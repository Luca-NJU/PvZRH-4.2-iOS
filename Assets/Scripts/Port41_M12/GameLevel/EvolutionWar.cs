using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using PlantType = MixData.PlantType;
using Towards = Corner.Towards;
using BulletType = CreateBullet.BulletType;
using Layer = PlaceRule.Layer;
using BoardTag = Board.BoardTag;
using RhythmLevelData = RhythmGame.RhythmLevelData;
using EvolutionConfig = PlantEvolution.PlantEvolutionConfigLoader.EvolutionConfig;
using GameLevel;
using GameLevel.Scene;
using GameLevel.IZ;
using GameLevel.EventNodes;
using GameLevel.OnLine;

namespace GameLevel
{
    public class EvolutionWar : ChallengeLevelData
    {
        public class BigSkill
        {
            public string name;
            public float cd;
        }

        public class PlantConfig
        {
            public PlantType PlantType;
            public int cost;
            public float cd;
            public PlantConfig() { }
        }

        public enum Stage
        {
            Stage1 = 0, Stage2 = 1, Stage3 = 2, Stage4 = 3, Stage5 = 4
        }

        public class WarConfig
        {
            public BigSkill BigSkill { get; set; }
            public List<PlantConfig> Plants { get; set; } = new List<PlantConfig>();
            public Stage Stage { get; set; }
            public int UpgradeCost { get; set; }
            public List<ZombieConfig> Zombies { get; set; } = new List<ZombieConfig>();
            public WarConfig() { }
        }

        public class ZombieConfig
        {
            public ZombieType ZombieType;
            public int attackDamage;
            public int cost;
            public float cd;
            public ZombieConfig() { }
        }

        private float AITime;
        private Board runningBoard;
        private SpecialCard upgradeCard;
        private UIButton upgradeButton;
        private readonly Dictionary<Stage, WarConfig> configs = new Dictionary<Stage, WarConfig>();

        private int AIExperience { get; set; }
        private int AIMoney { get; set; }
        private Stage AIStage { get; set; }
        protected override ChallengeLevel Level => (ChallengeLevel)192;
        public override int MaxWave => 100;
        public override string Name => "战争进化史";
        private int PlayerExperience { get; set; }
        private int PlayerMoney { get; set; }
        private Stage PlayerStage { get; set; }
        public override SceneType SceneType => (SceneType)27;

        public EvolutionWar() { }

        public void AIUpdate()
        {
            var board = runningBoard;
            if (board == null || board != Board.Instance || board.over || board.droppedAwardOrOver
                || board.theWave >= board.theMaxWave || !M16WorldPointer.CanPlay) return;
            AITime += Time.deltaTime;
            if (AITime < 12f) return;
            AITime = 0f;
            int row = UnityEngine.Random.Range(0, board.roadNum);
            if (board.createZombie != null && board.createZombie.SetZombie(0, row, (int)AIStage, 9.9f) != null)
                board.theWave++;
        }

        private SpecialCard CreateCoolCard(string name, int cost, Action<SpecialCard> action, float cd)
        {
            var card = SpecialCard.GetCard(FunctionCardType.InfoCard);
            if (card == null) return null;
            card.name = name;
            card.theSeedCost = cost;
            card.cool = true;
            card.fullCD = card.CD = cd;
            card.onClickedThis = action;
            return card;
        }

        private SpecialCard CreateInfoCard(string name, int cost, Action<SpecialCard> action, string text = "")
        {
            var card = SpecialCard.GetCard(FunctionCardType.InfoCard);
            if (card == null) return null;
            card.name = name;
            card.theSeedCost = cost;
            card.onClickedThis = action;
            return card;
        }

        private async void MainUpdate(Board board)
        {
            if (board == null) return;
            var token = board.GetCancellationTokenOnDestroy();
            try
            {
                while (board != null && !token.IsCancellationRequested)
                {
                    await UniTask.Yield(PlayerLoopTiming.Update, token);
                    if (board == null || Board.Instance != board || board.over || board.droppedAwardOrOver) break;
                    AIUpdate();
                }
            }
            catch (OperationCanceledException)
            {
            }
        }

        public override void OnBoardAwake(Board board)
        {
            base.OnBoardAwake(board);
            if (board == null) return;
            board.boardTag.evolutionWar = true;
            board.boardTag.disableInInterlude = true;
            board.boardTag.disableSummonZombie = true;
            board.boardTag.disableNormalSun = true;
            board.theMaxWave = MaxWave;
            board.timeUntilNextWave = 10f;
        }

        public override void OnBoardStart(Board board)
        {
            base.OnBoardStart(board);
            if (board == null || board == runningBoard) return;
            runningBoard = board;
            AITime = 0f;
            PlayerStage = Stage.Stage1;
            AIStage = Stage.Stage1;
            upgradeCard = null;
            upgradeButton = null;
            MainUpdate(board);
        }

        public override void OnAnimUIOver(Board board)
        {
            base.OnAnimUIOver(board);
            var hud = InGameUI.Instance;
            if (board == null || board != runningBoard || hud == null || upgradeCard != null || upgradeButton != null)
                return;

            bool hasFreeSlot = hud.seed != null && hud.seed.Any(slot =>
                slot != null && slot.GetComponentInChildren<CardUI>(true) == null);
            if (hasFreeSlot && InitBoard.Instance?.CreateCard(FunctionCardType.InfoCard) is SpecialCard card)
            {
                upgradeCard = card;
                card.onClickedThis = _ => UpgradeStage();
            }
            else
            {
                upgradeButton = hud.CreateLeftButton("进化阶段", _ => UpgradeStage());
            }
            UpdateUpgradeControl();
        }

        private int UpgradeCost => PlayerStage == Stage.Stage5 ? 0 : 500 * ((int)PlayerStage + 1);

        private void UpdateUpgradeControl()
        {
            int stage = (int)PlayerStage + 1;
            string title = $"进化阶段 {stage}";
            string cost = PlayerStage == Stage.Stage5 ? "等级已满" : UpgradeCost.ToString();
            if (upgradeCard != null)
            {
                upgradeCard.name = title;
                upgradeCard.theSeedCost = UpgradeCost;
                var label = upgradeCard.transform.Find("Text")?.GetComponent<TextMeshProUGUI>();
                if (label != null) label.text = title;
                var price = upgradeCard.transform.Find("Cost")?.GetComponent<TextMeshProUGUI>();
                if (price != null) price.text = cost;
            }
            else if (upgradeButton != null)
            {
                var label = upgradeButton.GetComponentInChildren<TextMeshProUGUI>(true);
                if (label != null) label.text = $"{title} ({cost})";
            }
        }

        private void UpgradeStage()
        {
            var board = runningBoard;
            if (board == null || board != Board.Instance || board.over || board.droppedAwardOrOver
                || !M16WorldPointer.CanPlay) return;
            if (PlayerStage == Stage.Stage5)
            {
                GameAPP.PlaySound(26);
                InGameText.Instance?.ShowText("等级已满", 2f, -400f);
                return;
            }
            int price = Mathf.RoundToInt(Lawnf.TravelDebuff(37) ? UpgradeCost * 1.5f : UpgradeCost);
            if (board.theSun < price)
            {
                GameAPP.PlaySound(26);
                InGameText.Instance?.ShowText("阳光不足", 2f, -400f);
                return;
            }
            board.UseSun(UpgradeCost);
            PlayerStage++;
            UpdateUpgradeControl();
        }
    }
}

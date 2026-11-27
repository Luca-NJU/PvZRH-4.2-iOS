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
    public class ChestChallenge : ChallengeLevelData
    {
        public class CommissionConfig
        {
            public int cost;
            public float cd;
            public int count;
            public int rewardWeight;
        }

        public class GamblingConfig
        {
            public string name;
            public string description;
            public int cost;
            public float cd;
            public int chestCount;
            public List<GamblingReward> rewards = new List<GamblingReward>();
            public GamblingConfig() { }
        }

        public class GamblingReward
        {
            public int matchCount;
            public string message;
            public int rewardId;
            public int sunReward;
            public int extraReward;
            public GamblingReward() { }
        }

        private readonly Dictionary<string, SpecialCard> lockedCards = new Dictionary<string, SpecialCard>();
        private readonly HashSet<string> unlockedCards = new HashSet<string>();
        private int luckyLevel;
        private SpecialCard luckyInfoCard;
        private SpecialCard luckyUpgradeCard;

        protected override ChallengeLevel Level => (ChallengeLevel)191;
        public override int MaxWave => 100;
        public override string Name => "超级随机：随机箱子";
        public override SceneType SceneType => (SceneType)6;
        public override List<ZombieType> SpawnZombies => new List<ZombieType>
        {
            (ZombieType)105, (ZombieType)110, (ZombieType)215
        };

        public ChestChallenge() { }

        private void BuyChest(SpecialCard card, TreasureDifficulty difficulty)
        {
            var b = Board.Instance;
            if (b == null || card == null || b.over || b.droppedAwardOrOver || !M16WorldPointer.CanPlay) return;
            if (!CanPay(b, card.theSeedCost)) return;
            if (!CheckPositionAvailable()) return;
            const int chestPlantId = 1410;
            var template = GameAPP.plantPrefab[chestPlantId];
            if (b.createPlant == null || template == null || !template.TryGetComponent<Pumpiner>(out _))
                return;
            var go = b.createPlant.SetPlant(0, 0, chestPlantId);
            var pumpiner = go != null ? go.GetComponent<Pumpiner>() : null;
            if (pumpiner == null)
            {
                InGameText.Instance?.ShowText("当前无法放置箱子", 2f, -400f);
                return;
            }
            b.UseSun(card.theSeedCost);
            var effective = (TreasureDifficulty)Mathf.Min((int)TreasureDifficulty.Fate, (int)difficulty + luckyLevel / 3);
            var pool = TreasureData.GetLastPool(effective);
            int count = 2 + Mathf.Min(3, (int)difficulty + luckyLevel / 2);
            for (int i = 0; i < count && pool != null && pool.Count > 0; i++)
                pumpiner.Add(pool[UnityEngine.Random.Range(0, pool.Count)], ignoreStack: true);
            Vector3 pos = pumpiner.transform.position;
            CreateParticle.SetParticle(11, pos, 0);
            GameAPP.PlaySound(30, 0.6f, 1.0f);
            if (pool != null && pool.Count > 0)
                Lawnf.SetDroppedCard((Vector2)pos + new Vector2(0.3f, 0f), pool[UnityEngine.Random.Range(0, pool.Count)], 0);
        }

        private bool CheckPositionAvailable()
        {
            if (Lawnf.Get1x1Plants(0, 0).Count > 0)
            {
                InGameText.Instance?.ShowText("1-1被占用了，请先清空该格子的植物", 5f, -400f);
                return false;
            }
            return true;
        }

        private void CreateChestBuyingCards()
        {
            CreateInfoCard("购买木质箱子", 100, c => BuyChest(c, TreasureDifficulty.Normal), "购买木质箱子");
            CreateInfoCard("购买白银箱子", 500, c => BuyChest(c, TreasureDifficulty.Hard), "购买白银箱子");
            CreateInfoCard("购买黄金箱子", 1000, c => BuyChest(c, TreasureDifficulty.Hell), "购买黄金箱子");
            CreateInfoCard("购买钻石箱子", 1500, c => BuyChest(c, TreasureDifficulty.Upgrade), "购买钻石箱子");
        }

        private void CreateCommissionCards(Board board)
        {
            var easy = new CommissionConfig { cost = 500, cd = 7.5f, count = 1, rewardWeight = 1 };
            var normal = new CommissionConfig { cost = 1000, cd = 30f, count = 2, rewardWeight = 2 };
            var hard = new CommissionConfig { cost = 3000, cd = 50f, count = 3, rewardWeight = 3 };
            CreateCoolCard("简单委托", -easy.cost, c => ExecuteCommission(c, board, easy), easy.cd);
            CreateCoolCard("普通委托", -normal.cost, c => ExecuteCommission(c, board, normal), normal.cd);
            CreateCoolCard("困难委托", -hard.cost, c => ExecuteCommission(c, board, hard), hard.cd);
        }

        private void ExecuteCommission(SpecialCard card, Board board, CommissionConfig config)
        {
            var b = board != null ? board : Board.Instance;
            if (b == null || b != Board.Instance || b.over || b.droppedAwardOrOver
                || config == null || !M16WorldPointer.CanPlay) return;
            card.StartCooldown();
            b.GetSun(config.cost);
            GameAPP.PlaySound(30, 0.5f, 1.0f);
            if (config.rewardWeight >= 2)
            {
                var pool = TreasureData.GetLastPool(config.rewardWeight >= 3 ? TreasureDifficulty.Hell : TreasureDifficulty.Hard);
                if (pool != null && pool.Count > 0)
                    Lawnf.SetDroppedCard(new Vector2(UnityEngine.Random.Range(-1f, 1f), 0f), pool[UnityEngine.Random.Range(0, pool.Count)], 0);
            }
            InGameText.Instance?.ShowText($"委托完成！获得 {config.cost} 阳光", 2.5f, -400f);
        }

        private SpecialCard CreateCoolCard(string name, int cost, Action<SpecialCard> action, float cd)
        {
            var cardUI = InitBoard.Instance != null
                ? InitBoard.Instance.CreateCard(FunctionCardType.InfoCard)
                : SpecialCard.GetCard(FunctionCardType.InfoCard);
            var card = cardUI as SpecialCard;
            if (card == null) return null;
            ConfigureSpecialCard(card, name, cost, action);
            card.cool = true;
            card.DeferCooldown = true;
            card.fullCD = card.CD = cd;
            return card;
        }

        private void CreateGamblingCards()
        {
            var c1 = new GamblingConfig { name = "小赌一手", description = "送你一个箱子，如果里面有两个相同的植物则获得二等奖，有三个相同则获得一等奖", cost = 200, cd = 3f, chestCount = 3 };
            var c2 = new GamblingConfig { name = "开就别怕", description = "送你一个箱子，根据相同植物数量获得不同等级奖励", cost = 1000, cd = 7.5f, chestCount = 5 };
            var c3 = new GamblingConfig { name = "怕就别开", description = "高风险高回报赌箱", cost = 5000, cd = 15f, chestCount = 5 };
            var c4 = new GamblingConfig { name = "生死有命", description = "终极赌箱", cost = 20000, cd = 30f, chestCount = 5 };
            CreateCoolCard(c1.name, c1.cost, card => SetupGamblingChest(card, c1), c1.cd);
            CreateCoolCard(c2.name, c2.cost, card => SetupGamblingChest(card, c2), c2.cd);
            CreateCoolCard(c3.name, c3.cost, card => SetupGamblingChest(card, c3), c3.cd);
            CreateCoolCard(c4.name, c4.cost, card => SetupGamblingChest(card, c4), c4.cd);
        }

        private SpecialCard CreateInfoCard(string name, int cost, Action<SpecialCard> action, string text = "")
        {
            var cardUI = InitBoard.Instance != null
                ? InitBoard.Instance.CreateCard(FunctionCardType.InfoCard)
                : SpecialCard.GetCard(FunctionCardType.InfoCard);
            var card = cardUI as SpecialCard;
            if (card == null) return null;
            ConfigureSpecialCard(card, name, cost, action);
            return card;
        }

        private void ConfigureSpecialCard(SpecialCard card, string name, int cost, Action<SpecialCard> action)
        {
            card.name = name;
            card.theSeedCost = cost;
            card.onClickedThis = action;
            var textTmp = card.transform.Find("Text")?.GetComponent<TMPro.TextMeshProUGUI>();
            if (textTmp != null) textTmp.text = name;
            var costTmp = card.transform.Find("Cost")?.GetComponent<TMPro.TextMeshProUGUI>();
            if (costTmp != null) costTmp.text = cost >= 0 ? cost.ToString() : $"+{-cost}";
            if (card.transform.parent != null && card.transform.parent != InGameUI.Instance?.transform)
                InGameHudControls.Pin(card.gameObject, card.transform.parent, new Vector2(0.5f, 0.5f), Vector2.zero, 0.45f);
            lockedCards[name] = card;
        }

        private void HideCard(string cardName)
        {
            if (lockedCards.TryGetValue(cardName, out var c) && c != null)
                c.gameObject.SetActive(false);
        }

        public override void OnAnimUIOver(Board board)
        {
            base.OnAnimUIOver(board);
            if (board != null) board.maxSun = 1000000;
            InGameText.Instance?.ShowText("点击南瓜可以打开箱子\n卡槽上有许多功能卡牌供你使用\n赚取一百万阳光以获取胜利", 10f, -400f);
        }

        public override void OnBoardAwake(Board board)
        {
            base.OnBoardAwake(board);
            if (board == null) return;
            board.boardTag.isSuperRandom = true;
            board.boardTag.enableAllTravelPlant = true;
            board.boardTag.disableSelectCard = true;
            TravelMgr.Instance?.GetNormalBuff(1000);
        }

        public override void OnBoardStart(Board board)
        {
            base.OnBoardStart(board);
            if (board == null) return;
            luckyLevel = 0;
            lockedCards.Clear();
            unlockedCards.Clear();
            CreateChestBuyingCards();
            CreateGamblingCards();
            CreateCommissionCards(board);
            luckyInfoCard = CreateInfoCard("查看幸运", 0, ShowLuckyInfo, "查看当前幸运值");
            luckyUpgradeCard = CreateInfoCard("升级幸运值", 500, UpgradeLucky, "提高稀有掉落概率");
            HideCard("购买白银箱子");
            HideCard("开就别怕");
            HideCard("简单委托");
            HideCard("购买黄金箱子");
            HideCard("怕就别开");
            HideCard("普通委托");
            HideCard("购买钻石箱子");
            HideCard("生死有命");
            HideCard("困难委托");
            SetupCardUnlockSystem(board);
        }

        private void ShowLuckyInfo(SpecialCard _)
        {
            int nextCost = 500 * (luckyLevel + 1);
            InGameText.Instance?.ShowText($"当前幸运等级：Lv.{luckyLevel}\n下次升级消耗：{nextCost} 阳光", 3f, -400f);
        }

        private async void SetupCardUnlockSystem(Board board)
        {
            if (board == null) return;
            var token = board.GetCancellationTokenOnDestroy();
            bool silverUnlocked = false;
            bool goldUnlocked = false;
            bool diamondUnlocked = false;
            try
            {
                while (board != null && !token.IsCancellationRequested)
                {
                    await UniTask.Delay(1000, false, PlayerLoopTiming.Update, token);
                    if (board == null || Board.Instance != board || board.over || board.droppedAwardOrOver) break;
                    if (!M16WorldPointer.CanPlay) continue;
                    if (!silverUnlocked && board.theWave > 8) board.theWave = 8;
                    else if (!goldUnlocked && board.theWave > 18) board.theWave = 18;
                    else if (!diamondUnlocked && board.theWave > 28) board.theWave = 28;
                    if (board.theWave > 98) board.theWave = 98;

                    int sun = board.theSun;
                    if (sun >= 2000 && !silverUnlocked)
                    {
                        UnlockCard("购买白银箱子");
                        UnlockCard("开就别怕");
                        UnlockCard("简单委托");
                        silverUnlocked = true;
                        InGameText.Instance?.ShowText("你已经有一定资本了，给你多开几个卡牌玩玩", 5f, -400f);
                    }
                    if (sun >= 10000 && !goldUnlocked)
                    {
                        UnlockCard("购买黄金箱子");
                        UnlockCard("怕就别开");
                        UnlockCard("普通委托");
                        goldUnlocked = true;
                        InGameText.Instance?.ShowText("赚取到了足够的资本，现在能够尝试更高级的挑战了", 5f, -400f);
                    }
                    if (sun >= 100000 && !diamondUnlocked)
                    {
                        UnlockCard("购买钻石箱子");
                        UnlockCard("生死有命");
                        UnlockCard("困难委托");
                        diamondUnlocked = true;
                        InGameText.Instance?.ShowText("所有功能已开放，加油获取胜利吧", 5f, -400f);
                    }
                    if (sun >= 1000000)
                    {
                        BoardVictory.Win(board);
                        break;
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
        }

        private void SetupGamblingChest(SpecialCard card, GamblingConfig config)
        {
            var b = Board.Instance;
            if (b == null || card == null || config == null || b.over || b.droppedAwardOrOver
                || !M16WorldPointer.CanPlay || !CanPay(b, config.cost)) return;
            b.UseSun(config.cost);
            card.StartCooldown();
            GameAPP.PlaySound(30, 0.6f, 1.0f);
            CreateParticle.SetParticle(11, Vector3.zero, 2);

            var pool = new List<PlantType> { PlantType.Peashooter, PlantType.SunFlower, PlantType.CherryBomb, PlantType.WallNut, (PlantType)901, (PlantType)903 };
            var counts = new Dictionary<PlantType, int>();
            int maxMatch = 0;
            PlantType best = pool[0];
            for (int i = 0; i < Mathf.Max(1, config.chestCount); i++)
            {
                var p = pool[UnityEngine.Random.Range(0, pool.Count)];
                counts.TryGetValue(p, out int cur);
                cur++;
                counts[p] = cur;
                if (cur > maxMatch) { maxMatch = cur; best = p; }
            }

            if (maxMatch >= 3)
            {
                int bonus = config.cost * 4 + luckyLevel * 200;
                b.GetSun(bonus);
                Lawnf.SetDroppedCard(Vector2.zero, best, 0);
                InGameText.Instance?.ShowText($"{config.name} 一等奖！获得 {bonus} 阳光与 {Lawnf.GetName((int)best)} 卡牌", 3f, -400f);
            }
            else if (maxMatch == 2)
            {
                int bonus = Mathf.RoundToInt(config.cost * 1.5f);
                b.GetSun(bonus);
                InGameText.Instance?.ShowText($"{config.name} 二等奖！获得 {bonus} 阳光", 2.5f, -400f);
            }
            else
            {
                int consolation = Mathf.Max(50, config.cost / 4);
                b.GetSun(consolation);
                InGameText.Instance?.ShowText($"{config.name} 未中奖，返还 {consolation} 阳光", 2.5f, -400f);
            }
        }

        private void UnlockCard(string cardName)
        {
            unlockedCards.Add(cardName);
            if (lockedCards.TryGetValue(cardName, out var c) && c != null)
                c.gameObject.SetActive(true);
            InGameText.Instance?.ShowText("解锁新卡牌：" + cardName, 2f, -400f);
        }

        private static bool CanPay(Board board, int cost)
        {
            int price = Mathf.RoundToInt(Lawnf.TravelDebuff(37) ? cost * 1.5f : cost);
            if (board.theSun >= price) return true;
            InGameText.Instance?.ShowText("阳光不足", 2f, -400f);
            GameAPP.PlaySound(26, 0.5f, 1.0f);
            return false;
        }

        private void UpgradeLucky(SpecialCard card)
        {
            var b = Board.Instance;
            int cost = card != null ? card.theSeedCost : 500 * (luckyLevel + 1);
            if (b == null || b.over || b.droppedAwardOrOver || !M16WorldPointer.CanPlay || !CanPay(b, cost))
                return;
            b.UseSun(cost);
            luckyLevel++;
            int nextCost = 500 * (luckyLevel + 1);
            if (card != null)
            {
                card.theSeedCost = nextCost;
                var costTmp = card.transform.Find("Cost")?.GetComponent<TMPro.TextMeshProUGUI>();
                if (costTmp != null) costTmp.text = nextCost.ToString();
            }
            GameAPP.PlaySound(30, 0.6f, 1.0f);
            CreateParticle.SetParticle(11, Vector3.zero, 2);
            InGameText.Instance?.ShowText($"幸运等级提升至 Lv.{luckyLevel}！", 3f, -400f);
        }
    
        private async void ProcessGamblingResult(PumpinerChestMenu menu, GamblingConfig config)
        {
            var b = Board.Instance;
            if (b == null || config == null) return;
            await UniTask.Delay(150);
            int rewardSun = config.cost * 2 + luckyLevel * 150;
            b.GetSun(rewardSun);
            await SpawnItemsAsync(4, 2, 0, Mathf.Clamp(config.chestCount, 1, 5), 25);
            InGameText.Instance?.ShowText($"{config.name} 结算完成：+{rewardSun} 阳光", 2.5f, -400f);
        }

        private async UniTask SpawnItemsAsync(int column, int row, int itemType, int totalCount, int sunValue = 1)
        {
            var b = Board.Instance;
            if (b == null || totalCount <= 0) return;
            var token = b.GetCancellationTokenOnDestroy();
            for (int i = 0; i < totalCount; i++)
            {
                if (token.IsCancellationRequested || b == null) break;
                Vector3 p = new Vector3(Lawnf.GetBoxXFromColumn(column), Lawnf.GetBoxYFromRow(row), 0f);
                if (CreateCoin.Instance != null)
                    CreateCoin.Instance.SetCoin(column, row, itemType, sunValue, p);
                await UniTask.Delay(80, false, PlayerLoopTiming.Update, token);
            }
        }
}
}

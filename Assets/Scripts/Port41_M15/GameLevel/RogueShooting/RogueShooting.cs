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
using UnityEngine.Networking;
using UnityEngine.Pool;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using SortingGroup = UnityEngine.Rendering.SortingGroup;
using SkeletonRenderer = Spine.Unity.SkeletonRenderer;
using PlantType = MixData.PlantType;
using Towards = Corner.Towards;
using BulletType = CreateBullet.BulletType;
using Layer = PlaceRule.Layer;
using BoardTag = Board.BoardTag;
using BLiveConfig = OpenBLive.Runtime.BLiveConfig;
using WorkView = HoverGardenInterface.WorkView;
using Indicator = HoverGardenInterface.Indicator;
using Core;
using GameLevel;
using GameLevel.Scene;
using GameLevel.IZ;
using GameLevel.Abyss;
using GameLevel.Tower;
using GameLevel.OnLine;
using GameLevel.EventNodes;
using GameLevel.RogueShooting;
using GameLevel.RogueShooting.CurseBuffs;
using AdvBuffData;
using ZenGarden;
using UI;

namespace GameLevel.RogueShooting
{
    public class RogueShooting : ChallengeLevelData
    {
        public override int CardCount => 1;
        protected override ChallengeLevel Level => (ChallengeLevel)140;
        public override int MaxWave => 100;
        public override string Name => "诸神：进化，推荐难度0~3";
        public override List<ZombieType> SpawnZombies => new List<ZombieType>
        {
            (ZombieType)0, (ZombieType)2, (ZombieType)4, (ZombieType)8, (ZombieType)5, (ZombieType)9,
            (ZombieType)16, (ZombieType)10, (ZombieType)35
        };

        public RogueShooting() { }

        private void CustomDifficulty()
        {
            var data = ShootingManager.Data;
            if (UIResourcesLoader.Push<MultipleChoiceMenu>(UIType.MultipleChoiceMenu, out var menu) == null) return;
            GameAPP.theGameStatus = (int)GameAPP.GameStatus.InInterlude;
            menu.RegisterWindow(4);
            menu.SetCancelable(false);
            menu.SetRefreshable(false);
            string[] names = { "简单", "普通", "困难", "炼狱" };
            for (int i = 0; i < names.Length; i++)
            {
                int diff = i;
                string desc = data != null ? data.DifficultyDescription(diff) : names[i];
                menu.RegisterOption(names[i], desc, () =>
                {
                    if (ShootingManager.Instance != null)
                    {
                        ShootingManager.Instance.difficulty = diff;
                        ShootingManager.Instance.hellMode = diff >= 3;
                    }
                    menu.PopMenu();
                    CustomStage();
                });
            }
        }

        private void CustomStage()
        {
            var data = ShootingManager.Data;
            if (UIResourcesLoader.Push<MultipleChoiceMenu>(UIType.MultipleChoiceMenu, out var menu) == null)
            {
                GameAPP.theGameStatus = (int)GameAPP.GameStatus.InGame;
                return;
            }
            menu.RegisterWindow(5);
            menu.SetCancelable(false);
            menu.SetRefreshable(false);
            string[] names = { "诸神的挑战", "大帅的复仇", "僵王的复仇", "黄金僵王的复仇", "无尽的复仇" };
            for (int i = 0; i < names.Length; i++)
            {
                int stg = i;
                int stageLimit = stg == 4 ? int.MaxValue : stg;
                string desc = data != null ? data.StageDescription(stageLimit) : names[i];
                menu.RegisterOption(names[i], desc, () =>
                {
                    if (ShootingManager.Instance != null)
                    {
                        ShootingManager.Instance.endless = stg == 4;
                        ShootingManager.Instance.maxStage = stageLimit;
                    }
                    menu.PopMenu();
                    GameAPP.theGameStatus = (int)GameAPP.GameStatus.InGame;
                });
            }
        }

        public override void OnAnimUIOver(Board board)
        {
            base.OnAnimUIOver(board);
            if (board == null) return;
            var hud = InGameUIMgr.Instance;
            var manager = board.GetComponent<GodManager>();
            if (hud == null || manager == null) return;
            var starter = GodManager.godData.selectedPlant;
            if (!GodEvolution.Evolutions.ContainsKey(starter)) starter = PlantType.Peashooter;
            var slots = (GameObject[])hud.cardOnBank.Clone();
            foreach (var entry in slots)
            {
                if (entry == null || !entry.TryGetComponent<CardUI>(out var card) || card.thePlantType == starter) continue;
                hud.RemoveCardFromBank(entry);
                entry.SetActive(false);
                UnityEngine.Object.Destroy(entry);
            }
            var packet = hud.CreateAndAddCard((int)starter, quick: true);
            manager.RegisterStageCard(packet, starter);
            if (Level == (ChallengeLevel)140) SelectPlantCount();
        }

        public override void OnBoardAwake(Board board)
        {
            base.OnBoardAwake(board);
            if (board == null) return;
            board.boardTag.isShooting = true;
            board.boardTag.rogueShooting = true;
            GodManager.LoadRoutes();
            if (!board.TryGetComponent<GodManager>(out _)) board.gameObject.AddComponent<GodManager>();
            if (!board.TryGetComponent<ShootingManager>(out _)) board.gameObject.AddComponent<ShootingManager>();
            if (TravelMgr.Instance != null)
            {
                TravelMgr.Instance.GetNormalBuff((AdvBuff)1000);
                TravelMgr.Instance.GetNormalBuff((AdvBuff)1018);
                TravelMgr.Instance.GetNormalBuff((AdvBuff)257);
            }
        }

        public override bool GameOver(Board board)
        {
            if (board != null && board.TryGetComponent<ShootingManager>(out var manager))
                manager.SettleGodCoins(GameResult.Defeat);
            return base.GameOver(board);
        }

        public override bool ClickCard(CardUI card)
        {
            var manager = GodManager.Instance;
            if (GameAPP.theGameStatus != (int)GameAPP.GameStatus.InGame || manager == null || !manager.HandlesCard(card))
                return false;
            manager.ClickCard(card);
            return true;
        }

        public override void ReinforcePlant(Plant plant)
        {
            base.ReinforcePlant(plant);
            if (plant == null) return;
            plant.ModifyDamage(PlantDamageAdder.Shooting, 0.25f, true);
            if (TravelMgr.Instance != null && TravelMgr.Instance.data != null)
            {
                PlantType pt = (PlantType)plant.thePlantType;
                float dMult = TravelMgr.Instance.data.GetDamageMultiplier(pt);
                if (dMult > 0f) plant.ModifyDamage(PlantDamageAdder.Shooting, dMult, true);
                float spd = TravelMgr.Instance.data.GetSpeed(pt);
                if (spd > 0f) plant.AddSpeed(spd);
            }
        }

        public override void ReinforceZombie(Zombie zombie)
        {
            base.ReinforceZombie(zombie);
            if (zombie == null || ShootingManager.Instance == null) return;
            float hpMult = Mathf.Max(1f, ShootingManager.Instance.BaseHealthMulitpier);
            if (hpMult > 1f)
            {
                zombie.theMaxHealth = Mathf.RoundToInt(zombie.theMaxHealth * hpMult);
                zombie.theHealth = zombie.theMaxHealth;
            }
        }

        protected virtual void SelectPlantCount()
        {
            CustomDifficulty();
        }
    }
}

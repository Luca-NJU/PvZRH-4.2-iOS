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
    public abstract class TravelAdvantureLevelData : LevelData
    {
        private List<PlantType> plants = new List<PlantType>();

        protected virtual TravelAdvanture Level => default(TravelAdvanture);
        public override int LevelNumber => (int)Level;
        public override LevelType LevelType => LevelType.TravelAdvanture;
        public override string Name => "旅行冒险 " + Lawnf.GetName(PlantType);
        public override List<PlantType> PreselectCards => plants;
        private PlantType PlantType => Enum.TryParse<PlantType>(Level.ToString(), out var pt) ? pt : PlantType.DoomGatling;

        protected TravelAdvantureLevelData()
        {
        }

        private void AddPlant(PlantType thePlantType)
        {
            if (plants.Contains(thePlantType)) return;
            plants.Add(thePlantType);
            TravelMgr.Instance?.UnlockPlant((TravelUnlocks)0);
            if (TravelDictionary.PlantInfo.TryGetValue(thePlantType, out var info))
            {
                if (info.Item2 is AdvBuff b1) TravelMgr.Instance?.GetNormalBuff(b1);
                if (info.Item3 is AdvBuff b2) TravelMgr.Instance?.GetNormalBuff(b2);
            }
        }

        public override void OnBoardAwake(Board board)
        {
            base.OnBoardAwake(board);
            if (board != null && board.config != null)
            {
                board.config.zombieCountMultiplier = 5f;
                board.config.tipTime = 10f;
            }
        }

        public override void OnBoardStart(Board board)
        {
            base.OnBoardStart(board);
            if (board == null) return;
            plants = new List<PlantType>();
            if (GameAPP.config?.travelLevelCompleted_runTime != null)
            {
                var ordered = GameAPP.config.travelLevelCompleted_runTime.OrderBy(t => (int)t);
                foreach (var ta in ordered)
                {
                    if ((int)ta < (int)Level && Enum.TryParse<PlantType>(ta.ToString(), out var pt))
                        AddPlant(pt);
                }
            }
            AddPlant(PlantType);
            if (SeedLibrary.Instance != null)
            {
                SeedLibrary.Instance.CreateNewTypeofCards("UltimateCards", new List<PlantType>(plants), OnCreateUltimateCard, true, "究极植物");
                SeedLibrary.Instance.ShowCards("UltimateCards");
            }
            InGameText.Instance?.TimeOver();
            EventManager.AddListener(GameEvent.BoardWaveAdd, () =>
            {
                if (Board.Instance == board) OnWaveAdd();
            }, board);
        }

        private void OnCreateUltimateCard(CardUI card)
        {
            if (card == null) return;
            var pd = PlantData.plantData;
            int cost = card.theSeedType >= 0 && card.theSeedType < pd.Length ? Mathf.RoundToInt(pd[card.theSeedType].cardPrice) : card.theSeedCost;
            card.fullCD = card.CD = 90f;
            card.theSeedCost = cost;
            if (TypeMgr.IsNut((PlantType)card.theSeedType))
                card.fullCD = card.CD = Mathf.Max(7.5f, card.fullCD);
            else
                card.fullCD = card.CD = Mathf.Min(30f, card.fullCD);
        }

        protected virtual void OnWaveAdd()
        {
            InGameText.Instance?.ShowText("大波僵尸即将来袭！", 3f, -400f);
        }

        public override void ReinforceZombie(Zombie zombie)
        {
            base.ReinforceZombie(zombie);
            if (zombie != null && !TypeMgr.UltimateZombie(zombie.theZombieType))
                Lawnf.SetZombieHealth(zombie, 4f);
        }
    }
}

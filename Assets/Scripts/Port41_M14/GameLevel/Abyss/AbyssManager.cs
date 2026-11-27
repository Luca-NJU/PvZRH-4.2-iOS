using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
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
using Core;
using GameLevel;
using GameLevel.Scene;
using GameLevel.IZ;
using GameLevel.Abyss;
using GameLevel.Tower;
using GameLevel.OnLine;
using GameLevel.EventNodes;
using GameLevel.RogueShooting;
using AdvBuffData;
using UI;
using TaskType = TreasureTask.TaskType;
using Command = MultipleChoiceMenu3.Command;
using Option = MultipleChoiceMenu3.Option;
using ItemGainEffect = TravelRogueManager.ItemGainEffect;

namespace GameLevel.Abyss
{
    public class AbyssManager : Singleton<AbyssManager>
    {
        public readonly Dictionary<ZombieBuff, ValueTuple<string, int>> ZombieBuffDescription =
            new Dictionary<ZombieBuff, ValueTuple<string, int>>();

        private static AbyssData data;
        private static EvolutionModeSaves dataStore;
        private readonly ConditionalWeakTable<Plant, object> reinforcedPlants = new ConditionalWeakTable<Plant, object>();
        private static readonly object Reinforced = new object();
        private Board activeBoard;
        private Board zombieBuffBoard;
        private Board rewardedBoard;
        private bool rewardNeedsSave;

        public static AbyssData Data
        {
            get
            {
                var current = EvolutionModeSaves.Current;
                if (dataStore != current)
                {
                    data = current.LoadAbyss();
                    dataStore = current;
                }
                return data;
            }
        }

        public bool SaveProgress() => data != null && dataStore == EvolutionModeSaves.Current && dataStore.SaveAbyss(data);

        internal static void ReleaseCachedData()
        {
            data = null;
            dataStore = null;
        }

        public AbyssManager()
        {
        }
        private void ApplyBuffEffect(Board board)
        {
            if (board == null) return;
            foreach (var p in Lawnf.GetAllPlants(board)) ReinforcePlant(p);
        }
        internal void ApplyZombieBuffs(Board board, int level)
        {
            if (board == null || board.config == null || ReferenceEquals(zombieBuffBoard, board)) return;
            zombieBuffBoard = board;
            UpdateZombieBuff();
            if (level <= 5 || Data == null) return;

            var config = board.config;
            foreach (var buff in Data.zombieBuffs)
            {
                switch (buff)
                {
                    case ZombieBuff.Health1:
                    case ZombieBuff.Health2:
                    case ZombieBuff.Health3:
                        config.zombieHealthMultiplier += (int)buff;
                        break;
                    case ZombieBuff.Damage1:
                    case ZombieBuff.Damage2:
                    case ZombieBuff.Damage3:
                        config.zombieDamageMultiplier += ((int)buff - (int)ZombieBuff.Damage1 + 1) * 2;
                        break;
                    case ZombieBuff.Speed1:
                    case ZombieBuff.Speed2:
                    case ZombieBuff.Speed3:
                        config.zombieSpeedMultiplier += (int)buff - (int)ZombieBuff.Speed1 + 1;
                        break;
                }
            }
        }

        internal static bool TryGetZombieBuffDescription(ZombieBuff buff, out ValueTuple<string, int> info)
        {
            switch (buff)
            {
                case ZombieBuff.Health1: info = ("强健体魄I：全体僵尸血量增加100%", 1); return true;
                case ZombieBuff.Health2: info = ("强健体魄II：全体僵尸血量增加200%", 2); return true;
                case ZombieBuff.Health3: info = ("强健体魄III：全体僵尸血量增加300%", 3); return true;
                case ZombieBuff.Damage1: info = ("怒不可遏I：全体僵尸攻击增加200%", 1); return true;
                case ZombieBuff.Damage2: info = ("怒不可遏II：全体僵尸攻击增加400%", 2); return true;
                case ZombieBuff.Damage3: info = ("怒不可遏III：全体僵尸攻击增加600%", 3); return true;
                case ZombieBuff.Speed1: info = ("迅捷如风I：全体僵尸速度增加100%", 1); return true;
                case ZombieBuff.Speed2: info = ("迅捷如风II：全体僵尸速度增加200%", 2); return true;
                case ZombieBuff.Speed3: info = ("迅捷如风III：全体僵尸速度增加300%", 3); return true;
                default: info = default; return false;
            }
        }

        private void InitializeZombieBuffDescriptions()
        {
            foreach (ZombieBuff buff in Enum.GetValues(typeof(ZombieBuff)))
            {
                if (TryGetZombieBuffDescription(buff, out var info))
                    ZombieBuffDescription[buff] = info;
            }
        }

        public void OnBoardStart(Board board)
        {
            if (board == null || ReferenceEquals(activeBoard, board)) return;
            activeBoard = board;
            InitializeZombieBuffDescriptions();
            ApplyZombieBuffs(board, GameAPP.theBoardLevel);
            ApplyBuffEffect(board);
            EventManager.AddListener_obj(GameEvent.OnCardCreate, o => { if (o is CardUI c) OnCardCreate(c); }, activeBoard);
        }

        public void OnBoardEnd(Board board)
        {
            if (!ReferenceEquals(board, activeBoard)) return;
            EventManager.RemoveOwner(activeBoard);
            activeBoard = null;
            rewardedBoard = null;
            rewardNeedsSave = false;
            zombieBuffBoard = null;
            ZombieBuffDescription.Clear();
            ZombieBuffDescription.TrimExcess();
            ReleaseCachedData();
        }
        public void OnBoardWin(Board board)
        {
            if (board == null || (activeBoard != null && !ReferenceEquals(activeBoard, board))) return;
            if (ReferenceEquals(rewardedBoard, board))
            {
                if (rewardNeedsSave) rewardNeedsSave = !SaveProgress();
                return;
            }

            var progress = Data;
            if (progress == null) return;
            int wonLevel = GameAPP.theBoardLevel > 0 ? GameAPP.theBoardLevel : progress.arrivedLevel;
            progress.arrivedLevel = Mathf.Max(progress.arrivedLevel, wonLevel + 1);
            progress.GetTicket(Quality.Default, 1);
            if (wonLevel > 0 && wonLevel % 5 == 0)
                progress.GetTicket(Quality.silver, 1);
            if (wonLevel > 0 && wonLevel % 10 == 0)
                progress.GetTicket(Quality.gold, 1);
            rewardedBoard = board;
            rewardNeedsSave = true;
            UpdateZombieBuff(reroll: true);
            rewardNeedsSave = !SaveProgress();
        }
        private void OnCardCreate(CardUI card)
        {
            if (card == null) return;
            var pd = PlantDataManager.GetPlantData(card.theSeedType);
            int cost = Mathf.RoundToInt(pd.cardPrice);
            if (cost > 0)
            {
                int reduced = Lawnf.MultiplyPercent(cost, 85f);
                card.theSeedCost = Mathf.Max(25, reduced);
            }
        }
        public void ReinforcePlant(Plant plant)
        {
            if (plant == null || plant.thePlantHealth <= 0 || reinforcedPlants.TryGetValue(plant, out _)) return;
            reinforcedPlants.Add(plant, Reinforced);

            var reinforcement = Data?.reinforceDatas?.FirstOrDefault(entry => entry != null && (int)entry.thePlantType == plant.thePlantType);
            if (reinforcement != null)
            {
                if (reinforcement.healthLevel > 0)
                {
                    int bonusHealth = Mathf.RoundToInt(plant.thePlantMaxHealth * reinforcement.Health);
                    plant.thePlantMaxHealth += bonusHealth;
                    plant.thePlantHealth += bonusHealth;
                }
                if (reinforcement.damageLevel > 0)
                    EvoCompatExtensions.ModifyDamage(plant, PlantDamageAdder.AbyssBuff, reinforcement.Damage);
                if (reinforcement.speedLevel > 0 && plant.thePlantAttackInterval > 0.1f)
                    plant.thePlantAttackInterval = Mathf.Max(0.15f, plant.thePlantAttackInterval / (1f + reinforcement.Speed));
            }
            plant.thePlantMaxHealth = Mathf.Max(plant.thePlantMaxHealth, 400);
            plant.Recover(Mathf.Max(50, plant.thePlantMaxHealth / 10));
        }
        public void StartNewAdventure()
        {
            UpdateZombieBuff(reroll: true);
            if (Data != null) SaveProgress();
        }

        private void UpdateZombieBuff(bool reroll = false)
        {
            var progress = Data;
            if (progress == null) return;

            progress.zombies = (progress.zombies ?? new List<ZombieType>()).Distinct().ToList();
            var candidates = Enum.GetValues(typeof(ZombieBuff)).Cast<ZombieBuff>()
                .Where(buff => buff != ZombieBuff.None).ToList();
            int count = Mathf.Clamp((progress.arrivedLevel - 1) / 5, 0, candidates.Count);
            var savedBuffs = (progress.zombieBuffs ?? new List<ZombieBuff>())
                .Where(candidates.Contains).Distinct().ToList();
            if (!reroll && savedBuffs.Count == count)
            {
                progress.zombieBuffs = savedBuffs;
                return;
            }

            for (int i = 0; i < count; i++)
            {
                int choice = UnityEngine.Random.Range(i, candidates.Count);
                (candidates[i], candidates[choice]) = (candidates[choice], candidates[i]);
            }
            progress.zombieBuffs = candidates.Take(count).ToList();
        }
    }
}

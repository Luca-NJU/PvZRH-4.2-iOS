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
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Jobs;
using Unity.VisualScripting;
using UnityEngine.U2D;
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
using AutoChess;
using RhythmGame;
using RhythmGameEditor;
using VarietyFX;
using PVPScaryPot;
using HuaLun;
using UI;

namespace AutoChess
{
    public class SynergyManager : MonoBehaviour
    {
        public class SynergyConfig
        {
        public SynergyType synergyType;
        public string displayName;
        public int[] thresholds;
        public float[] level1Bonus;
        public float[] level2Bonus;
        public float[] level3Bonus;
        public string bonusDescription;
        
        public SynergyConfig() { }
        
        public float[] GetBonus(int level)
        {
            switch (level)
            {
                case 1: return level1Bonus;
                case 2: return level2Bonus;
                case 3: return level3Bonus;
                default: return null;
            }
        }

        public int GetLevel(int count)
        {
            if (thresholds == null) return 0;
            int lvl = 0;
            for (int i = 0; i < thresholds.Length; i++) if (count >= thresholds[i]) lvl = i + 1;
            return lvl;
        }

        }

        private Dictionary<SynergyType, int> currentSynergies = new Dictionary<SynergyType, int>();
        private Dictionary<SynergyType, int> activeSynergies = new Dictionary<SynergyType, int>();
        private Dictionary<PlantType, PlantData> plantDatas = new Dictionary<PlantType, PlantData>();
        private Dictionary<SynergyType, SynergyConfig> synergyConfigs = new Dictionary<SynergyType, SynergyConfig>();

        public event Action OnAllSynergiesRefreshed;
        public event Action<SynergyType, int> OnSynergyActivated;
        public event Action<SynergyType, int> OnSynergyChanged;
        public event Action<SynergyType> OnSynergyDeactivated;
        public IReadOnlyDictionary<SynergyType, int> ActiveSynergies => activeSynergies;
        public IReadOnlyDictionary<SynergyType, int> CurrentSynergies => currentSynergies;
        public static SynergyManager Instance { get; private set; }

        public SynergyManager()
        {
        }
        public void AddPlant(Plant plant)
        {
            if (plant == null) return;
            RecalculateAllSynergies();
        }
        public ValueTuple<float, float, float> ApplySynergyBonuses(PlantData plant, float baseAttack, float baseHP, float baseArmor)
        {
            float atkMul = 1f, hpMul = 1f, armAdd = 0f;
            if (plant == null) return (baseAttack, baseHP, baseArmor);
            foreach (var synergy in plant.Synergy)
            {
                if (!activeSynergies.ContainsKey(synergy)) continue;
                var b = GetSynergyBonus(synergy);
                if (b != null && b.Length > 0)
                {
                    atkMul += b[0];
                    if (b.Length > 1) hpMul += b[1];
                    if (b.Length > 2) armAdd += b[2];
                }
            }
            return (baseAttack * atkMul, baseHP * hpMul, baseArmor + armAdd);
        }
        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Awake()
        {
            Instance = this;
            InitializeSynergies();
        }
        private void CheckSynergyActivation(SynergyType synergyType)
        {
            int cnt = GetSynergyCount(synergyType);
            int lvl = synergyConfigs.TryGetValue(synergyType, out var cfg) && cfg != null
                ? cfg.GetLevel(cnt)
                : (cnt >= 6 ? 3 : (cnt >= 4 ? 2 : (cnt >= 2 ? 1 : 0)));
            activeSynergies.TryGetValue(synergyType, out var oldLvl);
            if (lvl > 0)
            {
                activeSynergies[synergyType] = lvl;
                if (oldLvl == 0) OnSynergyActivated?.Invoke(synergyType, lvl);
                else if (oldLvl != lvl) OnSynergyChanged?.Invoke(synergyType, lvl);
            }
        }
        private void CheckSynergyDeactivation(SynergyType synergyType)
        {
            int cnt = GetSynergyCount(synergyType);
            int lvl = synergyConfigs.TryGetValue(synergyType, out var cfg) && cfg != null
                ? cfg.GetLevel(cnt)
                : (cnt >= 6 ? 3 : (cnt >= 4 ? 2 : (cnt >= 2 ? 1 : 0)));
            if (lvl <= 0 && activeSynergies.Remove(synergyType))
                OnSynergyDeactivated?.Invoke(synergyType);
        }
        public void ClearAllSynergies()
        {
            currentSynergies.Clear();
            activeSynergies.Clear();
            OnAllSynergiesRefreshed?.Invoke();
        }
        public List<ValueTuple<string, int, int, string>> GetActiveSynergiesInfo()
        {
            var res = new List<ValueTuple<string, int, int, string>>();
            foreach (var kv in activeSynergies)
            {
                var cfg = GetSynergyConfig(kv.Key);
                res.Add((cfg?.displayName ?? kv.Key.ToString(), GetSynergyCount(kv.Key), kv.Value, cfg?.bonusDescription ?? ""));
            }
            return res;
        }
        public float[] GetSynergyBonus(SynergyType synergyType)
        {
            int lvl = GetSynergyLevel(synergyType);
            if (lvl <= 0) return null;
            if (synergyConfigs.TryGetValue(synergyType, out var cfg) && cfg != null)
                return cfg.GetBonus(lvl);
            return new[] { 0.1f * lvl, 0.15f * lvl, 5f * lvl };
        }
        public SynergyConfig GetSynergyConfig(SynergyType synergyType)
        {
            return synergyConfigs.TryGetValue(synergyType, out var cfg) ? cfg : null;
        }
        public int GetSynergyCount(SynergyType synergyType)
        {
            return currentSynergies.TryGetValue(synergyType, out var cnt) ? cnt : 0;
        }
        public string GetSynergyInfo()
        {
            var sb = new StringBuilder();
            foreach (var item in GetActiveSynergiesInfo())
                sb.AppendLine($"{item.Item1} ({item.Item2}) Lv.{item.Item3}");
            return sb.ToString();
        }
        public int GetSynergyLevel(SynergyType synergyType)
        {
            if (activeSynergies.TryGetValue(synergyType, out var lvl)) return lvl;
            int cnt = GetSynergyCount(synergyType);
            if (synergyConfigs.TryGetValue(synergyType, out var cfg) && cfg != null && cfg.thresholds != null)
            {
                int l = 0;
                for (int i = 0; i < cfg.thresholds.Length; i++) if (cnt >= cfg.thresholds[i]) l = i + 1;
                return l;
            }
            return cnt >= 6 ? 3 : (cnt >= 4 ? 2 : (cnt >= 2 ? 1 : 0));
        }
        private void InitializeSynergies()
        {
            InitializeSynergyConfigs();
        }
        private void InitializeSynergyConfigs()
        {
            if (synergyConfigs.Count > 0) return;
            foreach (SynergyType st in Enum.GetValues(typeof(SynergyType)))
            {
                synergyConfigs[st] = new SynergyConfig
                {
                    synergyType = st,
                    displayName = st.ToString(),
                    thresholds = new[] { 2, 4, 6 },
                    level1Bonus = new[] { 0.1f, 0.15f, 5f },
                    level2Bonus = new[] { 0.25f, 0.3f, 12f },
                    level3Bonus = new[] { 0.5f, 0.6f, 25f },
                    bonusDescription = st.ToString()
                };
            }
        }
        private static readonly Dictionary<int, List<SynergyType>> PlantSynergies = new PlantData[]
        {
            new Sunflower(), new ElectricOnion(), new Garlicfume(), new JalaCaltrop(),
            new GoldCorn(), new IceScaredy(), new JackboxStar()
        }.ToDictionary(plant => (int)plant.PlantType, plant => plant.Synergy);

        public void RecalculateAllSynergies()
        {
            currentSynergies.Clear();
            var board = GetComponent<Board>();
            if (board != null && board == Board.Instance)
            {
                foreach (var plant in Lawnf.GetAllPlants(board))
                {
                    if (plant == null || !plant.isActiveAndEnabled || plant.thePlantRow == 0
                        || !PlantSynergies.TryGetValue(plant.thePlantType, out var synergies)) continue;
                    foreach (var synergy in synergies)
                    {
                        if (synergy == SynergyType.None) continue;
                        currentSynergies[synergy] = GetSynergyCount(synergy) + 1;
                    }
                }
            }
            foreach (var syn in new List<SynergyType>(currentSynergies.Keys))
            {
                CheckSynergyActivation(syn);
                CheckSynergyDeactivation(syn);
            }
            foreach (var syn in new List<SynergyType>(activeSynergies.Keys))
                if (!currentSynergies.ContainsKey(syn)) CheckSynergyDeactivation(syn);
            OnAllSynergiesRefreshed?.Invoke();
        }
        public void RemovePlant(Plant plant)
        {
            if (plant == null) return;
            RecalculateAllSynergies();
        }
    }
}

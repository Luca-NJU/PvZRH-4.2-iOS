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

public class TravelMgr : MonoBehaviour
{
    public static Dictionary<SynergyType, BaseSynergyData> SynergysData = new Dictionary<SynergyType, BaseSynergyData>();
    public static Dictionary<InvestBuff, InvestBuffData> InvestBuffsData = new Dictionary<InvestBuff, InvestBuffData>();
    public static Dictionary<AdvBuff, BaseBuff<AdvBuff>> AdvBuffData = new Dictionary<AdvBuff, BaseBuff<AdvBuff>>();
    public static Dictionary<TravelDebuff, BaseBuff<TravelDebuff>> DeBuffData = new Dictionary<TravelDebuff, BaseBuff<TravelDebuff>>();
    private static TravelMgr _instance;
    private static readonly HashSet<AdvBuff> MiniBuffs = new HashSet<AdvBuff>
    {
        (AdvBuff)4000, (AdvBuff)4001, (AdvBuff)4002, (AdvBuff)4003, (AdvBuff)4004,
        (AdvBuff)4005, (AdvBuff)4006, (AdvBuff)4007, (AdvBuff)4008,
    };

    private EvolutionModeSaves saves;
    private Board activeBoard;
    private readonly List<BaseSynergyData> boardSynergies = new List<BaseSynergyData>();
    public TravelData data = new TravelData();
    public List<PlantType> ulockedPlants_temp = new List<PlantType>();
    public TravelPackage TravelPackage;
    public float damageReduction;
    public float luckyStrike;
    public float luckyDamage;
    public float damageAmplification;
    public bool plantZeroHealth;

    public int BasicDamage
    {
        get
        {
            int round = Board.Instance != null ? Math.Max(1, Board.Instance.theCurrentSurvivalRound) : 1;
            int diff = data != null ? data.difficulty : 0;
            return (int)(Mathf.Pow(1.05f, diff) * (round * 10000));
        }
    }
    public float DamageAmplification => (data != null ? data.damageAmplification : 0f) + damageAmplification;
    public static TravelMgr Instance
    {
        get
        {
            if (_instance == null)
            {
                if (GameAPP.gameAPP != null && GameAPP.gameAPP.TryGetComponent<TravelMgr>(out var persistent))
                    _instance = persistent;
                else
                    _instance = FindFirstObjectByType<TravelMgr>();
            }
            return _instance;
        }
    }

    public static TravelMgr EnsureInstance(Board fallbackBoard = null)
    {
        if (_instance != null) return _instance;
        if (GameAPP.gameAPP != null)
        {
            if (!GameAPP.gameAPP.TryGetComponent<TravelMgr>(out _instance))
                _instance = GameAPP.gameAPP.AddComponent<TravelMgr>();
            return _instance;
        }
        _instance = FindFirstObjectByType<TravelMgr>();
        if (_instance != null) return _instance;
        var boardHost = fallbackBoard != null ? fallbackBoard : Board.Instance;
        if (boardHost != null)
        {
            if (!boardHost.TryGetComponent<TravelMgr>(out _instance))
                _instance = boardHost.gameObject.AddComponent<TravelMgr>();
            return _instance;
        }
        var host = new GameObject("TravelMgrHost");
        if (Application.isPlaying) DontDestroyOnLoad(host);
        _instance = host.AddComponent<TravelMgr>();
        return _instance;
    }
    public float LuckyStrike => (data != null ? data.moreLuckyStrike : 0f) + luckyStrike;

    static TravelMgr()
    {
        try
        {
            var asm = typeof(TravelMgr).Assembly;
            Type[] types;
            try { types = asm.GetTypes(); }
            catch (ReflectionTypeLoadException ex) { types = ex.Types; }
            if (types == null) return;

            foreach (var t in types)
            {
                if (t == null || t.IsInterface || t.IsAbstract) continue;
                try
                {
                    if (typeof(BaseSynergyData).IsAssignableFrom(t))
                    {
                        if (Activator.CreateInstance(t) is BaseSynergyData syn)
                        {
                            var st = syn.GetSynergyType();
                            SynergysData[st] = syn;
                            if (SynergyManager.Instance != null)
                                syn.plantsContained = SynergyManager.Instance.GetAllPlantsBySynergy(st).ToHashSet();
                        }
                    }
                    else if (typeof(InvestBuffData).IsAssignableFrom(t))
                    {
                        if (Activator.CreateInstance(t) is InvestBuffData inv)
                            InvestBuffsData[inv.GetBuffType()] = inv;
                    }
                    else if (typeof(BaseBuff<AdvBuff>).IsAssignableFrom(t))
                    {
                        if (Activator.CreateInstance(t) is BaseBuff<AdvBuff> ab)
                            AdvBuffData[ab.BuffType] = ab;
                    }
                    else if (typeof(BaseBuff<TravelDebuff>).IsAssignableFrom(t))
                    {
                        if (Activator.CreateInstance(t) is BaseBuff<TravelDebuff> db)
                            DeBuffData[db.BuffType] = db;
                    }
                }
                catch { }
            }
        }
        catch { }
    }

    public TravelMgr()
    {
        if (data == null) data = new TravelData();
    }

    public void Clear()
    {
        if (!ReferenceEquals(activeBoard, null)) OnBoardEnd(activeBoard);
        EventManager.RemoveOwner(this);
        CancelInvoke();
        StopAllCoroutines();
        if (AdvBuffData != null && data != null && data.advBuffs != null)
        {
            foreach (var b in data.advBuffs)
                if (AdvBuffData.TryGetValue(b, out var impl)) impl?.EndRuntime();
        }
        if (DeBuffData != null && data != null && data.travelDebuffs != null)
        {
            foreach (var d in data.travelDebuffs)
                if (DeBuffData.TryGetValue(d, out var impl)) impl?.EndRuntime();
        }
        if (InvestBuffsData != null)
        {
            foreach (var buff in GetActiveInvestments())
                if (InvestBuffsData.TryGetValue(buff, out var impl)) impl?.EndRuntime();
        }
        if (_instance == this) _instance = null;
        activeBoard = null;
        data = new TravelData();
        ulockedPlants_temp.Clear();
        if (ulockedPlants_temp.Capacity > 64) ulockedPlants_temp.TrimExcess();
        TravelPackage = null;
        saves = null;
        damageReduction = luckyStrike = luckyDamage = damageAmplification = 0f;
        plantZeroHealth = false;
    }

    internal void PrepareCustomTravel(SurvivalData checkpoint)
    {
        Clear();
        _instance = this;
        var config = TravelMenu.Config;
        data = checkpoint?.travelData ?? new TravelData
        {
            routeBossType = config.routeBossType,
            travelDifficulty = config.travelDifficulty,
            travelProcess = config.travelProcess
        };
        data.temp_round = Mathf.Max(1, checkpoint?.boardData?.theCurrentSurvivalRound ?? 1);
        if (!TravelDictionary.travelPackages.TryGetValue(data.routeBossType, out var route))
        {
            data.routeBossType = ZombieType.UltimateGargantuar;
            route = new TravelPackage1();
        }
        TravelPackage = (TravelPackage)Activator.CreateInstance(route.GetType());
        TravelPackage.Init();
    }

    public bool SaveProgress() => TravelPackage != null && saves != null && saves == EvolutionModeSaves.Current
        && saves.SaveTravel(TravelPackage);

    private void OnDestroy() => Clear();

    public List<AdvBuff> GetAdvancedBuffPool(bool inStore = false)
    {
        var result = new List<AdvBuff>();
        if (data == null) return result;
        bool isCurse = Lawnf.TravelCurse();
        var activeAdv = data.advBuffs ?? new List<AdvBuff>();
        var unlockedUlti = GetAllNormalUltimatePlantBuffID();

        foreach (AdvBuff buff in Enum.GetValues(typeof(AdvBuff)))
        {
            if (activeAdv.Contains(buff)) continue;
            if ((int)buff == 11000) continue; // Tool_手拖车
            if (IsRandomBuff(buff)) continue;
            if (!isCurse && IsCurseBuff(buff)) continue;
            if (inStore && (int)buff == 6007) continue;

            if (IsMini(buff))
            {
                if (activeAdv.Any(IsMini)) continue;
            }

            if ((int)buff == 1022)
            {
                if (!Lawnf.TravelAdvanced(1021)) continue;
            }
            else if (TravelDictionary.AdvBuffPlantPairs != null && TravelDictionary.AdvBuffPlantPairs.TryGetValue(buff, out var pairedPlant))
            {
                if (TravelDictionary.allStrongUltimtePlant != null && TravelDictionary.allStrongUltimtePlant.Contains(pairedPlant))
                {
                    if (StrongUltiPlantBuffUnlockCount(pairedPlant) != 2) continue;
                }
                else
                {
                    if (GetPlantBuffUnlockCount(pairedPlant) != 2) continue;
                }
            }
            else if (unlockedUlti.Contains(buff))
            {
                var pt = GetPlantTypeByAdvBuff(buff);
                if (pt != PlantType.Nothing && GetPlantBuffUnlockCount(pt) != 2 && StrongUltiPlantBuffUnlockCount(pt) != 2)
                    continue;
            }

            result.Add(buff);
        }
        return result;
    }

    public HashSet<AdvBuff> GetAllNormalUltimatePlantBuffID()
    {
        var set = new HashSet<AdvBuff>();
        if (TravelDictionary.PlantInfo == null) return set;
        foreach (var kv in TravelDictionary.PlantInfo)
        {
            if (kv.Value.Item2 is AdvBuff b1) set.Add(b1);
            if (kv.Value.Item3 is AdvBuff b2) set.Add(b2);
        }
        return set;
    }

    public int GetBuffPoolIndex(List<object> pool)
    {
        if (pool == null || pool.Count == 0) return -1;
        Board board = Board.Instance;
        bool early = board != null && board.boardTag.isTravel
            && board.theCurrentSurvivalRound >= 1 && board.theCurrentSurvivalRound <= 3;
        if (!early) return UnityEngine.Random.Range(0, pool.Count);

        int total = 0;
        for (int i = 0; i < pool.Count; i++)
            total += GetEarlyBuffWeight(pool[i]);
        if (total <= 0) return UnityEngine.Random.Range(0, pool.Count);

        int roll = UnityEngine.Random.Range(0, total);
        int acc = 0;
        for (int i = 0; i < pool.Count; i++)
        {
            acc += GetEarlyBuffWeight(pool[i]);
            if (roll < acc) return i;
        }
        return pool.Count - 1;
    }

    public void GetDebuff(TravelDebuff buff)
    {
        if (data == null) data = new TravelData();
        if (data.travelDebuffs == null) data.travelDebuffs = new List<TravelDebuff>();
        if (data.travelDebuffs.Contains(buff)) return;
        data.travelDebuffs.Add(buff);
        if (DeBuffData != null && DeBuffData.TryGetValue(buff, out var impl) && impl != null)
        {
            impl.BeginRuntime();
            impl.OnSelect(Board.Instance);
        }
        if ((int)buff == 10018)
            RefreshHardening();
        UpdateSynergies();
    }

    public List<TravelDebuff> GetDebuffPool()
    {
        var pool = new List<TravelDebuff>();
        var active = data?.travelDebuffs;
        foreach (TravelDebuff d in Enum.GetValues(typeof(TravelDebuff)))
        {
            if (TravelDictionary.debuffData != null && !TravelDictionary.debuffData.ContainsKey(d))
                continue;
            if (active != null && active.Contains(d)) continue;
            pool.Add(d);
        }
        return pool;
    }

    private static int GetEarlyBuffWeight(object buff)
    {
        if (buff is AdvBuff ab)
        {
            int id = (int)ab;
            if (id == 1000 || id == 1001 || id == 1006 || id == 1010 || id == 1023) return 5;
        }
        return 1;
    }

    private IEnumerable<InvestBuff> GetActiveInvestments()
    {
        var persistent = data?.investmentBuffs ?? Enumerable.Empty<InvestBuff>();
        return persistent.Union(data?.investBuffs ?? Enumerable.Empty<InvestBuff>());
    }

    public void GetInvestBuff(InvestBuff buff)
    {
        if (data == null) data = new TravelData();
        if (data.investmentBuffs == null) data.investmentBuffs = new List<InvestBuff>();
        if (data.investmentBuffs.Contains(buff)) return;
        data.investmentBuffs.Add(buff);
        if ((int)buff >= 2000) data.difficulty += 2;
        else if ((int)buff >= 1000) data.difficulty += 1;

        var board = Board.Instance;
        if (board != null && board.boardData != null)
            board.boardData.zombieLevelDic = ZombieLevelDictionary.GetZombieLevelProbabilitySmart(data.difficulty);

        if (InvestBuffsData != null && InvestBuffsData.TryGetValue(buff, out var impl) && impl != null)
        {
            impl.BeginRuntime();
            impl.OnSelect(board);
        }
        UpdateSynergies();
    }

    public int GetInvestLevel(InvestBuff investBuff)
    {
        int id = (int)investBuff;
        if (id < 1000) return 1;
        return id >= 2000 ? 3 : 2;
    }

    public void GetNormalBuff(AdvBuff buff)
    {
        if (data == null) data = new TravelData();
        if (data.advBuffs == null) data.advBuffs = new List<AdvBuff>();
        if (data.advBuffs.Contains(buff))
        {
            if (!IsRandomBuff(buff)) return;
        }
        else
        {
            data.advBuffs.Add(buff);
        }

        var board = Board.Instance;
        if (AdvBuffData != null && AdvBuffData.TryGetValue(buff, out var impl) && impl != null)
        {
            impl.BeginRuntime();
            impl.OnSelect(board);
        }

        int id = (int)buff;
        if (id == 1018)
        {
            board?.AddLightLevel(1);
        }
        else if (id == 4008)
        {
            if (board != null)
                MiniPet.SetPet(board, board.transform.position, 0);
        }
        else if (buff == AdvBuff.强力打击)
        {
            foreach (var plant in Lawnf.GetAllPlants(board))
                EvoCompatExtensions.ModifyDamage(plant, PlantDamageAdder.TravelNormalBuff, 0.2f);
        }

        if (id >= 13022 && id <= 13025)
            RefreshHardening();
        UpdateSynergies();
    }

    public int GetPlantBuffUnlockCount(PlantType plantType)
    {
        if (TravelDictionary.PlantInfo == null || !TravelDictionary.PlantInfo.TryGetValue(plantType, out var info))
            return 0;
        int cnt = 0;
        if (info.Item2 is AdvBuff b1 && Lawnf.TravelAdvanced(b1)) cnt++;
        if (info.Item3 is AdvBuff b2 && Lawnf.TravelAdvanced(b2)) cnt++;
        return cnt;
    }

    public static PlantType GetPlantTypeByAdvBuff(object buff)
    {
        if (buff == null) return PlantType.Nothing;
        if (buff is AdvBuff ab)
        {
            if (TravelDictionary.AdvBuffPlantPairs != null && TravelDictionary.AdvBuffPlantPairs.TryGetValue(ab, out var pt))
                return pt;
            if (IsRandomBuff(ab)) return PlantType.Nothing;
        }
        return TravelHelper.GetPlantTypeFromBuff(buff);
    }

    public static int GetStringUltimtePlantIndex(PlantType plantType)
    {
        return TravelDictionary.allStrongUltimtePlant != null ? TravelDictionary.allStrongUltimtePlant.IndexOf(plantType) : -1;
    }

    public string GetText(object buff)
    {
        if (buff == null) return "获得5000阳光";
        if (buff is InvestBuff ib)
        {
            if (InvestBuffsData != null && InvestBuffsData.TryGetValue(ib, out var impl) && impl != null && !string.IsNullOrEmpty(impl.Description))
                return ib.ToString() + "：" + impl.Description;
            return ib.ToString();
        }
        if (buff is TravelDebuff db)
        {
            if (TravelDictionary.debuffData != null && TravelDictionary.debuffData.TryGetValue(db, out var d))
                return d.Item1 ?? db.ToString();
            if (DeBuffData != null && DeBuffData.TryGetValue(db, out var impl) && impl != null)
                return impl.Description;
            return db.ToString();
        }
        if (buff is UltiBuff ub)
        {
            if (TravelDictionary.ultimateBuffsText != null && TravelDictionary.ultimateBuffsText.TryGetValue(ub, out var txt))
                return txt;
            return ub.ToString();
        }
        if (buff is AdvBuff ab)
        {
            if (TravelDictionary.advancedBuffsText != null && TravelDictionary.advancedBuffsText.TryGetValue(ab, out var txt))
                return txt;
            if (AdvBuffData != null && AdvBuffData.TryGetValue(ab, out var impl) && impl != null)
                return impl.Description;
            return ab.ToString();
        }
        if (buff is TravelUnlocks tu)
        {
            if (TravelDictionary.unlocksText != null && TravelDictionary.unlocksText.TryGetValue(tu, out var txt))
                return txt;
            return tu.ToString();
        }
        return "未知索引";
    }

    public void GetUltiBuff(UltiBuff buff, bool upgrade = false)
    {
        if (data == null) data = new TravelData();
        if (upgrade)
        {
            if (data.ultiBuffs_lv2 == null) data.ultiBuffs_lv2 = new List<UltiBuff>();
            if (!data.ultiBuffs_lv2.Contains(buff)) data.ultiBuffs_lv2.Add(buff);
        }
        if (data.ultiBuffs == null) data.ultiBuffs = new List<UltiBuff>();
        if (!data.ultiBuffs.Contains(buff))
        {
            data.ultiBuffs.Add(buff);
            if ((int)buff == 16 && Board.Instance != null)
            {
                float baseHp = PlantDataManager.GetPlantData(913).plantHealth;
                if (baseHp <= 0f) baseHp = 4000f;
                int targetHp = Mathf.RoundToInt(baseHp * 3f);
                foreach (var p in Lawnf.GetAllPlants(Board.Instance))
                {
                    if (p != null && (p.thePlantType == 913 || p.thePlantType == 925))
                    {
                        p.thePlantHealth = targetHp;
                        p.thePlantMaxHealth = targetHp;
                    }
                }
            }
        }
        UpdateSynergies();
    }

    public List<UltiBuff> GetUltiBuffPool()
    {
        var pool = new List<UltiBuff>();
        if (data == null || data.unlockedPlants == null || TravelDictionary.UnlockToPlant == null || TravelDictionary.PlantInfo == null)
            return pool;

        foreach (var u in data.unlockedPlants)
        {
            if (!TravelDictionary.UnlockToPlant.TryGetValue(u, out var pt)) continue;
            if (!TravelDictionary.PlantInfo.TryGetValue(pt, out var info)) continue;
            if (info.Item2 is UltiBuff b1 && (data.ultiBuffs == null || !data.ultiBuffs.Contains(b1)))
                pool.Add(b1);
            if (info.Item3 is UltiBuff b2 && (data.ultiBuffs == null || !data.ultiBuffs.Contains(b2)))
                pool.Add(b2);
        }
        return pool;
    }

    public List<TravelUnlocks> GetUnlocksPool()
    {
        var list = Enum.GetValues(typeof(TravelUnlocks))
            .Cast<TravelUnlocks>()
            .Where(u => data == null || data.unlockedPlants == null || !data.unlockedPlants.Contains(u))
            .ToList();
        return list;
    }

    public static bool IsCurseBuff(AdvBuff buff)
    {
        return TravelDictionary.CurseBuffs != null && TravelDictionary.CurseBuffs.Contains(buff);
    }

    public bool IsMini(AdvBuff advBuff)
    {
        return MiniBuffs.Contains(advBuff);
    }

    public static bool IsRandomBuff(AdvBuff buff)
    {
        return TravelDictionary.RandomBuffs != null && TravelDictionary.RandomBuffs.Contains(buff);
    }

    public void OnBoardEnd(Board board)
    {
        if (ReferenceEquals(board, null) || !ReferenceEquals(activeBoard, board)) return;
        activeBoard = null;
        if (AdvBuffData != null && data != null && data.advBuffs != null)
        {
            foreach (var b in data.advBuffs)
                if (AdvBuffData.TryGetValue(b, out var impl)) { impl?.OnBoardEnd(board); impl?.EndRuntime(); }
        }
        if (InvestBuffsData != null)
        {
            foreach (var buff in GetActiveInvestments())
                if (InvestBuffsData.TryGetValue(buff, out var impl)) { impl?.OnBoardEnd(board); impl?.EndRuntime(); }
        }
        if (DeBuffData != null && data != null && data.travelDebuffs != null)
        {
            foreach (var d in data.travelDebuffs)
                if (DeBuffData.TryGetValue(d, out var impl)) { impl?.OnBoardEnd(board); impl?.EndRuntime(); }
        }
        foreach (var impl in boardSynergies)
        {
            impl.OnBoardEnd(board);
            impl.EndRuntime();
        }
        boardSynergies.Clear();
    }

    public void OnBoardStart(Board board)
    {
        if (board == null || ReferenceEquals(activeBoard, board)) return;
        if (!ReferenceEquals(activeBoard, null)) OnBoardEnd(activeBoard);
        activeBoard = board;
        plantZeroHealth = false;
        _instance = this;
        saves = EvolutionModeSaves.Current;
        if (TravelPackage == null) TravelPackage = saves.LoadTravelPackage();
        if (data == null) data = new TravelData();
        UpdateSynergies();
        RefreshHardening();

        if (AdvBuffData != null && data.advBuffs != null)
        {
            foreach (var b in data.advBuffs)
                if (AdvBuffData.TryGetValue(b, out var impl) && impl != null)
                {
                    impl.BeginRuntime();
                    impl.OnBoardStart(board);
                }
        }
        if (InvestBuffsData != null)
        {
            foreach (var buff in GetActiveInvestments())
                if (InvestBuffsData.TryGetValue(buff, out var impl) && impl != null)
                {
                    impl.BeginRuntime();
                    impl.OnBoardStart(board);
                }
        }
        if (SynergysData != null && SynergyManager.Instance != null)
        {
            foreach (var syn in SynergyManager.Instance.GetActiveSynergies())
                if (SynergysData.TryGetValue(syn, out var impl) && impl != null)
                {
                    if (impl.plantsContained == null || impl.plantsContained.Count == 0)
                        impl.plantsContained = new HashSet<PlantType>(SynergyManager.Instance.GetAllPlantsBySynergy(syn));
                    impl.BeginRuntime();
                    boardSynergies.Add(impl);
                    impl.OnBoardStart(board);
                }
        }
        if (DeBuffData != null && data.travelDebuffs != null)
        {
            foreach (var d in data.travelDebuffs)
                if (DeBuffData.TryGetValue(d, out var impl) && impl != null)
                {
                    impl.BeginRuntime();
                    impl.OnBoardStart(board);
                }
        }

        if (board.boardData != null)
            board.boardData.zombieLevelDic = ZombieLevelDictionary.GetZombieLevelProbabilitySmart(data.difficulty);
    }

    public void OnGameStart(Board board)
    {
        if (board == null || data == null) return;
        int ztype = (int)data.routeBossType;
        if (ztype == 220) GetDebuff((TravelDebuff)220);
        else if (ztype == 222) GetDebuff((TravelDebuff)222);
        else if (ztype == 229) GetDebuff((TravelDebuff)229);
        else if (ztype == 234) GetDebuff((TravelDebuff)234);
        else if (ztype == 212) GetDebuff((TravelDebuff)212);

        if (AdvBuffData != null && data.advBuffs != null)
        {
            foreach (var b in data.advBuffs)
                if (AdvBuffData.TryGetValue(b, out var impl)) impl?.OnBoardLateStart(board);
        }
        if (InvestBuffsData != null)
        {
            foreach (var buff in GetActiveInvestments())
                if (InvestBuffsData.TryGetValue(buff, out var impl)) impl?.OnBoardLateStart(board);
        }
        if (SynergysData != null && SynergyManager.Instance != null)
        {
            foreach (var syn in SynergyManager.Instance.GetActiveSynergies())
                if (SynergysData.TryGetValue(syn, out var impl)) impl?.OnBoardLateStart(board);
        }
        if (DeBuffData != null && data.travelDebuffs != null)
        {
            foreach (var d in data.travelDebuffs)
                if (DeBuffData.TryGetValue(d, out var impl)) impl?.OnBoardLateStart(board);
        }
    }

    public void OnUpdate()
    {
    }

    private void RefreshHardening()
    {
        var adv = data?.advBuffs;
        if (adv == null)
        {
            damageReduction = 0f;
            return;
        }
        if (adv.Contains((AdvBuff)13025))
        {
            bool punish = data.travelDebuffs != null && data.travelDebuffs.Contains((TravelDebuff)10018);
            damageReduction = punish ? 0.99f : 0.9f;
            return;
        }
        if (adv.Contains((AdvBuff)13024)) { damageReduction = 0.6f; return; }
        if (adv.Contains((AdvBuff)13023)) { damageReduction = 0.4f; return; }
        if (adv.Contains((AdvBuff)13022)) { damageReduction = 0.2f; return; }
        damageReduction = 0f;
    }

    public void ReinforcePlant(Board board, Plant plant)
    {
        if (plant == null || data == null) return;
        if (AdvBuffData != null && data.advBuffs != null)
        {
            foreach (var b in data.advBuffs)
                if (AdvBuffData.TryGetValue(b, out var impl)) impl?.ReinforcePlant(board, plant);
        }
        if (SynergysData != null && SynergyManager.Instance != null)
        {
            foreach (var syn in SynergyManager.Instance.GetActiveSynergies())
                if (SynergysData.TryGetValue(syn, out var impl)) impl?.ReinforcePlant(board, plant);
        }
        if (InvestBuffsData != null && data.investBuffs != null)
        {
            foreach (var ib in data.investBuffs)
                if (InvestBuffsData.TryGetValue(ib, out var impl)) impl?.ReinforcePlant(board, plant);
        }
        if (DeBuffData != null && data.travelDebuffs != null)
        {
            foreach (var d in data.travelDebuffs)
                if (DeBuffData.TryGetValue(d, out var impl)) impl?.ReinforcePlant(board, plant);
        }
        float hm = data.GetHealthMultiplier((PlantType)plant.thePlantType);
        if (!Mathf.Approximately(hm, 0f))
            plant.ModifyHealth(PlantHealthAdder.TravelData, hm);
    }

    public void ReinforceZombie(Zombie zombie)
    {
        if (zombie == null || data == null || data.travelDebuffs == null || DeBuffData == null) return;
        foreach (var d in data.travelDebuffs)
            if (DeBuffData.TryGetValue(d, out var impl)) impl?.ReinforceZombie(zombie);
    }

    internal static int ScaleSynergyDamage(Board board, PlantType source, int damage)
    {
        var owner = _instance;
        if (damage <= 0 || board == null || board != Board.Instance || owner == null
            || !ReferenceEquals(owner.activeBoard, board)) return damage;

        float bonus = 0f;
        foreach (var impl in owner.boardSynergies)
            bonus += impl.GetBoardDamageBonus(board, source);
        if (bonus == 0f) return damage;
        return (int)Math.Min(int.MaxValue, damage * (1d + bonus));
    }

    public bool RemoveDebuff(TravelDebuff buff)
    {
        if (data == null || data.travelDebuffs == null) return false;
        if (data.travelDebuffs.RemoveAll(d => d == buff) == 0) return false;
        if (DeBuffData != null && DeBuffData.TryGetValue(buff, out var impl) && impl != null)
        {
            impl.OnRemoved(Board.Instance);
            impl.EndRuntime();
        }
        if ((int)buff == 10018) RefreshHardening();
        return true;
    }

    public bool RemoveNormalBuff(AdvBuff buff)
    {
        if (data == null || data.advBuffs == null) return false;
        if (data.advBuffs.RemoveAll(b => b == buff) == 0) return false;
        if (AdvBuffData != null && AdvBuffData.TryGetValue(buff, out var impl) && impl != null)
        {
            impl.OnRemoved(Board.Instance);
            impl.EndRuntime();
        }
        int id = (int)buff;
        if (buff == AdvBuff.强力打击)
        {
            foreach (var plant in Lawnf.GetAllPlants(Board.Instance))
                EvoCompatExtensions.ModifyDamage(plant, PlantDamageAdder.TravelNormalBuff, 0f);
        }
        if (id >= 13022 && id <= 13025)
            RefreshHardening();
        UpdateSynergies();
        return true;
    }

    public bool StrongUltiPlantBuffUnlock(PlantType plantType)
    {
        return StrongUltiPlantBuffUnlockCount(plantType) == 2;
    }

    public int StrongUltiPlantBuffUnlockCount(PlantType plantType)
    {
        if (TravelDictionary.PlantInfo == null || !TravelDictionary.PlantInfo.TryGetValue(plantType, out var info))
            return 0;
        int cnt = 0;
        if (info.Item2 is UltiBuff u1 && Lawnf.TravelUltimate(u1)) cnt++;
        if (info.Item3 is UltiBuff u2 && Lawnf.TravelUltimate(u2)) cnt++;
        return cnt;
    }

    public void UnlockPlant(TravelUnlocks unlock)
    {
        if (data == null) data = new TravelData();
        if (data.unlockedPlants == null) data.unlockedPlants = new List<TravelUnlocks>();
        if (!data.unlockedPlants.Contains(unlock))
            data.unlockedPlants.Add(unlock);
        UpdateSynergies();
    }

    public void UpdateRandom()
    {
        if (data == null) data = new TravelData();
        if (data.investBuffs == null) data.investBuffs = new List<InvestBuff>();
        var pool = Enum.GetValues(typeof(InvestBuff))
            .Cast<InvestBuff>()
            .Where(b => Lawnf.TravelInvest(b))
            .ToList();
        if (pool.Count == 0) return;

        var candidates = new List<InvestBuff>();
        foreach (var b in pool)
        {
            if (data.investBuffs.Contains(b)) continue;
            candidates.Add(b);
        }
        if (candidates.Count == 0) return;

        if (UnityEngine.Random.Range(0, 20) == 0)
            candidates.RemoveAll(b => (int)b == 2006);
        if (candidates.Count == 0) return;

        var pick = candidates[UnityEngine.Random.Range(0, candidates.Count)];
        data.investBuffs.Add(pick);
    }

    public void UpdateSynergies()
    {
        var active = new HashSet<PlantType>();
        if (data != null)
        {
            if (TravelDictionary.PlantInfo != null)
            {
                foreach (var kv in TravelDictionary.PlantInfo)
                {
                    if (GetPlantBuffUnlockCount(kv.Key) >= 2 || StrongUltiPlantBuffUnlockCount(kv.Key) >= 2)
                    {
                        active.Add(kv.Key);
                        if (kv.Value.Item1.HasValue) active.Add(kv.Value.Item1.Value);
                    }
                }
            }
            if (data.unlockedPlants != null && TravelDictionary.UnlockToPlant != null)
            {
                foreach (var u in data.unlockedPlants)
                {
                    if (TravelDictionary.UnlockToPlant.TryGetValue(u, out var pt))
                        active.Add(pt);
                }
            }
            if (data.unlockedWeaks != null)
            {
                foreach (var pt in data.unlockedWeaks)
                    active.Add(pt);
            }
            if (data.advBuffs != null)
            {
                foreach (var ab in data.advBuffs)
                {
                    var pt = GetPlantTypeByAdvBuff(ab);
                    if (pt != PlantType.Nothing) active.Add(pt);
                }
            }
        }
        SynergyManager.Instance?.UpdateActiveSynergies(active.ToList());
    }

    public bool WeakUltiPlantBuffUnlock(PlantType plantType)
    {
        return GetPlantBuffUnlockCount(plantType) == 2;
    }

    public void GetNormalBuff(int id) => GetNormalBuff((AdvBuff)id);
    public void GetDebuff(int id) => GetDebuff((TravelDebuff)id);
    public bool HasNormalBuff(int id) => data?.advBuffs != null && data.advBuffs.Contains((AdvBuff)id);
    public bool HasDebuff(int id) => data?.travelDebuffs != null && data.travelDebuffs.Contains((TravelDebuff)id);
}

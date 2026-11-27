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

public class DrawCardManager : MonoBehaviour
{
    public static DrawCardManager Instance;
    private const float BASE_ULTI_RATE = 0.02f;
    private const int PITY_COUNT = 90;
    private const int SOFT_PITY_START = 75;
    private const float SOFT_PITY_INCREMENT = 0.06f;
    private GameObject textHead;
    private readonly List<TextMeshProUGUI> texts = new List<TextMeshProUGUI>();
    public PlantType up;
    private string upName;
    private float timer;
    private float updateTimer;
    private List<PlantType> NormalPool = new List<PlantType>();
    private List<PlantType> WeakUltiPool = new List<PlantType>();
    private List<PlantType> StrongUltiPool = new List<PlantType>();
    private int pullCountSinceLastUlti;
    private bool lastPullWasUlti;

    public DrawCardManager()
    {
    }
    private void Awake()
    {
        Instance = this;
    }
    private string GetName()
    {
        return string.IsNullOrEmpty(upName) ? up.ToString() : upName;
    }
                    private List<PlantType> GetNormalPool()
    {
        if (NormalPool == null) NormalPool = new List<PlantType>();
        if (NormalPool.Count == 0)
        {
            InitializePools();
            NormalPool.RemoveAll(pt => Lawnf.IsUltiPlant(pt) || TypeMgr.IsWaterPlant(pt));
        }
        return NormalPool;
    }
    private PlantType GuaranteedUltiPull()
    {
        if (StrongUltiPool.Count == 0 && WeakUltiPool.Count == 0) InitializePools();
        pullCountSinceLastUlti = 0;
        lastPullWasUlti = true;
        if ((int)up >= 0 && UnityEngine.Random.value < 0.5f) return up;
        return UltiPull();
    }
    public void InitializePools()
    {
        if (NormalPool.Count == 0)
        {
            int[] normals = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 12, 13, 14, 15, 16, 17, 18, 19, 20 };
            for (int i = 0; i < normals.Length; i++) NormalPool.Add((PlantType)normals[i]);
        }
        if (WeakUltiPool.Count == 0)
        {
            int[] weak = { 1001, 1008, 1017, 1030, 1032, 1034, 1105, 1106 };
            for (int i = 0; i < weak.Length; i++) WeakUltiPool.Add((PlantType)weak[i]);
        }
        if (StrongUltiPool.Count == 0)
        {
            int[] strong = { 901, 907, 1165, 1168 };
            for (int i = 0; i < strong.Length; i++) StrongUltiPool.Add((PlantType)strong[i]);
        }
    }
    private PlantType PerformSinglePull()
    {
        InitializePools();
        pullCountSinceLastUlti++;
        if (pullCountSinceLastUlti >= PITY_COUNT) return GuaranteedUltiPull();
        float rate = BASE_ULTI_RATE;
        if (pullCountSinceLastUlti >= SOFT_PITY_START)
            rate += (pullCountSinceLastUlti - SOFT_PITY_START + 1) * SOFT_PITY_INCREMENT;
        if (UnityEngine.Random.value < rate) return GuaranteedUltiPull();
        lastPullWasUlti = false;
        return NormalPool[UnityEngine.Random.Range(0, NormalPool.Count)];
    }
    public List<PlantType> Pull(int pullCount)
    {
        var results = new List<PlantType>(Mathf.Max(0, pullCount));
        for (int i = 0; i < pullCount; i++) results.Add(PerformSinglePull());
        UpdateText();
        return results;
    }
    public void SetUpPlant(PlantType upPlant)
    {
        up = upPlant;
        upName = upPlant.ToString();
        UpdateText();
    }
    private void Start()
    {
        InitializePools();
        UpdateText();
    }
    private PlantType UltiPull()
    {
        if (StrongUltiPool.Count > 0 && (UnityEngine.Random.value < 0.5f || WeakUltiPool.Count == 0))
            return StrongUltiPool[UnityEngine.Random.Range(0, StrongUltiPool.Count)];
        if (WeakUltiPool.Count > 0)
            return WeakUltiPool[UnityEngine.Random.Range(0, WeakUltiPool.Count)];
        return NormalPool.Count > 0 ? NormalPool[0] : (PlantType)0;
    }
                    private void Update()
    {
        if (GameAPP.theGameStatus != 0) return;
        timer += Time.deltaTime;
        updateTimer += Time.deltaTime;
        if (updateTimer >= 0.5f)
        {
            updateTimer = 0f;
            UpdateText();
        }
    }
                    private void UpdateText()
    {
        if (texts == null || texts.Count == 0) return;
        string summary = $"{GetName()} ({pullCountSinceLastUlti}/{PITY_COUNT})";
        for (int i = 0; i < texts.Count; i++)
        {
            if (texts[i] != null) texts[i].text = summary;
        }
    }
}

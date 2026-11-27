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
using RhythmLevelData = RhythmGame.RhythmLevelData;
using EvolutionConfig = PlantEvolution.PlantEvolutionConfigLoader.EvolutionConfig;
using RouteConfig = PlantEvolution.PlantEvolutionConfigLoader.RouteConfig;
using StageConfig = PlantEvolution.PlantEvolutionConfigLoader.StageConfig;
using NumberField = GameLevel.EventNodes.EventDataEditorWindow.NumberField;
using AlmanacDataLoader = AlmanacData.AlmanacDataLoader;
using GameLevel;
using GameLevel.Scene;
using GameLevel.IZ;
using GameLevel.EventNodes;
using GameLevel.OnLine;
using GameLevel.Abyss;
using GameLevel.RogueShooting;
using Core.RightMenu;
using RhythmGame;
using RhythmGameEditor;
using ZenGarden;
using OpenBLive.Runtime;
using AutoChess;
using UI;
using ButtonState = MainMenu.ButtonState;
using Product = HoverGardenPanel.Product;
using TaskType = TreasureTask.TaskType;
using ItemGainEffect = TravelRogueManager.ItemGainEffect;

public class ExploreMakeMenu : BaseMenu
{
    public static ExploreMakeMenu Instance;
    public PlantType from1;
    public PlantType from2;
    public PlantType thePlantType;
    public List<TextMeshProUGUI> titleName = new List<TextMeshProUGUI>();
    public RectTransform plantViewContent;
    [Header("预选植物")]
    public GameObject plantView;
    public List<RectTransform> selectPlantHeads = new List<RectTransform>();
    [Header("场景设置")]
    public PlantType selectedPlantType;
    public GameObject sceneView;
    public List<ExploreGrid> exploreGrids = new List<ExploreGrid>();
    public ExploreMakeSceneButton currentSelectScene;
    [Header("关卡设置")]
    public GameObject levelView;
    public TMP_InputField setSun;
    public TMP_InputField setWave;
    public TMP_InputField setZombieHealth;
    public TMP_InputField setZombieSpeed;
    public TMP_InputField setGloveCD;
    public TMP_InputField setConveyTime;
    public TMP_InputField setFirstWaveTime;
    public TMP_InputField setWaveInterval;
    public TMP_InputField setTip;
    public Toggle setConvey;
    [Header("出怪设置")]
    public GameObject zombieView;
    public RectTransform zombieViewContent;
    public RectTransform selectedZombieContent;
    public LevelData levelData;
    public LevelData originalData;
    private GameObject currentView;

    public ExploreMakeMenu()
    {
    }
    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        foreach (var tb in GetComponentsInChildren<TheButton>(true))
        {
            if (tb == null || tb.GetComponent<Graphic>() != null) continue;
            var img = tb.gameObject.AddComponent<Image>();
            img.color = Color.clear;
            img.raycastTarget = true;
            tb.image = img;
            foreach (var g in tb.GetComponentsInChildren<Graphic>(true))
                if (g != img) g.raycastTarget = false;
            UISafeAreaAdapter.EnsureTouchTarget(img);
        }
    }
    protected override void OnDestroy()
    {
        if (Instance == this) Instance = null;
        base.OnDestroy();
    }

    public void ClearRecord()
    {
        if (GameAPP.gameLevelCompleted != null && (int)thePlantType >= 0 && (int)thePlantType < GameAPP.gameLevelCompleted.Length)
            GameAPP.gameLevelCompleted[(int)thePlantType] = false;
        SaveInfo.Instance?.SavePlayerData();
        InGameText.Instance?.ShowText("已清除该关卡通关记录", 2.5f, -400f);
    }
    public void DeleteLevel()
    {
        if (!ExploreDataManager.DeleteLocalData(thePlantType))
        {
            InGameText.Instance?.ShowText("未能删除自定义探索关卡", 2.5f, -400f);
            return;
        }
        InGameText.Instance?.ShowText("已删除自定义探索关卡", 2.5f, -400f);
    }
    public void EnterAlmanacToSelectPlant()
    {
        var prefab = Resources.Load<GameObject>("ui/prefabs/AlmanacPlantMenu");
        if (PushPrefab(prefab) is AlmanacPlantMenu almanac)
        {
            almanac.SetEventSelection(pt =>
            {
                selectedPlantType = pt;
                return true;
            });
        }
    }
    private void GetLevelSetting()
    {
        if (levelData == null) levelData = new LevelData();
        if (setSun != null && int.TryParse(setSun.text, out int sun)) levelData.theSun = Math.Max(0, sun);
        if (setWave != null && int.TryParse(setWave.text, out int w)) levelData.maxWave = Math.Max(1, w);
        if (setZombieHealth != null && float.TryParse(setZombieHealth.text, out float zh)) levelData.zombieHealthMultiplier = Math.Max(0.1f, zh);
        if (setZombieSpeed != null && float.TryParse(setZombieSpeed.text, out float zs)) levelData.zombieSpeedAdder = zs;
        if (setGloveCD != null && float.TryParse(setGloveCD.text, out float gcd)) levelData.gloveCD = Math.Max(0f, gcd);
        if (setConveyTime != null && float.TryParse(setConveyTime.text, out float ct)) levelData.convayTimer = Math.Max(0.2f, ct);
        if (setFirstWaveTime != null && float.TryParse(setFirstWaveTime.text, out float ft)) levelData.firstWaveCountdown = Math.Max(1f, ft);
        if (setWaveInterval != null && float.TryParse(setWaveInterval.text, out float wi)) levelData.nextWaveInterval = Math.Max(1f, wi);
        if (setTip != null) levelData.tips = setTip.text ?? string.Empty;
        if (setConvey != null) levelData.convay = setConvey.isOn;
        if (currentSelectScene != null) levelData.sceneType = currentSelectScene.sceneType;
    }
    private void InitCards()
    {
        if (plantViewContent == null) return;
        foreach (PlantType pt in Enum.GetValues(typeof(PlantType)))
        {
            if ((int)pt < 0) continue;
            var btn = plantViewContent.Find(pt.ToString())?.GetComponent<Button>();
            if (btn != null)
            {
                var captured = pt;
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => selectedPlantType = captured);
            }
        }
    }
    public void InitMenu()
    {
        if (titleName != null)
        {
            string title = Lawnf.GetName(thePlantType);
            foreach (var t in titleName) if (t != null) t.text = title;
        }
        OriginalSettings();
    }
    private void InitZombieButtons()
    {
        if (zombieViewContent == null) return;
        for (int i = 0; i < zombieViewContent.childCount; i++)
        {
            var zb = zombieViewContent.GetChild(i).GetComponent<ExploreMakeZombieButton>();
            if (zb != null) zb.gameObject.SetActive(true);
        }
    }
    private void OriginalSettings()
    {
        if (levelData == null)
        {
            var saved = ExploreDataManager.GetLevelData(thePlantType);
            levelData = saved == null ? new LevelData() : JsonUtility.FromJson<LevelData>(JsonUtility.ToJson(saved));
        }
        SetUIText(levelData);
        if (exploreGrids != null)
        {
            foreach (var g in exploreGrids) g?.SetBox();
        }
    }
    public void SaveData(bool test)
    {
        GetLevelSetting();
        levelData.level = thePlantType;
        SaveDraft(test);
    }

    private bool SaveDraft(bool test)
    {
        if (!ExploreDataManager.SaveData(levelData))
        {
            InGameText.Instance?.ShowText("探索关卡未能保存", 2f, -400f);
            return false;
        }
        InGameText.Instance?.ShowText(test ? "已保存并进入测试" : "已保存探索关卡", 2f, -400f);
        return true;
    }
    private void SetUIText(LevelData data)
    {
        if (data == null) return;
        if (setSun != null) setSun.text = data.theSun.ToString();
        if (setWave != null) setWave.text = data.maxWave.ToString();
        if (setZombieHealth != null) setZombieHealth.text = data.zombieHealthMultiplier.ToString("0.##");
        if (setZombieSpeed != null) setZombieSpeed.text = data.zombieSpeedAdder.ToString("0.##");
        if (setGloveCD != null) setGloveCD.text = data.gloveCD.ToString("0.##");
        if (setConveyTime != null) setConveyTime.text = data.convayTimer.ToString("0.##");
        if (setFirstWaveTime != null) setFirstWaveTime.text = data.firstWaveCountdown.ToString("0.##");
        if (setWaveInterval != null) setWaveInterval.text = data.nextWaveInterval.ToString("0.##");
        if (setTip != null) setTip.text = data.tips ?? string.Empty;
        if (setConvey != null) setConvey.isOn = data.convay;
    }
    private void Start()
    {
        InitCards();
        InitZombieButtons();
    }
    public void TextLevel()
    {
        GetLevelSetting();
        if (levelData == null) return;
        levelData.level = thePlantType;
        string title = Lawnf.GetName((int)thePlantType);
        string json = JsonUtility.ToJson(levelData);
        if (!LevelLoader.TryRead(json, title, LevelSource.Explore, out var entry, out var error))
        {
            InGameText.Instance?.ShowText(error, 3f, -400f);
            return;
        }
        if (!SaveDraft(true)) return;
        LevelManager.Active();
        LevelManager.registry.RegisterDynamicLevel(entry.Data);
        CursorChange.SetDefaultCursor();
        UIMgr.EnterGame((int)LevelType.Explore, (int)thePlantType);
    }
    public void UpdateContentSize()
    {
        if (selectedZombieContent != null)
        {
            int cnt = selectedZombieContent.childCount;
            selectedZombieContent.sizeDelta = new Vector2(selectedZombieContent.sizeDelta.x, Mathf.Max(120f, cnt * 48f));
        }
    }
    public void ViewLevel()
    {
        if (currentView != null) currentView.SetActive(false);
        currentView = levelView;
        if (currentView != null) currentView.SetActive(true);
    }
    public void ViewPlant()
    {
        if (currentView != null) currentView.SetActive(false);
        currentView = plantView;
        if (currentView != null) currentView.SetActive(true);
    }
    public void ViewScene()
    {
        if (currentView != null) currentView.SetActive(false);
        currentView = sceneView;
        if (currentView != null) currentView.SetActive(true);
    }
    public void ViewZombie()
    {
        if (currentView != null) currentView.SetActive(false);
        currentView = zombieView;
        if (currentView != null) currentView.SetActive(true);
    }
}

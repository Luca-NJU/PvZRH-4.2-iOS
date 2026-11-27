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

public class CustomButton_enterGame : TheButton
{
    public TextMeshProUGUI levelName;
    public GameObject trophy;
    public CustomLevelData levelData;
    public GameLevel.LevelData _levelData;
    public SerializedLevelData serializedLevel;
    public Image icon;
    public bool useOriginalAction;
    public bool needCheck;
    private OnlineLevelInfo onlineLevelInfo;
    private bool isOnlineLevel;

    public CustomButton_enterGame()
    {
    }
    public void Init(string name, PlantType icon)
    {
        theEvent ??= new UnityEvent();
        theEvent.RemoveListener(OpenLevel);
        theEvent.AddListener(OpenLevel);
        var surface = HitGraphic;
        if (surface != null)
        {
            foreach (var graphic in GetComponentsInChildren<Graphic>(true))
                graphic.raycastTarget = graphic == surface;
            UISafeAreaAdapter.EnsureTouchTarget(surface);
        }
        if (levelName != null) levelName.text = name ?? string.Empty;
        if (this.icon != null)
        {
            var prefab = GameAPP.prePlantPrefab[(int)icon] ?? GameAPP.plantPrefab[(int)icon];
            Sprite s = prefab != null ? prefab.GetComponentInChildren<SpriteRenderer>(true)?.sprite : null;
            if (s == null) s = Round17MenuBindings.GetPlantPortrait((int)icon);
            if (s != null)
            {
                this.icon.sprite = s;
                this.icon.preserveAspect = true;
                this.icon.enabled = true;
            }
        }
    }
    private UniTask LoadOnlineLevelAsync(bool user)
    {
        if (levelData != null) return UniTask.CompletedTask;
        if (serializedLevel != null)
        {
            levelData = serializedLevel.BuildLevel();
            return UniTask.CompletedTask;
        }
        InGameText.Instance?.ShowText("离线模式下无法下载云端关卡，请使用本地自定义关卡", 2.5f, -400f);
        return UniTask.CompletedTask;
    }
    private void OpenLevel()
    {
        if (useOriginalAction) return;
        CursorChange.SetDefaultCursor();
        if (isOnlineLevel)
        {
            LoadOnlineLevelAsync(false).Forget();
            return;
        }
        if (serializedLevel != null && levelData == null)
            levelData = serializedLevel.BuildLevel();
        var target = levelData ?? (_levelData as CustomLevelData);
        if (target != null)
        {
            LevelManager.Active();
            LevelManager.registry?.RegisterDynamicLevel(target, true);
            UIMgr.EnterGame((int)LevelType.CustomLevel, target.LevelNumber, gameObject);
        }
        else if (_levelData != null)
        {
            LevelManager.Active();
            LevelManager.registry?.RegisterDynamicLevel(_levelData, true);
            UIMgr.EnterGame((int)_levelData.LevelType, _levelData.LevelNumber, gameObject);
        }
    }
    public void SetOnlineLevelInfo(OnlineLevelInfo levelInfo)
    {
        onlineLevelInfo = levelInfo;
        isOnlineLevel = levelInfo != null;
        if (levelInfo != null && levelName != null)
            levelName.text = levelInfo.levelName ?? string.Empty;
    }
}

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

public class ExploreEnterWindow : UIButton
{
    [Header("属性")]
    public bool basicPlant;
    public int selfType;
    public PlantType targetType;
    public bool disabled;
    public PlantType mix1;
    public PlantType mix2;
    [Header("引用")]
    public Transform sceneHead;
    public Image plantIcon;
    public GameObject trophy;
    public TextMeshProUGUI nameText;

    public ExploreEnterWindow()
    {
    }
    private void Awake()
    {
        if (nameText == null) nameText = GetComponentInChildren<TextMeshProUGUI>(true);
        var hit = HitGraphic;
        foreach (var g in GetComponentsInChildren<Graphic>(true))
            g.raycastTarget = g == hit;
        if (hit != null) UISafeAreaAdapter.EnsureTouchTarget(hit);
    }
    private SceneType GetPlantScene(PlantType thePlantType)
    {
        if (TypeMgr.IsWaterPlant(thePlantType)) return SceneType.Pool;
        if (TypeMgr.IsPot(thePlantType)) return SceneType.Roof;
        return SceneType.Day;
    }
                    public void SetDisable(bool disabled)
    {
        this.disabled = disabled;
        Interactable = true;
        if (plantIcon != null)
            plantIcon.color = disabled ? new Color(0.45f, 0.45f, 0.45f, 0.7f) : Color.white;
        if (trophy != null && disabled)
            trophy.SetActive(false);
        transform.localScale = Vector3.one * (disabled ? 0.96f : 1f);
    }
    private void SetIcon(PlantType thePlantType)
    {
        if (plantIcon == null) return;
        var sprite = Round17MenuBindings.GetPlantPortrait((int)thePlantType);
        plantIcon.sprite = sprite;
        plantIcon.preserveAspect = true;
        plantIcon.enabled = sprite != null;
    }
    public void SetInfo(PlantType thePlantType)
    {
        targetType = thePlantType;
        if (basicPlant)
            selfType = (int)thePlantType;
        SetIcon(thePlantType);
        if (nameText != null) nameText.text = Lawnf.GetName(thePlantType);
        bool done = GameAPP.exploreLevelCompleted.Contains((int)thePlantType)
            || (GameAPP.gameLevelCompleted != null && (int)thePlantType >= 0
                && (int)thePlantType < GameAPP.gameLevelCompleted.Length
                && GameAPP.gameLevelCompleted[(int)thePlantType]);
        if (trophy != null) trophy.SetActive(done);
        if (basicPlant)
        {
            bool unlocked = ((int)thePlantType >= 0 && (int)thePlantType <= 5)
                || GameAPP.developerMode
                || EvolutionCardIndex.IsUnlocked((int)thePlantType)
                || PlantDataManager.IsUnlocked((int)thePlantType);
            SetDisable(!unlocked);
        }
    }
                    protected override void Start()
    {
        base.Start();
        SetIcon(targetType);
        if (nameText != null && string.IsNullOrEmpty(nameText.text))
            nameText.text = Lawnf.GetName(targetType);
    }
}

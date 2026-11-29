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

public class Money : MonoBehaviour
{
    public static Money Instance;
    public Transform moneyPos;
    public TextMeshProUGUI textMesh;
    public TextMeshProUGUI beanCount;
    public TextMeshProUGUI beanCount2;
    public GameObject count;
    private Board board;
    private readonly Dictionary<PlantType, PlantType> plantUpgrades = new Dictionary<PlantType, PlantType>();

    public Money()
    {
    }
    private void Awake()
    {
        Instance = this;
        if (board == null) board = Board.Instance;
        foreach (var graphic in GetComponentsInChildren<Graphic>(true)) graphic.raycastTarget = false;
    }
    public void EnableMoneyBank()
    {
        if (count != null) count.SetActive(true);
    }
    private static int GetSuperSkillCost(PlantType thePlantType)
    {
        if (thePlantType == PlantType.GoldSunflower) return 1000;
        if (Lawnf.IsUltiPlant((int)thePlantType)) return 2000;
        if (Lawnf.IsSuperPlant((int)thePlantType)) return 1000;
        return 500;
    }
    private int GetUpgradeCost(PlantType thePlantType)
    {
        return plantUpgrades.ContainsKey(thePlantType) ? 500 : 250;
    }
    public static bool IsGoldPlant(PlantType thePlantType)
    {
        int id = (int)thePlantType;
        string name = AlmanacMgr.GetPlantName(id);
        return !string.IsNullOrEmpty(name) && (name.Contains("金") || name.Contains("Gold"));
    }
    private void OtherSuperSkill(Plant originalPlant)
    {
        if (originalPlant == null) return;
        originalPlant.Recover(Mathf.Max(50, originalPlant.thePlantMaxHealth));
        originalPlant.FlashOnce();
    }
    public void ReinforcePlant(Plant plant)
    {
        if (plant == null) return;
        int cost = GetSuperSkillCost((PlantType)plant.thePlantType);
        if (board == null) board = Board.Instance;
        if (board == null || board.theMoney < cost) return;
        if (plant is GoldSunflower sunflower && plant.thePlantType == (int)PlantType.GoldSunflower)
        {
            if (sunflower.SuperSkill()) UsedEvent(plant.thePlantColumn, plant.thePlantRow, cost);
            return;
        }
        UsedEvent(plant.thePlantColumn, plant.thePlantRow, cost);
        OtherSuperSkill(plant);
    }
    private void Update()
    {
        if (board == null) board = Board.Instance;
        if (board != null && textMesh != null) textMesh.text = board.theMoney.ToString();
    }
    private void UsedEvent(int theColumn, int theRow, int cost)
    {
        if (board != null) board.theMoney = Mathf.Max(0, board.theMoney - cost);
        CreateParticle.SetParticle((int)ParticleType.PrizeSplat, new Vector3(Lawnf.GetBoxXFromColumn(theColumn), Lawnf.GetBoxYFromRow(theRow), 0f), Mathf.Clamp(theRow, 0, 5));
    }
}

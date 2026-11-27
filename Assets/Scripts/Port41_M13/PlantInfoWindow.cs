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

public class PlantInfoWindow : BaseWindow
{
    public BigGardenPlant plant;
    public GardenEquipment equipment;

    public PlantInfoWindow()
    {
    }
public void InitText()
    {
        if (equipment != null && equipment.data != null)
        {
            var info = TreasureData.GetEquipmentCostAndName(equipment.data.theEquipmentType);
            if (title != null) title.text = $"{info.Item2} Lv.{equipment.data.level + 1}";
            SetDescription($"设备类型：{info.Item2}\n当前等级：{equipment.data.level + 1}\n升级费用：{info.Item1} 币");
            return;
        }
        if (plant != null)
        {
            string pName = Lawnf.GetName((int)plant.thePlantType);
            int price = TreasureData.GetPlantCost(plant.thePlantType);
            var lvl = TreasureData.GetCardLevel(plant.thePlantType);
            if (title != null) title.text = pName;
            SetDescription($"植物：{pName}\n品质：{lvl}\n成长阶段：{plant.stage}/3  培养：{plant.cultivateLevel}/6\n估值：{price} 币");
        }
    }
public override void OnAnimOver()
    {
        base.OnAnimOver();
        if (equipment != null && equipment.data != null)
        {
            if (show != null) Destroy(show);
            var go = GardenEquipment.SetEquipmentPreviewWithShadow(equipment.data.theEquipmentType);
            if (go != null)
            {
                Transform parent = axis != null ? axis : transform;
                go.transform.SetParent(parent, true);
                go.transform.position = parent.position;
                if (go.TryGetComponent<SortingGroup>(out var sg)) sg.sortingLayerName = "UI";
                show = go;
            }
            return;
        }
        if (plant != null)
            SetPlant(plant.thePlantType);
    }
    protected override void Start()
    {
        InitText();
    }
}

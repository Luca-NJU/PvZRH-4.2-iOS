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
using UI;

[Serializable]
public class SavePlantData
{
    public SavePlantData()
    {
    }
    public string attachedFlyJson;
    [SerializeReference]
    public TravelRoguePlantData travelRoguePlant;
    [SerializeReference]
    public HoverGardenPlantData hoverGardenPlant;
    public int travelRogueShieldHealth;
    public float travelRogueEquipmentAura;
    public int thePlantColumn;
    public int thePlantRow;
    public PlantType thePlantType;
    public int thePlantHealth;
    public PlantType theLilyType;
    public int thePlantStage;
    public int theAttributeCount;
    public int theLevel;
    public bool imitatless;
    public bool diemeanlose;
    public bool uncrashable;
    public bool starUp;
    public Towards towards;
    public TowerUpgradeType upgradeType;
    [SerializeReference]
    public List<object> objects = new List<object>();

    public SavePlantData(Plant plant)
    {
        if (plant == null) return;
        thePlantColumn = plant.thePlantColumn;
        thePlantRow = plant.thePlantRow;
        thePlantType = (PlantType)plant.thePlantType;
        thePlantHealth = plant.thePlantHealth;
        if (plant.TryGetComponent<HoverGardenPlant>(out var hover))
            hoverGardenPlant = hover.Data?.Copy();
        if (plant.TryGetComponent<TravelRoguePlant>(out var travel))
            travelRoguePlant = travel.data?.Copy();
        if (plant is TowerPlant tower)
        {
            towards = tower.towards;
            upgradeType = tower.upgradeType;
        }
    }
    public void LoadData(Plant plant)
    {
        if (plant == null) return;
        plant.thePlantColumn = thePlantColumn;
        plant.thePlantRow = thePlantRow;
        plant.thePlantType = (int)thePlantType;
        if (hoverGardenPlant != null)
            HoverGardenPlant.Apply(plant, hoverGardenPlant);
        if (thePlantHealth > 0)
            plant.thePlantHealth = hoverGardenPlant != null ? Mathf.Min(thePlantHealth, plant.thePlantMaxHealth) : thePlantHealth;
        if (travelRoguePlant != null)
            TravelRoguePlant.Apply(plant, travelRoguePlant);
        if (plant is TowerPlant tower)
        {
            tower.towards = towards;
            tower.upgradeType = upgradeType;
        }
    }
    public Plant SetPlant()
    {
        if (CreatePlant.Instance == null) return null;
        var go = CreatePlant.Instance.SetPlant(thePlantColumn, thePlantRow, (int)thePlantType, null, default(Vector2), true);
        if (go != null && go.TryGetComponent<Plant>(out var p))
        {
            LoadData(p);
            return p;
        }
        return null;
    }
}

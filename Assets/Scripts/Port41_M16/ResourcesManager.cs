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

public class ResourcesManager
{
    public readonly Dictionary<PlantType, GameObject> plantPrefabs = new Dictionary<PlantType, GameObject>();
    public readonly Dictionary<PlantType, List<GameObject>> _plantPrefabs = new Dictionary<PlantType, List<GameObject>>();
    public readonly Dictionary<PlantType, GameObject> plantPreviews = new Dictionary<PlantType, GameObject>();
    public readonly Dictionary<PlantType, List<GameObject>> _plantPreviews = new Dictionary<PlantType, List<GameObject>>();
    public readonly Dictionary<PlantType, int> plantSkinDic = new Dictionary<PlantType, int>();
    public readonly Dictionary<ZombieType, GameObject> zombiePrefabs = new Dictionary<ZombieType, GameObject>();
    public readonly Dictionary<ZombieType, Sprite> zombieSprites = new Dictionary<ZombieType, Sprite>();
    public readonly Dictionary<BulletType, GameObject> bulletPrefabs = new Dictionary<BulletType, GameObject>();
    public readonly Dictionary<ParticleType, GameObject> particlePrefabs = new Dictionary<ParticleType, GameObject>();
    public readonly Dictionary<GridItemType, GameObject> gridItemPrefabs = new Dictionary<GridItemType, GameObject>();
    public readonly Dictionary<EquipmentType, GameObject> equipmentPrefabs = new Dictionary<EquipmentType, GameObject>();
    public readonly Dictionary<SceneType, GameObject> backgroundPrefabs = new Dictionary<SceneType, GameObject>();
    public readonly Dictionary<FunctionCardType, GameObject> specialCards = new Dictionary<FunctionCardType, GameObject>();
    public readonly Dictionary<CardBgType, Sprite> CardBgTypes = new Dictionary<CardBgType, Sprite>();
    public readonly Dictionary<PetType, GameObject> petPrefabs = new Dictionary<PetType, GameObject>();
    public readonly List<PlantType> allPlants = new List<PlantType>();
    public readonly List<ZombieType> allZombieTypes = new List<ZombieType>();
    public readonly List<BulletType> allBullets = new List<BulletType>();
    public readonly List<ParticleType> allParticles = new List<ParticleType>();
    public readonly List<GameObject> gravePrefabs = new List<GameObject>();
    public readonly Dictionary<GardenToolType, AnimTool> ToolAnimPrefabs = new Dictionary<GardenToolType, AnimTool>();
    public readonly Dictionary<Item, Sprite> ZenGardenGoodsSprites = new Dictionary<Item, Sprite>();
    private bool zombieSpritesLoaded;

    public ResourcesManager()
    {
    }

    public void EnsureZombieSpritesLoaded()
    {
        if (zombieSpritesLoaded) return;
        zombieSpritesLoaded = true;
        var loaded = Resources.LoadAll<Sprite>("zombieimage");
        if (loaded == null) return;
        foreach (var sprite in loaded)
        {
            if (sprite != null && Enum.TryParse<ZombieType>(sprite.name, ignoreCase: true, out var zType) && !zombieSprites.ContainsKey(zType))
                zombieSprites[zType] = sprite;
        }
    }

    public Sprite GetZombieSprite(ZombieType type)
    {
        EnsureZombieSpritesLoaded();
        if (zombieSprites.TryGetValue(type, out var direct) && direct != null)
            return direct;
        string name = Enum.GetName(typeof(ZombieType), type);
        if (!string.IsNullOrEmpty(name))
        {
            var single = Resources.Load<Sprite>($"zombieimage/{name}");
            if (single != null)
            {
                zombieSprites[type] = single;
                return single;
            }
        }
        if ((int)type == 233)
        {
            if (zombieSprites.TryGetValue((ZombieType)41, out var ironGarg) && ironGarg != null) return ironGarg;
            if (zombieSprites.TryGetValue(ZombieType.Gargantuar, out var garg) && garg != null) return garg;
        }
        return null;
    }
    public Sprite GetCardBackground(CardBgType type)
    {
        if (CardBgTypes.TryGetValue(type, out var background) && background != null) return background;
        background = Resources.Load<Sprite>($"ui/cards/SeedPacket_{type}");
        if (background != null) CardBgTypes[type] = background;
        return background;
    }

    public int GetSkin(PlantType thePlantType)
    {
        return plantSkinDic.TryGetValue(thePlantType, out var skin) ? skin : 0;
    }
    private void LoadBullet()
    {
        foreach (BulletType bt in Enum.GetValues(typeof(BulletType)))
        {
            int id = (int)bt;
            var go = GameAPP.bulletPrefab[id] ?? Resources.Load<GameObject>($"Bullet/Prefabs/{bt}");
            if (go != null)
            {
                bulletPrefabs[bt] = go;
                if (!allBullets.Contains(bt)) allBullets.Add(bt);
            }
        }
    }
    private void LoadCursePlant()
    {
        LoadNormalSkin();
    }
    private void LoadGraves()
    {
        for (int i = 0; i < 6; i++)
        {
            var g = Resources.Load<GameObject>($"GridItem/Grave/Graves_{i}");
            if (g != null && !gravePrefabs.Contains(g)) gravePrefabs.Add(g);
        }
    }
    private void LoadGridItem()
    {
        LoadGraves();
        LoadGridItem(GridItemType.CraterDay, "GridItem/Crater/CraterDay");
        LoadGridItem(GridItemType.IceBlock, "GridItem/FreezedPlant/IceBlock");
        LoadGridItem(GridItemType.Ladder, "GridItem/Ladder");
        LoadGridItem(GridItemType.ScaryPot, "GridItem/ScaryPot/ScaryPot");
        LoadGridItem(GridItemType.ScaryPot_plant, "GridItem/ScaryPot/ScaryPot_plant");
        LoadGridItem(GridItemType.ScaryPot_zombie, "GridItem/ScaryPot/ScaryPot_zombie");
        LoadGridItem(GridItemType.ScaryPot_gold, "GridItem/ScaryPot/ScaryPot_gold");
    }
    private void LoadGridItem(GridItemType theItemType, string path)
    {
        var go = GameAPP.gridItemPrefab[(int)theItemType] ?? Resources.Load<GameObject>(path);
        if (go != null) gridItemPrefabs[theItemType] = go;
    }
    private void LoadNormalSkin()
    {
        foreach (PlantType pt in Enum.GetValues(typeof(PlantType)))
        {
            int id = (int)pt;
            if (id < 0) continue;
            var pf = GameAPP.plantPrefab[id];
            if (pf != null) plantPrefabs[pt] = pf;
            var pv = GameAPP.prePlantPrefab[id] ?? pf;
            if (pv != null) plantPreviews[pt] = pv;
            if (pf != null && !allPlants.Contains(pt)) allPlants.Add(pt);
        }
    }
    private void LoadPlant()
    {
        LoadNormalSkin();
        LoadSkin();
    }
    private void LoadPlant(PlantType thePlantType, string path, string prefabSuffix = "prefab", string previewSuffix = "preview")
    {
        if (string.IsNullOrEmpty(path)) return;
        var pf = Resources.Load<GameObject>(path);
        if (pf != null) plantPrefabs[thePlantType] = pf;
        var pv = Resources.Load<GameObject>(path + "_" + previewSuffix) ?? pf;
        if (pv != null) plantPreviews[thePlantType] = pv;
        if (!allPlants.Contains(thePlantType)) allPlants.Add(thePlantType);
    }
    private void LoadPlantWalker()
    {
        LoadPlant((PlantType)1247, "Plants/NightSnowPlants/SnowBird/SnowBird");
        LoadPlant((PlantType)1248, "Plants/NightSnowPlants/Leigon/Legion");
    }
    private void LoadSkin()
    {
        foreach (var kv in plantSkinDic)
        {
            if (_plantPrefabs.TryGetValue(kv.Key, out var list) && kv.Value >= 0 && kv.Value < list.Count && list[kv.Value] != null)
                plantPrefabs[kv.Key] = list[kv.Value];
        }
    }
    public void SetSkin(PlantType thePlantType, int index)
    {
        plantSkinDic[thePlantType] = index;
    }
    public List<PlantSkinData> SkinDicToList()
    {
        var list = new List<PlantSkinData>();
        foreach (var kv in plantSkinDic)
            list.Add(new PlantSkinData { thePlantType = kv.Key, skinIndex = kv.Value });
        return list;
    }
    public void SkinListToDic(List<PlantSkinData> list)
    {
        if (list == null) return;
        foreach (var item in list)
            if (item != null) SetSkin(item.thePlantType, item.skinIndex);
    }
}

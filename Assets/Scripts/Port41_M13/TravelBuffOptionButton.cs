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

public class TravelBuffOptionButton : UIButton
{
    public enum BgType
    {
    Day = 0,
    Night = 1,
    Pool = 2,
    }

    public Transform axis;
    public TextMeshProUGUI introduce;
    public TravelMgr manager;
    private Image background;
    public bool set;
    public object buff;
    public InvestBuff refreshedbuffIndex;
    public GameObject show;

    public TravelBuffOptionButton()
    {
    }
    private void Awake()
    {
        if (manager == null) manager = TravelMgr.Instance;
        if (transform.childCount > 0)
            background = transform.GetChild(0).GetComponent<Image>();
        if (background == null) background = GetComponent<Image>();
    }
    public virtual void Clear()
    {
        ClearPreview();
        SetBackground(BgType.Day);
        buff = null;
        set = false;
        if (introduce != null) introduce.text = string.Empty;
    }
    public void OnAnimOver()
    {
        SetPlant();
    }
    private void SetBackground(BgType bgType)
    {
        if (background == null) return;
        background.enabled = true;
        switch (bgType)
        {
            case BgType.Night:
                background.color = new Color32(150, 165, 215, 255);
                break;
            case BgType.Pool:
                background.color = new Color32(155, 215, 225, 255);
                break;
            default:
                background.color = Color.white;
                break;
        }
    }
    public virtual void SetBuff(object buff, bool refresh = false)
    {
        this.buff = buff;
        this.set = buff != null;
        var mgr = manager != null ? manager : TravelMgr.Instance;
        if (introduce != null)
            introduce.text = buff == null ? string.Empty : mgr != null ? mgr.GetText(buff) : buff.ToString();
        SetPlant();
    }
    private void SetPlant()
    {
        ClearPreview();
        if (buff == null)
        {
            SetBackground(BgType.Day);
            return;
        }
        if (buff is TravelDebuff td)
        {
            SetBackground(BgType.Night);
            if (TravelDictionary.debuffData != null && TravelDictionary.debuffData.TryGetValue(td, out var info))
                SetZombie(info.Item2);
            return;
        }
        if (buff is InvestBuff ib)
        {
            SetBackground((int)ib >= 1000 ? BgType.Pool : BgType.Day);
            return;
        }
        PlantType pt = TravelMgr.GetPlantTypeByAdvBuff(buff);
        if (pt != PlantType.Nothing)
        {
            SetBackground(buff is UltiBuff ? BgType.Night : BgType.Day);
            SetPlant(pt);
        }
        else
        {
            SetBackground(BgType.Day);
        }
    }
    private void ClearPreview()
    {
        if (show == null) return;
        show.SetActive(false);
        if (Application.isPlaying) Destroy(show);
        else DestroyImmediate(show);
        show = null;
    }
    private void SetPlant(PlantType thePlantType)
    {
        Transform parent = axis != null ? axis : transform;
        GameObject go = CreatePlant.SetPlantInAlmamac(parent.position, (int)thePlantType);
        if (go == null) return;
        go.transform.SetParent(parent, true);
        go.transform.position = parent.position;
        if (TypeConfiguration.HasPlantCategory((int)thePlantType, PlantCategory.DoubleBoxPlants))
            go.transform.localScale *= 0.8f;
        if (!go.TryGetComponent<SortingGroup>(out var sg) || sg == null) sg = go.AddComponent<SortingGroup>();
        sg.sortingLayerName = "UI";
        show = go;
    }
    private void SetZombie(ZombieType theZombieType)
    {
        Transform parent = axis != null ? axis : transform;
        GameObject go = ZombiePreview.CreateLineup((int)theZombieType, parent);
        if (go == null) return;
        go.transform.position = parent.position;
        if (!go.TryGetComponent<SortingGroup>(out var sg) || sg == null) sg = go.AddComponent<SortingGroup>();
        sg.sortingLayerName = "UI";
        show = go;
    }
    protected override void Start()
    {
        SetPlant();
        base.Start();
    }
}

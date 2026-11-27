using System;
using System.IO;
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

public class CustomLevelMenu : BaseMenu
{
    private bool needCheck;
    public static bool local;
    public CustomButton_enterGame sampleLevel;
    public GameObject samplePage;
    public Transform pageHead;
    private bool loading;
    private List<CustomButton_enterGame> levels = new List<CustomButton_enterGame>();
    public List<Transform> containers = new List<Transform>();
    private readonly List<CustomLevelData> localLevels = new List<CustomLevelData>();

    public CustomLevelMenu()
    {
    }
    protected override void Awake()
    {
        base.Awake();
    }
    private void Start() => InitLocalWindows();

    private void InitLocalWindows()
    {
        LevelManager.ReLoad();
        localLevels.Clear();
        var list = LevelManager.GetAllDynamicLevels();
        if (list != null)
            localLevels.AddRange(list.Where(level => level != null).OrderBy(level => level.LevelNumber));
        RebuildPages();
    }
    private void RebuildPages(Func<SerializedLevelData, bool> filter = null)
    {
        if (sampleLevel == null || pageHead == null) return;
        sampleLevel.gameObject.SetActive(false);
        if (samplePage != null) samplePage.SetActive(false);
        foreach (var entry in levels)
        {
            if (entry == null || entry.transform.parent != pageHead) continue;
            entry.gameObject.SetActive(false);
            entry.transform.SetParent(null, false);
            Destroy(entry.gameObject);
        }
        levels.Clear();

        containers ??= new List<Transform>();
        foreach (var page in containers)
        {
            if (page == null || page.parent != pageHead) continue;
            page.gameObject.SetActive(false);
            page.SetParent(null, false);
            Destroy(page.gameObject);
        }
        containers.Clear();

        int capacity = PageCapacity();
        Transform container = pageHead;
        foreach (var data in localLevels)
        {
            if (filter != null && (data.SerializedLevelData == null || !filter(data.SerializedLevelData))) continue;
            if (samplePage != null && levels.Count % capacity == 0)
            {
                var page = Instantiate(samplePage, pageHead, false);
                page.SetActive(false);
                container = page.transform;
                containers.Add(container);
            }
            var button = Instantiate(sampleLevel, container, false);
            button.levelData = data;
            button._levelData = data;
            button.serializedLevel = data.SerializedLevelData;
            button.useOriginalAction = false;
            button.Init(string.IsNullOrEmpty(data.Name) ? $"自定义关卡 {data.LevelNumber}" : data.Name, PlantType.Peashooter);
            button.gameObject.SetActive(true);
            levels.Add(button);
        }
        if (pageHead.TryGetComponent<Page>(out var pager)) pager.Show(0);
        else if (containers.Count > 0) containers[0].gameObject.SetActive(true);
    }

    private int PageCapacity()
    {
        if (samplePage == null || samplePage.transform is not RectTransform rect ||
            !samplePage.TryGetComponent<GridLayoutGroup>(out var grid))
            return 1;
        float height = rect.rect.height;
        if (transform is RectTransform viewport)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            float bottom = float.PositiveInfinity;
            float top = float.NegativeInfinity;
            foreach (var point in corners)
            {
                float y = viewport.InverseTransformPoint(point).y;
                bottom = Mathf.Min(bottom, y);
                top = Mathf.Max(top, y);
            }
            height = Mathf.Min(top, viewport.rect.yMax) - Mathf.Max(bottom, viewport.rect.yMin + grid.cellSize.y);
        }
        int columns = Mathf.Max(1, Mathf.FloorToInt((rect.rect.width - grid.padding.horizontal + grid.spacing.x)
            / Mathf.Max(1f, grid.cellSize.x + grid.spacing.x)));
        int rows = Mathf.Max(1, Mathf.FloorToInt((height - grid.padding.vertical + grid.spacing.y)
            / Mathf.Max(1f, grid.cellSize.y + grid.spacing.y)));
        if (grid.constraint == GridLayoutGroup.Constraint.FixedColumnCount) columns = Mathf.Max(1, grid.constraintCount);
        if (grid.constraint == GridLayoutGroup.Constraint.FixedRowCount) rows = Mathf.Max(1, grid.constraintCount);
        return columns * rows;
    }

    private void InitOnlineWindow(bool needCheck)
    {
        this.needCheck = needCheck;
    }
    public void IZ() => RebuildPages(metadata => metadata.boardTag.isIZ);
    public void LoadOnlineFiles()
    {
        InGameText.Instance?.ShowText("离线模式：已显示全部本地自定义关卡", 2.5f, -400f);
        InitLocalWindows();
    }
    public void LookAll() => RebuildPages();
    public void OpenFile()
    {
        string folder = LevelConstants.LevelFolderPath;
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        Debug.Log($"[CustomLevelMenu] CustomLevels folder: {folder}");
        InGameText.Instance?.ShowText($"本地关卡目录：{folder}", 3f, -400f);
    }
    public void ReloadFiles()
    {
        InitLocalWindows();
    }
    public void ScaryPot() => RebuildPages(metadata => metadata.boardTag.isScaryPot);
    public void Shooting() => RebuildPages(metadata => metadata.boardTag.isShooting);
    public void SuperRandom() => RebuildPages(metadata => metadata.boardTag.isSuperRandom || metadata.boardConfig?.applyRandomData == true);
}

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

public class AdvantureMenu : BaseMenu
{
    private const int nextSceneNeedCount = 6;
    private static SceneType lastSceneType;
    public SceneType currentScene;
    public Stack<SceneType> sceneTypes;
    public Page page;
    public List<TextMeshProUGUI> title = new List<TextMeshProUGUI>();
    public TextMeshProUGUI starCount;
    public TextMeshProUGUI difficulty;
    public TextMeshProUGUI chapterDifficulty;
    public GameObject lastSceneButton;
    public GameObject nextSceneButton;
    [Header("存储数据")]
    public AdvantureData data;
    private readonly Dictionary<SceneType, ValueTuple<SceneType, string, AdvantureLevel>> sceneNeedLevel = new Dictionary<SceneType, ValueTuple<SceneType, string, AdvantureLevel>>();

    private static readonly SceneType[] Chapters =
    {
        SceneType.Day, SceneType.Night, SceneType.Pool, SceneType.NightPool, SceneType.Roof, SceneType.Snow
    };
    private static readonly string[] Names = { "白天", "黑夜", "泳池", "雾夜", "屋顶", "雪地" };

    protected override void Awake()
    {
        base.Awake();
        data = AdvantureConfig.data;
        if (page == null) page = GetComponentInChildren<Page>(true);
        currentScene = Array.IndexOf(Chapters, lastSceneType) >= 0 ? lastSceneType : currentScene;
        var exit = Round17MenuBindings.Find(transform, "Goback");
        var legacyExit = exit != null ? exit.GetComponent<Advanture_Btn>() : null;
        if (legacyExit != null)
        {
            legacyExit.enabled = false;
            Round17MenuBindings.Bind(exit.gameObject, PopMenu);
        }
    }

    public void ChangeDifficulty()
    {
        data.hardMode = !data.hardMode;
        OnSceneChanged();
    }

    public void LastScene() => Show(Mathf.Max(0, Array.IndexOf(Chapters, currentScene) - 1));

                    public void NextScene()
    {
        int curIdx = Mathf.Max(0, Array.IndexOf(Chapters, currentScene));
        int nextIdx = Mathf.Min(Chapters.Length - 1, curIdx + 1);
        if (nextIdx == curIdx) return;
        var nextScene = Chapters[nextIdx];
        if (sceneNeedLevel.TryGetValue(nextScene, out var req) && data != null && data.GetSceneStars(req.Item1) < nextSceneNeedCount)
        {
            InGameText.Instance?.ShowText($"需要 {req.Item2} 章节达到 {nextSceneNeedCount} 星", 2f, -400f);
            GameAPP.PlaySound(29);
            return;
        }
        Show(nextIdx);
    }

    public override void OnBackEnter() => OnSceneChanged();

    private void Show(int index)
    {
        if (index < 0 || index >= Chapters.Length || currentScene == Chapters[index]) return;
        currentScene = Chapters[index];
        GameAPP.PlaySound(6);
        OnSceneChanged();
    }

    private void Start()
    {
        OnSceneChanged();
        UpdateStarCount();
    }

    private void OnSceneChanged()
    {
        int index = Mathf.Max(0, Array.IndexOf(Chapters, currentScene));
        page?.Show(index);
        lastSceneType = currentScene;
        foreach (var label in title)
            if (label != null) label.text = Names[index];
        if (lastSceneButton != null) lastSceneButton.SetActive(index > 0);
        if (nextSceneButton != null) nextSceneButton.SetActive(index + 1 < Chapters.Length);
        UpdateStarCount();
        UpdateChapterDifficulty();
    }

    public void UpdateStarCount()
    {
        if (data == null) data = AdvantureConfig.data;
        if (starCount != null && data != null) starCount.text = data.GetStars().ToString();
    }

    public void UpdateChapterDifficulty()
    {
        if (data == null) data = AdvantureConfig.data;
        if (difficulty != null && data != null) difficulty.text = data.hardMode ? "困难" : "普通";
        if (chapterDifficulty != null && data != null) chapterDifficulty.text = GetChapterDifficulty().ToString();
    }

    private int GetChapterDifficulty()
    {
        return data != null ? data.GetSceneStars(currentScene) : 0;
    }

        private void InitScene()
    {
        int curIdx = Mathf.Max(0, Array.IndexOf(Chapters, currentScene));
        if (page != null) page.Show(curIdx);
        OnSceneChanged();
        UpdateStarCount();
        UpdateChapterDifficulty();
        GameAPP.PlaySound(6);
    }

    protected override void OnDestroy()
    {
        lastSceneType = currentScene;
        if (sceneTypes != null) sceneTypes.Clear();
        // The new board may already own the camera when Unity destroys this menu.
        // Keep its canonical letterboxed framing instead of restoring the old menu zoom.
        if (Camera.main != null && GameAPP.board == null && !IOSDisplayAdapter.UsesLetterbox)
            Camera.main.orthographicSize = GameAPP.config != null && GameAPP.config.cameraSize > 0f ? GameAPP.config.cameraSize : 5.4f;
        Resources.UnloadUnusedAssets();
        base.OnDestroy();
    }
}

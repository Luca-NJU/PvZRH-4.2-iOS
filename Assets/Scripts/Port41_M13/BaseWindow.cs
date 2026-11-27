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

public class BaseWindow : UIButton
{
    public Transform axis;
    public TextMeshProUGUI title;
    public TextMeshProUGUI introduce;
    public GameObject show;
    public Action onAnimOver;
    protected Animator anim;
    public Image frameImage;
    private CancellationTokenSource CancellationTokenSource;

    public BaseWindow()
    {
    }
    protected virtual void Awake()
    {
        anim = GetComponent<Animator>();
        if (frameImage == null) frameImage = GetComponent<Image>();
    }
    public virtual void OnAnimOver()
    {
        GetComponentInParent<UISafeAreaAdapter>()?.InvalidateLayout();
        onAnimOver?.Invoke();
    }
    public GameObject ResetPlant(PlantType thePlantType)
    {
        if (show != null)
        {
            if (Application.isPlaying) Destroy(show);
            else DestroyImmediate(show);
            show = null;
        }
        return SetPlant(thePlantType);
    }
    public void SetDescription(string text)
    {
        if (introduce == null) return;
        introduce.text = text ?? string.Empty;
        introduce.enableAutoSizing = true;
        introduce.fontSizeMin = Mathf.Min(22f, introduce.fontSize);
        introduce.fontSizeMax = introduce.fontSize;
        introduce.enableWordWrapping = true;
    }
    public void SetImage(Quality frameType)
    {
        if (frameImage == null) return;
        Sprite s = Resources.Load<Sprite>($"ui/img_almanac/Frame_{frameType}");
        if (s != null) frameImage.sprite = s;
        frameImage.color = frameType switch
        {
            Quality.silver => new Color(0.85f, 0.90f, 1.00f, 1f),
            Quality.gold => new Color(1.00f, 0.88f, 0.45f, 1f),
            Quality.diamond => new Color(0.55f, 0.92f, 1.00f, 1f),
            Quality.curse => new Color(0.75f, 0.45f, 0.95f, 1f),
            Quality.iridescent => new Color(0.95f, 0.72f, 1.00f, 1f),
            Quality.supremeRed => new Color(1.00f, 0.45f, 0.45f, 1f),
            _ => Color.white
        };
    }
    public GameObject SetPlant(PlantType thePlantType)
    {
        Transform parent = axis != null ? axis : transform;
        GameObject go = CreatePlant.SetPlantInAlmamac(parent.position, (int)thePlantType);
        if (go == null) return null;
        go.transform.SetParent(parent, true);
        go.transform.position = parent.position;
        if (go.TryGetComponent<SortingGroup>(out var sg))
            sg.sortingLayerName = "UI";
        show = go;
        return go;
    }
    protected void SetChoiceTitle(string value)
    {
        if (title == null && introduce != null)
        {
            var heading = EvolutionCardPanel.MakeRect("Choice title", introduce.rectTransform);
            heading.anchorMin = new Vector2(0f, 1f);
            heading.anchorMax = Vector2.one;
            heading.offsetMin = new Vector2(0f, -42f);
            heading.offsetMax = Vector2.zero;
            title = EvolutionCardPanel.MakeText(heading, value, 38f, introduce.color, TextAlignmentOptions.TopLeft);
            title.font = introduce.font;
            title.fontSharedMaterial = introduce.fontSharedMaterial;
            title.fontSizeMin = 21f;
            title.enableWordWrapping = false;
            Vector4 insets = introduce.margin;
            insets.y += 46f;
            introduce.margin = insets;
        }
        if (title != null) title.text = value;
    }

    public void SetPreviewSprite(Sprite sprite)
    {
        var background = axis != null ? axis.parent?.Find("Background")?.GetComponent<Image>() : null;
        Round17MenuBindings.ShowPortrait(axis, sprite, background);
    }
    public void SetZombie(ZombieType theZombieType, float scale = 1)
    {
        if (show != null)
        {
            if (Application.isPlaying) Destroy(show);
            else DestroyImmediate(show);
            show = null;
        }
        Transform parent = axis != null ? axis : transform;
        GameObject go = ZombiePreview.CreateLineup((int)theZombieType, parent);
        if (go != null)
        {
            go.transform.position = parent.position;
            go.transform.localScale *= Mathf.Max(0.1f, scale);
            if (!go.TryGetComponent<SortingGroup>(out var sg) || sg == null) sg = go.AddComponent<SortingGroup>();
            sg.sortingLayerName = "UI";
            show = go;
            return;
        }
        var portrait = EvolutionZombieIndex.GetPortrait((int)theZombieType);
        if (portrait != null) SetPreviewSprite(portrait);
    }
    private async void ShaderUpdate(Material mt, CancellationTokenSource cancellationTokenSource)
    {
        if (mt == null || cancellationTokenSource == null) return;
        var token = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationTokenSource.Token,
            this.GetCancellationTokenOnDestroy()).Token;
        while (!token.IsCancellationRequested && mt != null)
        {
            mt.SetFloat("_UnscaledTime", Time.unscaledTime);
            try { await UniTask.Yield(PlayerLoopTiming.Update, token); }
            catch { return; }
        }
    }
    private async void ShaderUpdate2(Material mt, CancellationTokenSource cancellationTokenSource)
    {
        if (mt == null || cancellationTokenSource == null) return;
        var token = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationTokenSource.Token,
            this.GetCancellationTokenOnDestroy()).Token;
        while (!token.IsCancellationRequested && mt != null)
        {
            mt.SetFloat("_Progress", Mathf.PingPong(Time.unscaledTime * 0.5f, 1f));
            try { await UniTask.Yield(PlayerLoopTiming.Update, token); }
            catch { return; }
        }
    }
}

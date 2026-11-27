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

public class AlmanacPlantWindow : MonoBehaviour
{
    private int skinIndex;
    private readonly List<Sprite> availablePortraits = new List<Sprite>();
    public AlmanacPlantMenu menu;
    public PlantType currentPlantType;
    public GameObject skinButton;
    public GameObject showedPlant;
    public Scrollbar plantTextScrollbar;
    public Transform showedPlantAxis;
    public Transform showedPlantAxis2;
    public RectTransform plantTextContent;
    public TextMeshProUGUI showedPlantIntroduce;
    public List<TextMeshProUGUI> showedPlantName = new List<TextMeshProUGUI>();
    [Header("背景设置")]
    public Image background;
    public Sprite landBackground;
    public Sprite poolBackground;
    [Header("PVP砸罐子设置")]
    public GameObject pvpButton;
    public TextMeshProUGUI buttonText;

    public AlmanacPlantWindow()
    {
    }
    public void InitWindow(PlantType thePlantType)
    {
        currentPlantType = thePlantType;
        SkinSetting(thePlantType);
        UpdateText(thePlantType);
        SetPlant(thePlantType);
    }
public void LeftSkin()
    {
        if (availablePortraits.Count < 2) return;
        skinIndex = (skinIndex + availablePortraits.Count - 1) % availablePortraits.Count;
        SetPlant(currentPlantType);
    }
    private void PvPSetting()
    {
        var board = Board.Instance;
        bool inPvP = board != null && board.boardTag.pvpScaryPot;
        if (pvpButton != null) pvpButton.SetActive(inPvP);
        if (inPvP && buttonText != null)
            buttonText.text = GameAPP.bannedInPVPScaryPot?.Contains(currentPlantType) == true ? "已禁用" : "已启用";
    }
public void RightSkin()
    {
        if (availablePortraits.Count < 2) return;
        skinIndex = (skinIndex + 1) % availablePortraits.Count;
        SetPlant(currentPlantType);
    }
private void SetBackground(PlantType thePlantType)
    {
        if (background == null) return;
        bool water = TypeMgr.IsWaterPlant(thePlantType);
        if (water && poolBackground != null) background.sprite = poolBackground;
        else if (landBackground != null) background.sprite = landBackground;
    }
private void SetPlant(PlantType thePlantType)
    {
        currentPlantType = thePlantType;
        if (showedPlant != null)
        {
            if (Application.isPlaying) Destroy(showedPlant);
            else DestroyImmediate(showedPlant);
            showedPlant = null;
        }
        SetBackground(thePlantType);
        var portrait = availablePortraits.Count > 0 ? availablePortraits[skinIndex] : null;
        Round17MenuBindings.ShowPortrait(showedPlantAxis, portrait, background);
        PvPSetting();
    }
private void SkinSetting(PlantType thePlantType)
    {
        availablePortraits.Clear();
        skinIndex = 0;
        var original = Round17MenuBindings.GetPlantPortrait((int)thePlantType);
        if (original != null) availablePortraits.Add(original);
        var registry = GameAPP.resourcesManager;
        if (registry != null)
        {
            if (registry._plantPreviews.TryGetValue(thePlantType, out var previews))
                AddSkinPortraits(previews);
            if (registry._plantPrefabs.TryGetValue(thePlantType, out var prefabs))
                AddSkinPortraits(prefabs);
        }
        if (skinButton != null) skinButton.SetActive(availablePortraits.Count > 1);

        void AddSkinPortraits(List<GameObject> variants)
        {
            if (variants == null) return;
            foreach (var variant in variants)
            {
                if (variant == null) continue;
                var sprite = variant.GetComponentsInChildren<SpriteRenderer>(true)
                    .FirstOrDefault(renderer => renderer.sprite != null
                        && renderer.name.IndexOf("shadow", StringComparison.OrdinalIgnoreCase) < 0)?.sprite;
                if (sprite != null && !availablePortraits.Contains(sprite)) availablePortraits.Add(sprite);
            }
        }
    }
    public void UpdatePvPSetting()
    {
        var board = Board.Instance;
        if (board == null || !board.boardTag.pvpScaryPot) return;
        var banned = GameAPP.bannedInPVPScaryPot;
        if (banned == null) return;
        if (!banned.Remove(currentPlantType)) banned.Add(currentPlantType);
        PvPSetting();
    }
    private void UpdateText(PlantType thePlantType)
    {
        int id = (int)thePlantType;
        string title = $"{AlmanacMgr.GetPlantName(id)} ({id})";
        if (showedPlantName != null)
            foreach (var label in showedPlantName) if (label != null) label.text = title;
        if (showedPlantIntroduce != null)
            showedPlantIntroduce.text = AlmanacMgr.TryGetPlantInfo(id, out var entry) ? AlmanacMgr.GetDisplayDescription(entry) : string.Empty;
        if (plantTextScrollbar != null) plantTextScrollbar.value = 1;
    }
}

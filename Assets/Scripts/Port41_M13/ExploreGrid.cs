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

public class ExploreGrid : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
    public List<PrePlantData> plantData = new List<PrePlantData>();
    public List<Image> images = new List<Image>();
    public Vector2Int box;
    public ExploreMakeMenu menu;

    public ExploreGrid()
    {
    }
    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (!isActiveAndEnabled || eventData == null || !UIModalInput.CanReceive(this)) return;
        if (menu == null) menu = GetComponentInParent<ExploreMakeMenu>();
        if (menu == null) return;
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            plantData?.Clear();
            UpdateImages();
        }
        else if (eventData.button == PointerEventData.InputButton.Left)
        {
            SetPlant(menu.selectedPlantType);
        }
    }
    public void SetBox()
    {
        int idx = transform.GetSiblingIndex();
        int cols = 9;
        box = new Vector2Int(idx % cols, idx / cols);
        if (menu == null) menu = GetComponentInParent<ExploreMakeMenu>();
    }
    private void SetIcon(Image icon, PlantType thePlantType)
    {
        if (icon == null) return;
        var sprite = Round17MenuBindings.GetPlantPortrait((int)thePlantType);
        icon.sprite = sprite;
        icon.preserveAspect = true;
        icon.enabled = sprite != null;
    }
                    public void SetPlant(PlantType thePlantType)
    {
        plantData ??= new List<PrePlantData>();
        if (thePlantType == PlantType.Nothing)
        {
            plantData.Clear();
        }
        else
        {
            var entry = new PrePlantData { thePlantType = thePlantType, theColumn = box.x, theRow = box.y };
            if (plantData.Count >= Mathf.Max(1, images != null ? images.Count : 1))
                plantData.Clear();
            plantData.Add(entry);
        }
        UpdateImages();
        GameAPP.PlaySound(26);
    }
    private void Start()
    {
        SetBox();
        UpdateImages();
    }
    private void UpdateImages()
    {
        if (images == null) return;
        for (int i = 0; i < images.Count; i++)
        {
            var img = images[i];
            if (img == null) continue;
            if (plantData != null && i < plantData.Count && plantData[i] != null)
            {
                img.gameObject.SetActive(true);
                SetIcon(img, plantData[i].thePlantType);
            }
            else
            {
                img.gameObject.SetActive(false);
            }
        }
    }
}

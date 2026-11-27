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

public class HoverGardenDragItem : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public HoverGardenToolData Tool;
    public HoverGardenCard Reader;
    public HoverGardenPotData Pot;
    public HoverGardenCardData PlantCard;
    public Image Icon;
    public Image Frame;
    public TextMeshProUGUI State;
    public TextMeshProUGUI QualityNumber;
    public Image QualityFrame;
    public bool Dragged;

    private static HoverGardenDragItem dragSource;
    private HoverGardenManager dragOwner;
    private int dragPointerId;

    private bool HasStandaloneTouchOwner => TryGetComponent<GardenToolTouch>(out var touch) && touch.isActiveAndEnabled;

    public HoverGardenDragItem()
    {
    }
    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        if (HasStandaloneTouchOwner || eventData == null || eventData.button != PointerEventData.InputButton.Left)
            return;
        var owner = HoverGardenManager.Instance;
        if (owner == null || (dragSource != null && dragSource.Dragged && dragSource.dragOwner == owner))
            return;
        if (owner.BeginVisualDrag(this, eventData.position))
        {
            dragSource = this;
            dragOwner = owner;
            dragPointerId = eventData.pointerId;
        }
    }
    public virtual void OnDrag(PointerEventData eventData)
    {
        if (OwnsDrag(eventData)) dragOwner.MoveVisualDrag(eventData.position);
    }
    public virtual void OnEndDrag(PointerEventData eventData)
    {
        if (dragSource != this || eventData == null || eventData.pointerId != dragPointerId) return;
        var owner = dragOwner;
        bool canDrop = OwnsDrag(eventData);
        dragSource = null;
        dragOwner = null;
        if (canDrop) owner.EndVisualDrag(eventData.position);
        else if (Dragged && owner != null) owner.CancelVisualDrag();
        Dragged = false;
    }
    private bool OwnsDrag(PointerEventData eventData)
    {
        return !HasStandaloneTouchOwner && Dragged && dragSource == this && dragOwner != null
            && dragOwner == HoverGardenManager.Instance && eventData != null && eventData.pointerId == dragPointerId;
    }
    private void OnDisable()
    {
        if (dragSource != this) return;
        var owner = dragOwner;
        dragSource = null;
        dragOwner = null;
        if (Dragged && owner != null) owner.CancelVisualDrag();
        Dragged = false;
    }
    public virtual void OnPointerClick(PointerEventData eventData)
    {
        if (!HasStandaloneTouchOwner && !Dragged && eventData != null && eventData.button == PointerEventData.InputButton.Left)
            HoverGardenManager.Instance?.SelectVisualItem(this);
    }
    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (!HasStandaloneTouchOwner && eventData != null && eventData.button == PointerEventData.InputButton.Left)
            HoverGardenManager.Instance?.HintVisualItem(this);
    }
    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        HoverGardenManager.Instance?.HintVisualItem(this);
    }
    public virtual void OnPointerExit(PointerEventData eventData)
    {
        HoverGardenManager.Instance?.ClearVisualHint();
    }
}

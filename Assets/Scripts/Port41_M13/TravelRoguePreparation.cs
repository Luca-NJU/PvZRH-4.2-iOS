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

public class TravelRoguePreparation : MonoBehaviour
{
    public class HiddenItemGain
    {
    public CanvasGroup group;
    public float alpha;
    public bool interactable;
    public bool blocksRaycasts;
    public bool pending;
    
    public HiddenItemGain() { }
    
    }

    public class HiddenPurchaseCard
    {
    public CanvasGroup group;
    public float alpha;
    public bool pending;
    
    public HiddenPurchaseCard() { }
    
    }

    public class ItemGainFlight
    {
    public TravelRoguePurchaseEffect effect;
    public ItemGainEffect item;
    public CanvasGroup group;
    
    public ItemGainFlight() { }
    
    }

    public class PurchaseFlight
    {
    public TravelRoguePurchaseEffect effect;
    public TravelRogueCardData card;
    
    public PurchaseFlight() { }
    
    }

    private TravelRogueCraftingOverlay crafting;
    private TravelRogueCardSlot hoveredCard;
    [SerializeField]
    private RectTransform benchRoot;
    [SerializeField]
    private RectTransform activeRoot;
    [SerializeField]
    private TravelRogueSellZone sellZone;
    [SerializeField]
    private List<TravelRogueCardSlot> benchSlots = new List<TravelRogueCardSlot>();
    [SerializeField]
    private List<TravelRogueCardSlot> activeSlots = new List<TravelRogueCardSlot>();
    [SerializeField]
    private RectTransform equipmentRoot;
    [SerializeField]
    private RectTransform itemsRoot;
    [SerializeField]
    private RectTransform equipmentContent;
    [SerializeField]
    private RectTransform itemsContent;
    [SerializeField]
    private TravelRogueItemCell itemCellTemplate;
    [SerializeField]
    private TravelRogueCardSlot overflowSlot;
    [SerializeField]
    private RectTransform overflowRoot;
    private TravelRogueManager manager;
    private MultipleChoiceMenu3 menu;
    private GameObject preparationView;
    private RectTransform ghost;
    private TravelRogueCardSlot dragging;
    private TravelRogueItemCell draggingItem;
    private ScrollRect draggedScroll;
    private TravelRogueTooltip tooltip;
    private TravelRogueEquipmentPopup equipmentPopup;
    private readonly List<TravelRogueItemCell> equipmentCells = new List<TravelRogueItemCell>();
    private readonly List<TravelRogueItemCell> itemCells = new List<TravelRogueItemCell>();
    private readonly List<TravelRogueCardSlot> overflowSlots = new List<TravelRogueCardSlot>();
    private readonly List<TravelRogueShopHighlight> shopHighlights = new List<TravelRogueShopHighlight>();
    private int shopHighlightPage;
    private bool shopHighlightsVisible;
    private readonly Vector3[] corners;
    private readonly List<ItemGainEffect> pendingItemGains = new List<ItemGainEffect>();
    private readonly List<ItemGainFlight> itemGainFlights = new List<ItemGainFlight>();
    private readonly List<HiddenItemGain> hiddenItemGains = new List<HiddenItemGain>();
    private RectTransform purchaseEffectsRoot;
    private readonly List<TravelRoguePurchaseEffect> purchaseEffects = new List<TravelRoguePurchaseEffect>();
    private readonly List<PurchaseFlight> purchaseFlights = new List<PurchaseFlight>();
    private readonly List<HiddenPurchaseCard> hiddenPurchaseCards = new List<HiddenPurchaseCard>();
    private int? pointerId;
    private TravelRogueRunData dragRun;
    private TravelRogueCardData dragCard;
    private TravelRogueEquipmentId dragItemId;
    private List<TravelRogueEquipmentId> dragItems;
    private int dragItemIndex;
    private string dragItemSource;

    private bool CanInteract => manager != null && Visible && UIModalInput.CanReceive(this) && !TravelRogueManager.ShopInputBlocked;
    private bool DragSourceIsCurrent => dragRun != null && TravelRogueManager.Run == dragRun
        && (dragging != null
            ? dragging.isActiveAndEnabled && dragging.Card == dragCard
                && dragRun.cards?.Contains(dragCard) == true && dragCard.reserve == dragging.Reserve && dragCard.slot == dragging.Index
            : draggingItem != null && draggingItem.isActiveAndEnabled && draggingItem.Id == dragItemId
                && draggingItem.Index == dragItemIndex && dragItems == CurrentDragItems
                && (uint)dragItemIndex < (uint)(dragItems?.Count ?? 0)
                && dragItems[dragItemIndex] == dragItemId && CurrentItemSource == dragItemSource);
    private List<TravelRogueEquipmentId> CurrentDragItems => draggingItem.Tool ? dragRun.items : dragRun.inventory;
    private string CurrentItemSource => !draggingItem.Tool && dragRun.inventorySources != null
        && (uint)dragItemIndex < (uint)dragRun.inventorySources.Count
        ? dragRun.inventorySources[dragItemIndex] : null;

    private bool CardGainEffectsVisible => true;
    private bool GiftCardsVisible => true;
    private bool ItemGainEffectsVisible => true;
    public bool Visible => isActiveAndEnabled && preparationView != null && preparationView.activeInHierarchy;

    public TravelRoguePreparation()
    {
    }
    public void BeginDrag(TravelRogueCardSlot slot, PointerEventData pointer)
    {
        if (!CanInteract || pointerId.HasValue || slot?.Card == null
            || pointer == null || pointer.button != PointerEventData.InputButton.Left
            || TravelRogueManager.Run == null) return;
        pointerId = pointer.pointerId;
        dragging = slot;
        dragRun = TravelRogueManager.Run;
        dragCard = slot.Card;
        slot.SetDropHighlight(true);
        sellZone?.Show(manager.CardSellPrice(slot.Card.id));
    }
    public void BeginItemDrag(TravelRogueItemCell cell, PointerEventData pointer)
    {
        if (!CanInteract || pointerId.HasValue || cell == null || cell.Id == TravelRogueEquipmentId.None
            || pointer == null || pointer.button != PointerEventData.InputButton.Left
            || TravelRogueManager.Run == null) return;
        pointerId = pointer.pointerId;
        draggingItem = cell;
        dragRun = TravelRogueManager.Run;
        dragItemId = cell.Id;
        dragItemIndex = cell.Index;
        dragItems = CurrentDragItems;
        dragItemSource = CurrentItemSource;
        cell.SetDragging(true);
    }
    public void Bind(TravelRogueManager owner)
    {
        manager = owner;
        menu = GetComponentInParent<MultipleChoiceMenu3>();
        var group = menu != null ? menu.transform.Find("Preparation") : null;
        preparationView = group != null ? group.gameObject : menu != null && menu.gameObject != gameObject
            ? gameObject : null;
        foreach (var slot in benchSlots.Concat(activeSlots))
            if (slot != null) slot.Bind(this);
        if (sellZone != null)
        {
            sellZone.Bind(this);
            sellZone.Show(-1);
        }
        Refresh();
    }
    internal void SetVisible(bool visible)
    {
        if (!visible)
        {
            EndDrag();
            HideTooltip();
            HideEquipmentPopup();
            CloseCrafting();
        }
        if (preparationView != null)
            preparationView.SetActive(visible);
    }

    private void ClearItemGainEffects()
    {
        pendingItemGains.Clear();
        foreach (var f in itemGainFlights)
            if (f?.effect != null) f.effect.Stop();
        itemGainFlights.Clear();
        foreach (var h in hiddenItemGains) RestoreItemGain(h);
        hiddenItemGains.Clear();
    }
    private void ClearPurchaseEffects()
    {
        foreach (var f in purchaseFlights)
            if (f?.effect != null) f.effect.Stop();
        purchaseFlights.Clear();
        hiddenPurchaseCards.Clear();
    }
    public void ClickCard(TravelRogueCardSlot slot)
    {
        if (CanInteract && !pointerId.HasValue && slot?.Card != null) ShowCardTooltip(slot);
    }
    public void ClickItem(TravelRogueItemCell cell)
    {
        if (!CanInteract || pointerId.HasValue || cell == null || cell.Id == TravelRogueEquipmentId.None) return;
        if (cell.Tool && TravelRogueManager.IsEquipmentChoiceItem(cell.Id) && manager.OpenChoiceItem(cell.Id, cell.Index))
            return;
        ShowItemTooltip(cell);
    }
    private void CloseCrafting()
    {
        crafting?.Close();
        crafting?.HidePreviews();
    }
    private bool CombineInventoryItems(int first, int second, RectTransform anchor)
    {
        return manager != null && manager.CombineInventoryItems(first, second);
    }
    private TravelRogueCraftingOverlay Crafting()
    {
        return crafting != null ? crafting : (crafting = TravelRogueCraftingOverlay.Create(this, menu));
    }
    private TravelRoguePurchaseEffect CreateGainEffect(Vector3 origin, RectTransform target, int quality)
    {
        if (purchaseEffectsRoot == null) purchaseEffectsRoot = transform as RectTransform;
        var fx = purchaseEffects.FirstOrDefault(e => e != null && !e.Playing);
        if (fx == null && purchaseEffectsRoot != null)
        {
            var go = new GameObject("GainEffect", typeof(RectTransform), typeof(TravelRoguePurchaseEffect));
            go.transform.SetParent(purchaseEffectsRoot, false);
            fx = go.GetComponent<TravelRoguePurchaseEffect>();
            purchaseEffects.Add(fx);
        }
        if (fx != null) fx.Play(origin, target, quality);
        return fx;
    }
    public bool Drop(TravelRogueCardSlot target, PointerEventData pointer)
    {
        if (!CanInteract || !OwnsDrag(pointer) || !DragSourceIsCurrent || target == null) return false;
        bool changed = draggingItem != null ? manager.DropItemOnCard(draggingItem, target.Card)
            : dragging != null && target != dragging && manager.MoveCard(dragging.Reserve, dragging.Index, target.Reserve, target.Index);
        EndDrag();
        if (changed) Refresh();
        return changed;
    }
    public bool DropItem(TravelRogueItemCell target, PointerEventData pointer)
    {
        if (!CanInteract || !OwnsDrag(pointer) || !DragSourceIsCurrent || draggingItem == null || target == null
            || draggingItem == target || draggingItem.Tool || target.Tool) return false;
        bool changed = manager.CombineInventoryItems(draggingItem.Index, target.Index);
        EndDrag();
        if (changed) Refresh();
        return changed;
    }
    public void EndDrag()
    {
        dragging?.SetDropHighlight(false);
        draggingItem?.SetDragging(false);
        dragging = null;
        draggingItem = null;
        pointerId = null;
        dragRun = null;
        dragCard = null;
        dragItems = null;
        dragItemSource = null;
        sellZone?.Show(-1);
    }
    internal void FinishDrag(PointerEventData pointer)
    {
        if (OwnsDrag(pointer)) EndDrag();
    }
    internal bool OwnsDrag(PointerEventData pointer) => pointer != null && pointerId == pointer.pointerId;
    internal void EnqueueItemGainEffect(ItemGainEffect item)
    {
        if (item == null) return;
        pendingItemGains.Add(item);
        RefreshItemGainEffects();
    }
    private void HideEquipmentPopup()
    {
        equipmentPopup?.Hide();
    }
    public void HideTooltip()
    {
        tooltip?.Hide();
    }
    public void HoverCard(TravelRogueCardSlot target)
    {
        hoveredCard = target;
        if (target?.Card != null) ShowCardTooltip(target);
        else HideTooltip();
    }
    public void HoverItem(TravelRogueItemCell target)
    {
        if (target != null && target.Id != TravelRogueEquipmentId.None) ShowItemTooltip(target);
        else HideTooltip();
    }
    private TravelRogueItemCell ItemGainCell(ItemGainEffect item)
    {
        if (item == null) return null;
        var list = item.tool ? itemCells : equipmentCells;
        return list.FirstOrDefault(c => c != null && c.gameObject.activeSelf && c.Id == item.id);
    }
    private void LateUpdate()
    {
        if (pointerId.HasValue && (!CanInteract || !DragSourceIsCurrent)) EndDrag();
    }
    public void LeaveCard(TravelRogueCardSlot target)
    {
        HideTooltip();
    }
    public void LeaveItem(TravelRogueItemCell target)
    {
        HideTooltip();
    }
    public void MoveDrag(PointerEventData pointer)
    {
        if (OwnsDrag(pointer) && (!CanInteract || !DragSourceIsCurrent)) EndDrag();
    }
    private void OnDisable()
    {
        EndDrag();
        HideTooltip();
    }
    private void OnDestroy()
    {
        if (tooltip != null) Destroy(tooltip.gameObject);
    }
    public void PlayPurchaseEffect(Vector3 origin, TravelRogueCardData card, int quality)
    {
        var view = PurchaseCardView(card);
        if (view != null)
        {
            var fx = CreateGainEffect(origin, view.transform as RectTransform, quality);
            if (fx != null) purchaseFlights.Add(new PurchaseFlight { effect = fx, card = card });
        }
        RefreshPurchaseCards();
    }
    private CardUI PurchaseCardView(TravelRogueCardData card)
    {
        if (card == null) return null;
        return benchSlots.Concat(activeSlots).FirstOrDefault(s => s != null && s.Card == card)?.Preview;
    }
    private void RebuildItemGrids()
    {
        var run = TravelRogueManager.Run;
        RenderGrid(equipmentCells, equipmentContent, run?.inventory, false);
        RenderGrid(itemCells, itemsContent, run?.items, true);
    }
    public void Refresh()
    {
        if (manager == null) return;
        var cards = TravelRogueManager.Run?.cards;
        foreach (var slot in benchSlots.Concat(activeSlots))
            if (slot != null)
                slot.Render(cards?.Find(card => card != null && card.reserve == slot.Reserve && card.slot == slot.Index));
        RebuildItemGrids();
    }
    private void RefreshItemGainEffects()
    {
        for (int i = pendingItemGains.Count - 1; i >= 0; i--)
        {
            var item = pendingItemGains[i];
            var cell = ItemGainCell(item);
            if (cell != null)
            {
                var fx = CreateGainEffect(item.origin, cell.transform as RectTransform, item.quality);
                if (fx != null) itemGainFlights.Add(new ItemGainFlight { effect = fx, item = item });
                pendingItemGains.RemoveAt(i);
            }
        }
    }
    private void RefreshPurchaseCards()
    {
        for (int i = purchaseFlights.Count - 1; i >= 0; i--)
            if (purchaseFlights[i]?.effect == null || !purchaseFlights[i].effect.Playing)
                purchaseFlights.RemoveAt(i);
    }
    private void RefreshShopHighlights()
    {
        var run = TravelRogueManager.Run;
        if (run?.offers == null) return;
        for (int i = 0; i < shopHighlights.Count && i < run.offers.Count; i++)
        {
            var offer = run.offers[i];
            if (offer == null || shopHighlights[i] == null) continue;
            bool owned = run.cards != null && run.cards.Any(c => c != null && c.plant == offer.plant);
            bool canMerge = run.WouldMergeCard(offer);
            shopHighlights[i].SetState(owned, canMerge);
        }
    }
    private void RenderGrid(List<TravelRogueItemCell> cells, RectTransform content, List<TravelRogueEquipmentId> ids, bool tool)
    {
        if (content == null || itemCellTemplate == null) return;
        int count = ids?.Count ?? 0;
        while (cells.Count < count)
        {
            var cell = Instantiate(itemCellTemplate, content, false);
            cell.Bind(this);
            cells.Add(cell);
        }
        for (int i = 0; i < cells.Count; i++)
        {
            if (i < count) cells[i].Render(ids[i], i, TravelRogueManager.Icon(ids[i]), tool);
            cells[i].gameObject.SetActive(i < count);
        }
    }
    private void RenderOverflowCards()
    {
        var run = TravelRogueManager.Run;
        var over = run != null ? run.OverflowCards.ToList() : new List<TravelRogueCardData>();
        if (overflowRoot != null) overflowRoot.gameObject.SetActive(over.Count > 0);
        if (overflowSlot != null)
        {
            overflowSlot.gameObject.SetActive(over.Count > 0);
            if (over.Count > 0) overflowSlot.Render(over[0]);
        }
    }
    private bool RequestInventoryCraft(int first, int second, TravelRogueItemCell target)
    {
        return CombineInventoryItems(first, second, target != null ? target.transform as RectTransform : null);
    }
    private static void RestoreItemGain(HiddenItemGain hidden)
    {
        if (hidden?.group == null) return;
        hidden.group.alpha = hidden.alpha;
        hidden.group.interactable = hidden.interactable;
        hidden.group.blocksRaycasts = hidden.blocksRaycasts;
        hidden.pending = false;
    }
    public bool SellDraggedCard()
    {
        var card = dragging?.Card;
        if (!CanInteract || !DragSourceIsCurrent || card == null) return false;
        EndDrag();
        if (!manager.SellPreparationCard(card.id)) return false;
        Refresh();
        return true;
    }
    public void ShowCardTooltip(TravelRogueCardSlot slot)
    {
        if (slot?.Card != null && manager != null)
            Tooltip().Show(AlmanacMgr.GetPlantName((int)slot.Card.plant), manager.CardDescription(slot.Card), (RectTransform)slot.transform);
    }
    public void ShowCraftTooltip(TravelRogueEquipmentId result, RectTransform anchor)
    {
        if (result == TravelRogueEquipmentId.None) return;
        Tooltip().Show(TravelRogueManager.ItemName(result), TravelRogueManager.ItemDescription(result), anchor);
    }
    public void ShowItemTooltip(TravelRogueItemCell cell)
    {
        if (cell == null || manager == null || cell.Id == TravelRogueEquipmentId.None) return;
        Tooltip().Show(TravelRogueManager.ItemName(cell.Id), TravelRogueManager.ItemDescription(cell.Id), (RectTransform)cell.transform);
    }
    private TravelRogueTooltip Tooltip()
    {
        return tooltip != null ? tooltip : tooltip = TravelRogueTooltip.Create(transform);
    }
    public bool TryGetCardGainOrigin(int optionIndex, out Vector3 position)
    {
        if (menu?.Windows != null && optionIndex >= 0 && optionIndex < menu.Windows.Count && menu.Windows[optionIndex] != null)
        {
            position = menu.Windows[optionIndex].transform.position;
            return true;
        }
        position = Vector3.zero;
        return false;
    }
    internal bool TryGetItemGainOrigin(int optionIndex, out Vector3 origin)
    {
        return TryGetCardGainOrigin(optionIndex, out origin);
    }
    public bool TryGetPurchaseOrigin(int offerIndex, out Vector3 position)
    {
        return TryGetCardGainOrigin(offerIndex, out position);
    }
    private void UpdateVisibility()
    {
        bool vis = TravelRogueManager.IsLevel && TravelRogueManager.Run != null;
        if (gameObject != null && gameObject.activeSelf != vis) gameObject.SetActive(vis);
    }
}

using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Connects the authored 4.1 controls to navigation and the existing game commands.</summary>
internal static class Round17MenuBindings
{
    internal static Transform Find(Transform root, string name) =>
        root.GetComponentsInChildren<Transform>(true).FirstOrDefault(item => item.name == name);

    internal static UIButton Bind(GameObject target, UnityAction action)
    {
        if (target == null || action == null) return null;
        var image = target.GetComponent<Image>();
        if (image == null) return null;
        image.raycastTarget = true;
        if (!target.TryGetComponent<UIButton>(out var button))
            button = target.AddComponent<UIButton>();
        button.image = image;
        button.clickEvent ??= new UnityEvent();
        button.clickEvent.AddListener(action);
        UISafeAreaAdapter.EnsureTouchTarget(image);
        return button;
    }

    internal static void ShowPortrait(Transform anchor, Sprite sprite, Image frame = null)
    {
        if (frame == null && anchor == null) return;
        Transform parent = frame != null ? frame.rectTransform : anchor;
        if (!(parent is RectTransform))
        {
            var preview = parent.Find("Almanac portrait")?.GetComponent<SpriteRenderer>();
            if (preview == null)
            {
                var child = new GameObject("Almanac portrait", typeof(SpriteRenderer));
                child.layer = parent.gameObject.layer;
                child.transform.SetParent(parent, false);
                preview = child.GetComponent<SpriteRenderer>();
                var renderer = parent.GetComponentInParent<SpriteRenderer>();
                if (renderer != null)
                {
                    preview.sortingLayerID = renderer.sortingLayerID;
                    preview.sortingOrder = renderer.sortingOrder + 1;
                }
            }
            preview.sprite = sprite;
            preview.enabled = sprite != null;
            if (sprite != null)
            {
                float fit = 1.8f / Mathf.Max(sprite.bounds.size.x, sprite.bounds.size.y, .001f);
                preview.transform.localScale = Vector3.one * fit;
                preview.transform.localPosition = -sprite.bounds.center * fit;
            }
            return;
        }
        var image = parent.Find("Almanac portrait")?.GetComponent<Image>();
        if (image == null)
        {
            var rect = EvolutionCardPanel.MakeRect("Almanac portrait", parent);
            if (frame != null)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.one * 12f;
                rect.offsetMax = -Vector2.one * 12f;
            }
            else
            {
                rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
                rect.sizeDelta = new Vector2(174f, 174f);
            }
            image = rect.gameObject.AddComponent<Image>();
            image.preserveAspect = true;
            image.raycastTarget = false;
        }
        image.sprite = sprite;
        image.enabled = sprite != null;
    }

    internal static Sprite GetPlantPortrait(int type)
    {
        return FindPlantSprite(GameAPP.prePlantPrefab[type]) ?? FindPlantSprite(GameAPP.plantPrefab[type]);
    }

    private static Sprite FindPlantSprite(GameObject prefab)
    {
        if (prefab == null) return null;
        foreach (var renderer in prefab.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (renderer.sprite == null) continue;
            if (renderer.name.IndexOf("shadow", StringComparison.OrdinalIgnoreCase) >= 0 ||
                renderer.sprite.name.IndexOf("shadow", StringComparison.OrdinalIgnoreCase) >= 0) continue;
            return renderer.sprite;
        }
        return null;
    }

    internal static void BindLegacy(BaseMenu menu, string prefabName)
    {
        if (menu == null) return;

        foreach (var source in menu.GetComponentsInChildren<Advanture_Btn>(true))
        {
            if (!source.enabled && source.GetComponent<TheButton>() != null) continue;
            source.enabled = false;
            var captured = source;
            var button = Bind(captured.gameObject, () =>
            {
                if (captured.buttonNumber == -1) menu.PopMenu();
                else if (captured.buttonNumber > 0) UIMgr.EnterGame(captured.levelType, captured.buttonNumber, menu.gameObject);
                else if (captured.levelCtrl != null && captured.levelCtrl.transform.childCount > 0)
                {
                    int next = captured.levelCtrl.currentPage + (captured.buttonNumber == -2 ? 1 : -1);
                    captured.levelCtrl.ChangePage(Mathf.Clamp(next, 0, captured.levelCtrl.transform.childCount - 1));
                }
            });
            if (button != null && captured.highLightSprite != null) button.highLightSprite = captured.highLightSprite;
            if (captured.buttonNumber <= 0 || captured.transform.childCount < 2) continue;
            var trophyChild = captured.transform.GetChild(1);
            if (trophyChild != null && trophyChild.GetComponent<TMPro.TextMeshProUGUI>() == null)
                trophyChild.gameObject.SetActive(UIMgr.IsLevelComplete(captured.levelType, captured.buttonNumber));
        }

        foreach (var entry in menu.GetComponentsInChildren<FirstBtns>(true))
        {
            entry.enabled = false;
            var captured = entry;
            var btn = Bind(captured.gameObject, () =>
            {
                if (captured.pageToOpen == null) return;
                if (captured.firstBtns != null) captured.firstBtns.SetActive(false);
                captured.pageToOpen.SetActive(true);
            });
            if (btn != null && captured.highLightSprite != null) btn.highLightSprite = captured.highLightSprite;
        }

        foreach (var back in menu.GetComponentsInChildren<BackToIndex>(true))
        {
            back.enabled = false;
            var captured = back;
            var btn = Bind(captured.gameObject, () =>
            {
                Transform page = captured.transform.parent;
                if (page != null && page != menu.transform) page.gameObject.SetActive(false);
                GameObject fb = captured.firstBtns;
                if (fb == null) fb = Find(menu.transform, "FirstBtns")?.gameObject;
                if (fb != null) fb.SetActive(true);
            });
            if (btn != null && captured.highLightSprite != null) btn.highLightSprite = captured.highLightSprite;
        }

        foreach (var pageBtn in menu.GetComponentsInChildren<PageBtn>(true))
        {
            pageBtn.enabled = false;
            var captured = pageBtn;
            var btn = Bind(captured.gameObject, () =>
            {
                var ctrl = captured.clgLevel;
                if (ctrl == null && captured.transform.parent != null)
                    ctrl = captured.transform.parent.GetComponentInChildren<ClgLevelMgr>(true);
                if (ctrl == null || ctrl.transform.childCount == 0) return;
                int max = captured.maxPage > 0
                    ? Mathf.Min(captured.maxPage, ctrl.transform.childCount - 1)
                    : ctrl.transform.childCount - 1;
                int next = Mathf.Clamp(ctrl.currentPage + (captured.next ? 1 : -1), 0, max);
                ctrl.ChangePage(next);
            });
            if (btn != null && captured.highLightSprite != null) btn.highLightSprite = captured.highLightSprite;
        }

        foreach (var pauseBtn in menu.GetComponentsInChildren<PauseMenu_Btn>(true))
        {
            if (pauseBtn == null || !pauseBtn.enabled) continue;
            if (!(menu is PauseMenu) && pauseBtn.buttonNumber == 10)
            {
                pauseBtn.enabled = false;
                var target = pauseBtn.thisMenu != null ? pauseBtn.thisMenu : menu.gameObject;
                Bind(pauseBtn.gameObject, () =>
                {
                    GameAPP.PlaySound(19);
                    UIMgr.BackToGame(target);
                });
            }
        }

        // Ensure every legacy UIBtn without native IPointerClickHandler responds reliably to Canvas touch.
        foreach (var legacyBtn in menu.GetComponentsInChildren<UIBtn>(true))
        {
            if (legacyBtn == null || !legacyBtn.enabled || legacyBtn is IPointerClickHandler) continue;
            if (legacyBtn.GetComponent<UIButton>() != null) continue;
            var img = legacyBtn.GetComponent<Graphic>();
            if (img != null)
            {
                img.raycastTarget = true;
                UISafeAreaAdapter.EnsureTouchTarget(img);
            }
            if (legacyBtn.GetComponent<LegacyUIBtnPointerRelay>() == null)
                legacyBtn.gameObject.AddComponent<LegacyUIBtnPointerRelay>();
        }

        foreach (var uiButton in menu.GetComponentsInChildren<UIButton>(true))
        {
            if (uiButton == null || !uiButton.enabled) continue;
            var hit = uiButton.HitGraphic;
            if (hit != null)
            {
                hit.raycastTarget = true;
                UISafeAreaAdapter.EnsureTouchTarget(hit);
            }
        }
    }
}

internal sealed class LegacyUIBtnPointerRelay : MonoBehaviour, IPointerClickHandler, IPointerUpHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (TryGetComponent<UIBtn>(out var btn) && btn.enabled && eventData != null
            && RetinaPointerInput.IsTap(eventData, btn, eventData.pressPosition))
        {
            btn.TriggerTapFromCanvas();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (TryGetComponent<UIBtn>(out var btn) && btn.enabled && eventData != null
            && RetinaPointerInput.CommitOnPointerUp(eventData, btn, eventData.pressPosition))
        {
            btn.TriggerTapFromCanvas();
        }
    }
}

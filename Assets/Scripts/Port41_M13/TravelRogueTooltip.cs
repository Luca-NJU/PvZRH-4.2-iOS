using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TravelRogueTooltip : MonoBehaviour
{
    public sealed class EquipmentEntry
    {
        public RectTransform root;
        public GameObject divider;
        public Image icon;
        public TextMeshProUGUI name;
        public TextMeshProUGUI stats;
        public TextMeshProUGUI effect;
    }

    private static TravelRogueTooltip visible;
    private Transform owner;
    private RectTransform anchor;
    private RectTransform frame;
    private GameObject standalone;
    private TextMeshProUGUI title;
    private TextMeshProUGUI body;
    private ScrollRect scroll;
    private int openedFrame;
    private bool tracksAnchor;
    private Vector3 anchorPosition;
    private Vector2 anchorSize;

    public static TravelRogueTooltip Create(Transform parent)
    {
        Transform host = parent;
        GameObject standalone = null;
        if (parent != null)
        {
            var menu = parent.GetComponentInParent<BaseMenu>();
            if (menu != null) host = menu.transform;
        }
        if (host == null || host.GetComponentInParent<Canvas>() == null)
        {
            standalone = new GameObject("TravelRogueTooltipCanvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            if (parent != null) standalone.transform.SetParent(parent, false);
            var c = standalone.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 31500;
            var scaler = standalone.GetComponent<CanvasScaler>();
            IOSDisplayAdapter.ConfigureOverlayCanvas(scaler);
            host = standalone.transform;
        }

        var rect = EvolutionCardPanel.MakeRect("TravelRogueTooltip", host);
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.pivot = new Vector2(.5f, .5f);
        rect.SetAsLastSibling();
        var go = rect.gameObject;
        go.SetActive(false);
        var tip = go.AddComponent<TravelRogueTooltip>();
        tip.owner = parent;
        tip.standalone = standalone;
        tip.frame = rect;
        tip.Build();
        return tip;
    }

    private void Build()
    {
        var panel = frame.gameObject.AddComponent<Image>();
        panel.color = new Color32(37, 54, 42, 255);
        panel.raycastTarget = false;
        var heading = EvolutionCardPanel.MakeRect("Title", frame);
        Place(heading, new Vector2(0, 1), Vector2.one, new Vector2(14f, -44f), new Vector2(-14f, -6f));
        title = EvolutionCardPanel.MakeText(heading, "", 24f, Color.white, TextAlignmentOptions.MidlineLeft);
        var viewport = EvolutionCardPanel.MakeRect("Viewport", frame);
        Place(viewport, Vector2.zero, Vector2.one, new Vector2(8f, 8f), new Vector2(-8f, -48f));
        viewport.gameObject.AddComponent<Image>().color = new Color32(248, 233, 199, 255);
        viewport.gameObject.AddComponent<RectMask2D>();
        scroll = viewport.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        var description = EvolutionCardPanel.MakeRect("Description", viewport);
        Place(description, new Vector2(0, 1), Vector2.one, Vector2.zero, Vector2.zero);
        description.pivot = new Vector2(.5f, 1f);
        body = EvolutionCardPanel.MakeText(description, "", 20f,
            new Color32(39, 40, 33, 255), TextAlignmentOptions.TopLeft);
        body.enableAutoSizing = false;
        body.margin = new Vector4(12, 8, 12, 8);
        description.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = description;
    }

    private static void Place(RectTransform rect, Vector2 min, Vector2 max, Vector2 low, Vector2 high)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = low;
        rect.offsetMax = high;
    }

    private void OnEnable()
    {
        IOSDisplayAdapter.SafeAreaChanged += PlaceAtAnchor;
        PlaceAtAnchor();
    }

    private void OnDisable()
    {
        IOSDisplayAdapter.SafeAreaChanged -= PlaceAtAnchor;
        if (visible == this) visible = null;
    }

    private static Camera CanvasCamera(RectTransform rect)
    {
        var canvas = rect.GetComponentInParent<Canvas>();
        if (canvas == null) return null;
        canvas = canvas.rootCanvas;
        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay) return null;
        return canvas.worldCamera != null ? canvas.worldCamera : Camera.main;
    }

    private void PlaceAtAnchor()
    {
        if (!(transform.parent is RectTransform host) || body == null) return;
        var camera = CanvasCamera(host);
        var safeArea = IOSDisplayAdapter.SafeArea;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(host, safeArea.min, camera, out var low)
            || !RectTransformUtility.ScreenPointToLocalPointInRectangle(host, safeArea.max, camera, out var high))
        {
            low = host.rect.min;
            high = host.rect.max;
        }
        const float gap = 10f;
        float width = Mathf.Max(1f, Mathf.Min(460f, high.x - low.x - 2f * gap));
        float maxHeight = Mathf.Max(1f, Mathf.Min(300f, high.y - low.y - 2f * gap));
        float preferredHeight = body.GetPreferredValues(body.text, Mathf.Max(1f, width - 40f), float.PositiveInfinity).y;
        float height = Mathf.Min(maxHeight, Mathf.Max(88f, preferredHeight + 72f));
        frame.sizeDelta = new Vector2(width, height);

        Vector2 focus = (low + high) * .5f;
        Vector2 anchorLow = focus, anchorHigh = focus;
        if (anchor != null)
        {
            var worldCamera = CanvasCamera(anchor);
            var bounds = anchor.rect;
            anchorPosition = anchor.position;
            anchorSize = bounds.size;
            Vector2 a = RectTransformUtility.WorldToScreenPoint(worldCamera, anchor.TransformPoint(bounds.min));
            Vector2 b = RectTransformUtility.WorldToScreenPoint(worldCamera, anchor.TransformPoint(bounds.max));
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(host, a, camera, out var lower)
                && RectTransformUtility.ScreenPointToLocalPointInRectangle(host, b, camera, out var upper))
            {
                anchorLow = Vector2.Min(lower, upper);
                anchorHigh = Vector2.Max(lower, upper);
                focus = (anchorLow + anchorHigh) * .5f;
            }
        }
        var half = frame.sizeDelta * .5f;
        float y = anchorHigh.y + gap + half.y;
        if (y + half.y > high.y - gap) y = anchorLow.y - gap - half.y;
        Vector2 minimum = low + half + Vector2.one * gap;
        Vector2 maximum = high - half - Vector2.one * gap;
        frame.anchoredPosition = new Vector2(Mathf.Clamp(focus.x, minimum.x, Mathf.Max(minimum.x, maximum.x)),
            Mathf.Clamp(y, minimum.y, Mathf.Max(minimum.y, maximum.y))) - host.rect.center;
    }

    private void LateUpdate()
    {
        if ((owner != null && !owner.gameObject.activeInHierarchy)
            || (tracksAnchor && (anchor == null || !anchor.gameObject.activeInHierarchy)))
        {
            Hide();
            return;
        }
        if (anchor != null && (anchor.position != anchorPosition || anchor.rect.size != anchorSize))
            PlaceAtAnchor();
        if (openedFrame == Time.frameCount) return;
        var events = EventSystem.current;
        var input = events != null ? (events.currentInputModule as StandaloneInputModule)?.inputOverride : null;
        int touchCount = input != null ? input.touchCount : Input.touchCount;
        for (int i = 0; i < touchCount; i++)
        {
            var touch = input != null ? input.GetTouch(i) : Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began && !ContainsPointer(touch.position))
            {
                Hide();
                return;
            }
        }
        bool mouse = input != null ? input.GetMouseButtonDown(0) : Input.GetMouseButtonDown(0);
        if (touchCount == 0 && mouse && !ContainsPointer(input != null ? input.mousePosition : (Vector2)Input.mousePosition))
            Hide();
    }

    private bool ContainsPointer(Vector2 position) =>
        RectTransformUtility.RectangleContainsScreenPoint(frame, position, CanvasCamera(frame));

    public void Hide()
    {
        gameObject.SetActive(false);
        if (owner == null && standalone != null) Destroy(standalone);
    }

    public void Show(string titleText, string bodyText, RectTransform element)
    {
        if (visible != null && visible != this) visible.Hide();
        anchor = element;
        tracksAnchor = element != null;
        openedFrame = Time.frameCount;
        title.text = titleText ?? string.Empty;
        body.text = bodyText ?? string.Empty;
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
        PlaceAtAnchor();
        visible = this;
        scroll.StopMovement();
        scroll.verticalNormalizedPosition = 1f;
    }

    public void ShowEquipment(string context, TravelRogueManager manager,
        IReadOnlyList<TravelRogueEquipmentId> equipment, IReadOnlyList<string> sources, RectTransform element)
    {
        var lines = new List<string>();
        if (equipment != null)
            for (int i = 0; i < equipment.Count; i++)
                lines.Add(sources != null && i < sources.Count && !string.IsNullOrEmpty(sources[i])
                    ? equipment[i] + " · " + sources[i] : equipment[i].ToString());
        Show(context, string.Join("\n", lines), element);
    }
}

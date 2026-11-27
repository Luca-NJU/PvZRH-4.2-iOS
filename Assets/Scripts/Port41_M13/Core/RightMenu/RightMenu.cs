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

namespace Core.RightMenu
{
    public class RightMenu : MonoBehaviour
    {
        public static RightMenu Instance { get; private set; }
        public static bool on;
        private const float width = 222;
        private const float height = 52;
        [Header("预制体")]
        public TheButton selectionPrefab;
        public GameObject splitLinePrefab;
        [Header("主要")]
        public RectTransform layout;
        public Stack<GameObject> currentDisplay;
        private bool mouseUsed;
        private Mouse mouse;

        public RightMenu()
        {
        }
    private void Awake()
    {
        Instance = this;
        if (currentDisplay == null) currentDisplay = new Stack<GameObject>();
        mouse = Mouse.Instance;
        on = false;
    }

    private void Start()
    {
        if (currentDisplay.Count == 0) gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!on) return;
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 pos = Input.mousePosition;
            if (!ContainsMenuPoint(pos)) CloseMenu();
        }
        else if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Vector2 pos = Input.GetTouch(0).position;
            if (!ContainsMenuPoint(pos)) CloseMenu();
        }
    }

    private bool ContainsMenuPoint(Vector2 position)
    {
        if (layout != null && RectTransformUtility.RectangleContainsScreenPoint(layout, position, Camera.main))
            return true;
        return currentDisplay != null && currentDisplay.Count > 1
            && currentDisplay.Peek() != null && currentDisplay.Peek().activeInHierarchy
            && currentDisplay.Peek().transform is RectTransform submenu
            && RectTransformUtility.RectangleContainsScreenPoint(submenu, position, Camera.main);
    }

    public static void EnsureOpenAt(Vector2 worldPos, Plant plant)
    {
        if (plant == null || Board.Instance == null || GameAPP.theGameStatus != 0 || UIModalInput.BlocksWorldInput) return;
        var menu = Instance;
        if (menu == null)
        {
            menu = FindObjectsOfType<RightMenu>(true).FirstOrDefault();
        }
        if (menu == null && GameAPP.canvas != null)
        {
            var prefab = Resources.Load<GameObject>("ui/prefabs/RightMenu");
            if (prefab == null || !prefab.TryGetComponent<RightMenu>(out _))
                prefab = Resources.Load<GameObject>("ui/rightmenu/RightMenu");
            if (prefab != null && prefab.TryGetComponent<RightMenu>(out var template))
            {
                menu = Instantiate(template, GameAPP.canvas.transform, false);
            }
        }
        if (menu == null) return;
        menu.OpenForPlant(worldPos, plant);
    }

    public void OpenForPlant(Vector2 worldPos, Plant plant)
    {
        if (plant == null) return;
        ClearOptions();
        CreatePlantButtons(plant);
        if (transform is RectTransform rt && rt.parent is RectTransform parentRt && Camera.main != null)
        {
            Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(Camera.main, worldPos);
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRt, screenPos, Camera.main, out var localPt))
            {
                rt.anchoredPosition = localPt;
            }
        }
        else
        {
            transform.position = worldPos;
        }
        currentDisplay ??= new Stack<GameObject>();
        currentDisplay.Clear();
        currentDisplay.Push(gameObject);
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        on = true;
    }
    private void ClearOptions()
    {
        currentDisplay?.Clear();
        if (layout != null)
        {
            for (int i = layout.childCount - 1; i >= 0; i--)
            {
                var option = layout.GetChild(i).gameObject;
                option.SetActive(false);
                if (selectionPrefab != null && option == selectionPrefab.gameObject) continue;
                if (Application.isPlaying) Destroy(option);
                else DestroyImmediate(option);
            }
        }
        on = false;
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        on = false;
    }

    private void CloseMenu()
    {
        if (currentDisplay != null)
        {
            while (currentDisplay.TryPop(out var go))
                if (go != null) go.SetActive(false);
        }
        on = false;
        gameObject.SetActive(false);
        CursorChange.SetDefaultCursor();
    }
    private void CloseToMain()
    {
        if (currentDisplay == null) return;
        while (currentDisplay.Count > 1 && currentDisplay.TryPop(out var go))
        {
            if (go != null && go != gameObject) go.SetActive(false);
        }
        if (currentDisplay.Count == 0) currentDisplay.Push(gameObject);
    }
    private void CreatePlantButtons(Plant plant)
    {
        if (plant == null) return;
        string pName = Lawnf.GetName((PlantType)plant.thePlantType);
        RegisterButton(string.IsNullOrEmpty(pName) ? "植物信息" : pName, () =>
        {
            if (UIResourcesLoader.Push<AlmanacPlantWindow>(UIType.PlantInfoMenu, out var win) != null)
                win.InitWindow((PlantType)plant.thePlantType);
        });
        if (plant is TowerPlant tp)
        {
            RegisterButton("升级植物", () => tp.Upgrade());
        }
        RegisterButton("升星强化", () => plant.StarUp());
        if (GameAPP.developerMode || GameAPP.config != null && GameAPP.config.debug)
        {
            var debugGroup = new Dictionary<string, UnityEngine.Events.UnityAction>
            {
                { "伤害 +100%", () => { plant.ModifyDamage(0, 1f, true); InGameText.Instance?.ShowText($"{pName} 伤害 +100%", 2f, -400f); } },
                { "攻速 +100%", () => { plant.AddSpeed(1f); InGameText.Instance?.ShowText($"{pName} 攻速 +100%", 2f, -400f); } },
                { "掉落卡牌", () => Lawnf.SetDroppedCard(plant.transform.position + new Vector3(0f, 0.4f, 0f), (PlantType)plant.thePlantType) }
            };
            RegisterGroupButton("调试功能", debugGroup);
        }
    }
    public bool OnUpdate()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Camera cam = Camera.main;
            Vector3 world = cam != null ? cam.ScreenToWorldPoint(Input.mousePosition) : Input.mousePosition;
            ShowMenu(new Vector2(world.x, world.y));
            return on;
        }
        if (on && Input.GetMouseButtonDown(0))
        {
            if (!ContainsMenuPoint(Input.mousePosition)) CloseMenu();
        }
        return on;
    }
    private void OpenSubMenu(TheButton parent)
    {
        if (parent == null) return;
        CloseToMain();
        for (int i = 0; i < parent.transform.childCount; i++)
        {
            var child = parent.transform.GetChild(i).gameObject;
            if (child.name.StartsWith("SubMenu_"))
            {
                child.SetActive(true);
                currentDisplay.Push(child);
            }
        }
    }
    private void ShowMenu(Vector2 position)
    {
        ClearOptions();
        if (mouse == null) mouse = Mouse.Instance;
        var plants = mouse != null ? mouse.GetPlantsOnMouse() : null;
        if (plants == null || plants.Count == 0)
        {
            CloseMenu();
            return;
        }
        foreach (var p in plants)
        {
            if (p != null) CreatePlantButtons(p);
        }
        transform.position = position;
        currentDisplay ??= new Stack<GameObject>();
        currentDisplay.Clear();
        currentDisplay.Push(gameObject);
        gameObject.SetActive(true);
        on = true;
    }

    public TheButton RegisterButton(string name, UnityEngine.Events.UnityAction onclick)
    {
        if (selectionPrefab == null || layout == null) return null;
        var btn = Instantiate(selectionPrefab, layout, false);
        btn.gameObject.name = name ?? "Button";
        btn.gameObject.SetActive(true);
        var label = btn.GetComponentInChildren<TextMeshProUGUI>(true);
        if (label != null) label.text = name ?? string.Empty;
        if (btn.theEvent == null) btn.theEvent = new UnityEngine.Events.UnityEvent();
        btn.theEvent.RemoveAllListeners();
        if (onclick != null) btn.theEvent.AddListener(onclick);
        btn.theEvent.AddListener(CloseMenu);
        return btn;
    }

    public TheButton RegisterGroupButton(string name, Dictionary<string, UnityEngine.Events.UnityAction> onclicks)
    {
        if (selectionPrefab == null || layout == null) return null;
        var rootBtn = Instantiate(selectionPrefab, layout, false);
        rootBtn.gameObject.name = name ?? "Group";
        rootBtn.gameObject.SetActive(true);
        var label = rootBtn.GetComponentInChildren<TextMeshProUGUI>(true);
        if (label != null) label.text = (name ?? string.Empty) + " >";

        var panel = new GameObject("SubMenu_" + name, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        panel.transform.SetParent(rootBtn.transform, false);
        var rt = (RectTransform)panel.transform;
        rt.anchorMin = new Vector2(1f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(4f, 0f);
        rt.sizeDelta = new Vector2(width, height);
        var csf = panel.GetComponent<ContentSizeFitter>();
        csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        if (onclicks != null)
        {
            foreach (var kv in onclicks)
            {
                var sub = Instantiate(selectionPrefab, panel.transform, false);
                sub.gameObject.name = kv.Key ?? "Option";
                sub.gameObject.SetActive(true);
                var sl = sub.GetComponentInChildren<TextMeshProUGUI>(true);
                if (sl != null) sl.text = kv.Key ?? string.Empty;
                if (sub.theEvent == null) sub.theEvent = new UnityEngine.Events.UnityEvent();
                sub.theEvent.RemoveAllListeners();
                var act = kv.Value;
                sub.theEvent.AddListener(() => { act?.Invoke(); CloseMenu(); });
            }
        }
        panel.SetActive(false);

        if (rootBtn.theEvent == null) rootBtn.theEvent = new UnityEngine.Events.UnityEvent();
        rootBtn.theEvent.RemoveAllListeners();
        rootBtn.theEvent.AddListener(() =>
        {
            CloseToMain();
            panel.SetActive(true);
            currentDisplay.Push(panel);
        });
        return rootBtn;
    }
}

}

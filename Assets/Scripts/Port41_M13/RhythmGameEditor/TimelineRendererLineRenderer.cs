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

namespace RhythmGameEditor
{
    public class TimelineRendererLineRenderer : MonoBehaviour
    {
        [Header("UI引用")]
        public RectTransform timelineContainer;
        [Header("渲染设置")]
        public float timelineWidth;
        public float timelineHeight;
        [Range(0.1f, 10)]
        public float timelineZoom;
        [Range(0, 1)]
        public float timelineScroll;
        public float bpm;
        [Header("颜色设置")]
        public Color backgroundColor;
        public Color noteColor;
        public Color selectedNoteColor;
        public Color playheadColor;
        public Color gridColor;
        [Header("调试设置")]
        public bool debugMode;
        public int selectedNoteIndex;
        private List<NoteObject> noteObjects = new List<NoteObject>();
        private int lastNotesCount;
        private ObjectPool<GameObject> beatLinePool;
        private HashSet<GameObject> activeBeatLines;
        private GameObject playheadLine;
        private AudioSource audioSource;
        private Camera uiCamera;
        private bool isDraggingTimeline;
        public Action<int> OnNoteSelected;
        public Action<float> OnPositionClicked;
        public Action<NoteData> OnNoteDragged;

        public float clipLength => audioSource != null && audioSource.clip != null ? audioSource.clip.length : 60f;
        public float currentTime { get; private set; }

        public TimelineRendererLineRenderer()
        {
        }
        public void ClearSelection()
        {
            selectedNoteIndex = -1;
            isDraggingTimeline = false;
        }
        private void CreateBackground()
        {
            CreateTrackLines();
        }
        private void CreateBeatLinePool()
        {
            if (beatLinePool != null || timelineContainer == null) return;
            beatLinePool = new ObjectPool<GameObject>(
                () =>
                {
                    var go = new GameObject("BeatLine", typeof(RectTransform), typeof(Image));
                    go.transform.SetParent(timelineContainer, false);
                    go.GetComponent<Image>().color = gridColor.a > 0f ? gridColor : new Color(1f, 1f, 1f, 0.25f);
                    return go;
                },
                go => go.SetActive(true),
                go => go.SetActive(false),
                go => Destroy(go),
                false, 16, 128);
            activeBeatLines ??= new HashSet<GameObject>();
        }
        private void CreateNoteObject()
        {
            if (timelineContainer == null) return;
            var go = new GameObject($"NoteObj_{noteObjects.Count}", typeof(RectTransform), typeof(Image), typeof(NoteObject));
            go.transform.SetParent(timelineContainer, false);
            var img = go.GetComponent<Image>();
            img.color = noteColor.a > 0f ? noteColor : Color.cyan;
            noteObjects.Add(go.GetComponent<NoteObject>());
        }
        private void CreatePlayheadLine()
        {
            if (playheadLine != null || timelineContainer == null) return;
            playheadLine = new GameObject("PlayheadLine", typeof(RectTransform), typeof(Image));
            playheadLine.transform.SetParent(timelineContainer, false);
            playheadLine.GetComponent<Image>().color = playheadColor.a > 0f ? playheadColor : Color.red;
            if (playheadLine.transform is RectTransform rt) rt.sizeDelta = new Vector2(3f, Mathf.Max(120f, timelineHeight));
        }
        private void CreateTrackLines()
        {
            if (timelineContainer == null) return;
            CreatePlayheadLine();
        }
        public void DragNoteTail(int noteIndex, Vector2 mousePosition, Vector2 dragOffset, bool enableSnap)
        {
            selectedNoteIndex = noteIndex;
        }
        public void DragNoteWhole(int noteIndex, Vector2 mousePosition, Vector2 dragOffset, bool enableSnap)
        {
            selectedNoteIndex = noteIndex;
        }
        private bool GetLocalMousePosition(out Vector2 localPoint)
        {
            localPoint = default;
            return false;
        }
        private void HandleMouseDown(List<NoteData> notes, bool enableSnap)
        {
            if (!GetLocalMousePosition(out var pt) || notes == null) return;
            float clickT = Mathf.Max(0f, (pt.x + timelineWidth * 0.5f) / Mathf.Max(10f, 80f * Mathf.Max(0.1f, timelineZoom)));
            if (enableSnap) clickT = SnapToBeat(clickT);
            OnPositionClicked?.Invoke(clickT);
        }
        private void HandleMouseDrag(List<NoteData> notes, bool enableSnap)
        {
            if (isDraggingTimeline && selectedNoteIndex >= 0 && notes != null && selectedNoteIndex < notes.Count)
            {
                OnNoteDragged?.Invoke(notes[selectedNoteIndex]);
            }
        }
        private void HandleMouseInput(List<NoteData> notes, bool enableSnap)
        {
            HandleMouseUp();
        }
        private void HandleMouseUp() => isDraggingTimeline = false;
        public void Initialize(AudioSource source, float beatsPerMinute)
        {
            audioSource = source;
            bpm = beatsPerMinute;
            ClearSelection();
            CreateBeatLinePool();
            CreateTrackLines();
        }
        private bool IsPointOnCircle(Vector2 point, Vector3 circleCenter, float radius)
        {
            return Vector2.Distance(point, (Vector2)circleCenter) <= radius;
        }
        private void OnDestroy()
        {
            beatLinePool?.Dispose();
        }
        private void RemoveNoteObject(int index)
        {
            if (index >= 0 && index < noteObjects.Count)
            {
                var obj = noteObjects[index];
                noteObjects.RemoveAt(index);
                if (obj != null) Destroy(obj.gameObject);
            }
        }
        private float SnapToBeat(float time)
        {
            if (bpm <= 0f) return time;
            float step = 60f / (bpm * 4f);
            return Mathf.Round(time / step) * step;
        }
        private void UpdateBeatLines()
        {
            CreateBeatLinePool();
        }
        private void UpdateNoteObjects(List<NoteData> notes)
        {
            CreateNoteObject();
        }
        private void UpdatePlayheadLine()
        {
            if (playheadLine == null) CreatePlayheadLine();
            if (playheadLine?.transform is RectTransform rt)
            {
                float x = (currentTime * 80f * Mathf.Max(0.1f, timelineZoom)) - timelineWidth * 0.5f;
                rt.anchoredPosition = new Vector2(x, 0f);
            }
        }
        public void UpdateTimeline(List<NoteData> notes, float time, bool enableSnap)
        {
            currentTime = float.IsNaN(time) || float.IsInfinity(time) ? 0f : Mathf.Max(0f, time);
            UpdatePlayheadLine();
            UpdateBeatLines();
        }
    }
}

using System;
using System.IO;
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
    public class RhythmGameChartEditorUI : BaseMenu
    {
        [Header("主面板")]
        [Tooltip("主面板GameObject")]
        public GameObject mainPanel;
        [Header("顶部信息")]
        [Tooltip("歌曲名称文本")]
        public TextMeshProUGUI songNameText;
        [Tooltip("BPM文本")]
        public TextMeshProUGUI bpmText;
        [Tooltip("当前时间文本")]
        public TextMeshProUGUI timeText;
        [Tooltip("节拍文本")]
        public TextMeshProUGUI beatText;
        [Tooltip("音符数量文本")]
        public TextMeshProUGUI noteCountText;
        [Tooltip("选中音符信息文本")]
        public TextMeshProUGUI selectedNoteInfoText;
        [Header("控制按钮")]
        [Tooltip("加载BGM按钮")]
        public TheButton loadBgmButton;
        [Tooltip("预设BGM按钮")]
        public TMP_Dropdown dropdown;
        [Tooltip("播放按钮")]
        public TheButton playButton;
        [Tooltip("暂停按钮")]
        public TheButton pauseButton;
        [Tooltip("停止按钮")]
        public TheButton stopButton;
        [Tooltip("保存JSON按钮")]
        public TheButton saveJsonButton;
        [Tooltip("加载JSON按钮")]
        public TheButton loadJsonButton;
        [Tooltip("复制代码按钮")]
        public TheButton copyCodeButton;
        [Tooltip("清空数据按钮")]
        public TheButton clearDataButton;
        [Tooltip("关闭按钮")]
        public TheButton closeButton;
        [Header("设置")]
        [Tooltip("吸附开关")]
        public Toggle snapToggle;
        [Tooltip("自动跟随开关")]
        public Toggle autoFollowToggle;
        [Tooltip("Hold模式开关")]
        public Toggle holdModeToggle;
        [Tooltip("BPM输入框")]
        public TMP_InputField bpmInputField;
        [Tooltip("歌曲名输入框")]
        public TMP_InputField songNameInputField;
        [Tooltip("音频偏移输入框")]
        public TMP_InputField audioOffsetInputField;
        [Header("缩放控制")]
        [Tooltip("缩放滑块")]
        public Slider zoomSlider;
        [Tooltip("缩放文本")]
        public TextMeshProUGUI zoomText;
        [Tooltip("滚动条")]
        public Scrollbar scrollScrollbar;
        [Header("子系统")]
        [Tooltip("时间轴渲染器")]
        public TimelineRendererLineRenderer timelineRenderer;
        [Tooltip("音符录制器")]
        public NoteRecorder noteRecorder;
        [Tooltip("数据管理器")]
        public RhythmEditorDataManager dataManager;
        public RhythmLevelData levelData;
        [Header("播放状态")]
        [Tooltip("是否正在录制")]
        private bool isPlaying;
        [Tooltip("是否正在录制")]
        private bool isRecording;
        [Tooltip("是否自动跟随")]
        private bool autoFollow;
        [Tooltip("音频源")]
        private AudioSource audioSource;
        [Tooltip("当前选中的音符索引")]
        private int selectedNoteIndex;
        [Header("Hold录制状态")]
        [Tooltip("是否正在录制Hold音符")]
        private bool isRecordingHold;
        [Tooltip("当前正在录制的Hold音符")]
        private NoteData currentHoldNote;

        public float AudioOffset { get; set; }
        public float BPM { get; set; }
        public List<NoteData> RecordedNotes => levelData != null ? levelData.notes : new List<NoteData>();
        public string SongName { get; set; }

        public RhythmGameChartEditorUI()
        {
        }
        protected override void Awake()
        {
            base.Awake();
        }
        private void BindUIEvents()
        {
            if (closeButton != null)
            {
                closeButton.theEvent ??= new UnityEvent();
                closeButton.theEvent.AddListener(OnExit);
            }
            if (playButton != null) { playButton.theEvent ??= new UnityEvent(); playButton.theEvent.AddListener(StartRecording); }
            if (pauseButton != null) { pauseButton.theEvent ??= new UnityEvent(); pauseButton.theEvent.AddListener(TogglePause); }
            if (stopButton != null) { stopButton.theEvent ??= new UnityEvent(); stopButton.theEvent.AddListener(StopRecording); }
            if (saveJsonButton != null) { saveJsonButton.theEvent ??= new UnityEvent(); saveJsonButton.theEvent.AddListener(SaveAsJSON); }
            if (loadJsonButton != null) { loadJsonButton.theEvent ??= new UnityEvent(); loadJsonButton.theEvent.AddListener(LoadFromJSON); }
            if (copyCodeButton != null) { copyCodeButton.theEvent ??= new UnityEvent(); copyCodeButton.theEvent.AddListener(CopyToClipboard); }
            if (clearDataButton != null) { clearDataButton.theEvent ??= new UnityEvent(); clearDataButton.theEvent.AddListener(ClearData); }
            if (loadBgmButton != null) { loadBgmButton.theEvent ??= new UnityEvent(); loadBgmButton.theEvent.AddListener(LoadBGM); }
            if (bpmInputField != null) bpmInputField.onEndEdit.AddListener(OnBPMChanged);
            if (songNameInputField != null) songNameInputField.onEndEdit.AddListener(OnSongNameChanged);
            if (audioOffsetInputField != null) audioOffsetInputField.onEndEdit.AddListener(OnAudioOffsetChanged);
            if (zoomSlider != null) zoomSlider.onValueChanged.AddListener(OnZoomChanged);
            if (scrollScrollbar != null) scrollScrollbar.onValueChanged.AddListener(OnScrollChanged);
        }
        private void CheckClickOutsideToDeselect()
        {
            ClearNoteSelection();
            UpdateSelectedNoteInfo();
        }
        private void ClearData()
        {
            ClearNoteSelection();
            UpdateUI();
        }
        private void ClearNoteSelection()
        {
            selectedNoteIndex = -1;
            timelineRenderer?.ClearSelection();
        }
        private void CopyToClipboard()
        {
            if (dataManager == null) return;
            string code = dataManager.GenerateCSharpCode(RecordedNotes, SongName, BPM);
            dataManager.CopyToClipboard(code);
            InGameText.Instance?.ShowText("已复制谱面 C# 代码到剪贴板", 2.5f, -400f);
        }
        private void GoBackOneBeat() => noteRecorder?.GoBackOneBeat();
        private void InitializeSubSystems()
        {
            if (levelData == null) levelData = new RhythmLevelData { bpm = BPM > 0f ? BPM : 120f, musicName = SongName ?? "song" };
            if (audioSource == null && !TryGetComponent(out audioSource)) audioSource = gameObject.AddComponent<AudioSource>();
            if (BPM <= 0f) BPM = 120f;
            noteRecorder?.Initialize(audioSource, BPM);
            timelineRenderer?.Initialize(audioSource, BPM);
            if (noteRecorder != null)
            {
                noteRecorder.OnNoteRecorded = OnNoteRecorded;
                noteRecorder.OnPauseToggle = TogglePause;
                noteRecorder.OnNoteDeleted = OnNoteDeleted;
            }
            if (timelineRenderer != null)
            {
                timelineRenderer.OnNoteSelected = OnNoteSelected;
                timelineRenderer.OnPositionClicked = OnPositionClicked;
                timelineRenderer.OnNoteDragged = OnNoteDragged;
            }
            UpdateUI();
        }
        private void LoadBGM()
        {
            if (dropdown != null && dropdown.value < Enum.GetValues(typeof(MusicType)).Length)
            {
                var mt = (MusicType)dropdown.value;
                if (levelData != null) levelData.musicType = mt;
                GameAPP.ChangeMusic((int)mt);
            }
        }
        private void LoadFromJSON()
        {
            if (dataManager == null) return;
            var charts = dataManager.GetSavedCharts();
            if (charts != null && charts.Length > 0)
            {
                var loaded = dataManager.LoadFromJSON(charts[0]);
                if (loaded != null) LoadLevelData(loaded);
            }
        }
        private void LoadLevelData(RhythmLevelData data)
        {
            UpdateUI();
        }
        private void OnAudioOffsetChanged(string value)
        {
            if (float.TryParse(value, out float v))
            {
                AudioOffset = v;
                if (levelData != null) levelData.audioOffset = v;
            }
        }
        private void OnBPMChanged(string value)
        {
            UpdateUI();
        }
        public override void OnExit()
        {
            StopRecording();
            PopMenu();
        }
        private void OnNoteDeleted()
        {
            ClearNoteSelection();
            UpdateUI();
        }
        private void OnNoteDragged(NoteData note)
        {
            UpdateUI();
            UpdateSelectedNoteInfo();
        }
        private void OnNoteRecorded(int trackIndex, float time, float bpm)
        {
            UpdateUI();
        }
        private void OnNoteSelected(int noteIndex)
        {
            UpdateSelectedNoteInfo();
        }
        private void OnPositionClicked(float clickTime)
        {
            ClearNoteSelection();
            UpdateSelectedNoteInfo();
        }
        private void OnScrollChanged(float value)
        {
            if (timelineRenderer != null) timelineRenderer.timelineScroll = value;
        }
        private void OnSongNameChanged(string value)
        {
            UpdateUI();
        }
        private void OnZoomChanged(float value)
        {
            if (timelineRenderer != null) timelineRenderer.timelineZoom = Mathf.Clamp(value, 0.1f, 10f);
            if (zoomText != null) zoomText.text = $"{value:F1}x";
        }
        public void OpenFile()
        {
            string dir = Path.Combine(SaveInfo.GetDataPath(), "RhythmCharts");
            Directory.CreateDirectory(dir);
            InGameText.Instance?.ShowText($"谱面目录：{dir}", 3f, -400f);
        }
        private void PlayOneBeat() => noteRecorder?.PlayOneBeat();
        private void SaveAsJSON()
        {
            bool saved = dataManager != null && dataManager.TrySaveAsJSON(
                RecordedNotes, SongName, BPM, AudioOffset, levelData != null ? levelData.musicType : MusicType.MainMenu);
            InGameText.Instance?.ShowText(saved ? "已保存节奏谱面 JSON" : "未能保存节奏谱面 JSON", 2.5f, -400f);
        }
        private void Start()
        {
            InitializeSubSystems();
            BindUIEvents();
            if (Application.isMobilePlatform)
            {
                foreach (var hint in GetComponentsInChildren<TMP_Text>(true))
                    if (hint.text != null && hint.text.Contains("操作指南") && hint.text.Contains("Delete/Backspace"))
                        hint.text = "操作指南：通过缩放滑块和滚动条查看谱面。";
            }
        }
        private void StartRecording()
        {
            UpdateUI();
        }
        private void StopRecording()
        {
            UpdateUI();
        }
        private void TogglePause()
        {
            UpdateUI();
        }
        private void Update()
        {
            float t = audioSource != null ? audioSource.time : 0f;
            timelineRenderer?.UpdateTimeline(RecordedNotes, t, snapToggle != null && snapToggle.isOn);
            UpdateTimeDisplay();
            UpdateAutoScroll();
        }
        private void UpdateAutoScroll()
        {
            if (!autoFollow && (autoFollowToggle == null || !autoFollowToggle.isOn)) return;
            if (audioSource == null || audioSource.clip == null || scrollScrollbar == null || audioSource.clip.length <= 0f) return;
            scrollScrollbar.SetValueWithoutNotify(Mathf.Clamp01(audioSource.time / audioSource.clip.length));
        }
        private void UpdateSelectedNoteInfo()
        {
            if (selectedNoteInfoText == null) return;
            var notes = RecordedNotes;
            if (selectedNoteIndex >= 0 && selectedNoteIndex < notes.Count && notes[selectedNoteIndex] != null)
            {
                var n = notes[selectedNoteIndex];
                selectedNoteInfoText.text = $"选中音符 #{selectedNoteIndex} | 轨道:{n.track} | 时间:{n.time:F2}s";
            }
            else
            {
                selectedNoteInfoText.text = "未选中音符";
            }
        }
        private void UpdateTimeDisplay()
        {
            float t = audioSource != null ? audioSource.time : 0f;
            if (timeText != null) timeText.text = $"{t:F2}s";
            if (beatText != null && BPM > 0f) beatText.text = $"Beat {(t * BPM / 60f):F1}";
        }
        private void UpdateUI()
        {
            if (songNameText != null) songNameText.text = string.IsNullOrEmpty(SongName) ? "未命名谱面" : SongName;
            if (bpmText != null) bpmText.text = $"BPM: {BPM:F0}";
            if (noteCountText != null) noteCountText.text = $"音符: {RecordedNotes.Count}";
            UpdateTimeDisplay();
            UpdateSelectedNoteInfo();
        }
    }
}

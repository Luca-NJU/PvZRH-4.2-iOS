using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RhythmGame
{
    public class RhythmGameManager : MonoBehaviour
    {
        public static RhythmGameManager Instance;

        public AudioSource bgmSource;
        public float songStartTime;
        public float currentBGMTime;
        public List<NoteTrack> tracks = new List<NoteTrack>();
        public GameObject notePrefab;
        public RhythmLevelData currentLevel = new RhythmLevelData();
        public NoteJudgeSystem judgeSystem;
        public ComboManager comboManager = new ComboManager();
        public TextMeshPro comboText;
        public TextMeshPro comboText2;
        public Board board;
        public bool isPlaying;
        public bool isPaused;
        public bool allSet;
        public bool[] holdKeyPressed = new bool[4];

        private const int LaneCount = 4;
        private sealed class PlaybackNote
        {
            public NoteData Source;
            public float Hit;
            public float End;
            public FallingNote View;
            public bool Holding;
        }

        private readonly List<PlaybackNote> chart = new List<PlaybackNote>();
        private readonly List<PlaybackNote> active = new List<PlaybackNote>();
        private readonly int?[] owners = new int?[LaneCount];
        private readonly bool[] nativeContacts = new bool[LaneCount];
        private readonly PlaybackNote[] held = new PlaybackNote[LaneCount];
        private readonly Stack<FallingNote> visuals = new Stack<FallingNote>();
        private CanvasGroup input;
        private RectTransform safe;
        private GameObject hud;
        private TextMeshProUGUI status;
        private Sprite noteSprite;
        private AudioSource mutedMusic;
        private AudioSource mutedDrums;
        private bool originalMute;
        private bool originalDrumMute;
        private int nextNote;
        private bool audioStarted;
        private double startClock;
        private double pausedAt;
        private bool useDspClock;
        private bool suspended;
        private bool focusLost;
        private bool appPaused;
        private double Clock => useDspClock ? AudioSettings.dspTime : Time.realtimeSinceStartupAsDouble;
        public bool TouchReady => isActiveAndEnabled && isPlaying && !isPaused && !focusLost && !appPaused
            && M16WorldPointer.CanPlay && !TouchSkillRouter.ModalOpen && (board == null || Board.Instance == board);

        private void Awake() => Instance = this;
        private void OnEnable() => UIModalInput.WorldInputBlocked += Suspend;

        private void Start() => AlignWithCamera();

        private void AlignWithCamera()
        {
            if (board != null) BoardViewportController.RefreshModeFraming(board);
            if (tracks.Count == 0) return;
            var cam = Camera.main;
            if (cam == null) return;
            if (!cam.TryGetComponent<BoardViewportController>(out var vp) || !vp.IsTrackingLayout)
            {
                cam.orthographicSize = 7f;
                var p = cam.transform.position;
                cam.transform.position = new Vector3(6f, -1f, p.z);
            }
            transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, 0f);
        }

        public void StartRhythmGame(RhythmLevelData levelData)
        {
            StopRhythmGame();
            Instance = this;
            board = board != null ? board : GetComponentInParent<Board>();
            currentLevel = levelData ?? new RhythmLevelData();
            chart.Clear();
            if (currentLevel.notes != null)
            {
                foreach (var note in currentLevel.notes)
                {
                    if (note == null || note.track < 0 || note.track >= LaneCount
                        || float.IsNaN(note.time) || float.IsInfinity(note.time)) continue;
                    float hit = Mathf.Max(0f, note.time + currentLevel.audioOffset);
                    float end = note.type == NoteType.Hold ? Mathf.Max(hit, note.endTime + currentLevel.audioOffset) : hit;
                    if (!float.IsNaN(end) && !float.IsInfinity(end))
                        chart.Add(new PlaybackNote { Source = note, Hit = hit, End = end });
                }
                chart.Sort((a, b) => a.Hit.CompareTo(b.Hit));
            }

            comboManager = new ComboManager();
            judgeSystem = judgeSystem ?? new NoteJudgeSystem();
            holdKeyPressed = new bool[LaneCount];
            nextNote = 0;
            isPlaying = true;
            isPaused = false;
            allSet = false;
            audioStarted = false;
            currentBGMTime = 0f;
            songStartTime = Time.time;
            useDspClock = AudioSettings.dspTime > 0d;
            startClock = Clock;
            suspended = true;
            pausedAt = startClock;
            if (bgmSource == null) bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.playOnAwake = false;
            bgmSource.loop = false;
            bgmSource.spatialBlend = 0f;
            bgmSource.clip = string.IsNullOrEmpty(currentLevel.musicName) ? null
                : Resources.Load<AudioClip>(currentLevel.musicName);
            if (bgmSource.clip == null) bgmSource.clip = GameAPP.GetMusicClip(currentLevel.musicType);
            mutedMusic = GameAPP.music != bgmSource ? GameAPP.music : null;
            mutedDrums = GameAPP.musicDrum != bgmSource ? GameAPP.musicDrum : null;
            if (mutedMusic != null) { originalMute = mutedMusic.mute; mutedMusic.mute = true; }
            if (mutedDrums != null) { originalDrumMute = mutedDrums.mute; mutedDrums.mute = true; }
            if (bgmSource.clip != null) bgmSource.time = 0f;
            BuildLanes();
            RefreshJudgement(null);
        }

        private void BuildLanes()
        {
            AlignWithCamera();
            hud = null;
            safe = null;
            input = null;
            noteSprite = notePrefab != null ? notePrefab.GetComponentInChildren<SpriteRenderer>()?.sprite : null;
            for (int lane = 0; lane < tracks.Count; lane++)
            {
                var track = tracks[lane];
                if (track == null) continue;
                track.trackIndex = lane;
                track.RefreshLine();
                if (track.GetComponent<Collider2D>() == null)
                {
                    var box = track.gameObject.AddComponent<BoxCollider2D>();
                    box.isTrigger = true;
                    box.size = new Vector2(1.8f, 8.5f);
                }
            }
        }

        private float GetLaneX(int lane)
        {
            if (lane >= 0 && lane < tracks.Count && tracks[lane] != null)
                return tracks[lane].transform.position.x;
            return (lane - (LaneCount - 1) * 0.5f) * 2.2f;
        }

        private (float hitY, float spawnY) GetLaneRangeY(int lane)
        {
            if (lane >= 0 && lane < tracks.Count && tracks[lane] != null)
            {
                float trackHitY = tracks[lane].transform.position.y;
                return (trackHitY, trackHitY + 13f);
            }
            return (-3.5f, 4.0f);
        }

        private int FindNearestWorldLane(Vector2 screen)
        {
            var cam = Camera.main;
            if (cam == null || !M16WorldPointer.TryToWorld(cam, screen, transform.position.z, out Vector2 world))
                return -1;
            int bestLane = -1;
            float bestDist = tracks.Count > 0 ? 2.4f : 1.4f;
            int count = tracks.Count > 0 ? Mathf.Min(LaneCount, tracks.Count) : LaneCount;
            for (int lane = 0; lane < count; lane++)
            {
                float d = Mathf.Abs(world.x - GetLaneX(lane));
                if (d < bestDist)
                {
                    bestDist = d;
                    bestLane = lane;
                }
            }
            return bestLane;
        }

        private readonly bool[] virtualKeysDown = new bool[LaneCount];

        public bool BeginLane(int lane, int pointerId)
        {
            if (lane < 0 || lane >= LaneCount || !TouchReady || owners[lane].HasValue
                || Array.IndexOf(owners, (int?)pointerId) >= 0) return false;
            if (suspended) Resume();
            AdvanceChart();
            owners[lane] = pointerId;
            nativeContacts[lane] = pointerId >= 0 && M16WorldPointer.TryRead(pointerId, out _, out _);
            holdKeyPressed[lane] = true;
            SetTrackSprite(lane, true);
            PlaybackNote closest = null;
            float distance = NoteJudgeSystem.HitWindow;
            foreach (var note in active)
            {
                if (note.Source.track != lane || note.Holding) continue;
                float error = Mathf.Abs(currentBGMTime - note.Hit);
                if (error <= distance) { distance = error; closest = note; }
            }
            if (closest == null) return true;
            if (closest.End > closest.Hit + 0.01f)
            {
                closest.Holding = true;
                held[lane] = closest;
            }
            else Finish(closest, judgeSystem.Judge(currentBGMTime, closest.Hit));
            return true;
        }

        public void EndLane(int lane, int pointerId)
        {
            if (lane < 0 || lane >= LaneCount || owners[lane] != pointerId) return;
            bool canceled = nativeContacts[lane] && M16WorldPointer.TryRead(pointerId, out _, out var phase)
                && phase == TouchPhase.Canceled;
            owners[lane] = null;
            nativeContacts[lane] = false;
            holdKeyPressed[lane] = false;
            SetTrackSprite(lane, false);
            var note = held[lane];
            held[lane] = null;
            if (note == null) return;
            if (canceled || !TouchReady) { note.Holding = false; return; }
            float releaseTime = (float)(Clock - startClock);
            Finish(note, judgeSystem.JudgeHoldReleasedEarly(releaseTime, note.End)
                ? JudgeResult.Miss : JudgeResult.Perfect);
        }

        private readonly Dictionary<int, int> activeTouchLanes = new Dictionary<int, int>();

        private static Sprite fallbackNoteSprite;
        private static Sprite GetFallbackNoteSprite()
        {
            if (fallbackNoteSprite != null) return fallbackNoteSprite;
            var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            var cols = new Color32[16 * 16];
            for (int i = 0; i < cols.Length; i++) cols[i] = new Color32(255, 224, 96, 255);
            tex.SetPixels32(cols);
            tex.Apply();
            fallbackNoteSprite = Sprite.Create(tex, new Rect(0f, 0f, 16f, 16f), new Vector2(0.5f, 0.5f), 16f);
            return fallbackNoteSprite;
        }

        private void HandleWorldTouchInput()
        {
            for (int i = 0; i < M16WorldPointer.TouchCount; i++)
            {
                UnityEngine.Touch t = M16WorldPointer.GetTouch(i);
                if (t.phase == TouchPhase.Began && M16WorldPointer.CanBeginOnLawn(t.fingerId, t.position))
                {
                    int lane = FindNearestWorldLane(t.position);
                    if (lane >= 0 && BeginLane(lane, t.fingerId))
                        activeTouchLanes[t.fingerId] = lane;
                }
                else if ((t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                    && activeTouchLanes.TryGetValue(t.fingerId, out int lane))
                {
                    activeTouchLanes.Remove(t.fingerId);
                    EndLane(lane, t.fingerId);
                }
            }
            if (M16WorldPointer.TouchCount == 0 && M16WorldPointer.TryGetMouseDown(out Vector2 mPos)
                && M16WorldPointer.CanBeginOnLawn(M16WorldPointer.MouseId, mPos))
            {
                int lane = FindNearestWorldLane(mPos);
                if (lane >= 0 && BeginLane(lane, M16WorldPointer.MouseId))
                    activeTouchLanes[M16WorldPointer.MouseId] = lane;
            }
            if (activeTouchLanes.TryGetValue(M16WorldPointer.MouseId, out int mLane)
                && (!M16WorldPointer.TryRead(M16WorldPointer.MouseId, out _, out TouchPhase mPhase)
                    || mPhase == TouchPhase.Ended || mPhase == TouchPhase.Canceled))
            {
                activeTouchLanes.Remove(M16WorldPointer.MouseId);
                EndLane(mLane, M16WorldPointer.MouseId);
            }
        }

        private void Update()
        {
            if (!isPlaying) return;
            if (!TouchReady) { Suspend(); return; }
            if (suspended) Resume();
            if (bgmSource != null && GameAPP.music != null) bgmSource.volume = GameAPP.music.volume;
            AdvanceChart();
            HandleWorldTouchInput();
            for (int lane = 0; lane < LaneCount; lane++)
            {
                if (nativeContacts[lane] && owners[lane].HasValue
                    && (!M16WorldPointer.TryRead(owners[lane].Value, out _, out var phase) || phase == TouchPhase.Canceled))
                {
                    activeTouchLanes.Remove(owners[lane].Value);
                    if (held[lane] != null) held[lane].Holding = false;
                    held[lane] = null;
                    owners[lane] = null;
                    nativeContacts[lane] = false;
                    holdKeyPressed[lane] = false;
                    SetTrackSprite(lane, false);
                }
                if (lane >= tracks.Count || tracks[lane] == null || tracks[lane].keyCode == KeyCode.None) continue;
                var code = tracks[lane].keyCode;
                if (GameAPP.GetKeyDown(code))
                {
                    virtualKeysDown[lane] = true;
                    BeginLane(lane, -100 - lane);
                }
                else if (virtualKeysDown[lane] && (!GameAPP.GetKey(code) || Input.GetKeyUp(code)))
                {
                    virtualKeysDown[lane] = false;
                    EndLane(lane, -100 - lane);
                }
            }
            if (allSet && active.Count == 0 && chart.Count > 0) StopRhythmGame(true);
        }

        private void AdvanceChart()
        {
            currentBGMTime = Mathf.Max(0, (float)(Clock - startClock));
            float fall = Mathf.Max(0.15f, currentLevel.fallTime);
            while (nextNote < chart.Count && chart[nextNote].Hit - fall <= currentBGMTime)
            {
                var note = chart[nextNote++];
                if (!GameAPP.developerMode && currentBGMTime - note.Hit > NoteJudgeSystem.HitWindow)
                    RefreshJudgement(JudgeResult.Miss);
                else
                {
                    note.View = GetVisual(note.Source);
                    active.Add(note);
                }
            }
            allSet = nextNote == chart.Count;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                var note = active[i];
                if (GameAPP.developerMode && currentBGMTime >= note.Hit) note.Holding = note.End > note.Hit;
                if (GameAPP.developerMode && currentBGMTime >= note.End
                    || note.Holding && currentBGMTime >= note.End)
                {
                    Finish(note, JudgeResult.Perfect);
                    continue;
                }
                if (!note.Holding && currentBGMTime - note.Hit > NoteJudgeSystem.HitWindow)
                {
                    Finish(note, JudgeResult.Miss);
                    continue;
                }
                if (note.View == null) continue;
                float progress = note.Holding ? 0f : Mathf.Clamp01((note.Hit - currentBGMTime) / fall);
                var (hitY, spawnY) = GetLaneRangeY(note.Source.track);
                note.View.transform.position = new Vector3(GetLaneX(note.Source.track), Mathf.Lerp(hitY, spawnY, progress), 0f);
            }
        }

        private FallingNote GetVisual(NoteData note)
        {
            FallingNote view;
            if (visuals.Count > 0) view = visuals.Pop();
            else if (notePrefab != null)
            {
                var go = Instantiate(notePrefab, transform);
                if (!go.TryGetComponent<FallingNote>(out view))
                    view = go.AddComponent<FallingNote>();
            }
            else
            {
                var go = new GameObject("FallingNote", typeof(SpriteRenderer), typeof(FallingNote));
                go.transform.SetParent(transform, false);
                var sr = go.GetComponent<SpriteRenderer>();
                sr.sprite = noteSprite ?? GetFallbackNoteSprite();
                sr.sortingOrder = 15;
                view = go.GetComponent<FallingNote>();
            }
            view.enabled = false;
            view.data = note;
            view.trackIndex = note.track;
            var (hitY, spawnY) = GetLaneRangeY(note.track);
            view.transform.position = new Vector3(GetLaneX(note.track), spawnY, 0f);
            view.gameObject.SetActive(true);
            if (note.track < tracks.Count && tracks[note.track] != null)
                tracks[note.track].activeNotes.Add(view);
            return view;
        }

        private void Finish(PlaybackNote note, JudgeResult result)
        {
            active.Remove(note);
            if (held[note.Source.track] == note) held[note.Source.track] = null;
            if (note.View != null)
            {
                if (note.Source.track < tracks.Count && tracks[note.Source.track] != null)
                    tracks[note.Source.track].activeNotes.Remove(note.View);
                note.View.gameObject.SetActive(false);
                visuals.Push(note.View);
                note.View = null;
            }
            note.Holding = false;
            RefreshJudgement(result);
            if (board == null || board != Board.Instance || result == JudgeResult.Miss) return;
            board.thePoints += judgeSystem.GetScore(result);
            if (note.Source.type != NoteType.Hold) Shoot(result);
        }

        private void Shoot(JudgeResult result)
        {
            var creator = CreateBullet.Instance;
            if (creator == null || board.roadNum <= 0) return;
            int bulletType = (int)(result == JudgeResult.Perfect ? CreateBullet.BulletType.SuperCherry
                : result == JudgeResult.Great ? CreateBullet.BulletType.Cherry : CreateBullet.BulletType.Pea);
            int damage = result == JudgeResult.Good ? 100 : 300;
            int shotCount = 1 + Mathf.Min(comboManager.currentCombo / 10, 5);
            float x = Lawnf.GetBoxXFromColumn(-1);
            Vector3 origin = new Vector2(x, Lawnf.GetBoxYFromRow(board.roadNum / 2));
            for (int i = 0; i < shotCount; i++)
            {
                // The PC chooses the nearest zombie lane two times out of three.
                var nearest = Lawnf.GetNearestZombie(origin, maxDist: float.PositiveInfinity);
                int row = nearest != null && UnityEngine.Random.Range(0, 3) != 0
                    ? nearest.theZombieRow : UnityEngine.Random.Range(0, board.roadNum);
                float y = Lawnf.GetBoxYFromRow(row) + 0.7f;
                var shot = creator.SetBullet(x, y, row, bulletType, 0);
                if (shot != null && shot.TryGetComponent<Bullet>(out var bullet)) bullet.Damage = damage;
            }
        }

        private void RefreshJudgement(JudgeResult? result)
        {
            if (result.HasValue)
            {
                switch (result.Value)
                {
                    case JudgeResult.Perfect: comboManager.perfectCount++; break;
                    case JudgeResult.Great: comboManager.greatCount++; break;
                    case JudgeResult.Good: comboManager.goodCount++; break;
                    case JudgeResult.Miss: comboManager.missCount++; break;
                }
                comboManager.currentCombo = result == JudgeResult.Miss ? 0 : comboManager.currentCombo + 1;
                comboManager.maxCombo = Mathf.Max(comboManager.maxCombo, comboManager.currentCombo);
            }
            if (comboText != null) comboText.text = comboManager.currentCombo.ToString();
            if (comboText2 != null) comboText2.text = comboManager.currentCombo.ToString();
            if (status != null) status.text = result.HasValue ? $"连击 {comboManager.currentCombo}  ·  {result.Value}" : "等待音符";
        }

        private void SetTrackSprite(int lane, bool highlighted)
        {
            if (safe != null)
            {
                var pad = safe.Find($"Rhythm lane {lane}/Pad inner")?.GetComponent<Image>();
                if (pad != null)
                    pad.color = highlighted ? new Color(1f, 0.96f, 0.65f, 0.45f) : new Color(1f, 1f, 1f, 0.14f);
            }
            if (lane >= tracks.Count || tracks[lane] == null || tracks[lane].trackRenderer == null) return;
            var track = tracks[lane];
            var sprite = highlighted ? track.highlightSprite : track.trackSprite;
            if (sprite != null) track.trackRenderer.sprite = sprite;
        }

        private void Suspend()
        {
            if (input != null) input.blocksRaycasts = false;
            activeTouchLanes.Clear();
            Array.Clear(virtualKeysDown, 0, virtualKeysDown.Length);
            for (int lane = 0; lane < LaneCount; lane++)
            {
                if (held[lane] != null) held[lane].Holding = false;
                held[lane] = null;
                owners[lane] = null;
                nativeContacts[lane] = false;
                if (holdKeyPressed != null && lane < holdKeyPressed.Length) holdKeyPressed[lane] = false;
                SetTrackSprite(lane, false);
            }
            if (!isPlaying || suspended) return;
            pausedAt = Clock;
            suspended = true;
            if (bgmSource != null) bgmSource.Pause();
        }

        private void Resume()
        {
            startClock += Math.Max(0d, Clock - pausedAt);
            suspended = false;
            if (input != null) input.blocksRaycasts = true;
            if (bgmSource != null && bgmSource.clip != null)
            {
                if (audioStarted) bgmSource.UnPause();
                else
                {
                    bgmSource.Play();
                    audioStarted = true;
                }
            }
        }

        private void StopRhythmGame(bool completedCleanly = false)
        {
            if (!isPlaying && hud == null) return;
            Suspend();
            isPlaying = false;
            if (bgmSource != null) bgmSource.Stop();
            if (mutedMusic != null) mutedMusic.mute = originalMute;
            if (mutedDrums != null) mutedDrums.mute = originalDrumMute;
            mutedMusic = mutedDrums = null;
            if (hud != null)
            {
                hud.SetActive(false);
                Destroy(hud);
                hud = null;
            }
            foreach (var track in tracks)
            {
                if (track == null) continue;
                track.activeNotes.Clear();
                track.currentHoldNote = null;
            }
            foreach (var note in active)
                if (note.View != null)
                {
                    note.View.gameObject.SetActive(false);
                    visuals.Push(note.View);
                    note.View = null;
                }
            active.Clear();
            if (completedCleanly && board != null && board == Board.Instance && !board.droppedAwardOrOver)
                GameLevel.BoardVictory.Win(board);
        }

        private void OnApplicationFocus(bool focused) { focusLost = !focused; if (!focused) Suspend(); }
        private void OnApplicationPause(bool paused) { appPaused = paused; if (paused) Suspend(); }
        private void OnDisable() { UIModalInput.WorldInputBlocked -= Suspend; Suspend(); }
        private void OnDestroy() { StopRhythmGame(); if (Instance == this) Instance = null; }
    }
}

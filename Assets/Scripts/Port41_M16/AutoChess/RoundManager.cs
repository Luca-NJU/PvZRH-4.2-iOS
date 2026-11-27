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
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Jobs;
using Unity.VisualScripting;
using UnityEngine.U2D;
using PlantType = MixData.PlantType;
using Towards = Corner.Towards;
using BulletType = CreateBullet.BulletType;
using Layer = PlaceRule.Layer;
using BoardTag = Board.BoardTag;
using BLiveConfig = OpenBLive.Runtime.BLiveConfig;
using WorkView = HoverGardenInterface.WorkView;
using Indicator = HoverGardenInterface.Indicator;
using Core;
using GameLevel;
using GameLevel.Scene;
using GameLevel.IZ;
using GameLevel.Abyss;
using GameLevel.Tower;
using GameLevel.OnLine;
using GameLevel.EventNodes;
using GameLevel.RogueShooting;
using GameLevel.RogueShooting.CurseBuffs;
using AdvBuffData;
using ZenGarden;
using AutoChess;
using RhythmGame;
using RhythmGameEditor;
using VarietyFX;
using PVPScaryPot;
using HuaLun;
using UI;

namespace AutoChess
{
    public class RoundManager : MonoBehaviour
    {
        public const int MaxRounds = 30;

        public Dictionary<int, ValueTuple<RoundType, string>> rounds = new Dictionary<int, ValueTuple<RoundType, string>>();
        public int currentRound;
        public RoundPhase currentPhase;
        public bool isGameOver;
        public bool lastRoundWon;

        public static RoundManager Instance { get; private set; }

        public RoundManager()
        {
        }
        private float phaseTimer;
        private Board board;
        private readonly List<Zombie> opponents = new List<Zombie>();
        private bool opponentEscaped;

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Awake()
        {
            Instance = this;
            board = GetComponent<Board>();
            if (board != null && board.config != null) board.config.ignoreZombieHouse = true;
            currentRound = 1;
            InitializeGame();
        }

        internal void RestoreCheckpoint(int round, RoundPhase phase, bool won, bool gameOver)
        {
            RetireOpponents();
            currentRound = round;
            lastRoundWon = won;
            isGameOver = gameOver;
            currentPhase = gameOver || phase == RoundPhase.Settlement
                ? RoundPhase.Settlement : RoundPhase.Preparation;
            // The save has no opponent positions or timers. Replay an interrupted battle from preparation.
            phaseTimer = BetweenBattleTime();
        }
        public void ChangeStatus(RoundPhase roundPhase, bool win = false)
        {
            if (isGameOver) return;
            if (currentPhase == roundPhase && roundPhase != RoundPhase.Preparation) return;
            currentPhase = roundPhase;
            phaseTimer = roundPhase == RoundPhase.Battle ? RoundTime(currentRound) : BetweenBattleTime();
            if (roundPhase == RoundPhase.Battle)
            {
                SpawnOpponents();
                if (opponents.Count == 0)
                {
                    // Missing resources or blocked lanes are setup failures, not a defeated player.
                    currentPhase = RoundPhase.Preparation;
                    phaseTimer = BetweenBattleTime();
                    Debug.LogWarning("[RoundManager] No opponents could be created; the round remains in preparation.");
                }
            }
            else if (roundPhase == RoundPhase.Settlement)
            {
                RetireOpponents();
                ProcessBattleResult(win);
            }
            else if (roundPhase == RoundPhase.Preparation)
            {
                currentRound++;
                StartRound();
            }
        }
        public int DamageWhenLose(int round)
        {
            return round > 20 ? Mathf.Clamp(2 + round, 2, 25) : RoundGroup(round) * 5;
        }
        private void GameOver(bool victory)
        {
            isGameOver = true;
            currentPhase = RoundPhase.Settlement;
            GameAPP.PlaySound(victory ? 14 : 40);
            if (victory) BoardVictory.Win(Board.Instance);
            else UIMgr.EnterLoseMenu();
        }
        private void InitializeGame()
        {
            if (rounds.Count == 0)
            {
                for (int round = 1; round <= MaxRounds; round++)
                    rounds[round] = (RoundTypeFor(round), $"Round {round}");
            }
            currentPhase = RoundPhase.Preparation;
            phaseTimer = BetweenBattleTime();
        }
        private void ProcessBattleResult(bool win)
        {
            lastRoundWon = win;
            if (EconomyManager.Instance != null)
            {
                if (win) EconomyManager.Instance.OnBattleWin();
                else
                {
                    EconomyManager.Instance.OnBattleLose(DamageWhenLose(currentRound));
                    if (EconomyManager.Instance.CurrentHealth <= 0) GameOver(false);
                }
            }
            if (!isGameOver && currentRound == MaxRounds)
                GameOver(win);
        }
        public int RoundGroup(int round)
        {
            if (round >= 15 && round <= 20) return 3;
            if (round >= 9 && round <= 14) return 2;
            return 1;
        }
        public int RoundTime(int round)
        {
            if (round > 20) return 25;
            if (rounds.TryGetValue(round, out var definition) && definition.Item1 == RoundType.Award)
                return 1000000;
            return 420 - 60 * RoundGroup(round);
        }
        private int BetweenBattleTime() => currentRound <= 1 ? 15 : 25;

        private void StartRound()
        {
            phaseTimer = BetweenBattleTime();
            currentPhase = RoundPhase.Preparation;
            EconomyManager.Instance?.BeginRound(currentRound);
            ShopManager.Instance?.OnRoundStart();
            Debug.Log($"[RoundManager] Round {currentRound} started ({phaseTimer}s)");
        }
        public static RoundType RoundTypeFor(int round)
        {
            if (round % 10 == 0) return RoundType.Boss;
            return round % 5 == 0 ? RoundType.Award : RoundType.Battle;
        }

        // The imported AutoChess level has round categories but no opposing roster.
        // Use the game's existing zombie prefabs to scale an explicit local roster.
        public static IReadOnlyList<ZombieType> OpponentsFor(int round, RoundType type)
        {
            const ZombieType normal = ZombieType.NormalZombie;
            const ZombieType cone = ZombieType.ConeZombie;
            const ZombieType bucket = ZombieType.BucketZombie;
            const ZombieType football = ZombieType.FootballZombie;

            if (type == RoundType.Boss)
            {
                if (round <= 10) return new[] { ZombieType.ZombieBoss, cone };
                if (round <= 20) return new[] { ZombieType.ZombieBoss2, bucket };
                return new[] { ZombieType.ZombieBoss2, football, bucket };
            }
            if (type == RoundType.Award)
            {
                if (round <= 5) return new[] { cone, cone };
                if (round <= 15) return new[] { bucket, bucket };
                return new[] { football, bucket, cone };
            }
            if (round <= 1) return new[] { normal };
            if (round <= 4) return new[] { normal, cone };
            if (round <= 9) return new[] { cone, bucket };
            if (round <= 14) return new[] { cone, bucket, bucket };
            if (round <= 19) return new[] { cone, bucket, football };
            if (round <= 24) return new[] { bucket, bucket, football };
            return new[] { cone, bucket, football, football };
        }

        private void SpawnOpponents()
        {
            opponentEscaped = false;
            RetireOpponents();
            if (board == null || board != Board.Instance || board.createZombie == null || board.roadNum < 2) return;

            // Row zero is the shop bench. Chess marks its pool lanes unavailable.
            var allowed = Enumerable.Range(1, board.roadNum - 1).Where(IsOpponentLaneAvailable).ToArray();
            if (allowed.Length == 0) return;
            var deployed = Lawnf.GetAllPlants(board)
                .Where(plant => plant != null && plant.isActiveAndEnabled && allowed.Contains(plant.thePlantRow))
                .Select(plant => plant.thePlantRow).Distinct().OrderBy(row => row).ToArray();
            if (deployed.Length == 0) deployed = new[] { allowed[allowed.Length - 1] };

            var type = rounds.TryGetValue(currentRound, out var definition) ? definition.Item1 : RoundTypeFor(currentRound);
            var roster = OpponentsFor(currentRound, type);
            var layout = board.SceneLayout;
            float entrance = layout != null ? layout.WorldX(layout.Columns - 1) + 0.35f : 8f;
            var laneOffsets = new int[board.roadNum];
            for (int i = 0; i < roster.Count; i++)
            {
                var enemy = roster[i];
                // One major boss per milestone, even with several deployed lanes.
                bool major = enemy == ZombieType.ZombieBoss || enemy == ZombieType.ZombieBoss2;
                bool spawned = false;
                foreach (int row in deployed)
                {
                    if (!CanSpawn(enemy, row)) continue;
                    int previousCount = opponents.Count;
                    SpawnOpponent(enemy, row, entrance + 1.15f * laneOffsets[row]);
                    if (opponents.Count == previousCount) continue;
                    laneOffsets[row]++;
                    spawned = true;
                    if (major) break;
                }
                if (spawned) continue;
                foreach (int row in allowed)
                {
                    if (!CanSpawn(enemy, row)) continue;
                    int previousCount = opponents.Count;
                    SpawnOpponent(enemy, row, entrance + 1.15f * laneOffsets[row]);
                    if (opponents.Count == previousCount) continue;
                    laneOffsets[row]++;
                    break;
                }
            }
        }

        private bool IsOpponentLaneAvailable(int row) =>
            board.roadType != null && row < board.roadType.Length && board.roadType[row] >= 0
            && (board.disAllowSetZombie == null || row >= board.disAllowSetZombie.Length || !board.disAllowSetZombie[row]);

        private bool CanSpawn(ZombieType enemy, int row) =>
            board.roadType[row] != 1 || CreateZombie.CanSpawnOnWater((int)enemy);

        private void SpawnOpponent(ZombieType enemy, int row, float x)
        {
            var actor = board.createZombie.SetZombie(0, row, (int)enemy, x);
            if (actor != null && actor.TryGetComponent<Zombie>(out var zombie))
                opponents.Add(zombie);
        }

        private void RetireOpponents()
        {
            foreach (var opponent in opponents)
                if (IsHostile(opponent)) opponent.Die(2);
            opponents.Clear();
        }

        private static bool IsHostile(Zombie zombie) =>
            zombie != null && zombie.theStatus != 1 && !zombie.isMindControlled;

        private void Update()
        {
            if (isGameOver || board == null || board != Board.Instance || board.over
                || GameAPP.theGameStatus != (int)GameAPP.GameStatus.InGame) return;
            phaseTimer -= Time.deltaTime;
            if (currentPhase == RoundPhase.Battle)
            {
                float house = board?.SceneLayout != null ? board.SceneLayout.Bounds.xMin - 0.7f : -8f;
                foreach (var opponent in opponents)
                    if (IsHostile(opponent) && opponent.transform.position.x < house) opponentEscaped = true;
                if (!opponentEscaped && opponents.Count > 0 && !opponents.Any(IsHostile))
                    ChangeStatus(RoundPhase.Settlement, true);
                else if (opponentEscaped || phaseTimer <= 0f)
                    ChangeStatus(RoundPhase.Settlement, false);
            }
            else if (phaseTimer <= 0f)
                ChangeStatus(currentPhase == RoundPhase.Preparation ? RoundPhase.Battle : RoundPhase.Preparation);
        }
    }
}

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
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using PlantType = MixData.PlantType;
using Towards = Corner.Towards;
using BulletType = CreateBullet.BulletType;
using Layer = PlaceRule.Layer;
using BoardTag = Board.BoardTag;
using RhythmLevelData = RhythmGame.RhythmLevelData;
using EvolutionConfig = PlantEvolution.PlantEvolutionConfigLoader.EvolutionConfig;
using GameLevel;
using GameLevel.Scene;
using GameLevel.IZ;
using GameLevel.EventNodes;
using GameLevel.OnLine;

namespace GameLevel
{
    public class RhythmGameLevelData : ChallengeLevelData
    {
        protected override ChallengeLevel Level => (ChallengeLevel)187;
        public override int MaxWave => 100;
        public override string Name => "节 奏 大 师";
        public override SceneType SceneType => SceneType.LongMap_rhy;
        public override List<ZombieType> SpawnZombies => new List<ZombieType>
        {
            (ZombieType)0, (ZombieType)2, (ZombieType)4, (ZombieType)4, (ZombieType)9
        };

        public RhythmGameLevelData() { }

        public override void OnBoardAwake(Board board)
        {
            base.OnBoardAwake(board);
            if (board == null) return;

            board.boardTag.disableSelectCard = true;
            board.boardTag.disableInInterlude = true;
            board.boardTag.disableNormalSun = true;
            board.theWave = 11;
            board.newZombieWaveCountDown = 3f;
            board.config.firstWaveArrivedTimer = 3f;
            board.config.zombieCountMultiplier = 3f;
            board.config.startTip = "根据音乐节奏点击到达目标区的音符";
            GetOrMountManager(board);
        }

        public override void OnBoardStart(Board board)
        {
            base.OnBoardStart(board);
            if (board == null) return;
            EventManager.AddListener(GameEvent.BoardWaveAdd, () =>
            {
                if (board == Board.Instance && board.theWave == 19) board.theWave = 18;
            }, board);
            if (GameAPP.theGameStatus == (int)GameAPP.GameStatus.InInterlude
                && board.TryGetComponent<InitBoard>(out var intro))
            {
                // The legacy intro assumes a plant selection. Use its normal battle transition directly.
                intro.CancelInvoke();
                intro.RemoveUI();
            }
            else if (GameAPP.theGameStatus == (int)GameAPP.GameStatus.InGame)
            {
                HideBattleTools(board);
            }

            var manager = GetOrMountManager(board);
            if (manager == null) return;

            manager.StartRhythmGame(LoadChart());
            foreach (var track in manager.tracks)
            {
                if (track == null) continue;
                if (track.trackRenderer != null) track.trackRenderer.sortingLayerName = "up";
                if (track.lineRenderer != null) track.lineRenderer.sortingLayerName = "up";
            }
        }

        public override void OnAnimUIOver(Board board)
        {
            base.OnAnimUIOver(board);
            HideBattleTools(board);
        }

        private static void HideBattleTools(Board board)
        {
            if (board == null || board.theInGameUI == null || !board.theInGameUI.TryGetComponent<InGameUIMgr>(out var hud))
                return;
            if (hud.SeedBank != null) hud.SeedBank.SetActive(false);
            if (hud.ShovelBank != null) hud.ShovelBank.SetActive(false);
            if (hud.SlowTrigger != null) hud.SlowTrigger.SetActive(false);
        }

        public static RhythmLevelData LoadChart()
        {
            var chart = Resources.Load<TextAsset>("audio/music/Loon");
            var parsed = chart != null ? JsonUtility.FromJson<RhythmLevelData>(chart.text.TrimStart('\uFEFF')) : null;
            var level = parsed ?? new RhythmLevelData();
            level.musicName = "music/loon";
            level.musicType = global::MusicType.Loon;
            if (level.fallTime <= 0f) level.fallTime = 1f;
            return level;
        }

        private static RhythmGame.RhythmGameManager GetOrMountManager(Board board)
        {
            var manager = board.GetComponentInChildren<RhythmGame.RhythmGameManager>(true);
            if (manager == null)
            {
                var prefab = Resources.Load<GameObject>("board/game/rhyhm/RhyhmManager");
                if (prefab != null) manager = UnityEngine.Object.Instantiate(prefab, board.transform)
                    .GetComponent<RhythmGame.RhythmGameManager>();
            }
            if (manager != null) manager.board = board;
            return manager;
        }
    }
}

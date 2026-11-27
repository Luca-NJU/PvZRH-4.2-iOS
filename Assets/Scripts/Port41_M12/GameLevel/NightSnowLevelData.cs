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
    public abstract class NightSnowLevelData : LevelData
    {
        public virtual int BirdCount => 0;
        public override LevelType LevelType => (LevelType)8;
        public override bool Passed
        {
            get
            {
                var progress = GameAPP.config?.levelComplete;
                return GameAPP.developerMode
                    || (progress != null && progress.TryGetClearanceRate(LevelType, LevelNumber, out float rate) && rate > 0f)
                    || ReadCleared(LevelNumber);
            }
        }
        public override SceneType SceneType => (SceneType)40;

        protected NightSnowLevelData() { }

        private const string ProgressFile = "night-snow-progress.json";

        [Serializable]
        private sealed class RouteProgress
        {
            public RouteProgress() { }
            public List<int> completed = new List<int>();
        }

        public static bool ReadCleared(int level)
        {
            return EvolutionSaveProfiles.Current.LegacySaves().Load<RouteProgress>(ProgressFile).completed?.Contains(level) == true;
        }

        public static bool SaveCleared(int level)
        {
            if (!LevelManager.TryGetLevelData(LevelType.NewAdvanture, level, out var entry) || !(entry is NightSnowLevelData))
                return false;
            var saves = EvolutionSaveProfiles.Current.LegacySaves();
            var progress = saves.Load<RouteProgress>(ProgressFile);
            progress.completed ??= new List<int>();
            if (!progress.completed.Contains(level)) progress.completed.Add(level);
            return saves.TrySave(ProgressFile, progress);
        }

        internal static bool SaveRouteProgress(bool cleared)
        {
            var progress = new RouteProgress();
            if (cleared)
            {
                LevelManager.Active();
                progress.completed.AddRange(LevelManager.registry.PredefinedLevels.Values
                    .OfType<NightSnowLevelData>()
                    .Select(level => level.LevelNumber)
                    .OrderBy(level => level));
            }
            return EvolutionSaveProfiles.Current.LegacySaves()
                .TrySave(ProgressFile, progress, preservePrevious: cleared);
        }

        private void DifficultyLimit(Board board)
        {
            if (board == null) return;
            if (GameAPP.difficulty < 3 && board.config != null)
            {
                board.config.zombieModifyMax = Mathf.Min(board.config.zombieModifyMax, 1.15f);
            }
            if (LevelNumber >= 16 && board.theMaxWave < 20)
                board.theMaxWave = Mathf.Max(board.theMaxWave, 15);
        }

        private static void FitPlotText(SpriteRenderer sprite, Camera camera)
        {
            if (sprite == null || sprite.sprite == null || camera == null) return;
            Bounds b = sprite.sprite.bounds;
            if (b.size.x <= 0f || b.size.y <= 0f) return;
            float h = camera.orthographicSize * 2f;
            float w = h * camera.aspect;
            float s = Mathf.Min(w / b.size.x, h / b.size.y);
            sprite.transform.localScale = new Vector3(s, s, 1f);
            sprite.transform.localPosition = new Vector3(0f, 0f, camera.nearClipPlane + 1f);
        }

        public override void OnAnimUIOver(Board board)
        {
            if (board == null || Board.Instance != board || !board.isActiveAndEnabled) return;
            base.OnAnimUIOver(board);
            DifficultyLimit(board);
            if (board.theInGameUI != null && GameAPP.canvasUp != null
                && board.theInGameUI.transform is RectTransform hud)
            {
                // The imported lawn layers sort above Default. Keep this board's
                // actual battle controls on the existing projected upper canvas.
                hud.SetParent(GameAPP.canvasUp.transform, false);
                InGameHudControls.Stretch(hud);
            }
            var creator = board.createPlant;
            if (creator != null)
            {
                if (LevelNumber <= 12) creator.SetPlant(1, 2, (int)PlantType.TorchWood, isFreeSet: true);
                else if (LevelNumber <= 15) creator.SetPlant(2, 2, (int)PlantType.Plantern, isFreeSet: true);
            }
            Update(board);
        }

        public override void OnBoardAwake(Board board)
        {
            base.OnBoardAwake(board);
            if (board == null) return;
            board.boardTag.isNight = true;
            foreach (var particles in board.GetComponentsInChildren<ParticleSystemRenderer>(true))
                if (particles.TryGetComponent<UnityEngine.Rendering.SortingGroup>(out var group))
                {
                    // Imported weather used a sorting layer ID absent from this project.
                    // Put the snow over terrain and below the authored ScreenSpaceCamera HUD.
                    group.sortingLayerName = "up";
                    particles.sortingLayerName = "up";
                }
            if (LevelNumber == 10) ShowPlotText(board, "Background/PlotText/NightSnow_lichen");
        }

        protected void ShowPlotText(Board board, string path)
        {
            if (board == null || string.IsNullOrEmpty(path)) return;
            var sprite = Resources.Load<Sprite>(path);
            if (sprite == null) return;
            var go = new GameObject("PlotText");
            go.transform.SetParent(board.transform);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            FitPlotText(sr, Camera.main);
            UnityEngine.Object.Destroy(go, 4f);
        }

        private void SingleUpdate(Board board, int id)
        {
            if (board == null) return;
            SnowMap.QuickSnow();
            if (id % 2 == 1) SnowMap.BigSnow();
        }

        private void Update(Board board)
        {
            if (board == null) return;
            for (int i = 0; i < BirdCount; i++) SingleUpdate(board, i);
        }
    }
}

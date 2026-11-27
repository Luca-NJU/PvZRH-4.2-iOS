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
using Core;
using GameLevel;
using GameLevel.Scene;
using GameLevel.IZ;
using GameLevel.Abyss;
using GameLevel.Tower;
using GameLevel.OnLine;
using GameLevel.EventNodes;
using GameLevel.RogueShooting;
using AdvBuffData;
using UI;
using TaskType = TreasureTask.TaskType;
using Command = MultipleChoiceMenu3.Command;
using Option = MultipleChoiceMenu3.Option;
using ItemGainEffect = TravelRogueManager.ItemGainEffect;
using System.IO;
using System.Text.RegularExpressions;

namespace GameLevel.Tower
{
    public class TowerLevelData : ChallengeLevelData
    {
        private bool customSpawning;
        private List<Corner> corners = new List<Corner>();

        protected override ChallengeLevel Level => (ChallengeLevel)196;
        public override int MaxWave => 100;
        public override string Name => "经典塔防：进化";
        public override SceneType SceneType => (SceneType)44;

        public TowerLevelData() { }

        private void AdjustPosition(Zombie zombie, Board board)
        {
            if (zombie == null || zombie.shadow == null || zombie.theStatus == TypeMgr.AirborneZombieStatus)
                return;

            int row = zombie.theZombieRow;
            int column = Lawnf.GetColumnFromX(zombie.shadow.transform.position.x);
            var entrance = corners.Where(corner => corner.LayoutRow == row)
                .OrderBy(corner => Mathf.Abs(corner.LayoutColumn - column)).FirstOrDefault();
            if (entrance == null && FindNearestDirt(board, column, row, out int pathColumn, out int pathRow))
                entrance = corners.Find(corner => corner.LayoutColumn == pathColumn && corner.LayoutRow == pathRow);
            if (entrance == null) return;

            if (entrance.LayoutRow != row)
            {
                zombie.theZombieRow = entrance.LayoutRow;
                board.createZombie.SetLayer(zombie.theZombieRow, zombie.gameObject);
            }
            zombie.AdjustPosition(zombie.gameObject, entrance.transform.position);
        }

        private void BoardWaveAdd()
        {
            var b = Board.Instance;
            if (b != null)
            {
                int bonus = 250;
                if (TravelMgr.Instance != null && TravelMgr.Instance.HasNormalBuff(AdvBuff.合理投资))
                    bonus += 100;
                b.theSun += bonus;
                if (InGameText.Instance != null)
                    InGameText.Instance.EnableText($"Wave {b.theWave}: +{bonus} Sun", 2f);
            }
        }

        public override bool CustomSpawn(Board board)
        {
            if (board == null || CreateZombie.Instance == null) return false;
            customSpawning = true;
            int wave = Mathf.Max(1, board.theWave);
            int count = Mathf.Clamp(2 + wave / 2, 2, 16);
            for (int i = 0; i < count; i++)
            {
                ZombieType zt = GetZombieType(wave, 5);
                int row = GetRow(zt, wave);
                var unit = CreateZombie.Instance.SetZombie(0, row, (int)zt, 9.9f);
                if (unit != null && unit.TryGetComponent<Zombie>(out var zombie))
                    board.zombieTotalHealth += (int)zombie.theHealth + zombie.theFirstArmorHealth + zombie.theSecondArmorHealth;
            }
            return true;
        }

        private bool FindNearestDirt(Board board, int zCol, int zRow, out int targetCol, out int targetRow)
        {
            targetCol = zCol;
            targetRow = zRow;
            if (board?.gridSystem == null) return false;
            int bestDist = int.MaxValue;
            for (int c = 0; c < board.gridSystem.ColumnCount; c++)
            {
                for (int r = 0; r < board.gridSystem.RowCount; r++)
                {
                    var g = board.gridSystem.GetGrid(c, r);
                    if (g != null && (g.boxType == BoxType.Dirt || g.boxType == BoxType.Dirt_water))
                    {
                        int d = Mathf.Abs(c - zCol) + Mathf.Abs(r - zRow);
                        if (d < bestDist) { bestDist = d; targetCol = c; targetRow = r; }
                    }
                }
            }
            return bestDist < int.MaxValue;
        }

        private Corner GetNextCorner(int theColumn, int theRow)
        {
            if (corners == null || corners.Count == 0) return null;
            for (int i = 0; i < corners.Count - 1; i++)
                if (corners[i].LayoutColumn == theColumn && corners[i].LayoutRow == theRow)
                    return corners[i + 1];
            return corners[0];
        }

        protected virtual int GetRow(ZombieType zombieType, int wave)
        {
            int rows = Board.Instance != null && Board.Instance.roadNum > 0 ? Board.Instance.roadNum : 5;
            return UnityEngine.Random.Range(0, rows);
        }

        public ZombieType GetZombieType(int wave, int waveToAdd = 5)
        {
            int[][] pools =
            {
                new[] { 0, 2, 4 },
                new[] { 0, 2, 4, 3, 5 },
                new[] { 2, 4, 8, 9, 10 },
                new[] { 4, 8, 9, 16, 17, 19 },
                new[] { 16, 17, 19, 24, 28, 32 },
                new[] { 24, 28, 32, 33, 35, 36 },
                new[] { 33, 35, 36, 39, 40, 45 },
                new[] { 39, 40, 45, 66, 75, 109 },
                new[] { 109, 112, 113, 119, 201, 204 },
                new[] { 201, 204, 210, 212, 218, 224 }
            };
            int idx = Mathf.Clamp((wave - 1) / Mathf.Max(1, waveToAdd), 0, pools.Length - 1);
            var p = pools[idx];
            return (ZombieType)p[UnityEngine.Random.Range(0, p.Length)];
        }

        public override void OnAnimUIOver(Board board)
        {
            base.OnAnimUIOver(board);
            var cam = Camera.main;
            if (cam != null)
            {
                cam.transform.position = new Vector3(11f, -5f, -200f);
                if (cam.orthographic) cam.orthographicSize = 12f;
            }
        }

        public override void OnBoardAwake(Board board)
        {
            base.OnBoardAwake(board);
            if (board == null) return;
            board.boardTag.isTowerDefence = true;
            board.boardTag.disableMower = true;
        }

        public override void OnBoardStart(Board board)
        {
            base.OnBoardStart(board);
            if (board == null) return;
            SetGirdType(board);
            SetDirt(board);
            ReInitZombies();
            EventManager.RemoveListener(GameEvent.OnZombieSpawn, OnZombieSpawn);
            EventManager.AddListener_obj(GameEvent.OnZombieSpawn, OnZombieSpawn, board);
            EventManager.RemoveListener(GameEvent.BoardWaveAdd, BoardWaveAdd);
            EventManager.AddListener(GameEvent.BoardWaveAdd, BoardWaveAdd, board);
        }

        private void OnZombieSpawn(object obj)
        {
            if (obj is Zombie zombie && zombie != null && !zombie.isMindControlled
                && zombie.board != null && zombie.board == Board.Instance)
                AdjustPosition(zombie, zombie.board);
        }

        private void ReInitZombies()
        {
            var types = TowerData.GetZombieTypes(GameAPP.theBoardLevel);
            if (types == null || types.Count == 0) return;
            InitZombieList.zombieTypeList = new int[64];
            for (int i = 0; i < types.Count && i < InitZombieList.zombieTypeList.Length; i++)
                InitZombieList.zombieTypeList[i] = (int)types[i];
            int waves = MaxWave > 0 ? MaxWave : TowerData.GetWave(GameAPP.theBoardLevel);
            int rows = Board.Instance != null && Board.Instance.roadNum > 0 ? Board.Instance.roadNum : 5;
            for (int w = 0; w <= waves && w < InitZombieList.zombieList.GetLength(1); w++)
            {
                for (int s = 0; s < rows && s < InitZombieList.zombieList.GetLength(0); s++)
                {
                    InitZombieList.zombieList[s, w] = (int)GetZombieType(w);
                }
            }
        }

        private void SetDirt(Board board)
        {
            if (board?.gridSystem == null) return;
            corners.Clear();
            for (int c = 0; c < board.gridSystem.ColumnCount; c++)
            {
                for (int r = 0; r < board.gridSystem.RowCount; r++)
                {
                    var g = board.gridSystem.GetGrid(c, r);
                    if (g == null) continue;
                    if (g.boxType == BoxType.Dirt || g.boxType == BoxType.Dirt_water)
                    {
                        var cornerObj = new GameObject($"Corner_{c}_{r}");
                        cornerObj.transform.SetParent(board.transform, false);
                        cornerObj.transform.position = new Vector3(Lawnf.GetBoxXFromColumn(c), Lawnf.GetBoxYFromRow(r), 0f);
                        var corner = cornerObj.AddComponent<Corner>();
                        corner.LayoutColumn = c;
                        corner.LayoutRow = r;
                        corners.Add(corner);
                    }
                }
            }
        }

        protected virtual void SetGirdType(Board board)
        {
            var bgRoot = board?.transform.Find("Background") ?? board?.transform;
            if (bgRoot == null || board.gridSystem == null) return;
            var tilemaps = bgRoot.GetComponentsInChildren<Tilemap>(true);
            foreach (var tm in tilemaps)
            {
                if (tm == null) continue;
                bool isWater = tm.name.IndexOf("water", StringComparison.OrdinalIgnoreCase) >= 0;
                for (int c = 0; c < board.gridSystem.ColumnCount; c++)
                {
                    for (int r = 0; r < board.gridSystem.RowCount; r++)
                    {
                        Vector3 pos = new Vector3(Lawnf.GetBoxXFromColumn(c), Lawnf.GetBoxYFromRow(r) + 0.5f, 0f);
                        if (tm.GetTile(tm.WorldToCell(pos)) != null)
                        {
                            var g = board.gridSystem.GetGrid(c, r);
                            if (g != null) g.boxType = isWater ? BoxType.Water : BoxType.Dirt;
                        }
                    }
                }
            }
        }
    }
}

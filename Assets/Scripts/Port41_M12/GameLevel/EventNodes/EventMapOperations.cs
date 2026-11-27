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

namespace GameLevel.EventNodes
{
    internal static class EventMapOperations
    {
        private static float _lastChangeTime = -10f;
        public static int Family(SceneType scene)
        {
            int s = (int)scene;
            if (s == 0 || s == 1 || s == 6 || s == 7 || s == 8 || s == 41) return 1; // grass
            if (s == 2 || s == 3 || s == 9 || s == 21 || s == 22 || s == 24) return 2; // pool
            if (s == 4 || s == 10 || s == 12 || s == 13 || s == 23 || s == 33 || s == 34) return 3; // roof
            if (s == 18 || s == 20 || s == 26 || s == 32 || s == 40) return 4; // snow
            return s;
        }
        public static bool TryChange(Board board, SceneType target, out string reason)
        {
            reason = string.Empty;
            if (board == null)
            {
                reason = "尚未进入战场";
                return false;
            }
            if (Time.unscaledTime - _lastChangeTime < 1f)
            {
                reason = "切图间隔至少1秒";
                return false;
            }
            if (Family(board.sceneType) != Family(target))
            {
                reason = "战斗中只支持同地形昼夜地图互换；改变水陆、坡度或行数请在关卡地图设置中完成";
                return false;
            }
            _lastChangeTime = Time.unscaledTime;
            board.ChangeMap((int)target);
            board.sceneType = target;
            return true;
        }
    }
}

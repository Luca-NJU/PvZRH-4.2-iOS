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
    public class TreasureFateLevel : TreasureExpeditionLevel
    {
        protected override ChallengeLevel Level => ChallengeLevel.Treasure_fate;
        public override int MaxWave => 100;
        public override string Name => "神秘：命运";
        public override SceneType SceneType => TreasureData.levelSceneType;
        public override List<ZombieType> SpawnZombies => TreasureData.GetZombieType();

        public TreasureFateLevel() { }

        private void GetBuffs(Board board)
        {
            if (TravelMgr.Instance == null) return;
            var advs = Enum.GetValues(typeof(AdvBuff));
            if (advs.Length > 0) TravelMgr.Instance.GetNormalBuff((AdvBuff)advs.GetValue(UnityEngine.Random.Range(0, advs.Length)));
            InGameText.Instance?.ShowText("命运词条已激活", 5f, -400f);
        }

        public override void OnBoardAwake(Board board)
        {
            base.OnBoardAwake(board);
            if (board == null) return;
            board.boardTag.isTreasure = true;
            if (board.config != null) board.config.startTip = "在剩余时间结束前撤离";
            TravelMgr.Instance?.GetDebuff(1006);
        }

        public override void OnBoardStart(Board board)
        {
            base.OnBoardStart(board);
            if (board == null || !board.TryGetComponent<TreasureManager>(out var manager)) return;
            EventManager.AddListener(GameEvent.BoardWaveAdd, () =>
            {
                if (Board.Instance == board && !board.droppedAwardOrOver && manager != null && !manager.Settled)
                    GetBuffs(board);
            }, board);
        }
    }
}

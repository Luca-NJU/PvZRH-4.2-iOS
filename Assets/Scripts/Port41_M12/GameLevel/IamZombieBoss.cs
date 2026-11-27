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
    public class IamZombieBoss : ChallengeLevelData
    {
        protected override ChallengeLevel Level => (ChallengeLevel)185;
        public override int MaxWave => 20;
        public override string Name => "我是僵？王";
        public override SceneType SceneType => (SceneType)7;
        public override List<ZombieType> SpawnZombies => new List<ZombieType>
        {
            (ZombieType)73, (ZombieType)2, (ZombieType)16, (ZombieType)30, (ZombieType)0, (ZombieType)4,
            (ZombieType)15, (ZombieType)74, (ZombieType)9, (ZombieType)8, (ZombieType)5
        };

        public IamZombieBoss()
        {
        }

        public override void OnBoardAwake(Board board)
        {
            base.OnBoardAwake(board);
            if (board == null) return;
            board.cardCountLimit = CardCount;
            board.boardTag.imZombieBoss = true;
            board.boardTag.disableSelectCard = true;
            board.timeUntilNextWave = 30f;
            if (board.config != null)
            {
                board.config.startTip = "种植僵尸后，火红莲会持续为你生产僵尸";
            }
        }

        public override void OnBoardStart(Board board)
        {
            base.OnBoardStart(board);
            if (InGameUI.Instance == null || InGameUI.Instance.Cards == null) return;
            foreach (var card in InGameUI.Instance.Cards)
            {
                if (card == null) continue;
                switch (card.theSeedType)
                {
                    case 0:
                    case 1:
                        card.fullCD = card.CD = 15f;
                        card.theSeedCost = 75;
                        break;
                    case 2:
                        card.fullCD = card.CD = 20f;
                        card.theSeedCost = 250;
                        break;
                    case 3:
                        card.fullCD = card.CD = 20f;
                        card.theSeedCost = 150;
                        break;
                    case 4:
                        card.fullCD = card.CD = 50f;
                        card.theSeedCost = 150;
                        break;
                    case 5:
                        card.fullCD = card.CD = 10f;
                        card.theSeedCost = 75;
                        break;
                    case 1098:
                    case 1099:
                        card.fullCD = card.CD = 50f;
                        card.theSeedCost = 400;
                        break;
                    case 1100:
                        card.fullCD = card.CD = 70f;
                        card.theSeedCost = 500;
                        break;
                    case 1101:
                        card.fullCD = card.CD = 30f;
                        card.theSeedCost = 300;
                        break;
                }
            }
        }
    }
}

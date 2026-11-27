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
    public class VectorVsZombie : ChallengeLevelData
    {
        protected override ChallengeLevel Level => (ChallengeLevel)186;
        public override int MaxWave => 10;
        public override string Name => "僵尸分拣大挑战";
        public override SceneType SceneType => (SceneType)29;
        public override List<ZombieType> SpawnZombies => new List<ZombieType>
        {
            (ZombieType)0, (ZombieType)3, (ZombieType)9, (ZombieType)210, (ZombieType)30
        };

        public VectorVsZombie() { }

        private Board initializedBoard;

        private void GameLogic(Board board)
        {
            if (board == null || Board.Instance != board || initializedBoard == board) return;
            initializedBoard = board;
            EventManager.AddListener_obj(GameEvent.OnZombieSpawn, obj =>
            {
                if (Board.Instance == board && !board.droppedAwardOrOver && obj is Zombie zombie
                    && zombie != null && zombie.board == board && board.TryGetComponent<Mouse>(out var mouse))
                    mouse.MoveZombie(zombie, 9.9f, zombie.theZombieRow, true);
            }, board);
            if (board.TryGetComponent<CreatePlant>(out var creator))
                for (int row = 0; row < board.roadNum; row++)
                    creator.SetPlant(0, row, (int)PlantType.VectorPlant, isFreeSet: true);
        }

        public override void OnAnimUIOver(Board board)
        {
            base.OnAnimUIOver(board);
            if (board == null) return;
            GameLogic(board);
            InGameText.Instance?.ShowText("僵尸分拣大挑战：引导僵尸走向对应路线", 5f, -400f);
            Time.timeScale = GameAPP.gameSpeed;
        }

        public override void OnBoardAwake(Board board)
        {
            base.OnBoardAwake(board);
            if (board == null) return;
            board.boardTag.disableSelectCard = true;
            board.fallSun = false;
        }

        public override void OnBoardStart(Board board)
        {
            base.OnBoardStart(board);
            if (board != null) board.theSun = 3;
            GameLogic(board);
        }

        public override void ReinforcePlant(Plant plant)
        {
            base.ReinforcePlant(plant);
            if (plant != null)
            {
                plant.thePlantMaxHealth = 25;
                plant.thePlantHealth = 25;
            }
        }
    }
}

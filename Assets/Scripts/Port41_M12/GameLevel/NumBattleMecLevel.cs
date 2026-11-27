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

using AdvBuffData;

namespace GameLevel
{
    public class NumBattleMecLevel : ChallengeLevelData
    {
        private readonly List<SavePlantData> savePlantDatas = new List<SavePlantData>();
        private int saveWave;

        protected override ChallengeLevel Level => (ChallengeLevel)183;
        public override int MaxWave => 40;
        public override string Name => "数值大战机制1";
        public override SceneType SceneType => (SceneType)2;
        public override List<ZombieType> SpawnZombies
        {
            get
            {
                var board = Board.Instance;
                int wave = board != null ? board.theWave : 0;
                int tier = board == null ? 1 : wave == 0 ? 10 : wave / 10 + 1;
                var zombies = new List<ZombieType>
                {
                    (ZombieType)28, (ZombieType)75, (ZombieType)17, (ZombieType)72, (ZombieType)64, (ZombieType)40,
                    (ZombieType)66, (ZombieType)62, (ZombieType)63, (ZombieType)70, (ZombieType)27
                };
                if (tier >= 2)
                {
                    zombies.AddRange(new ZombieType[]
                    {
                        (ZombieType)49, (ZombieType)50, (ZombieType)29, (ZombieType)26, (ZombieType)73, (ZombieType)129, (ZombieType)62
                    });
                }
                if (tier >= 3)
                {
                    zombies.AddRange(new ZombieType[]
                    {
                        (ZombieType)203, (ZombieType)207, (ZombieType)241, (ZombieType)326, (ZombieType)309, (ZombieType)320,
                        (ZombieType)229, (ZombieType)228, (ZombieType)219, (ZombieType)223, (ZombieType)221, (ZombieType)224
                    });
                }
                return zombies;
            }
        }

        public NumBattleMecLevel() { }

        public override bool GameOver(Board board)
        {
            if (board == null) return true;
            new Random_规则之力().OnSelect(board);
            foreach (var p in Lawnf.GetAllPlants(board)) p?.Die();
            foreach (var sp in savePlantDatas) sp?.SetPlant();
            board.theWave = saveWave;
            InGameText.Instance?.ShowText("有僵尸进家了，但是邪恶猫瓜将你回溯到上一个记录点\n但可能没收了一些东西", 3f, -400f);
            TravelMgr.Instance?.GetDebuff(29);
            return false;
        }

        public override void OnBoardAwake(Board board)
        {
            base.OnBoardAwake(board);
            if (board == null) return;
            board.cardCountLimit = CardCount;
            if (board.config != null)
            {
                board.config.applyRandomData = true;
                board.config.plantModifyMin = 40f;
                board.config.plantModifyMax = 40f;
                board.config.plantSpeedMin = 4f;
                board.config.plantSpeedMax = 4f;
                board.config.plantSpeedAvg = 4f;
                board.newZombieWaveCountDown = board.config.firstWaveArrivedTimer = 30f;
                board.config.startTip = "本关卡无法融合究极植物，但植物的数值大幅提高\n不要害怕死亡！";
            }
            if (TravelMgr.Instance != null)
            {
                foreach (int b in new[] { 9, 1011, 1006, 1003, 1004, 1005, 1001, 1002 })
                    TravelMgr.Instance.GetNormalBuff(b);
            }
        }

        public override void OnBoardStart(Board board)
        {
            base.OnBoardStart(board);
            savePlantDatas.Clear();
            saveWave = 0;
            if (SeedLibrary.Instance != null)
            {
                SeedLibrary.Instance.CreateNewTypeofCards("SuperCards", new List<PlantType>
                {
                    (PlantType)1098, (PlantType)1099, (PlantType)1164, (PlantType)1186, (PlantType)1115
                }, null, true, "超级植物");
                SeedLibrary.Instance.CreateNewTypeofCards("CountermeasureCards", new List<PlantType>
                {
                    (PlantType)1179, (PlantType)255, (PlantType)1040, (PlantType)1002, (PlantType)1242, (PlantType)1214, (PlantType)1332
                }, null, true, "对策植物");
            }
            EventManager.AddListener(GameEvent.BoardWaveAdd, SavePlants, board);
        }

        public override void ReinforceZombie(Zombie zombie)
        {
            base.ReinforceZombie(zombie);
            if (zombie != null && !TypeMgr.UltimateZombie(zombie.theZombieType))
                Lawnf.SetZombieHealth(zombie, 5f);
        }

        private void SavePlants()
        {
            savePlantDatas.Clear();
            var board = Board.Instance;
            if (board == null) return;
            saveWave = board.theWave;
            foreach (var p in Lawnf.GetAllPlants(board))
                if (p != null) savePlantDatas.Add(new SavePlantData(p));
        }
    }
}

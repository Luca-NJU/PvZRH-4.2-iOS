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
using RhythmLevelData = RhythmGame.RhythmLevelData;
using EvolutionConfig = PlantEvolution.PlantEvolutionConfigLoader.EvolutionConfig;
using RouteConfig = PlantEvolution.PlantEvolutionConfigLoader.RouteConfig;
using StageConfig = PlantEvolution.PlantEvolutionConfigLoader.StageConfig;
using NumberField = GameLevel.EventNodes.EventDataEditorWindow.NumberField;
using AlmanacDataLoader = AlmanacData.AlmanacDataLoader;
using GameLevel;
using GameLevel.Scene;
using GameLevel.IZ;
using GameLevel.EventNodes;
using GameLevel.OnLine;
using GameLevel.Abyss;
using GameLevel.RogueShooting;
using Core.RightMenu;
using RhythmGame;
using RhythmGameEditor;
using ZenGarden;
using OpenBLive.Runtime;
using AutoChess;
using UI;
using ButtonState = MainMenu.ButtonState;
using Product = HoverGardenPanel.Product;
using TaskType = TreasureTask.TaskType;
using ItemGainEffect = TravelRogueManager.ItemGainEffect;

public class RandomPlaceCard : SpecialCard
{
    public bool plant;

    public RandomPlaceCard()
    {
    }
                    public override void ClickedEvent()
    {
        if (!TryActivate()) return;
        var board = Board.Instance;
        int cost = Mathf.Max(0, theSeedCost);
        if (board == null || board.theSun < cost)
        {
            GameAPP.PlaySound(29);
            return;
        }
        board.UseSun(cost);
        int row = UnityEngine.Random.Range(0, Mathf.Max(1, board.roadNum));
        int col = UnityEngine.Random.Range(0, Mathf.Max(1, board.columnNum));
        if (plant && board.createPlant != null)
            board.createPlant.SetPlant(col, row, UnityEngine.Random.Range(0, 12), isFreeSet: true);
        else if (!plant && CreateZombie.Instance != null)
            CreateZombie.Instance.SetZombie(0, row, UnityEngine.Random.Range(0, 8));
        GameAPP.PlaySound(26);
    }
}

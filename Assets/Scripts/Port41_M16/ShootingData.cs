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

public static class ShootingData
{
    public static readonly List<List<PlantType>> UpgradeRoute_8;
    private static readonly Dictionary<PlantType, int> UpgradeCost_8;
    public static readonly List<List<PlantType>> UpgradeRoute_7;
    private static readonly Dictionary<PlantType, int> UpgradeCost_7;
    public static readonly List<List<PlantType>> UpgradeRoute_6;
    private static readonly Dictionary<PlantType, int> UpgradeCost_6;
    public static readonly List<List<PlantType>> UpgradeRoute_Chess;
    private static readonly Dictionary<PlantType, int> UpgradeCost_Chess;

                    private static void ChangeCardSprite(PlantType theSeedType, CardUI card)
    {
        if (card == null) return;
        card.ChangeCardSprite(theSeedType);
        card.thePlantType = theSeedType;
        if (card.transform is RectTransform rt)
        {
            rt.localScale = Vector3.one;
        }
        card.gameObject.SetActive(true);
    }
    public static void ChangeCost(PlantType theSeedType, CardUI card)
    {
        if (card == null) return;
        if (UpgradeCost_8 != null && UpgradeCost_8.TryGetValue(theSeedType, out var c8)) card.theSeedCost = c8;
        else if (UpgradeCost_Chess != null && UpgradeCost_Chess.TryGetValue(theSeedType, out var cc)) card.theSeedCost = cc;
    }
    public static bool Chess(CardUI card)
    {
        if (card == null) return false;
        TurnPlantsToNewPlants(card, (PlantType)card.theSeedType, (PlantType)card.theSeedType);
        return true;
    }
    public static List<PlantType> GetPlants(ChallengeLevel level)
    {
        switch (level)
        {
            case ChallengeLevel.Shooting6:
                return new List<PlantType> { (PlantType)32, (PlantType)15, (PlantType)25, (PlantType)3, (PlantType)0 };
            case ChallengeLevel.Shooting7:
                return new List<PlantType> { (PlantType)28, (PlantType)1, (PlantType)5 };
            case ChallengeLevel.Shooting8:
                return new List<PlantType> { (PlantType)28, (PlantType)26, (PlantType)17, (PlantType)32, (PlantType)2 };
            default:
                return new List<PlantType>();
        }
    }
    private static void ResurrectionPlant(CardUI card)
    {
        if (card == null || Board.Instance == null) return;
        TurnPlantsToNewPlants(card, (PlantType)card.theSeedType, (PlantType)card.theSeedType);
        Board.Instance.UseSun(100f);
    }
    public static bool Shooting6(CardUI card)
    {
        if (card == null) return false;
        ResurrectionPlant(card);
        return true;
    }
    public static bool Shooting7(CardUI card)
    {
        if (card == null) return false;
        ResurrectionPlant(card);
        return true;
    }
    public static bool Shooting8(CardUI card)
    {
        if (card == null) return false;
        ResurrectionPlant(card);
        return true;
    }
    private static List<Plant> TurnPlantsToNewPlants(CardUI card, PlantType newType, PlantType nextType)
    {
        var result = new List<Plant>();
        if (card == null || Board.Instance == null || Board.Instance.createPlant == null) return result;
        int curId = card.theSeedType;
        var list = Lawnf.GetAllPlants(Board.Instance);
        for (int i = 0; i < list.Count; i++)
        {
            var old = list[i];
            if (old == null || old.thePlantType != curId) continue;
            int col = old.thePlantColumn, row = old.thePlantRow;
            var chess = old.GetComponent<Chess>();
            old.Die();
            var go = Board.Instance.createPlant.SetPlant(col, row, (int)newType, isFreeSet: true);
            if (go != null && go.TryGetComponent<Plant>(out var np))
            {
                if (chess != null)
                {
                    if (!go.TryGetComponent<Chess>(out var nc))
                        nc = go.AddComponent<Chess>();
                    nc.CopyChessData(chess);
                }
                result.Add(np);
            }
        }
        card.theSeedType = (int)nextType;
        ChangeCardSprite(nextType, card);
        ChangeCost(nextType, card);
        return result;
    }
}

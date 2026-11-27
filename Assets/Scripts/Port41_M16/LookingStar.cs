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

public class LookingStar : MonoBehaviour
{
    public struct PreStar
    {
    public int theColumn;
    public int theRow;
    public PlantType thePlantType;
    public GameObject preview;
    
    }

    public LookingStar Instance;
    public readonly List<PreStar> preStars = new List<PreStar>();
    public ChallengeLevel level;
    private Board board;
    private bool over;

    public LookingStar()
    {
    }
    private void Awake()
    {
        if (board == null) board = Board.Instance;
    }
    private bool CheckPlant(int theColumn, int theRow, PlantType thePlantType)
    {
        foreach (var p in Lawnf.Get1x1Plants(theColumn, theRow))
            if (p != null && p.thePlantType == (int)thePlantType) return true;
        return false;
    }
    private void SetPlantPreview(int theColumn, int theRow, PlantType thePlantType)
    {
        var pv = GameAPP.prePlantPrefab[(int)thePlantType] ?? GameAPP.plantPrefab[(int)thePlantType];
        GameObject go = pv != null ? Instantiate(pv, new Vector3(Lawnf.GetBoxXFromColumn(theColumn), Lawnf.GetBoxYFromRow(theRow), 0f), Quaternion.identity, transform) : new GameObject($"StarPreview_{thePlantType}");
        preStars.Add(new PreStar { theColumn = theColumn, theRow = theRow, thePlantType = thePlantType, preview = go });
    }
    private void Start()
    {
        if (board == null) board = Board.Instance;
    }
}

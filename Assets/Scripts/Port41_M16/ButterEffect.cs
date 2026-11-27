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

public class ButterEffect : ZombieEffect
{
    public bool showButter;
    public float duration;
    public GameObject butter;

    public override EffectType EffectType => EffectType.Butter;
    public override bool HardControl => true;

    public ButterEffect(Zombie zombie, float duration, float value)
    {
    }
    public override void OnRemove()
    {
        base.OnRemove();
    }
                    public override void OnStart()
    {
        if (zombie == null || zombie.theStatus == 1) return;
        zombie.theSpeed = Mathf.Min(zombie.theSpeed, 0.2f);
        if (butter != null && showButter)
        {
            butter.SetActive(true);
            butter.transform.position = zombie.transform.position + new Vector3(0f, 0.9f, 0f);
        }
        GameAPP.PlaySound(40);
    }
    public override void OnUpdate()
    {
        if (zombie == null || zombie.theStatus == 1 || GameAPP.theGameStatus != 0) return;
        zombie.theSpeed = Mathf.Max(0.15f, zombie.theSpeed * 0.995f);
    }
}

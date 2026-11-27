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

public class SquashKelp : Tanglekelp
{
    public SquashKelp()
    {
    }
    private void AnimSquash()
    {
        if (Board.Instance != null && GameAPP.theGameStatus == 0)
        {
            var target = Lawnf.GetNearestZombie(transform.position, -1, 1.0f);
            if (target != null) target.TakeDamage(0, 237);
        }
    }
    protected virtual void GrabPrepare()
    {
        if (anim != null)
        {
            foreach (var p in anim.parameters)
            {
                if (p.name == "down") { anim.SetTrigger("down"); break; }
            }
        }
        StartCoroutine(Moving());
    }
                    protected virtual IEnumerator Moving()
    {
        if (TargetZombie != null && TargetZombie.theStatus != 1)
        {
            Vector3 start = transform.position;
            Vector3 dest = TargetZombie.transform.position;
            float t = 0f;
            while (t < 0.25f)
            {
                t += Time.deltaTime;
                transform.position = Vector3.Lerp(start, dest, Mathf.Clamp01(t / 0.25f));
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(0.25f);
        }
        AnimSquash();
    }
}

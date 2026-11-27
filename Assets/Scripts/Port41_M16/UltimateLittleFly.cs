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

public class UltimateLittleFly : LittleFly
{
    private LayerMask layerMask;
    public bool small;

    public UltimateLittleFly()
    {
    }
    protected override void AnimShoot()
    {
        Vector3 origin = shoot != null ? shoot.transform.position : transform.position;
        if (target != null && CheckZombie(target))
        {
            AttackZombie(target);
            GameAPP.PlaySound(30);
            return;
        }
        var hits = Physics2D.RaycastAll(origin, transform.right, 5f, layerMask);
        foreach (var h in hits)
        {
            if (h.collider != null && h.collider.TryGetComponent<Zombie>(out var z) && CheckZombie(z))
                AttackZombie(z);
        }
    }
    private void AttackZombie(Zombie zombie)
    {
        if (!CheckZombie(zombie)) return;
        int damage = parentPlant != null ? parentPlant.attackDamage : 200;
        if (Lawnf.TravelUltimate(25)) damage *= 3;
        zombie.TakeSourcedDamage(DamageType.NormalAll, damage, fromType);
        zombie.ModifyArmor(ArmorBonus.UlimatePumpkin, -200f);
    }
    protected override void Awake()
    {
        base.Awake();
        layerMask = LayerMask.GetMask("Zombie");
    }
    protected bool CheckZombie(Zombie zombie)
    {
        return zombie != null && zombie.theStatus != 1 && !zombie.isMindControlled;
    }
    private Zombie GetFlyingZombie()
    {
        Zombie best = null;
        float bestDist = float.MaxValue;
        foreach (var z in Lawnf.GetAllZombies(Board.Instance))
        {
            if (!CheckZombie(z) || !TypeMgr.IsAirborneZombie(z)) continue;
            float d = (z.transform.position - transform.position).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = z; }
        }
        return best;
    }
    protected override Zombie GetZombie()
    {
        var flying = GetFlyingZombie();
        if (flying != null) return flying;
        Zombie best = null;
        float bestDist = float.MaxValue;
        foreach (var z in Lawnf.GetAllZombies(Board.Instance))
        {
            if (!CheckZombie(z)) continue;
            float d = (z.transform.position - transform.position).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = z; }
        }
        return best ?? base.GetZombie();
    }
    protected override void Update()
    {
        if (GameAPP.theGameStatus != 0) return;

        if (target != null)
        {
            if (target.TryGetComponent<Collider2D>(out var col) && CheckZombie(target))
            {
                FollowingTarget(new Vector3(col.bounds.center.x - col.bounds.extents.y, col.bounds.center.y, 0f));
                if (shoot != null)
                    shoot.transform.SetPositionAndRotation(new Vector3(transform.position.x, transform.position.y - 0.15f, 0f), Quaternion.identity);
                if (onTarget) ShootUpdate();
                return;
            }
            target = null;
        }

        target = GetZombie();
        onTarget = false;
        if (target == null && parentPlant != null)
        {
            float guardX = parentPlant.thePlantColumn * 1.35f - 1.5f;
            if (transform.position.x > guardX)
            {
                Vector3 anchor = parentPlant.shadow != null ? parentPlant.shadow.transform.position : parentPlant.transform.position;
                Vector3 dest = new Vector3(anchor.x + positionOffset - 0.5f, anchor.y + 0.85f, transform.position.z);
                float spd = moveSpeed > 0f ? moveSpeed : 5f;
                float rotSpd = rotationSpeed > 0f ? rotationSpeed : 6f;
                Vector3 nextPos = Vector3.MoveTowards(transform.position, dest, spd * Time.deltaTime);
                Quaternion nextRot = Quaternion.Slerp(transform.rotation, Quaternion.identity, rotSpd * Time.deltaTime);
                transform.SetPositionAndRotation(nextPos, nextRot);
            }
        }
        if (shoot != null)
            shoot.transform.SetPositionAndRotation(new Vector3(transform.position.x, transform.position.y - 0.15f, 0f), Quaternion.identity);
        if (onTarget) ShootUpdate();
    }
}

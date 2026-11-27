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

public class UltimateTorch : SquashTorch
{
    private readonly List<ValueTuple<float, float>> cherryBoosts = new List<ValueTuple<float, float>>();

    protected virtual Dictionary<BulletType, ValueTuple<int, int, BulletType, int>> TorchDic { get; set; }

    public UltimateTorch()
    {
    }
    protected virtual void AttributeEvent()
    {
        if (Board.Instance != null && GameAPP.theGameStatus == 0)
        {
            var target = Lawnf.GetNearestZombie(transform.position, -1, 0.7f);
            if (target != null) target.TakeDamage(0, 235);
        }
        CreateParticle.SetParticle(1, transform.position, Mathf.Clamp(2, 0, 5));
        GameAPP.PlaySound(1);
    }
    protected override void Awake()
    {
        base.Awake();
    }
    protected virtual void DieEvent(DieReason reason = 0)
    {
        if (Board.Instance != null) new BoardAction(Board.Instance).CreateFireLine(2, 1800);
    }
    private float GetCherryBoost()
    {
        float sum = 1f;
        if (cherryBoosts != null)
            foreach (var b in cherryBoosts) sum += b.Item1;
        return sum;
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null || !collision.TryGetComponent<Bullet>(out var b)) return;
        if (b.isZombieBullet || b.torchWood == gameObject || b.theBulletRow != thePlantRow) return;
        b.torchWood = gameObject;
        int dmg = Mathf.RoundToInt(Mathf.Max(20, b.theBulletDamage) * 2f * GetCherryBoost());
        if (board != null) board.boardAction.FirePeas(b, this, dmg, (int)BulletType.FirePea_red);
        if (cherryBoosts != null) cherryBoosts.Add((0.1f, Time.time + 5f));
    }
    protected virtual void OnUpdate()
    {
        if (cherryBoosts != null)
        {
            float now = Time.time;
            for (int i = cherryBoosts.Count - 1; i >= 0; i--)
                if (now >= cherryBoosts[i].Item2) cherryBoosts.RemoveAt(i);
        }
        if (board == null || GameAPP.theGameStatus != 0) return;
        var nz = Lawnf.GetNearestZombie(transform.position, thePlantRow, 8f);
        if (nz != null && thePlantHealth < thePlantMaxHealth) Recover(1);
    }
    protected virtual bool SummonPlant(int dmg = 300)
    {
        if (board == null) return false;
        board.boardAction.CreateFireLine(thePlantRow, Mathf.Max(300, dmg));
        CreateParticle.SetParticle((int)ParticleType.Fire, transform.position, thePlantRow);
        return true;
    }
}

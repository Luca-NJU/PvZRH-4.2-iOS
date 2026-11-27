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

public class ZombieBattleManager : MonoBehaviour
{
    public static ZombieBattleManager Instance;
    public Zombie controlledZombie;
    private Vector2Int zombieBox;
    public int maxHealth;
    private bool lose;
    private float timer;

    public ZombieBattleManager()
    {
    }
    private void Awake()
    {
        Instance = this;
        zombieBox = new Vector2Int(7, 2);
        if (maxHealth <= 0) maxHealth = 500;
    }
    private Vector2 GetZombiePosition()
    {
        if (Mouse.Instance != null)
            return new Vector2(Mouse.Instance.GetBoxXFromColumn(zombieBox.x), Mouse.Instance.GetLandY(Mouse.Instance.GetBoxXFromColumn(zombieBox.x), zombieBox.y));
        return transform.position;
    }
                    public void InitZombie()
    {
        if (CreateZombie.Instance == null) return;
        Vector2 pos = GetZombiePosition();
        var go = CreateZombie.Instance.SetZombieWithMindControl(zombieBox.x, zombieBox.y, 0, pos.x, false);
        if (go != null && go.TryGetComponent<Zombie>(out var z))
        {
            controlledZombie = z;
            z.theMaxHealth = Mathf.Max(z.theMaxHealth, maxHealth);
            z.theHealth = z.theMaxHealth;
            z.transform.position = pos;
            z.AdjustPosition();
        }
    }
    private void MoveBox(int theColumn, int theRow)
    {
        zombieBox = new Vector2Int(Mathf.Clamp(theColumn, 0, 9), Mathf.Clamp(theRow, 0, 4));
        if (controlledZombie != null)
        {
            controlledZombie.theZombieRow = zombieBox.y;
            controlledZombie.transform.position = GetZombiePosition();
            controlledZombie.AdjustPosition();
            UnitVisualEffectBridge.GetOrAdd(controlledZombie.gameObject).SetSortingLayerAndOrder($"zombie{zombieBox.y}", 0);
        }
    }
                    public void SelectZombie(Zombie zombie)
    {
        if (zombie == null || CreateZombie.Instance == null) return;
        Vector3 pos = zombie.transform.position;
        var go = CreateZombie.Instance.SetZombieWithMindControl(Lawnf.GetColumnFromX(pos.x), zombie.theZombieRow, (int)zombie.theZombieType, pos.x, true);
        CreateParticle.SetParticle(2, pos, Mathf.Clamp(zombie.theZombieRow, 0, 5));
        if (go != null && go.TryGetComponent<Zombie>(out var z))
            controlledZombie = z;
        GameAPP.PlaySound(19);
    }
    private void Start()
    {
        InitZombie();
    }
    private void Update()
    {
        if (GameAPP.theGameStatus != 0) return;
        if (controlledZombie == null || controlledZombie.theStatus == 1)
        {
            if (!lose)
            {
                lose = true;
                timer = 10f;
                InGameText.Instance?.ShowText("你失去了你的僵尸，将在10秒后复活", 3f);
            }
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                lose = false;
                InitZombie();
                InGameText.Instance?.ShowText("你的僵尸复活了！", 3f);
            }
            return;
        }
        if (GameAPP.GetKeyDown(KeyCode.W)) MoveBox(zombieBox.x, zombieBox.y - 1);
        else if (GameAPP.GetKeyDown(KeyCode.S)) MoveBox(zombieBox.x, zombieBox.y + 1);
        else if (GameAPP.GetKeyDown(KeyCode.A)) MoveBox(zombieBox.x - 1, zombieBox.y);
        else if (GameAPP.GetKeyDown(KeyCode.D)) MoveBox(zombieBox.x + 1, zombieBox.y);
    }
}

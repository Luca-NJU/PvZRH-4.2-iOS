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

public class PlayerShootingData
{
    public static List<PlayerWeaponType> UnlockedWeapons;
    public static int arrivedLevel;
    public static readonly Dictionary<PlayerWeaponBuff, ValueTuple<PlayerWeaponType, Action<PlayerWeapon>>> buffActions;
    public static readonly Dictionary<PlayerWeaponBuff, string> BuffData;
    public static readonly Dictionary<PlayerWeaponType, string> EvolutionDescription;
    public static readonly Dictionary<PlayerWeaponType, ValueTuple<int, float, float>> WeaponDataDic;
    public static readonly Dictionary<PlayerWeaponType, PlantType> WeaponPlantPairs;
    public static readonly Dictionary<PlayerWeaponType, PlayerWeaponBuff[]> _weaponBuffsMap;
    public static readonly Dictionary<PlayerBuff, ValueTuple<string, int>> PlayerDescription;

    static PlayerShootingData()
    {
        arrivedLevel = 1;
        UnlockedWeapons = new List<PlayerWeaponType>
        {
            PlayerWeaponType.Pea, PlayerWeaponType.Puff, PlayerWeaponType.Star,
            PlayerWeaponType.Fume, PlayerWeaponType.Laser
        };
        buffActions = new Dictionary<PlayerWeaponBuff, ValueTuple<PlayerWeaponType, Action<PlayerWeapon>>>
        {
            { PlayerWeaponBuff.Pea_damage, (PlayerWeaponType.Pea, weapon => weapon.damageAdder += 0.3f) },
            { PlayerWeaponBuff.Pea_shootSpeed, (PlayerWeaponType.Pea, weapon => weapon.shootSpeed += 0.3f) },
            { PlayerWeaponBuff.Puff_shootSpeed, (PlayerWeaponType.Puff, weapon => weapon.shootSpeed += 0.3f) },
            { PlayerWeaponBuff.Star_count, (PlayerWeaponType.Star, weapon => weapon.shootCount += 2) },
            { PlayerWeaponBuff.Fume_damage, (PlayerWeaponType.Fume, weapon => weapon.damageAdder += 0.3f) },
            { PlayerWeaponBuff.Laser_damage, (PlayerWeaponType.Laser, weapon => weapon.damageAdder += 0.3f) },
        };
        BuffData = new Dictionary<PlayerWeaponBuff, string>
        {
            { PlayerWeaponBuff.Pea_damage, "豌豆武器伤害+30%" },
            { PlayerWeaponBuff.Pea_shootSpeed, "豌豆武器射速+30%" },
            { PlayerWeaponBuff.Star_count, "杨桃散射数量+2" },
            { PlayerWeaponBuff.Fume_damage, "喷菇伤害+30%" },
            { PlayerWeaponBuff.Puff_shootSpeed, "小喷菇武器射速+30%" },
            { PlayerWeaponBuff.Laser_damage, "激光伤害+30%" },
        };
        EvolutionDescription = new Dictionary<PlayerWeaponType, string>
        {
            { PlayerWeaponType.Pea, "连发加特林豌豆" },
            { PlayerWeaponType.Star, "全向磁暴杨桃" },
            { PlayerWeaponType.Fume, "穿甲幽灵喷射" },
            { PlayerWeaponType.Laser, "超能聚变射线" },
        };
        WeaponDataDic = new Dictionary<PlayerWeaponType, ValueTuple<int, float, float>>
        {
            { PlayerWeaponType.Pea, (40, 0.25f, 1.2f) },
            { PlayerWeaponType.Puff, (25, 0.16f, 0.9f) },
            { PlayerWeaponType.Star, (35, 0.28f, 1.1f) },
            { PlayerWeaponType.Fume, (55, 0.35f, 1.3f) },
            { PlayerWeaponType.Laser, (110, 0.45f, 1.6f) },
        };
        WeaponPlantPairs = new Dictionary<PlayerWeaponType, PlantType>
        {
            { PlayerWeaponType.Pea, PlantType.Peashooter },
            { PlayerWeaponType.Puff, PlantType.SmallPuff },
            { PlayerWeaponType.Star, PlantType.StarFruit },
            { PlayerWeaponType.Fume, PlantType.FumeShroom },
            { PlayerWeaponType.Laser, PlantType.DoomShroom },
        };
        _weaponBuffsMap = new Dictionary<PlayerWeaponType, PlayerWeaponBuff[]>
        {
            { PlayerWeaponType.Pea, new[] { PlayerWeaponBuff.Pea_damage, PlayerWeaponBuff.Pea_shootSpeed } },
            { PlayerWeaponType.Star, new[] { PlayerWeaponBuff.Star_count } },
            { PlayerWeaponType.Fume, new[] { PlayerWeaponBuff.Fume_damage } },
            { PlayerWeaponType.Puff, new[] { PlayerWeaponBuff.Puff_shootSpeed } },
            { PlayerWeaponType.Laser, new[] { PlayerWeaponBuff.Laser_damage } },
        };
        PlayerDescription = new Dictionary<PlayerBuff, ValueTuple<string, int>>();
    }
    public static int GetWave(int level)
    {
        switch (level)
        {
            case 2: return 100;
            case 3: return 150;
            case 4: return 200;
            case 5: return 1000;
            default: return 50;
        }
    }
}

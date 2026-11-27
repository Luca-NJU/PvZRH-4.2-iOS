using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using SortingGroup = UnityEngine.Rendering.SortingGroup;
using PlantType = MixData.PlantType;
using BulletType = CreateBullet.BulletType;
using BoardTag = Board.BoardTag;
using Core;
using GameLevel;
using GameLevel.Scene;
using GameLevel.IZ;
using GameLevel.Abyss;
using GameLevel.Tower;
using GameLevel.EventNodes;
using GameLevel.RogueShooting;
using AdvBuffData;
using UI;

public class PVPRandomManager : MonoBehaviour
{
    public static PVPRandomManager Instance;
    public Board board;
    public float sun;
    public List<TextMeshPro> texts = new List<TextMeshPro>();
    private readonly List<Vector2Int> playerPlantGrids = new List<Vector2Int>();
    private readonly List<Vector2Int> playerZombieGrids = new List<Vector2Int>();
    private readonly List<Vector2Int> aiPlantGrids = new List<Vector2Int>();
    private readonly List<Vector2Int> aiZombieGrids = new List<Vector2Int>();
    public int p1Health = 10;
    public int p2Health = 10;
    private float speed = 1f;
    private float timer;
    private float timerUntilStart;
    private float pendingSun;

    private bool InActivePlay => isActiveAndEnabled && board != null && board == Board.Instance && !board.over
        && GameAPP.theGameStatus == (int)GameAPP.GameStatus.InGame;

    private void Awake()
    {
        if (board == null) board = GetComponentInParent<Board>();
    }

    private void OnEnable() => Instance = this;

    private void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        if (board == null) board = Board.Instance;
        p1Health = 10;
        p2Health = 10;
        playerPlantGrids.Clear();
        playerZombieGrids.Clear();
        aiPlantGrids.Clear();
        aiZombieGrids.Clear();
        int rows = board != null ? Mathf.Max(1, board.roadNum) : 6;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c <= 4; c++)
            {
                if (r < 3) { playerPlantGrids.Add(new Vector2Int(c, r)); aiZombieGrids.Add(new Vector2Int(8 - c, r)); }
                else { aiPlantGrids.Add(new Vector2Int(c, r)); playerZombieGrids.Add(new Vector2Int(8 - c, r)); }
            }
        }
        GameAPP.ChangeMusic(MusicType.UltimateBattle);
        InGameText.Instance?.ShowText("PVP随机模式开始", 3f, false);
    }

    private void Update()
    {
        if (!InActivePlay) return;
        for (int i = 0; i < texts.Count; i++)
        {
            if (texts[i] != null)
                texts[i].text = $"{p1Health} : {p2Health}";
        }
        float dt = Time.deltaTime * speed;
        timer += dt;
        timerUntilStart += dt;
        sun += dt * 25f;
        AccruePlayerSun(dt * 25f);
        if (timer >= 4f)
        {
            timer = 0f;
            AISetPlant();
            AISetZombie();
        }
        if (timerUntilStart >= 180f)
        {
            timerUntilStart = 0f;
            InGameText.Instance?.TimeOver();
        }
    }

    private void AccruePlayerSun(float amount)
    {
        // Board.GetSun rounds each credit. Keep fractional income until it reaches a whole sun.
        float rate = board.sunEfficiency > 0f ? board.sunEfficiency : 1f;
        if (board.boardTag.lessSun) rate *= 0.5f;
        pendingSun += amount * rate;
        int credit = Mathf.FloorToInt(pendingSun);
        if (credit <= 0) return;
        pendingSun -= credit;
        board.GetSun(credit / rate, false);
    }

    private void AISetPlant()
    {
        if (board == null || CreatePlant.Instance == null || aiPlantGrids.Count == 0) return;
        var avail = new List<Vector2Int>(aiPlantGrids);
        for (int i = avail.Count - 1; i >= 0; i--)
        {
            var plants = Lawnf.Get1x1Plants(avail[i].x, avail[i].y);
            if (plants != null && plants.Count > 0 && Lawnf.IsUltiPlant(plants[0].thePlantType))
                avail.RemoveAt(i);
        }
        if (avail.Count == 0) return;
        var pos = avail.GetRandom();
        var pool = GameAPP.resourcesManager != null ? GameAPP.resourcesManager.allPlants : null;
        if (pool == null || pool.Count == 0) return;
        var pick = pool.GetRandom();
        CreatePlant.Instance.SetPlant(pos.x, pos.y, (int)pick, isFreeSet: true);
    }

    private void AISetZombie()
    {
        if (board == null || aiZombieGrids.Count == 0) return;
        var pos = aiZombieGrids.GetRandom();
        if (CreateZombie.Instance != null)
            CreateZombie.Instance.SetZombie(pos.x, pos.y, UnityEngine.Random.Range(0, 6), 0f, false);
    }

    public bool PlayerSetPlant()
    {
        if (!InActivePlay || CreatePlant.Instance == null || playerPlantGrids.Count == 0) return false;
        var avail = new List<Vector2Int>(playerPlantGrids);
        for (int i = avail.Count - 1; i >= 0; i--)
        {
            var plants = Lawnf.Get1x1Plants(avail[i].x, avail[i].y);
            if (plants != null && plants.Count > 0 && Lawnf.IsUltiPlant(plants[0].thePlantType))
                avail.RemoveAt(i);
        }
        if (avail.Count == 0) return false;
        var pos = avail.GetRandom();
        var pool = GameAPP.resourcesManager != null ? GameAPP.resourcesManager.allPlants : null;
        if (pool == null || pool.Count == 0) return false;
        var pick = pool.GetRandom();
        return CreatePlant.Instance.SetPlant(pos.x, pos.y, (int)pick, isFreeSet: true) != null;
    }

    public void PlayerSetZombie()
    {
        if (!InActivePlay || playerZombieGrids.Count == 0) return;
        var pos = playerZombieGrids.GetRandom();
        if (CreateZombie.Instance != null)
            CreateZombie.Instance.SetZombie(pos.x, pos.y, UnityEngine.Random.Range(0, 6), 0f, false);
    }

    private void DamagePlayer1()
    {
        if (board == null) return;
        p1Health--;
        if (p1Health <= 0)
        {
            UIMgr.EnterLoseMenu("");
            return;
        }
        for (int r = 0; r < Math.Min(3, board.roadNum); r++)
            board.boardAction?.CreateFireLine(r, 1000000, true, false, true);
    }

    private void DamagePlayer2()
    {
        if (board == null) return;
        p2Health--;
        if (p2Health <= 0 && !board.droppedAwardOrOver)
        {
            board.droppedAwardOrOver = true;
            Lawnf.SetAward(board, Vector2.zero, true);
            return;
        }
        for (int r = 3; r < board.roadNum; r++)
            board.boardAction?.CreateFireLine(r, 1000000, true, false, true);
    }

    public void ZombieEnterHouse(Zombie zombie)
    {
        if (!InActivePlay || zombie == null || zombie.board != board) return;
        if (zombie.theZombieRow >= 3)
        {
            sun += 500f;
            board.theWave++;
            DamagePlayer2();
        }
        else
        {
            board.GetSun(500f, true);
            DamagePlayer1();
        }
    }
}

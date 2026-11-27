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
using Core;
using GameLevel;
using GameLevel.Scene;
using GameLevel.IZ;
using GameLevel.Abyss;
using GameLevel.Tower;
using GameLevel.OnLine;
using GameLevel.EventNodes;
using GameLevel.RogueShooting;
using AdvBuffData;
using UI;
using TaskType = TreasureTask.TaskType;
using Command = MultipleChoiceMenu3.Command;
using Option = MultipleChoiceMenu3.Option;
using ItemGainEffect = TravelRogueManager.ItemGainEffect;
using System.IO;
using System.Text.RegularExpressions;

public class IZManager : MonoBehaviour
{
    public class AICard
    {
    public PlantType thePlantType;
    public int cost;
    public float cd;
    public float fullcd;
    public bool Avaliable => cd <= 0f && Board.Instance != null && Board.Instance.theSun > cost;
    
    public AICard() { }
    
    
    public void Update()
    {
        if (cd > 0f)
        {
            cd -= Time.deltaTime;
            if (cd < 0f) cd = 0f;
        }
    }
    
    public bool Use(int theColumn, int theRow)
    {
        int c = Mathf.Max(0, theColumn);
        var b = Board.Instance;
        if (b == null || CreatePlant.Instance == null) return false;
        var go = CreatePlant.Instance.SetPlant(c, theRow, (int)thePlantType);
        if (go != null)
        {
            cd = fullcd;
            b.UseSun(cost);
            return true;
        }
        return false;
    }
    
    }

    public Board board;
    public List<AICard> cards = new List<AICard>();
    public int sunCount;
    public int[] damageLevel;
    public int[] dangerLevel;
    public int[] subLevel;
    public Zombie[] leftestZombie;
    public int minValue;
    public int targetRow;
    private float timer;
    private readonly List<PlantType> avaliablePlants = new List<PlantType>();

    public IZManager()
    {
    }
    private void ActionUpdate()
    {
        var b = board != null ? board : Board.Instance;
        if (b == null || cards == null) return;
        for (int i = 0; i < cards.Count; i++)
        {
            var card = cards[i];
            if (card == null || !card.Avaliable || card.cost > b.theSun) continue;
            int pid = (int)card.thePlantType;
            if (pid == 1 || pid == 1008)
            {
                if (sunCount <= 10)
                {
                    for (int r = 0; r < Mathf.Max(1, b.roadNum); r++)
                    {
                        if (card.Use(0, r)) break;
                    }
                }
            }
            else if (leftestZombie != null && targetRow >= 0 && targetRow < leftestZombie.Length && leftestZombie[targetRow] != null)
            {
                int col = Lawnf.GetColumnFromX(leftestZombie[targetRow].transform.position.x);
                card.Use(Mathf.Clamp(col - 2, 1, 8), targetRow);
            }
        }
    }
    private void Awake()
    {
        if (board == null) board = Board.Instance;
    }
    private void CardUpdate()
    {
        if (GameAPP.theGameStatus != 0) return;
        timer += Time.deltaTime;
    }
    private void InitCards()
    {
        if (cards == null) cards = new List<AICard>();
        cards.Clear();
        foreach (var pt in avaliablePlants)
        {
            var pd = PlantDataManager.GetPlantData((int)pt);
            cards.Add(new AICard
            {
                thePlantType = pt,
                cost = pd.cardPrice > 0f ? Mathf.RoundToInt(pd.cardPrice) : 100,
                fullcd = pd.coolDownTime > 0f ? pd.coolDownTime : 7.5f,
                cd = 0f,
            });
        }
    }
    public void InitZombieCard()
    {
        if (InitBoard.Instance == null) return;
        var c1 = InitBoard.Instance.CreateCard((ZombieType)0, true);
        if (c1 != null) c1.theZombieCost = 50;
        var c2 = InitBoard.Instance.CreateCard((ZombieType)2, true);
        if (c2 != null) c2.theZombieCost = 75;
        var c3 = InitBoard.Instance.CreateCard((ZombieType)4, true);
        if (c3 != null) c3.theZombieCost = 100;
    }
    private void ObservalUpdate()
    {
        var b = board != null ? board : Board.Instance;
        if (b == null) return;
        int rows = Mathf.Max(1, b.roadNum);
        sunCount = 0;
        damageLevel = new int[rows];
        dangerLevel = new int[rows];
        subLevel = new int[rows];
        leftestZombie = new Zombie[rows];
        var plants = Lawnf.GetAllPlants(b);
        for (int i = 0; i < plants.Count; i++)
        {
            var p = plants[i];
            if (p == null) continue;
            int r = Mathf.Clamp(p.thePlantRow, 0, rows - 1);
            int pid = (int)p.thePlantType;
            if (pid == 1 || pid == 1008) sunCount += pid == 1 ? 1 : 2;
            if (pid == 0) damageLevel[r] += 1;
            else if (pid == 1001) damageLevel[r] += 2;
            else if (pid == 1008) damageLevel[r] += 4;
            else if (pid == 1017) damageLevel[r] += 8;
            else if (pid == 1090) damageLevel[r] += 3;
            else if (pid == 1108) damageLevel[r] += 6;
        }
        if (b.zombieArray != null)
        {
            for (int i = 0; i < b.zombieArray.Count; i++)
            {
                var zGo = b.zombieArray[i];
                var z = zGo != null ? zGo.GetComponent<Zombie>() : null;
                if (z == null || z.theStatus == 1 || z.isMindControlled) continue;
                int r = Mathf.Clamp(z.theZombieRow, 0, rows - 1);
                dangerLevel[r] += InitZombieList.GetPoint((ZombieType)z.theZombieType);
                if (leftestZombie[r] == null || z.transform.position.x < leftestZombie[r].transform.position.x)
                    leftestZombie[r] = z;
            }
        }
        for (int r = 0; r < rows; r++)
            subLevel[r] = damageLevel[r] - dangerLevel[r];
        minValue = subLevel.Min();
        targetRow = Array.IndexOf(subLevel, minValue);
    }
    private void Start()
    {
        if (board == null) board = Board.Instance;
    }
    private void Update()
    {
        CardUpdate();
        ObservalUpdate();
    }
}

using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class Lunar : MonoBehaviour
{
    private static readonly List<ZombieType> RedSummonZombies = new List<ZombieType> { (ZombieType)203, (ZombieType)204, (ZombieType)225, (ZombieType)36, (ZombieType)209 };
    private float summonTimer;
    private float timer;
    private Board board;
    public bool red;
    public float lifeTimer;

    public static void Init()
    {
        var b = Board.Instance;
        if (b == null) return;
        var existing = UnityEngine.Object.FindFirstObjectByType<Lunar>();
        if (existing != null)
        {
            existing.lifeTimer = Lawnf.TravelAdvanced(2010) ? 30f : 15f;
            return;
        }
        var go = new GameObject("Lunar");
        go.transform.SetParent(b.transform, false);
        var lunar = go.AddComponent<Lunar>();
        lunar.board = b;
        lunar.lifeTimer = Lawnf.TravelAdvanced(2010) ? 30f : 15f;
    }

    private void Awake()
    {
        board = Board.Instance;
        if (lifeTimer <= 0f) lifeTimer = Lawnf.TravelAdvanced(2010) ? 30f : 15f;
        if (transform.childCount > 0) transform.GetChild(0).gameObject.SetActive(red);
        float px = Mouse.Instance != null ? Mouse.Instance.GetBoxXFromColumn(4) : 0f;
        float py = Mouse.Instance != null ? Mouse.Instance.GetBoxYFromRow(2) : 0f;
        if (transform.position == Vector3.zero) transform.position = new Vector3(px, py, 0f);
    }

    private void Update()
    {
        if (GameAPP.theGameStatus != 0) return;
        if (board == null) board = Board.Instance;
        if (board == null) return;
        if (red)
        {
            RecoverUpdate();
            SummonUpdate();
        }
        LiveUpdate();
    }

    private void LiveUpdate()
    {
        if (Lawnf.GetPlantCount(board) <= 0)
        {
            Destroy(gameObject);
            return;
        }
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f) Destroy(gameObject);
    }

    private void RecoverUpdate()
    {
        timer += Time.deltaTime;
        if (timer < 1f) return;
        timer = 0f;
        float rate = Lawnf.TravelUltimate(12) ? 0.05f : 0.02f;
        foreach (var p in Lawnf.GetAllPlants(board))
        {
            if (p != null && p.thePlantHealth > 0)
                p.Recover(Mathf.Max(5, Mathf.RoundToInt(p.thePlantMaxHealth * rate)));
        }
    }

    private void SummonUpdate()
    {
        summonTimer += Time.deltaTime;
        if (summonTimer < 3f) return;
        summonTimer = 0f;
        if (CreateZombie.Instance == null || board == null) return;
        var free = GetFreeBoxes().ToList();
        if (free.Count == 0) return;
        var cell = free[UnityEngine.Random.Range(0, free.Count)];
        var zt = RedSummonZombies[UnityEngine.Random.Range(0, RedSummonZombies.Count)];
        float x = Mouse.Instance != null ? Mouse.Instance.GetBoxXFromColumn(cell.x) : Lawnf.GetBoxXFromColumn(cell.x);
        var go = CreateZombie.Instance.SetZombieWithMindControl(0, cell.y, (int)zt, x, false);
        if (go != null)
        {
            CreateParticle.SetParticle((int)ParticleType.MindControl, go.transform.position, cell.y);
            if (go.TryGetComponent<Zombie>(out var z)) Lawnf.SetZombieHealth(z, 1.5f);
        }
    }

    private HashSet<Vector2Int> GetFreeBoxes()
    {
        var set = new HashSet<Vector2Int>();
        var b = board != null ? board : Board.Instance;
        if (b == null) return set;
        var gs = GridSystem.GetOrCreate(b);
        if (gs != null)
        {
            foreach (var g in gs)
                if (g != null && g.plants.Count == 0 && g.graveNum == 0 && g.pitNum == 0)
                    set.Add(new Vector2Int(g.theColumn, g.theRow));
        }
        return set;
    }
}







using System.Collections.Generic;
using UnityEngine;

public class UltimateStarBlover : StarBlover
{
    private readonly HashSet<int> starTypes = new HashSet<int>();

    public float accTimer;

    protected float _portAttackTimer;

    protected override void Awake()
    {
        base.Awake();
        Transform sh = transform.Find("Shoot");
        if (sh == null) sh = transform.Find("shoot");
        if (sh == null && transform.Find("Shadow") == null)
        {
            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
        }
    }

    protected override void Start()
    {
        base.Start();
        EvolutionFogSystem.ClearFogTemporarily(30f);
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        if (thePlantAttackInterval > 0f || true)
        {
            float interval = thePlantAttackInterval > 0f ? thePlantAttackInterval : 1.5f;
            _portAttackTimer += Time.deltaTime;
            if (_portAttackTimer >= interval)
            {
                _portAttackTimer = 0f;
                if (FindNearestZombieInRange(14f, true) != null)
                {
                    { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 49, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } }
                }
            }
        }
    }

    protected void ProducePortResource()
    {
        if (CreateCoin.Instance != null)
        {
            CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position);
        }
    }

    protected GameObject FirePortBullet(int altOffsetY = 0)
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 49, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 49, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override void AnimBlow() { EvolutionFogSystem.ClearFogTemporarily(30f); }
    public virtual void OnStarReleased()
    {
        Recover(25);
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
    }
    protected virtual void SetAccelerateTime()
    {
        maxBullets = Lawnf.TravelUltimate(21) ? 100 : 40;
        GridSystem gs = board != null ? board.EnsureGridSystem() : null;
        if (gs != null)
        {
            var g = gs.GetGrid(thePlantColumn, thePlantRow);
            if (g != null && g.plants != null)
            {
                foreach (var p in g.plants)
                {
                    if (p != null && p.thePlantType == 1089) maxBullets += 20;
                }
            }
        }
    }

    protected void DoPortExplosion(float radius = 2.5f)
    {
        if (board == null) return;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && z.theStatus != 1 && Vector2.Distance(z.transform.position, transform.position) <= radius)
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
        }
    }

    protected virtual void AddDamage(Bullet_star star)
    {
        if (star == null || GameAPP.theGameStatus != 0) return;
        starTypes.Clear();
        float mult = Lawnf.TravelUltimate(21) ? 2.0f : 1.5f;
        if (starBullets != null)
        {
            foreach (var sb in starBullets)
            {
                if (sb != null && sb.IsCapturedBy(this)) starTypes.Add(sb.theBulletType);
            }
        }
        accTimer = 1.5f;
        star.theBulletDamage = Mathf.Max(1, Lawnf.Multiply(star.theBulletDamage, mult + starTypes.Count * 0.1f));
    }
}


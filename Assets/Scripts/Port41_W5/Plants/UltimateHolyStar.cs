using System.Collections.Generic;
using UnityEngine;

public class UltimateHolyStar : StarFruit
{
    public GameObject starWeapon;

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
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        Vector2[] dirs = new Vector2[] { Vector2.right, new Vector2(0.707f, 0.707f), Vector2.up, new Vector2(-0.707f, 0.707f), new Vector2(0.707f, -0.707f) };
        GameObject first = null;
        foreach (var d in dirs)
        {
            var g = Port41BulletHelper.SpawnDirectionalBullet(pos.x, pos.y, thePlantRow, d, 49, dmg, 7.5f, false);
            if (first == null) first = g;
        }
        GameObject go = first;
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    protected override int GetBulletType() => 49;

    public override GameObject AnimShoot()
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 100);
        GameObject first = null;
        for (int i = 0; i < 5; i++)
        {
            float ang = i * 72f;
            Vector2 dir = new Vector2(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad));
            var go = Port41BulletHelper.SpawnDirectionalBullet(transform.position.x, transform.position.y + 0.35f, thePlantRow, dir, 49, dmg, 8f, false);
            if (first == null) first = go;
        }
        return first;
    }

    public virtual void AnimExplode()
    {
        if (board == null) return;
        ParticleManager.Instance?.SetParticle(11, transform.position, Mathf.Clamp(thePlantRow, 0, 11));
        GameAPP.PlaySound(40, 0.5f, 1f);
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 600);
        foreach (var col in Physics2D.OverlapCircleAll(transform.position, 3.2f, zombieLayer))
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && Lawnf.InLandStatus(z))
                z.TakeDamage(0, dmg);
        }
    }
    public virtual void AttributeEvent()
    {
        var a = anim; if (a != null) a.Play("skill");
    }
    public void HitAward(Vector2 pos)
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        if (GameAPP.theGameStatus != 0 || CreateBullet.Instance == null) return;
        Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 49, 0, attackDamage);
    }
    public virtual void HitAward()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        HitAward(transform.position);
    }
    public virtual void OnFixedUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        var hitZ = FindNearestZombieInRange(1.0f, true);
        if (hitZ != null) hitZ.TakeDamage(0, Mathf.Max(10, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40) / 10));
    }
    public virtual bool Shootable()
    {
        return Lawnf.GetNearestZombie(transform.position, -1, 14f) != null;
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
}

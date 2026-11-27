using System.Collections.Generic;
using UnityEngine;

public class MelonScaredy : Melonpult
{
    public float SpeedPerShot;
    public float MaxSpeedBonus;
    public Transform Melon;
    public float FullChargeTime;
    public int MaxChargeDamage;
    public float flightTime = 1.1f;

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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        Zombie tz = FindNearestZombieInRange(14f, false) ?? FindNearestZombieInRange(16f, true);
        GameObject targetGo = tz != null ? tz.gameObject : null;
        GameObject go = Port41BulletHelper.SpawnLobbedBullet(pos.x, pos.y, thePlantRow, targetGo, 34, dmg, 1.8f, 0.75f);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    protected override int GetBulletType() => 34;

    public override GameObject AnimShoot()
    {
        Bullet b = Shoot1();
        return b != null ? b.gameObject : null;
    }

    public virtual void AnimReleaseCharge()
    {
        var a = anim; if (a != null) a.SetTrigger("chargedshoot");
    }
    public virtual bool HasNearZombie()
    {
        Collider2D[] cols = Physics2D.OverlapBoxAll(transform.position, new Vector2(3.5f, 2.2f), 0f, zombieLayer);
        foreach (var c in cols)
        {
            if (c != null && c.TryGetComponent<Zombie>(out var z) && z.theStatus != 1 && !z.isMindControlled)
                return true;
        }
        return false;
    }
    protected virtual void OnFixedUpdate()
    {
        if (!this.IsPlantActive() || GameAPP.theGameStatus != 0) return;
        if (HasNearZombie()) this.ModifySpeed(0, -0.3f, false);
        else this.ModifySpeed(0, SpeedPerShot, false);
    }
    private Zombie SearchChargedTarget()
    {
        Zombie best = null;
        float bestDist = float.MaxValue;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z == null || z.theStatus == 1 || z.isMindControlled || !Thrower.ThrowSearchZombie(z)) continue;
            float d = Vector2.Distance(z.transform.position, transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                best = z;
            }
        }
        return best;
    }
    public virtual Bullet Shoot1()
    {
        Zombie tz = SearchChargedTarget();
        if (tz == null || !this.IsPlantActive()) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, Mathf.Max(80, MaxChargeDamage));
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, Melon != null ? Melon : transform.Find("Shoot"), new Vector3(0.4f, 0.4f, 0f));
        GameObject go = Port41BulletHelper.SpawnLobbedBullet(origin.x, origin.y, thePlantRow, tz.gameObject, GetBulletType(), dmg, 1.8f, flightTime);
        this.ModifySpeed(0, Mathf.Min(MaxSpeedBonus, SpeedPerShot), true);
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return go != null ? go.GetComponent<Bullet>() : null;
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

    protected override void PlantShootUpdate()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        var tz = SearchChargedTarget();
        if (tz != null && this.IsPlantActive())
        {
        base.PlantShootUpdate();
        }
    }
}

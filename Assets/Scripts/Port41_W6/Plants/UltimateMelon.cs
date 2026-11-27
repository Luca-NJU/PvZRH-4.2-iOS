using System.Collections.Generic;
using UnityEngine;

public class UltimateMelon : SuperMelon
{
    public bool skin;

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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 120);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        Zombie tz = FindNearestZombieInRange(14f, false) ?? FindNearestZombieInRange(16f, true);
        GameObject targetGo = tz != null ? tz.gameObject : null;
        GameObject go = Port41BulletHelper.SpawnLobbedBullet(pos.x, pos.y, thePlantRow, targetGo, GetBulletType(), dmg, 1.8f, 0.75f);
        ConfigureProjectile(go);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    protected override int GetBulletType() => skin ? 252 : 72;

    public override GameObject AnimShoot() => Shoot1()?.gameObject;

    public virtual void ExtraShoot()
    {
        Zombie tz = ThrowerSearchZombie();
        if (tz == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 280);
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, transform.Find("Shoot"), new Vector3(0.4f, 0.4f, 0f));
        for (int i = 0; i < 2; i++)
        {
            var shot = Port41BulletHelper.SpawnLobbedBullet(origin.x, origin.y, thePlantRow,
                tz.gameObject, GetBulletType(), dmg, 2.0f, flightTime);
            ConfigureProjectile(shot);
        }
    }
    public virtual void OnCreate()
    {
        PotEffects.CabbagePotEffect(this);
    }
    public virtual void OnMove()
    {
        PotEffects.CabbagePotEffect(this);
    }
    public virtual bool OnStarUp()
    {
        ExtraShoot();
        return true;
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

    protected override void UniqueEffect(Bullet bullet)
    {
        base.UniqueEffect(bullet);
        if (starUp && bullet is Bullet_ultimateMelon melon && (melon.theBulletType == 72 || melon.theBulletType == 252))
            melon.MarkRaised();
        if (Lawnf.TravelUltimate(12) || Random.Range(0, 100) < 35) ExtraShoot();
    }

    private void ConfigureProjectile(GameObject shot)
    {
        if (shot == null || !shot.TryGetComponent<Bullet>(out var bullet)) return;

        bullet.parentPlant = gameObject;
        bullet.fromType = (MixData.PlantType)thePlantType;
        if (bullet is Bullet_ultimateMelon melon && (melon.theBulletType == 72 || melon.theBulletType == 252))
        {
            melon.p = this.GetExtraState().butterP;
            if (starUp) melon.MarkRaised();
        }
    }
}

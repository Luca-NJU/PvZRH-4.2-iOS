using System.Collections.Generic;
using UnityEngine;

public class FireSniper : SniperPea
{
    private int usedCount;

    public FirePoint pointPrefab;
    public int restPointCount;
    public FirePoint main;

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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 2, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 2, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot() => FirePortBullet();

    public virtual void AddWallCount(int count)
    {
        this.AddShootingLevel(count);
        if (main != null)
        {
            main.Die();
            main = null;
        }
        usedCount = 0;
    }

    public virtual void AddWallCount()
    {
        AddWallCount(1);
    }

    public virtual void AttackZombie()
    {
        var tz = FindNearestZombieInRange(4f, false);
        if (tz != null) tz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
    }
    public virtual void DieEventMustExecute()
    {
        DoPortExplosion(2.0f);
    }
    public virtual void OnClicked()
    {
        FirePortBullet();
        var a = anim; if (a != null) a.SetTrigger("shoot");
    }
    public virtual void SetTargetByMouse()
    {
        FirePortBullet();
        var a = anim; if (a != null) a.SetTrigger("shoot");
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

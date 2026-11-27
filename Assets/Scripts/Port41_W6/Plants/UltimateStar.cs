using System.Collections.Generic;
using UnityEngine;

public class UltimateStar : StarFruit
{
    public Transform star3;
    public GameObject star3Prefab;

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
        float atkCd = Lawnf.TravelUltimate(20) ? 0.5f : 1.0f;
        if (thePlantAttackInterval > atkCd) thePlantAttackInterval = atkCd;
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 30);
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        GameObject first = null;
        for (int i = 0; i < 5; i++)
        {
            float ang = i * 72f;
            Vector2 dir = new Vector2(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad));
            var go = Port41BulletHelper.SpawnDirectionalBullet(transform.position.x, transform.position.y + 0.35f, thePlantRow, dir, 49, dmg, 7f, false);
            if (first == null) first = go;
        }
        return first;
    }

    public virtual void AnimStarUpShoot()
    {
        if (board == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 100);
        for (int i = 0; i < 8; i++)
        {
            float ang = i * 45f;
            Vector2 dir = new Vector2(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad));
            Port41BulletHelper.SpawnDirectionalBullet(transform.position.x, transform.position.y + 0.35f, thePlantRow, dir, 49, dmg, 8.5f, false);
        }
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
    }

    public virtual void OnStarUp()
    {
        var a = anim; if (a != null) a.SetTrigger("starup");
    }
    public virtual void SetIFVStars()
    {
        if (board != null && CreateBullet.Instance != null)
        {
            var bGo = CreateBullet.Instance.SetBullet(transform.position.x + 0.4f, transform.position.y + 0.3f, thePlantRow, 30, 0);
            if (bGo != null && bGo.TryGetComponent<Bullet>(out var b)) b.theBulletDamage = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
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

    public virtual int GetBulletDamage()
    {
        float dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        int ultLvl = Lawnf.TravelUltimateLevel(20);
        if (ultLvl > 0) dmg *= (1.0f + ultLvl * 0.05f) * 3.0f;
        if (Lawnf.TravelAdvanced(28))
        {
            int stars = Lawnf.GetPlantCount(thePlantType, board);
            dmg += Lawnf.MultiplyPercent(Mathf.RoundToInt(dmg), stars * 0.5f);
        }
        if (board != null && board.theSun >= 25)
        {
            board.UseSun(5f);
        }
        return Mathf.Max(1, Mathf.RoundToInt(dmg));
    }

    protected override GameObject SearchZombie()
    {
        if (board == null) return null;
        var z = Lawnf.GetNearestZombie(transform.position, -1, 14f);
        return z != null ? z.gameObject : null;
    }

    public new GameObject Shoot1()
    {
        if (board == null) return null;
        var go = AnimShoot();
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return go;
    }
}

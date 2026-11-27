using System.Collections.Generic;
using UnityEngine;

public class SuperGatlingFume : PeaFume
{
    private bool super;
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot()
    {
        Bullet b = Shoot2();
        return b != null ? b.gameObject : null;
    }

    public virtual void AddDamage()
    {
        if (board == null) return;
        int baseDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 60);
        int bonusDmg = Lawnf.TravelUltimate(51) ? Lawnf.MultiplyPercent(baseDmg, 150) : Lawnf.MultiplyPercent(baseDmg, 120);
        Vector3 pos = transform.position + new Vector3(0.45f, 0.35f, 0f);
        for (int i = 0; i < 3; i++)
        {
            float ang = Random.Range(-18f, 18f);
            float spd = Random.Range(5f, 8f);
            SuperShoot(ang, spd, pos.x + Random.Range(-0.1f, 0.2f), pos.y + Random.Range(-0.15f, 0.15f), BulletMoveWay.Free, bonusDmg);
        }
    }
    public virtual void AnimShoot2() { { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 9, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } } }
    public virtual Bullet Shoot2()
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 55);
        Transform sTr = shoot2 != null ? shoot2 : (shoot != null ? shoot : transform);
        Vector3 pos = sTr.position;
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        if (super) AddDamage();
        return go != null ? go.GetComponent<Bullet>() : null;
    }
    private void SuperShoot(float angle, float speed, float x, float y, BulletMoveWay mw, int dmg)
    {
        if (board == null) return;
        float rad = angle * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        GameObject go = Port41BulletHelper.SpawnDirectionalBullet(x, y, thePlantRow, dir, 9, dmg, speed, false);
        if (go != null && go.TryGetComponent<Bullet>(out var b))
        {
            b.transform.Rotate(0f, 0f, angle);
            b.theBulletDamage = dmg;
            b.theMovingWay = (int)mw;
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

    public new void StartShooting()
    {
        base.StartShooting();
        super = Lawnf.TravelUltimate(50) && Random.Range(0, 100) < 35;
        if (anim != null) anim.SetBool("shoot", true);
    }
}

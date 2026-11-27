using System.Collections.Generic;
using UnityEngine;

public class SwordStarfruit : StarFruit
{
    private const int SwordBulletId = 51;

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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 200);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        Vector2[] dirs = new Vector2[] { Vector2.right, new Vector2(0.707f, 0.707f), Vector2.up, new Vector2(-0.707f, 0.707f), new Vector2(0.707f, -0.707f) };
        GameObject first = null;
        foreach (var d in dirs)
        {
            var g = Port41BulletHelper.SpawnDirectionalBullet(pos.x, pos.y, thePlantRow, d, 30, dmg, 7.5f, false);
            if (first == null) first = g;
        }
        GameObject go = first;
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    protected override int GetBulletType() => SwordBulletId;

    public override GameObject AnimShoot()
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform sTr = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 pos = sTr != null ? sTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, GetBulletType(), 0, dmg);
        if (go != null && go.TryGetComponent<Bullet>(out var shot))
            shot.fromType = (MixData.PlantType)thePlantType;
        GameAPP.PlaySound(57, 0.5f, 1f);
        return go;
    }

    public virtual void AnimAttack()
    {
        if (board == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        foreach (var col in Physics2D.OverlapCircleAll(transform.position, 1.5f))
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && z.theZombieRow == thePlantRow && Lawnf.InLandStatus(z))
                z.TakeDamage(0, dmg);
        }
        GameAPP.PlaySound(97, 0.5f, 1f);
    }
    public virtual void SetSwords()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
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

    protected override GameObject SearchZombie()
    {
        Vector2 origin = transform.position + Vector3.up * 0.3f;
        foreach (var collider in Physics2D.OverlapCircleAll(origin, 2f, zombieLayer))
        {
            if (collider.TryGetComponent<Zombie>(out var zombie) && SearchUniqueZombie(zombie))
                return zombie.gameObject;
        }

        return base.SearchZombie();
    }

    protected virtual void SetBullet(Transform _transform, BulletMoveWay theMovingWay)
    {
        if (board == null || _transform == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        GameObject go = Port41BulletHelper.SpawnBullet(_transform.position.x, _transform.position.y, thePlantRow, GetBulletType(), (int)theMovingWay, dmg);
        if (go != null && go.TryGetComponent<Bullet>(out var b))
        {
            b.transform.rotation = _transform.rotation;
            b.fromType = (MixData.PlantType)thePlantType;
        }
    }
}

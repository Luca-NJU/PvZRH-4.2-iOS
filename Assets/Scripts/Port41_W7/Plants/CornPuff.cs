using System.Collections.Generic;
using UnityEngine;

public class CornPuff : Cornpult
{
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

    protected GameObject FirePortBullet(int altOffsetY = 0) => FireCornPuff(GetBulletType(), attackDamage, altOffsetY);

    protected override int GetBulletType() => 112;

    protected override int GetBulletType2() => 113;

    public override GameObject AnimShoot() => FirePortBullet();

    public override GameObject AnimShoot2() => FireCornPuff(GetBulletType2(), GetButterDamage());

    protected override GameObject SearchZombie()
    {
        Zombie target = ThrowerSearchZombie();
        return target != null ? target.gameObject : null;
    }

    protected virtual Zombie ThrowerSearchZombie()
    {
        Zombie closest = null;
        float minimum = float.PositiveInfinity;
        float origin = shadow != null ? shadow.transform.position.x : transform.position.x;
        float entrance = IOSDisplayAdapter.UsesLetterbox
            ? Mathf.Max(9.2f, CreateZombie.GetDefaultEntranceX(board) + 0.05f) : 9.2f;
        foreach (Zombie target in Lawnf.GetAllZombies(board))
        {
            if (!Thrower.ThrowSearchZombie(target) || target.theZombieRow != thePlantRow
                || !SearchUniqueZombie(target)) continue;
            float x = target.shadow != null ? target.shadow.transform.position.x : target.transform.position.x;
            float distance = Mathf.Abs(x - origin);
            if (x >= entrance || distance >= minimum) continue;

            closest = target;
            minimum = distance;
        }
        return closest;
    }

    private GameObject FireCornPuff(int type, int damage, int altOffsetY = 0)
    {
        if (board == null || GameAPP.theGameStatus != 0 || GameAPP.bulletPrefab[type] == null)
            return null;

        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, null,
            new Vector3(0.45f, 0.75f + altOffsetY * 0.12f, 0f));
        GameObject shot = Port41BulletHelper.SpawnLobbedBullet(origin.x, origin.y, thePlantRow,
            SearchZombie(), type, damage, 1.6f, 0.8f);
        if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
        {
            bullet.Damage = damage;
            bullet.parentPlant = gameObject;
            bullet.fromType = (MixData.PlantType)thePlantType;
        }
        GameAPP.PlaySound(Random.Range(3, 5));
        return shot;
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

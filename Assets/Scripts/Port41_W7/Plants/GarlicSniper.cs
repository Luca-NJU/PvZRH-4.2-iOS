using System.Collections.Generic;
using UnityEngine;

public class GarlicSniper : SniperPea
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 500);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 61, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 61, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    private int shotCount;

    public override GameObject AnimShoot()
    {
        GameAPP.PlaySound(40, 0.2f, 1f);
        if (!SearchUniqueZombie(targetZombie)) SearchZombie();
        if (targetZombie == null) return null;

        int interval = Lawnf.TravelUltimate(51) ? 3 : 6;
        bool big = ++shotCount % interval == 0;
        AttackZombie(targetZombie, big ? 1000000 : attackDamage, big ? DamageType.MaxDamage : DamageType.Shieldless);
        if (targetZombie != null && (targetZombie.theStatus == 1 || targetZombie.beforeDying))
            targetZombie = null;
        return null;
    }

    protected override Bullet Shoot1()
    {
        AnimShoot();
        return null;
    }

    protected override void AttackZombie(Zombie zombie, int damage, DamageType theDamageType = DamageType.Shieldless)
    {
        if (zombie == null || zombie.theStatus == 1) return;
        Transform muzzle = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 position = muzzle != null ? muzzle.position : transform.position;
        CreateParticle.SetParticle(57, position, board?.VisualRow(zombie.theZombieRow) ?? zombie.theZombieRow);
        zombie.TakeSourcedDamage(theDamageType, damage, MixData.PlantType.GarlicSniper);
        Miasma.SetMiasma(zombie.Position, zombie.theZombieRow, board, true, theDamageType == DamageType.MaxDamage);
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

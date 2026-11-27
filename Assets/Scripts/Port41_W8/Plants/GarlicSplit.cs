using System.Collections.Generic;
using UnityEngine;

public class GarlicSplit : SplitPea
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

    private const int GarlicPeaBullet = 177;

    protected GameObject FirePortBullet(int altOffsetY = 0)
    {
        if (board == null) return null;
        return SetShotSource(ShootForward(GarlicPeaBullet, attackDamage));
    }

    public override GameObject AnimShoot() => FirePortBullet();

    public override GameObject AnimShoot2()
    {
        if (board == null) return null;
        return SetShotSource(ShootBackward(GarlicPeaBullet, attackDamage));
    }

    protected override Bullet Shoot1() => AnimShoot()?.GetComponent<Bullet>();

    protected override Bullet Shoot2() => AnimShoot2()?.GetComponent<Bullet>();

    private GameObject SetShotSource(GameObject shot)
    {
        if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
            bullet.fromType = (MixData.PlantType)thePlantType;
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

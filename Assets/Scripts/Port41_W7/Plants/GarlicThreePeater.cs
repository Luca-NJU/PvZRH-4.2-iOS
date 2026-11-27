using System.Collections.Generic;
using UnityEngine;

public class GarlicThreePeater : ThreePeater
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

    private const int GarlicPeaType = 177;

    protected GameObject FirePortBullet(int altOffsetY = 0)
    {
        if (board == null || GameAPP.theGameStatus != 0 || CreateBullet.Instance == null)
            return null;

        var muzzle = transform.Find("headPos2/Shoot");
        var origin = Port41BulletHelper.GetShootOrigin(transform, muzzle,
            new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f)) + Vector3.right * 0.1f;

        GameObject shot = FireGarlicPea(origin, thePlantRow, 0);
        GameAPP.PlaySound(Random.Range(3, 5));
        if (thePlantRow > 0)
            FireGarlicPea(origin, thePlantRow - 1, 4);
        if (thePlantRow + 1 < board.roadNum)
            FireGarlicPea(origin, thePlantRow + 1, 5);
        if (thePlantRow == 0 || thePlantRow == board.roadNum - 1)
            Invoke(nameof(FireExtraGarlicPea), 0.2f);
        return shot;
    }

    public override GameObject AnimShoot() => FirePortBullet();

    private void FireExtraGarlicPea()
    {
        if (board == null || CreateBullet.Instance == null || thePlantHealth <= 0) return;
        var muzzle = transform.Find("headPos2/Shoot");
        var origin = Port41BulletHelper.GetShootOrigin(transform, muzzle,
            new Vector3(0.45f, 0.35f, 0f)) + Vector3.right * 0.1f;
        FireGarlicPea(origin, thePlantRow, 0);
    }

    private GameObject FireGarlicPea(Vector3 origin, int row, int movingWay)
    {
        GameObject shot = CreateBullet.Instance.SetBullet(origin.x, origin.y, row, GarlicPeaType, movingWay);
        if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
        {
            bullet.Damage = attackDamage;
            bullet.fromType = (MixData.PlantType)thePlantType;
        }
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

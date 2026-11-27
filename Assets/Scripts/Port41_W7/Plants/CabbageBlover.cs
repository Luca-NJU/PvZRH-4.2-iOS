using System.Collections.Generic;
using UnityEngine;

public class CabbageBlover : Shooter
{
    [SerializeField] private Transform shoot = null;
    protected override void Awake()
    {
        base.Awake();
        isFly = true;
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
        EvolutionFogSystem.ClearFogTemporarily(30f);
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

    protected virtual int GetBulletType() => 52;

    protected GameObject FirePortBullet(int altOffsetY = 0)
    {
        if (board == null || GameAPP.theGameStatus != 0 || CreateBullet.Instance == null)
            return null;

        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, shoot,
            new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject first = null;
        for (int horizontalSpeed = -2; horizontalSpeed <= 2; horizontalSpeed += 2)
        {
            int type = GetBulletType();
            var shot = CreateBullet.Instance.SetBullet(origin.x, origin.y, thePlantRow, type, -1);
            if (shot == null || !shot.TryGetComponent<Bullet>(out var bullet)) continue;

            bullet.Damage = attackDamage + (type == 55 ? 20 : 0);
            bullet.fromType = (MixData.PlantType)thePlantType;
            bullet.parentPlant = gameObject;
            var mover = shot.AddComponent<Port41LobbedBulletMover>();
            mover.InitFragmentFlight(bullet, new Vector2(horizontalSpeed, 4f), new Vector2(0f, -15f));
            if (first == null) first = shot;
        }
        GameAPP.PlaySound(Random.Range(3, 5));
        return first;
    }

    public override GameObject AnimShoot() => FirePortBullet();

    public virtual void Shoot1() => FirePortBullet();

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
        if (board == null) return null;

        foreach (Zombie target in Lawnf.GetAllZombies(board))
        {
            if (target != null && target.theZombieRow == thePlantRow
                && Mathf.Abs(target.Column - thePlantColumn) <= 1 && SearchUniqueZombie(target))
                return target.gameObject;
        }
        return null;
    }
}

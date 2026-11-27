using System.Collections.Generic;
using UnityEngine;

public class SilverIceShroom : IceShroom
{
    private float silverFreezeCountdown = 1.5f;
    private bool silverFreezeTriggered;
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
        EvolutionSnowSystem.RegisterSnowImmunePlant(this);
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        if (silverFreezeTriggered || GameAPP.theGameStatus != 0) return;
        if (board != null && thePlantHealth > 0)
        {
            silverFreezeCountdown -= Time.deltaTime;
            if (silverFreezeCountdown < 0f)
            {
                Explode();
                return;
            }
        }
        base.Update();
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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 1, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AnimExplode() => Explode();

    public virtual void Explode()
    {
        if (silverFreezeTriggered || board == null) return;
        silverFreezeTriggered = true;
        Vector2 position = shadow != null ? shadow.transform.position : transform.position;
        new BoardAction(board).CreateFreeze(position, 5f);
        Die();
    }

    public override void Crashed()
    {
        if (isCrashed || TravelRoguePlant.HasCrushProtection(this)) return;
        isCrashed = true;
        Explode();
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

using System.Collections.Generic;
using UnityEngine;

public class CaltropFume : Caltrop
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

    protected GameObject FirePortBullet(int altOffsetY = 0)
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    protected override Collider2D[] GetContactColliders()
    {
        return Physics2D.OverlapCircleAll(transform.position, 1.5f, zombieLayer);
    }

    protected override void AnimAttack()
    {
        if (board == null || !this.IsPlantActive() || GameAPP.theGameStatus != 0) return;
        if (this.GetMaLiangDamageMultiplier() >= 1f) KillCar();

        int damage = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        var hit = new HashSet<Zombie>();
        foreach (var contact in GetContactColliders())
        {
            if (BulletHitFilter.TryResolveZombie(contact, out var zombie)
                && zombie.theZombieRow == thePlantRow && BulletHitFilter.CanHitGroundZombie(zombie) && hit.Add(zombie))
                zombie.TakeSourcedDamage(DamageType.Normal, damage, (MixData.PlantType)thePlantType);
        }
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
    }

    public virtual void StartShoot()
    {
        if (board == null || !this.IsPlantActive() || GameAPP.theGameStatus != 0) return;
        Vector3 position = shadow != null ? shadow.transform.position : transform.position;
        ParticleManager.Instance?.SetParticle(158, position, board.VisualRow(thePlantRow));
        GameAPP.PlaySound(58, 0.5f, 1f);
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

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && anim != null)
            base.OnTriggerEnter2D(collision);
    }

    protected override void ReadyToAttack()
    {
        if (board != null && anim != null && this.IsPlantActive() && GameAPP.theGameStatus == 0)
            base.ReadyToAttack();
    }
}

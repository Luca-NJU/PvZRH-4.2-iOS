using System.Collections.Generic;
using UnityEngine;

public class DeathMine : PotatoMine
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
        this.SetAttributeCountdown(30f);
        if (anim != null) anim.Play("idle");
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void DieEvent()
    {
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        GameAPP.PlaySound(57, 0.5f, 1f);
        if (board != null) new BoardAction(board).CreateCherryExplode(transform.position, thePlantRow, damage: 900);
    }
    public virtual void Killing()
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

    protected virtual void Explode()
    {
        if (board == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800);
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(141, transform.position, thePlantRow);
        new BoardAction(board).CreateCherryExplode(transform.position, thePlantRow, damage: dmg);
        GameAPP.PlaySound(47, 0.5f, 1f);
        ScreenShake.TriggerShake(0.08f);
    }

    protected virtual void SetVo()
    {
        SetVo(this, transform.position);
    }

    internal static void SetVo(Plant plant, Vector2 center)
    {
        if (plant == null || plant.board == null || plant.board.createZombie == null) return;

        Zombie source = null;
        foreach (Collider2D contact in Physics2D.OverlapCircleAll(center, 1f, plant.zombieLayer))
        {
            if (contact == null || !contact.TryGetComponent<Zombie>(out var candidate)
                || candidate.theZombieType == (int)ZombieType.VoodooDollZombie
                || candidate.theZombieRow != plant.thePlantRow)
                continue;

            if (source == null || candidate.CurrentAllHealth > source.CurrentAllHealth)
                source = candidate;
        }
        if (source == null) return;

        var spawned = plant.board.createZombie.SpawnCombatZombie(plant.thePlantRow,
            (int)ZombieType.VoodooDollZombie, plant.transform.position.x, false);
        if (spawned != null && spawned.TryGetComponent<VoodooDollZombie>(out var doll))
            doll.BindTarget(source);
    }
}

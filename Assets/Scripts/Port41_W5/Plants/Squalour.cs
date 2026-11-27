using System.Collections.Generic;
using UnityEngine;

public class Squalour : Squash
{
    public bool skin;
    public int squashCount;
    public bool squashed;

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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 34, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public void ActionOnZombie(Zombie zombie)
    {
        if (!IsImpactTarget(zombie)) return;
        zombie.TakeDamage(0, attackDamage);
        squashCount++;
        squashed = true;
        Sound();
    }
    public virtual void ActionOnZombie()
    {
        if (board == null) return;

        Zombie nearest = null;
        float nearestDistanceSquared = 2.5f * 2.5f;
        foreach (Zombie target in Lawnf.GetAllZombies(board))
        {
            if (!IsImpactTarget(target)) continue;
            float distanceSquared = ((Vector2)(target.transform.position - transform.position)).sqrMagnitude;
            if (distanceSquared >= nearestDistanceSquared) continue;
            nearestDistanceSquared = distanceSquared;
            nearest = target;
        }
        ActionOnZombie(nearest);
    }
    protected override void AttackZombie()
    {
        if (board == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 120);
        var hitTargets = new HashSet<Zombie>();
        foreach (Collider2D contact in Physics2D.OverlapBoxAll(
            transform.position + Vector3.right * 1.5f, new Vector2(4.2f, 2f), 0f, zombieLayer))
        {
            if (BulletHitFilter.TryResolveZombie(contact, out var target) && IsImpactTarget(target) && hitTargets.Add(target))
                target.TakeDamage(0, dmg);
        }
        GameAPP.PlaySound(57, 0.5f, 1f);
    }
    private bool IsImpactTarget(Zombie target)
    {
        return board != null && BulletHitFilter.CanHitGroundZombie(target)
            && target.board == board && target.theZombieRow == thePlantRow;
    }

    public virtual void LourDie()
    {
        if (board != null && board.createPlant != null) board.createPlant.SetPlant(Mathf.Clamp(thePlantColumn + 1, 0, 8), thePlantRow, 1054, isFreeSet: true);
    }
    public virtual void Sound()
    {
        if (GameAPP.theGameStatus != 0) return;
        GameAPP.PlaySound(Random.Range(41, 43));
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

    protected virtual void AnimMove()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (IsImpactTarget(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }
}

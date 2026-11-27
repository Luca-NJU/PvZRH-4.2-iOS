using UnityEngine;

/// <summary>A lane projectile with a finite budget of distinct opposing targets.</summary>
public class Bullet_pierce : Bullet
{
    [Min(1)] public int maxDistinctHits = 3;
    public int damageType;
    public bool allowAirborne;
    public bool requireSameLane = true;

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        TryImpact(collision);
    }

    public bool TryImpact(Collider2D collision)
    {
        if (IsDestructionRequested || hasHitTarget)
            return false;

        Plant targetPlant = null;
        bool hitZombie = BulletHitFilter.TryResolveZombie(collision, out var targetZombie);
        GameObject target;
        if (hitZombie)
        {
            if (!BulletHitFilter.CanHitZombie(this, targetZombie, requireSameLane, allowAirborne))
                return false;
            target = targetZombie.gameObject;
        }
        else
        {
            targetPlant = collision != null && isZombieBullet ? collision.GetComponentInParent<Plant>() : null;
            if (targetPlant == null || targetPlant.isShort || targetPlant.thePlantType == 254
                || targetPlant.thePlantHealth <= 0 || (requireSameLane && targetPlant.thePlantRow != theBulletRow))
                return false;
            target = targetPlant.gameObject;
        }

        if (!TryRecordDistinctHit(target))
            return false;

        hitTimes++;
        bool budgetSpent = hitTimes >= Mathf.Max(1, maxDistinctHits);
        if (budgetSpent)
            hasHitTarget = true;

        if (hitZombie)
            HitZombie(target);
        else
            targetPlant.TakeDamage(theBulletDamage);
        if (budgetSpent)
            Die();
        return true;
    }

    protected override void HitZombie(GameObject target)
    {
        if (target != null && target.TryGetComponent<Zombie>(out var zombie))
        {
            zombie.TakeDamage(damageType, theBulletDamage);
            PlaySound(zombie);
        }
    }
}

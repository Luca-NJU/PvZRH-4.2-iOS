using UnityEngine;

/// <summary>Target rules for projectiles with an explicit allegiance and flight policy.</summary>
public static class BulletHitFilter
{
    public static bool CanHitZombie(Bullet bullet, Zombie target, bool sameLane = true, bool allowAirborne = false)
    {
        if (bullet == null || target == null || target.theHealth <= 0f || !target.gameObject.activeInHierarchy
            || target.IsAwaitingVisibleEntrance || bullet.isZombieBullet != target.isMindControlled
            || (sameLane && bullet.theBulletRow != target.theZombieRow))
            return false;

        int status = target.theStatus;
        if (status == 1 || status == 3 || status == 9 || (target.theZombieType == 17 && status == 7))
            return false;

        return (allowAirborne || !TypeMgr.IsAirborneZombie(target))
            && (!(target is PolevaulterZombie jumper) || jumper.polevaulterStatus != 1);
    }

    public static bool CanHitGroundZombie(Zombie target)
    {
        if (target == null || target.theHealth <= 0 || !target.gameObject.activeInHierarchy
            || target.isMindControlled || target.IsAwaitingVisibleEntrance || TypeMgr.IsAirborneZombie(target))
            return false;

        switch ((ZombieStatus)target.theStatus)
        {
            case ZombieStatus.Dying:
            case ZombieStatus.Pol_jump:
            case ZombieStatus.Snokle_inWater:
            case ZombieStatus.Dolphinrider_jump:
            case ZombieStatus.Flying:
            case ZombieStatus.Miner_digging:
            case ZombieStatus.Miner_rising:
            case ZombieStatus.Imp_fly:
            case ZombieStatus.Polo_bigJump:
            case ZombieStatus.Boss:
            case ZombieStatus.Bungi_down:
            case ZombieStatus.Bungi_up:
            case ZombieStatus.Bungi_awake:
                return false;
            default:
                return true;
        }
    }

    public static bool TryResolveZombie(Collider2D contact, out Zombie target)
    {
        target = contact != null ? contact.GetComponentInParent<Zombie>() : null;
        return target != null;
    }

    public static bool TryGetAimPoint(Zombie target, out Vector2 point)
    {
        if (target != null)
        {
            var collider = target.GetComponent<Collider2D>();
            if (collider != null && collider.enabled && collider.gameObject.activeInHierarchy)
            {
                point = collider.bounds.center;
                return true;
            }
            foreach (var part in target.GetComponentsInChildren<Collider2D>())
            {
                if (!part.enabled) continue;
                point = part.bounds.center;
                return true;
            }
        }
        point = default;
        return false;
    }
}

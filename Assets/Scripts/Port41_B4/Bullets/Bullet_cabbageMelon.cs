using System.Collections.Generic;
using UnityEngine;

public class Bullet_cabbageMelon : Bullet_sunCabbage
{
    public override void HitLand()
    {
        if (IsDestructionRequested) return;

        ResolveSplash(null);
    }

    public void AttackOtherZombie(Zombie targetZombie, int damageType = 4)
    {
        var targets = new HashSet<Zombie>();
        foreach (Collider2D contact in Physics2D.OverlapCircleAll(transform.position, 1.5f, zombieLayer))
        {
            if (BulletHitFilter.TryResolveZombie(contact, out var target) && target != targetZombie
                && target.theStatus != 1 && !target.isMindControlled)
            {
                targets.Add(target);
            }
        }

        int splashDamage = Mathf.Max(20, theBulletDamage / 2);
        foreach (Zombie target in targets)
        {
            if (target != null)
                target.TakeDamage(damageType, splashDamage);
        }
    }

    protected override void HitZombie(GameObject zombie)
    {
        if (IsDestructionRequested) return;

        if (zombie == null || !zombie.TryGetComponent<Zombie>(out var target))
        {
            HitLand();
            return;
        }

        target.TakeDamage((int)DamageType.Shieldless, theBulletDamage);
        PlaySound(target);
        ResolveSplash(target);
    }

    private void ResolveSplash(Zombie target)
    {
        CreateParticle.SetParticle(55, transform.position, Mathf.Clamp(theBulletRow, 0, 5));
        AttackOtherZombie(target);
        GameAPP.PlaySound(Random.Range(104, 106), 0.5f, 1f);
        Die();
    }
}

using UnityEngine;

public class Bullet_passionFruit : Bullet
{
    protected override void HitZombie(GameObject zombie)
    {
        if (IsDestructionRequested) return;
        if (zombie == null || !zombie.TryGetComponent<Zombie>(out var target))
        {
            base.HitZombie(zombie);
            return;
        }

        ShowImpact();
        target.TakeSourcedDamage(DamageType.Normal, theBulletDamage, fromType);
        PlaySound(target);
        Die();
    }

    public override void HitLand()
    {
        if (IsDestructionRequested) return;

        ShowImpact();
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        base.HitLand();
    }

    private void ShowImpact()
    {
        ParticleManager.Instance?.SetParticle(102, transform.position, Mathf.Clamp(theBulletRow, 0, 11));
    }
}

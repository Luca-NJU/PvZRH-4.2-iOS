using UnityEngine;

public class Bullet_iceSpark : Bullet_pierce
{
    protected override void Awake()
    {
        base.Awake();
        maxDistinctHits = Mathf.Max(3, maxDistinctHits);
        damageType = 3;
    }

    public override void HitLand()
    {
        if (IsDestructionRequested) return;
        ParticleManager.Instance?.SetParticle(ParticleType.SnowPeaSplat, transform.position, Mathf.Clamp(theBulletRow, 0, 11));
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        Die();
    }

    protected override void HitZombie(GameObject zombie)
    {
        if (zombie == null || !zombie.TryGetComponent<Zombie>(out var z))
        {
            HitLand();
            return;
        }
        z.TakeDamage(3, theBulletDamage);
        z.SetCold(8f);
        ParticleManager.Instance?.SetParticle(ParticleType.SnowPeaSplat, transform.position, Mathf.Clamp(theBulletRow, 0, 11));
        PlaySound(z);
    }
}

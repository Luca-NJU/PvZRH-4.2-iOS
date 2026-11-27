using UnityEngine;

public class Bullet_pea_jala : Pea
{
    protected override void HitZombie(GameObject zombie)
    {
        if (zombie.TryGetComponent<Zombie>(out var z))
        {
            z.TakeDamage(1, Mathf.Max(60, theBulletDamage * 2));
            z.SetJalaed();
            if (GameAPP.particlePrefab[33] != null && Board.Instance != null)
            {
                Object.Instantiate(GameAPP.particlePrefab[33], transform.position, Quaternion.identity, Board.Instance.transform);
            }
            PlaySound(z);
        }
        Die();
    }

    public override void HitLand()
    {
        if (ParticleManager.Instance != null)
            ParticleManager.Instance.SetParticle(ParticleType.Fire, transform.position, theBulletRow);
        EventManager.TriggerEvent(GameEvent.OnBulletHitLand, this);
        if (Board.Instance != null)
        {
            foreach (var hit in Physics2D.OverlapCircleAll(transform.position, 0.8f))
            {
                if (hit != null && hit.TryGetComponent<Zombie>(out var z) && !z.isMindControlled && z.theStatus != 1)
                {
                    z.Warm();
                    z.TakeDamage(0, Mathf.Max(20, theBulletDamage / 2));
                }
            }
        }
        GameAPP.PlaySound(19);
        Die();
    }
}

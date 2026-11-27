using UnityEngine;

public class Bullet_ultimateCactus : IceDoomBullet
{
    private int remainingPenetrations;

    public void SetPenetrationTime(int count = 3)
    {
        remainingPenetrations = Mathf.Max(0, count);
    }

    public void SmallDoom(Zombie z)
    {
        Vector3 pos = z != null ? z.transform.position : transform.position;
        Collider2D[] cols = Physics2D.OverlapCircleAll(pos, 1f, zombieLayer);
        foreach (var col in cols)
        {
            if (col != null && col.TryGetComponent<Zombie>(out var oz) && oz.theStatus != 1 && !oz.isMindControlled)
            {
                oz.TakeDamage(0, Mathf.Max(100, theBulletDamage));
            }
        }
        ParticleManager.Instance?.SetParticle(27, pos, Mathf.Clamp(theBulletRow, 0, 11));
    }

    public void TrySetMindControl(Zombie zombie, int damage)
    {
        if (zombie == null || zombie.theStatus == 1 || zombie.isMindControlled) return;
        zombie.AddfreezeLevel(20);
        SmallDoom(zombie);
        GameAPP.PlaySound(70, 0.5f, 1f);
        float chance = Lawnf.TravelUltimate(4) ? 0.4f : 0.2f;
        if (zombie.CurrentFirstHealth <= Mathf.Max(200f, damage * 2f) || Random.value < chance)
        {
            zombie.SetMindControl();
        }
    }

    public override void HitLand()
    {
        ParticleManager.Instance?.SetParticle(28, transform.position, Mathf.Clamp(theBulletRow, 0, 11));
        GameAPP.PlaySound(70, 0.5f, 1f);
        Die();
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (!BulletHitFilter.TryResolveZombie(collision, out var target) || !target.CompareTag("Zombie")
            || !BulletHitFilter.CanHitZombie(this, target, allowAirborne: true)
            || !TryRecordDistinctHit(target.gameObject))
            return;

        HitZombie(target.gameObject);
    }

    protected override void HitZombie(GameObject zombie)
    {
        if (zombie == null || !zombie.TryGetComponent<Zombie>(out var z)) { HitLand(); return; }
        bool hitInFlight = TypeMgr.IsAirborneZombie(z);
        z.TakeDamage(0, Mathf.Max(40, theBulletDamage));
        // A flight hit damages its armour once. The ground effects apply to
        // future contacts after landing, even when this shot bursts the balloon.
        if (!hitInFlight)
            TrySetMindControl(z, theBulletDamage);
        PlaySound(z);
        if (remainingPenetrations == 0) Die();
        else remainingPenetrations--;
    }
}

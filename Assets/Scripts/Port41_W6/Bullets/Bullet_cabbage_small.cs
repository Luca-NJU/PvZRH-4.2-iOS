using UnityEngine;

public class Bullet_cabbage_small : Bullet_sunCabbage
{
    protected override void HitZombie(GameObject zombie)
    {
        if (zombie == null || !zombie.TryGetComponent<Zombie>(out var target))
        {
            HitLand();
            return;
        }

        target.TakeSourcedDamage(DamageType.Shieldless, theBulletDamage, fromType);
        PlaySound(target);
        CreateParticle.SetParticle(0, transform.position, theBulletRow);
        Die();
    }

    public override void HitLand()
    {
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        CreateParticle.SetParticle(0, transform.position, theBulletRow);
        Die();
    }
}

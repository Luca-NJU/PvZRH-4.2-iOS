using UnityEngine;

public class Bullet_garlicCabbage : Bullet_sunCabbage
{
    protected override void HitZombie(GameObject zombie)
    {
        if (zombie == null || !zombie.TryGetComponent<Zombie>(out var target))
        {
            HitLand();
            return;
        }

        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        CreateParticle.SetParticle(57, transform.position, target.theZombieRow);
        target.TakeSourcedDamage(DamageType.Shieldless, theBulletDamage + 20 * target.PoisonLevel, fromType);
        target.AddPoisonLevel();
        Die();
    }

    public override void HitLand()
    {
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        CreateParticle.SetParticle(57, transform.position, theBulletRow);
        Die();
    }
}

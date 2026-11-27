using UnityEngine;

public class Bullet_hypnoPea : Pea
{
    protected override void HitZombie(GameObject zombie)
    {
        if (zombie.TryGetComponent<Zombie>(out var z))
        {
            float hpBefore = z.theHealth + z.theFirstArmorHealth;
            z.TakeDamage(0, theBulletDamage);
            if ((z.theStatus == 1 || hpBefore <= theBulletDamage) && Board.Instance != null && Board.Instance.createZombie != null)
            {
                Board.Instance.createZombie.SetZombieWithMindControl(0, theBulletRow, 0, z.transform.position.x, true);
            }
            if (GameAPP.particlePrefab[20] != null && Board.Instance != null)
            {
                Object.Instantiate(GameAPP.particlePrefab[20], transform.position, Quaternion.identity, Board.Instance.transform);
            }
            PlaySound(z);
        }
        Die();
    }

    protected virtual void HitPlant(Plant plant)
    {
        if (plant == null) return;
        if (ParticleManager.Instance != null)
            ParticleManager.Instance.SetParticle(ParticleType.RandomCloud, transform.position, plant.thePlantRow);
        plant.Recover(Mathf.Max(20, theBulletDamage));
        plant.FlashOnce();
        GameAPP.PlaySound(57);
        Die();
    }
}

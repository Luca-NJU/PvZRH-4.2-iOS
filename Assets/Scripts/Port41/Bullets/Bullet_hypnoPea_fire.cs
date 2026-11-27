using UnityEngine;

public class Bullet_hypnoPea_fire : Pea
{
    protected override void HitZombie(GameObject zombie)
    {
        if (zombie.TryGetComponent<Zombie>(out var z))
        {
            z.TakeDamage(1, Mathf.Max(40, theBulletDamage * 2));
            z.SetJalaed();
            if (Random.Range(0, 100) < 25)
            {
                z.SetMindControl(false);
            }
            if (GameAPP.particlePrefab[33] != null && Board.Instance != null)
            {
                Object.Instantiate(GameAPP.particlePrefab[33], transform.position, Quaternion.identity, Board.Instance.transform);
            }
            PlaySound(z);
        }
        Die();
    }
}

using UnityEngine;

public class Bullet_cherryJalapeno : Bullet
{
    protected override void HitZombie(GameObject zombie)
    {
        if (Z.Contains(zombie))
        {
            hasHitTarget = false;
            return;
        }
        Z.Add(zombie);
        hitTimes++;
        if (zombie.TryGetComponent<Zombie>(out var z))
        {
            z.TakeDamage(10, Mathf.Max(theBulletDamage, 300));
            z.SetJalaed();
            PlaySound(z);
        }
        if (GameAPP.particlePrefab[14] != null && Board.Instance != null)
        {
            GameObject fx = Object.Instantiate(GameAPP.particlePrefab[14], transform.position, Quaternion.identity, Board.Instance.transform);
            if (fx.TryGetComponent<BombCherry>(out var bc))
            {
                bc.bombRow = theBulletRow;
                bc.bombType = 2;
            }
        }
        if (hitTimes >= 8)
        {
            Die();
        }
        else
        {
            hasHitTarget = false;
        }
    }

    public override void HitLand()
    {
        if (Board.Instance != null)
            new BoardAction(Board.Instance).CreateCherryExplode(transform.position, theBulletRow, CherryBombType.Normal, Mathf.Max(300, theBulletDamage));
        Die();
    }
}

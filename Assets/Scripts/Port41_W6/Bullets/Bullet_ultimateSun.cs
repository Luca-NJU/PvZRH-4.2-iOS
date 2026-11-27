using System.Collections.Generic;
using UnityEngine;

public class Bullet_ultimateSun : Bullet_pierce
{
    protected override void HitZombie(GameObject zombie)
    {
        if (zombie == null || !zombie.TryGetComponent<Zombie>(out var z)) { base.HitZombie(zombie); return; }
        z.TakeDamage(1, theBulletDamage);
        if (Board.Instance != null && Board.Instance.zombieArray != null)
        {
            var list = new List<GameObject>(Board.Instance.zombieArray);
            foreach (GameObject otherGo in list)
            {
                if (otherGo == null || otherGo == zombie || !otherGo.TryGetComponent<Zombie>(out var oz)) continue;
                if (oz.theStatus == 1 || oz.isMindControlled) continue;
                if (Vector2.Distance(oz.transform.position, z.transform.position) <= 1.6f)
                {
                    oz.TakeDamage(1, Mathf.Max(10, theBulletDamage / 2));
                }
            }
        }
        PlaySound(z);
        Die();
    }

    public override void HitLand()
    {
        if (IsDestructionRequested) return;
        if (CreateItem.Instance != null) CreateItem.Instance.SetCoin(0, 0, 2, 0, transform.position);
        CreateParticle.SetParticle(96, transform.position, theBulletRow);
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        Die();
    }

    protected override void Update()
    {
        base.Update();
        if (transform.childCount > 0 && TryGetComponent<Rigidbody2D>(out var rb)) transform.GetChild(0).rotation = Lawnf.GetRotateFromSpeed(rb.velocity);
    }

    protected override void Awake()
    {
        base.Awake();
    }

    public virtual void Explode()
    {
        int row = Mathf.Clamp(theBulletRow, 0, 5);
        ParticleManager.Instance?.SetParticle(96, transform.position, row);
        foreach (var col in Physics2D.OverlapCircleAll(transform.position, 2.2f, zombieLayer))
        {
            if (col != null && col.TryGetComponent<Zombie>(out var oz) && Lawnf.InLandStatus(oz.theStatus) && !oz.isMindControlled)
                oz.TakeDamage(1, Mathf.Max(20, theBulletDamage));
        }
        GameAPP.PlaySound(40, 0.5f, 1f);
    }
}

using System.Collections.Generic;
using UnityEngine;

public class SuperHypnoDoom : DoomShroom
{
    private bool _detonated;

    public override void AnimExplode()
    {
        if (_detonated || board == null)
            return;

        _detonated = true;
        Board owner = board;
        Vector3 position = transform.position;
        owner.SetDoom(thePlantColumn, thePlantRow, false, shadow != null ? shadow.transform.position : position);

        var damaged = new HashSet<Zombie>();
        foreach (Collider2D contact in Physics2D.OverlapCircleAll(position, 4.5f, zombieLayer))
        {
            if (!BulletHitFilter.TryResolveZombie(contact, out var zombie) || zombie.board != owner
                || zombie.isMindControlled || zombie.theHealth <= 0 || zombie.theStatus == 1
                || zombie.theZombieType == 44 || !damaged.Add(zombie))
                continue;

            zombie.TakeSourcedDamage(DamageType.Explode, 1800, (MixData.PlantType)thePlantType);
            if (zombie != null && zombie.theHealth > 0 && !zombie.beforeDying)
                zombie.SetMindControl(true);
        }

        if (owner.createZombie != null && GameAPP.zombiePrefab[35] != null)
            owner.createZombie.SetZombieWithMindControl(thePlantColumn, thePlantRow, 35, position.x + 0.5f, true);

        Die();
    }

    protected virtual void Effect()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

public class IceChomper : Chomper
{
    public Transform shoot;
    public Transform shoot2;

    private readonly HashSet<Zombie> biteTargets = new HashSet<Zombie>();

    public override void BiteEvent()
    {
        Vector2 origin = shoot != null ? shoot.position : transform.position;
        ParticleManager.Instance?.SetParticle((int)ParticleType.IceBallExplode, origin, thePlantRow);

        if (zombie != null && zombie.TryGetComponent<Zombie>(out var target) && target.HasBuff(EffectType.Freeze))
        {
            base.BiteEvent();
        }
        else
        {
            zombie = null;
            anim?.SetTrigger("back");
            GameAPP.PlaySound(49);
        }

        if (board == null) return;

        biteTargets.Clear();
        foreach (var hit in Physics2D.OverlapCircleAll(origin, 2f, zombieLayer != 0 ? zombieLayer : ~0))
        {
            if (hit == null || !hit.TryGetComponent(out Zombie nearby) || nearby.board != board ||
                !Lawnf.InLandStatus(nearby) || !Squash.IsThrowLandStatus(nearby) ||
                Mathf.Abs(nearby.theZombieRow - thePlantRow) > 1 || !biteTargets.Add(nearby))
                continue;

            nearby.SetCold(10f);
            nearby.AddfreezeLevel(51);
            nearby.TakeSourcedDamage(DamageType.MaxDamage, attackDamage, (MixData.PlantType)thePlantType);
        }
        biteTargets.Clear();
    }

    protected override void ChompTarget(Zombie target)
    {
        base.ChompTarget(target);
        Vector2 origin = shoot != null ? shoot.position : transform.position;
        board?.boardAction.CreateFreeze(origin, 1f);
    }
}

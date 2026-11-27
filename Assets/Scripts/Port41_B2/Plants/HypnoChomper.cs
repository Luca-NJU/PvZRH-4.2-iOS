using UnityEngine;

public class HypnoChomper : Chomper
{
    public Transform shoot;
    public Transform shoot2;

    protected override bool CanBiteTarget(Zombie target)
    {
        if (target == null || !target.isMindControlled) return base.CanBiteTarget(target);

        return !target.beforeDying && !target.IsAwaitingVisibleEntrance &&
            !target.HasBuff(EffectType.ZombieCurse) &&
            target.theStatus != (int)ZombieStatus.Dying &&
            target.theStatus != (int)ZombieStatus.Snokle_inWater &&
            target.theStatus != (int)ZombieStatus.Bungi_wating &&
            Squash.IsThrowLandStatus(target);
    }

    public override void BiteEvent()
    {
        if (zombie != null && zombie.TryGetComponent<Zombie>(out var target) &&
            target.isMindControlled && CanBiteTarget(target) && !TypeMgr.IsGargantuar(target.theZombieType))
        {
            ChompTarget(target);
            return;
        }
        base.BiteEvent();
    }

    protected override void ChompTarget(Zombie target)
    {
        bool dropSeed = target.isMindControlled;
        base.ChompTarget(target);
        if (!dropSeed) return;

        attributeCountdown *= 0.25f;
        Vector3 origin = shadow != null ? shadow.transform.position : transform.position;
        Lawnf.SetDroppedCard(origin + Vector3.up * 0.5f, MixData.PlantType.HypnoShroom);
    }
}

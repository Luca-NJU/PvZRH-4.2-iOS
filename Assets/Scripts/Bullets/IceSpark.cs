using UnityEngine;

public class IceSpark : IceDoomBullet
{
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        int hitLimit = Lawnf.TravelAdvanced(AdvBuff.势如破竹) ? int.MaxValue : 3;
        if (hitTimes >= hitLimit || !BulletHitFilter.TryResolveZombie(collision, out var target)
            || !target.CompareTag("Zombie") || target.theZombieRow != theBulletRow
            || target.isMindControlled || target.theStatus == 7
            || (target is PolevaulterZombie jumper && jumper.polevaulterStatus == 1)
            || !TryRecordDistinctHit(target.gameObject))
            return;

        hitTimes++;
        HitZombie(target.gameObject);
        if (hitTimes == hitLimit) Die();
    }

    public override void HitLand()
    {
        if (IsDestructionRequested) return;

        ParticleManager.Instance?.SetParticle(ParticleType.SnowPeaSplat, transform.position, theBulletRow);
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        Die();
    }

    protected override void HitZombie(GameObject zombie)
    {
        if (zombie == null || !zombie.TryGetComponent<Zombie>(out var target)) return;

        target.AddfreezeLevel(5);
        target.SetCold(1f);
        ParticleManager.Instance?.SetParticle(ParticleType.SnowPeaSplat, transform.position, target.theZombieRow);
        target.TakeSourcedDamage(DamageType.IceAll, theBulletDamage, fromType);
        PlaySound(target);
    }
}

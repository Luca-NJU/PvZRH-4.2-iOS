using UnityEngine;

public class CornUmbrella : Umbrellaleaf
{
    private float _pushCooldown;

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0) return;
        if (_pushCooldown > 0f)
        {
            _pushCooldown -= Time.deltaTime;
        }
    }

    protected virtual void OnTriggerStay2D(Collider2D collision)
    {
        if (_pushCooldown > 0f || board == null || GameAPP.theGameStatus != 0
            || !this.IsPlantActive() || !BulletHitFilter.TryResolveZombie(collision, out var z)
            || z.board != board || z.theZombieRow != thePlantRow || !BulletHitFilter.CanHitGroundZombie(z))
            return;
        _pushCooldown = 1.5f;
        BlockEffect(z);
        Block();
    }

    protected virtual void BlockEffect(Zombie z)
    {
        z.TakeSourcedDamage(DamageType.Shieldless, 40, (MixData.PlantType)thePlantType);
        if (z == null || z.theHealth <= 0 || z.beforeDying)
            return;
        z.theButterCountDown = 2f;
        z.SetFreeze(2f);
        z.transform.position += new Vector3(1.2f, 0f, 0f);
    }

    protected virtual void BlockZombies()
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

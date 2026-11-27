using UnityEngine;

public class SuperMelon : Thrower
{
    protected override int GetBulletType()
    {
        return 71;
    }

    protected override Bullet Shoot1()
    {
        Bullet bullet = ShootZombie(ThrowerSearchZombie());
        if (bullet == null) return null;

        bullet.Damage = attackDamage;
        bullet.fromType = (MixData.PlantType)thePlantType;
        bullet.parentPlant = gameObject;
        UniqueEffect(bullet);
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return bullet;
    }

    protected override void UniqueEffect(Bullet bullet)
    {
        if (bullet is Bullet_superMelon melon)
            melon.p = this.GetExtraState().butterP;
        if (Random.Range(0, 100) < 42)
            thePlantAttackCountDown = 0.1f;
    }

    public virtual void UniqueEffect()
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

    protected virtual void OnCreate(int theColumn, int theRow)
    {
        PotEffects.CabbagePotEffect(this);
        PotEffects.CornPotEffect(this);
    }

    protected virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
    {
        if (board != null)
        {
            PotEffects.CabbagePotEffect(this);
            PotEffects.MelonPotEffect(this);
        }
        Recover(20);
    }
}

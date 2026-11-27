using UnityEngine;

public class CabbageUmbrella : CornUmbrella
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.TryGetComponent<Bullet>(out var b) && !b.isZombieBullet && b.theBulletRow == thePlantRow && b is Bullet_cabbage)
        {
            if (b.GetComponent<Port41LobbedBulletMover>() != null)
            {
                b.theBulletDamage = Mathf.RoundToInt(b.theBulletDamage * 1.75f);
            }
        }
    }

    protected virtual void AdjustBulletSpeed()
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

    protected override void BlockEffect(Zombie zombie)
    {
        var pot = UmbrellaPot;
        bool hasUmbrellaPot = pot != null && pot.thePlantType == (int)MixData.PlantType.UmbrellaPot;
        zombie.KnockBack(hasUmbrellaPot ? 2f : 3f);
    }

    protected virtual void BlockEffect()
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

    protected virtual void UmbrellaSearchZombie()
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

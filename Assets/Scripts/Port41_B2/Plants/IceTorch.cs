using UnityEngine;

public class IceTorch : TorchWood
{
    public Transform shoot;
    public Transform shoot2;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (board == null || board != Board.Instance || !AdvancedTorchWood.TryGetBullet(collision, this, out var bullet)) return;
        int incomingType = AdvancedTorchWood.TorchBulletType(bullet);
        if (bullet.isHot || incomingType == 25 || incomingType == 26 || incomingType == 27 || incomingType == 50 || incomingType == 175)
        {
            AdvancedTorchWood.ConvertBullet(bullet, this, 0, 20 - bullet.theBulletDamage);
        }
        else if (incomingType == 0)
        {
            AdvancedTorchWood.ConvertBullet(bullet, this, 15, 20 - bullet.theBulletDamage);
        }
        else if (incomingType == 15)
        {
            int damage = Mathf.Max(40, bullet.theBulletDamage * 2);
            AdvancedTorchWood.ConvertBullet(bullet, this, 97, damage - bullet.theBulletDamage);
        }
    }

    protected virtual void TurnAtoB()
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

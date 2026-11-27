using UnityEngine;

public class IceCaltrop : Caltrop
{
    public Transform shoot;
    public Transform shoot2;

    protected override void HitContactTarget(Zombie target)
    {
        target.TakeSourcedDamage(DamageType.IceShieldless, attackDamage, (MixData.PlantType)thePlantType);
        target.AddfreezeLevel(10);
    }
}

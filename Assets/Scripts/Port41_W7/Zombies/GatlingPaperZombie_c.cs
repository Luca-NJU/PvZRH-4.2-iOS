using UnityEngine;
using UnityEngine.Rendering;

public class GatlingPaperZombie_c : GatlingPaperZombie_b
{
    public SortingGroup gun;
    public Transform shoot_gun;

    public virtual void AnimShootGun()
    {
        if (shoot_gun != null) ShootCherry(1800, shoot_gun);
    }

    public override void AttributeEvent()
    {
        base.AttributeEvent();
        if (theStatus == (int)ZombieStatus.Paper_angry) anim?.SetTrigger("shoot2");
    }

    public virtual void TakeGun()
    {
        if (gun != null) gun.sortingOrder = 25;
    }
}

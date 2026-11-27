using UnityEngine;

public class CattailPlant : CattailGirl
{
    public override GameObject AnimShoot() => Shoot1()?.gameObject;

    protected override Bullet Shoot1() =>
        ShootTrackingProjectile("Shoot", GameAPP.bulletPrefab[37] != null ? 37 : 33);

    protected override Bullet Shoot2() => Shoot1();
}

using UnityEngine;

public class FireCattail : CattailPlant
{
    public override GameObject AnimShoot() => Shoot1()?.gameObject;

    protected override Bullet Shoot1() => ShootTrackingProjectile("Shoot", (int)CreateBullet.BulletType.FireTrack);
}

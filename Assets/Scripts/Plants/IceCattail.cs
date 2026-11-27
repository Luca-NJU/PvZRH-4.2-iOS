using UnityEngine;

public class IceCattail : CattailPlant
{
    public override GameObject AnimShoot() => Shoot1()?.gameObject;

    protected override Bullet Shoot1() => ShootTrackingProjectile("Shoot", (int)CreateBullet.BulletType.IceTrack, 68);
}

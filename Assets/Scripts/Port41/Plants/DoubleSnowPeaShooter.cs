using BulletType = CreateBullet.BulletType;
using UnityEngine;

public class DoubleSnowPeaShooter : Shooter
{
    public Transform shoot;
    public Transform shoot2;

    protected override void Awake()
    {
        base.Awake();
        if (shoot == null)
        {
            shoot = Port41BulletHelper.FindChildRecursive(transform, "Shoot");
        }
    }

    public override GameObject AnimShoot()
    {
        Vector3 pos = Port41BulletHelper.GetShootOrigin(transform, shoot, new Vector3(0.4f, 0.4f, 0f));
        GameObject obj = Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y, thePlantRow, (int)GetBulletType(), 0, attackDamage);
        if (obj != null && obj.TryGetComponent<Bullet>(out var bullet))
            bullet.fromType = (MixData.PlantType)thePlantType;
        GameAPP.PlaySound(68);
        return obj;
    }

    protected virtual BulletType GetBulletType()
    {
        foreach (var p in Lawnf.Get3x3Plants(thePlantColumn, thePlantRow))
        {
            if (p != null && p.thePlantType == (int)MixData.PlantType.IceBean)
                return (BulletType)97;
        }
        return BulletType.SnowPea;
    }
}

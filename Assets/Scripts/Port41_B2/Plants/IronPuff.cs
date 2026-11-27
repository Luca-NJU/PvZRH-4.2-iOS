using UnityEngine;

public class IronPuff : SmallPuff
{
    public Transform shoot;
    public Transform shoot2;

    protected override void Awake()
    {
        base.Awake();
        if (shoot == null) shoot = Port41BulletHelper.FindChildRecursive(transform, "Shoot");
    }

    public override GameObject AnimShoot() => Shoot1()?.gameObject;

    protected override Bullet Shoot1()
    {
        if (board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive())
            return null;

        Vector3 position = Port41BulletHelper.GetShootOrigin(transform, shoot, new Vector3(0.3f, 0.2f, 0f));
        int damage = attackDamage > 0 ? attackDamage : this.CalculateAttackDamage(80);
        GameObject shot = Port41BulletHelper.SpawnBullet(position.x + 0.1f, position.y, thePlantRow, 90, 3, damage);
        if (shot == null || !shot.TryGetComponent<Bullet>(out var bullet))
            return null;

        bullet.fromType = (MixData.PlantType)thePlantType;
        GameAPP.PlaySound(57);
        return bullet;
    }
}

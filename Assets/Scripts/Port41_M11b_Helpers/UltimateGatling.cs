using UnityEngine;

public class UltimateGatling : SuperCherryShooter
{
    protected override void Start()
    {
        base.Start();
        if (Lawnf.TravelUltimate(UltiBuff.快速填装)) this.AddSpeed(1f);
    }

    protected override Bullet Shoot1()
    {
        Bullet primary = base.Shoot1();
        if (primary == null) return null;

        if (Lawnf.TravelAdvanced(AdvBuff.火力全开))
        {
            FireWave(primary, 0f);
            FireWave(primary, .5f);
        }

        return primary;
    }

    private void FireWave(Bullet primary, float phase)
    {
        Vector2 origin = primary.transform.position;
        var shot = CreateBullet.Instance.SetBullet(origin.x, origin.y, thePlantRow, 3, (int)BulletMoveWay.Sin);
        if (shot == null || !shot.TryGetComponent(out Bullet bullet)) return;
        bullet.Damage = attackDamage;
        bullet.fromType = (MixData.PlantType)thePlantType;
        bullet.theExistTime = phase;
    }
}

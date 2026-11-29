using UnityEngine;

public class UltimateDoomScared : GatlingDoomScaredy
{
    protected override void ScaredEvent()
    {
        if (board == null || attributeCountdown > 0f) return;
        board.boardAction.SetDoom(thePlantColumn, thePlantRow, false, damage: attackDamage, fromType: thePlantType);
        thePlantAttackInterval = 3f;
        this.SetAttributeCountdown(.3f);
    }

    public override GameObject Shoot1()
    {
        if (board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive()) return null;
        int shotLimit = Lawnf.TravelAdvanced(AdvBuff.核能威慑) ? 4 : 16;
        bool largeShot = ++doomTimes >= shotLimit;
        var muzzle = shoot != null ? shoot : Port41BulletHelper.FindChildRecursive(transform, "Shoot");
        if (muzzle == null) return null;
        if (muzzle.childCount > 0) muzzle = muzzle.GetChild(0);
        var position = muzzle.position;
        var shot = CreateBullet.Instance.SetBullet(position.x, position.y, thePlantRow, largeShot ? 195 : 194, 0);
        if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
        {
            bullet.Damage = largeShot ? 6 * attackDamage : attackDamage;
            bullet.fromType = (MixData.PlantType)thePlantType;
            bullet.parentPlant = gameObject;
        }
        thePlantAttackInterval = Mathf.Max(.2f, thePlantAttackInterval - .1f);
        if (largeShot)
        {
            doomTimes = 0;
            if (!Lawnf.TravelAdvanced(AdvBuff.枕戈待旦))
                thePlantAttackCountDown = 3f * thePlantAttackInterval;
        }
        GameAPP.PlaySound(Random.Range(3, 5), .5f, 1f);
        return shot;
    }
}

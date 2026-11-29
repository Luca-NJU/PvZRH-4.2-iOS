using UnityEngine;

public class FlyingThreePeater : ThreePeater
{
    protected override void Awake()
    {
        base.Awake();
        isFly = true;
    }

    protected override GameObject FireShot()
    {
        if (!CanFire()) return null;

        Vector3 origin = GetMuzzlePosition();
        GameObject center = FirePea(origin, thePlantRow, BulletMoveWay.MoveRight);
        if (center == null) return null;

        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        if (thePlantRow > 0) ShootUpper();
        if (thePlantRow + 1 < board.roadNum) ShootLower();
        if (thePlantRow == 0 || thePlantRow == board.roadNum - 1)
            Invoke(nameof(ExtraBullet), 0.2f);
        return center;
    }

    public override void DieEventMustExecute(DieReason reason = DieReason.Default)
    {
        EventManager.RemoveOwner(this);
        EvolutionFogSystem.UnregisterLightPlant(this);
        if (board != null)
            AoeDamage.SmallBomb(transform.position, 2.0f, LayerMask.GetMask("Zombie"), thePlantRow, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300), thePlantType);
    }

    protected virtual void ExtraBullet()
    {
        if (CanFire()) FirePea(GetMuzzlePosition(), thePlantRow, BulletMoveWay.MoveRight);
    }

    protected override Bullet Shoot1()
    {
        GameObject shot = AnimShoot();
        return shot != null ? shot.GetComponent<Bullet>() : null;
    }

    protected virtual void ShootLower()
    {
        if (!CanFire() || thePlantRow + 1 >= board.roadNum) return;
        FirePea(GetMuzzlePosition(), thePlantRow + 1, BulletMoveWay.Free);
    }

    protected virtual void ShootUpper()
    {
        if (!CanFire() || thePlantRow <= 0) return;
        FirePea(GetMuzzlePosition(), thePlantRow - 1, BulletMoveWay.Fly);
    }

    private bool CanFire() => board != null && GameAPP.theGameStatus == 0 && thePlantHealth > 0;

    private Vector3 GetMuzzlePosition()
    {
        return Port41BulletHelper.GetShootOrigin(transform, null, new Vector3(0.45f, 0.6f, 0f));
    }

    private GameObject FirePea(Vector3 origin, int row, BulletMoveWay movement)
    {
        const int superFirePea = 87;
        if (GameAPP.bulletPrefab[superFirePea] == null) return null;

        // Legacy threepeater movement modes 4 and 5 carry shots into the neighbouring lane.
        GameObject shot = Port41BulletHelper.SpawnBullet(origin.x, origin.y, row, superFirePea, (int)movement, attackDamage);
        if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
            bullet.fromType = (MixData.PlantType)thePlantType;
        return shot;
    }
}

using UnityEngine;

public class CactusBlover : Cactus
{
    protected override void Awake()
    {
        base.Awake();
        isFly = true;
    }

    protected override void Start()
    {
        base.Start();
        GameAPP.PlaySound((int)SoundType.Blover, 0.5f, 1f);
        Blover.BlowAllAirborne();
        if (FogMgr.Instance != null || board?.SceneLayout?.HasFog == true)
            FogMgr.Blown();
    }

    public override GameObject Shoot1()
    {
        if (board == null || GameAPP.theGameStatus != 0) return null;

        int bulletType = GetBulletType();
        if (GameAPP.bulletPrefab[bulletType] == null) return null;
        Vector3 pos = Port41BulletHelper.GetShootOrigin(transform, null, new Vector3(0.45f, 0.55f, 0f));
        GameObject shot = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, bulletType,
            (int)BulletMoveWay.Fly, attackDamage);
        if (shot == null || !shot.TryGetComponent<Bullet>(out var bullet)) return null;
        bullet.fromType = (MixData.PlantType)thePlantType;
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return shot;
    }

    protected virtual void BlowZombie()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        foreach (var z in Lawnf.GetAllZombies(board))
        {
        if (z != null && !z.isMindControlled && z.theStatus != 1)
        z.KnockBack(0.6f, 0);
        }
    }

    protected override GameObject SearchZombie()
    {
        if (this == null) return default;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        Zombie z = Lawnf.GetNearestZombie(transform.position, thePlantRow, 14f);
        return (z != null && Lawnf.InLandStatus(z)) ? z.gameObject : null;
    }
}

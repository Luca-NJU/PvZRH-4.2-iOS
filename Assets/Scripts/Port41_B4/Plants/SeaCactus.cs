using UnityEngine;

public class SeaCactus : Cactus
{
    private int growLevel;
    private float _growTimer = 15f;

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || !this.IsPlantActive() || growLevel != 0) return;
        _growTimer -= Time.deltaTime;
        if (_growTimer <= 0f) AttributeEvent();
    }

    public void AttributeEvent()
    {
        if (growLevel == 0) Grow();
    }

    public void Grow()
    {
        if (growLevel < 2)
        {
            growLevel++;
            if (anim != null) anim.SetTrigger("grow");
            GameAPP.PlaySound(SoundType.PlantGrow);
        }
    }

    public override GameObject Shoot1()
    {
        Vector3 pos = Port41BulletHelper.GetShootOrigin(transform, transform.Find("Shoot"), new Vector3(0.4f, 0.4f, 0f));
        GameObject shot = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, (int)CreateBullet.BulletType.Puff, 0, attackDamage);
        if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
        {
            bullet.fromType = (MixData.PlantType)thePlantType;
            GameAPP.PlaySound(SoundType.Puff);
        }
        return shot;
    }

    protected override void PlantShootUpdate()
    {
        thePlantAttackCountDown -= Time.deltaTime;
        if (thePlantAttackCountDown > 0f) return;

        thePlantAttackCountDown = (thePlantAttackInterval > 0f ? thePlantAttackInterval : 1.5f) + Random.Range(-0.1f, 0.1f);
        GameObject target = SearchZombie();
        if (target == null || !target.TryGetComponent<Zombie>(out var zombie)) return;

        bool airborne = TypeMgr.IsAirborneZombie(zombie);
        if (anim != null) anim.SetTrigger(airborne ? "shoot2" : "shoot");
        else if (airborne) AnimShoot2();
        else AnimShoot();
    }

    protected override GameObject SearchZombie()
    {
        if (board == null || board.zombieArray == null || shadow == null) return null;

        GameObject ground = null;
        float plantX = shadow.transform.position.x;
        float entranceLimit = IOSDisplayAdapter.UsesLetterbox
            ? Mathf.Max(9.2f, CreateZombie.GetDefaultEntranceX(board) + 0.05f)
            : 9.2f;
        foreach (GameObject candidate in board.zombieArray)
        {
            if (candidate == null || !candidate.TryGetComponent<Zombie>(out var zombie)
                || zombie.theZombieRow != thePlantRow || zombie.shadow == null
                || zombie.IsAwaitingVisibleEntrance || !SearchUniqueZombie(zombie))
                continue;

            float x = zombie.shadow.transform.position.x;
            if (x <= plantX || x >= entranceLimit) continue;
            if (TypeMgr.IsAirborneZombie(zombie)) return candidate;
            if (ground == null && BulletHitFilter.CanHitGroundZombie(zombie)) ground = candidate;
        }
        return ground;
    }

    public override GameObject Shoot2()
    {
        if (board == null || GameAPP.theGameStatus != 0) return null;

        Vector3 pos = Port41BulletHelper.GetShootOrigin(transform, transform.Find("Shoot2"), new Vector3(0.45f, 0.35f, 0f));
        GameObject shot = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, GetBulletType(), 3, attackDamage);
        if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
        {
            bullet.fromType = (MixData.PlantType)thePlantType;
            GameAPP.PlaySound(Random.Range(3, 5));
        }
        return shot;
    }
}

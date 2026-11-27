using UnityEngine;

public class Thrower : Shooter
{
    public float flightTime = 1.1f;

    protected override void Awake()
    {
        base.Awake();
        if (flightTime <= 0f) flightTime = 1.1f;
    }

    protected virtual bool CheckRange(Zombie zombie)
    {
        return zombie != null && zombie.theStatus != 1 && !zombie.isMindControlled && zombie.theZombieRow == thePlantRow;
    }

    protected virtual bool DetactiveEnermy()
    {
        if (board == null || board.zombieArray == null) return false;
        Zombie candidate = ThrowerSearchZombie();
        if (candidate != null && candidate.theStatus != 1 && !candidate.isMindControlled)
        {
            float dist = Mathf.Abs(candidate.transform.position.x - transform.position.x);
            return dist <= 14.5f;
        }
        foreach (var go in board.zombieArray)
        {
            if (go != null && go.TryGetComponent<Zombie>(out var z) && z.theZombieRow == thePlantRow && z.theStatus != 1 && !z.isMindControlled)
                return true;
        }
        return false;
    }

    protected Plant FindUmbrella(Vector2 startPosition)
    {
        var list = Lawnf.GetAllPlants(board);
        foreach (var p in list)
        {
            if (p != null && (p.thePlantType == 26 || p.thePlantType == 1138 || p.thePlantType == 1139))
            {
                if (Vector2.Distance(p.transform.position, startPosition) < 2.2f)
                    return p;
            }
        }
        return null;
    }

    protected virtual int GetBulletType() => 0;
    protected virtual int GetBulletType2() => GetBulletType();

    protected virtual Zombie ThrowerSearchZombie()
    {
        if (board == null || board.zombieArray == null) return null;
        Zombie nearest = null;
        float bestX = float.MaxValue;
        for (int i = 0; i < board.zombieArray.Count; i++)
        {
            var go = board.zombieArray[i];
            if (go == null || !go.TryGetComponent<Zombie>(out var z) || z.theStatus == 1 || z.isMindControlled) continue;
            if (z.theZombieRow == thePlantRow && z.transform.position.x >= transform.position.x - 0.5f && z.transform.position.x < bestX)
            {
                bestX = z.transform.position.x;
                nearest = z;
            }
        }
        return nearest;
    }

    public static bool ThrowSearchZombie(Zombie zombie)
    {
        return zombie != null && zombie.theStatus != 1 && !zombie.isMindControlled;
    }

    protected virtual Bullet Shoot1()
    {
        Bullet bullet = ShootZombie(ThrowerSearchZombie());
        if (bullet == null) return null;
        UniqueEffect(bullet);
        return bullet;
    }

    protected virtual Bullet Shoot2()
    {
        if (board == null) return null;
        Zombie target = ThrowerSearchZombie();
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, null, new Vector3(0.2f, 0.45f, 0f));
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        var go = Port41BulletHelper.SpawnLobbedBullet(origin.x, origin.y, thePlantRow, target != null ? target.gameObject : null, GetBulletType2(), dmg, 1.5f, Mathf.Max(0.4f, flightTime));
        if (go == null || !go.TryGetComponent<Bullet>(out var b)) return null;
        UniqueEffect2(b);
        return b;
    }

    protected virtual Bullet ShootZombie(Zombie zombie)
    {
        if (board == null) return null;
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, null, new Vector3(0.3f, 0.4f, 0f));
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        GameObject targetGo = zombie != null ? zombie.gameObject : null;
        var go = Port41BulletHelper.SpawnLobbedBullet(origin.x, origin.y, thePlantRow, targetGo, GetBulletType(), dmg, 1.5f, Mathf.Max(0.4f, flightTime));
        return go != null ? go.GetComponent<Bullet>() : null;
    }

    protected void MelonShoot()
    {
        if (board == null) return;
        Zombie target = ThrowerSearchZombie();
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, null, new Vector3(0.2f, 0.45f, 0f));
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        var go = Port41BulletHelper.SpawnLobbedBullet(origin.x, origin.y, thePlantRow, target != null ? target.gameObject : null, GetBulletType(), dmg, 1.8f, Mathf.Max(0.4f, flightTime));
        if (go != null && go.TryGetComponent<Bullet>(out var bullet))
        {
            bullet.theBulletDamage = dmg;
            if (target != null) bullet.ThrowTo(target, origin, flightTime);
            else bullet.ThrowToNull(origin, flightTime);
            UniqueEffect(bullet);
        }
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1.0f);
    }

    protected virtual void PlantShootUpdate()
    {
        if (GameAPP.theGameStatus != 0) return;
        thePlantAttackCountDown -= Time.deltaTime * Mathf.Max(0.1f, thePlantSpeed);
        if (thePlantAttackCountDown <= 0f)
        {
            thePlantAttackCountDown = Mathf.Max(0.25f, thePlantAttackInterval + Random.Range(-0.15f, 0.15f));
            if (DetactiveEnermy())
            {
                if (anim != null) anim.SetTrigger("shoot");
                else AnimShoot();
            }
        }
    }
    protected virtual void SetShoot() { AnimShoot(); }
    protected virtual void UniqueEffect(Bullet bullet) { }
    protected virtual void UniqueEffect2(Bullet bullet) { }

    public override GameObject AnimShoot()
    {
        var b = Shoot1();
        return b != null ? b.gameObject : null;
    }
}

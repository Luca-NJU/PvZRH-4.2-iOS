using UnityEngine;

public class FinalFume : IceDoomFume
{
    private ParticleSystem particle;
    private ParticleSystem.EmissionModule emission;

    protected override void Awake()
    {
        base.Awake();
        if (transform.childCount > 1 && transform.GetChild(1).TryGetComponent(out particle))
            emission = particle.emission;
    }

    protected override void PlantShootUpdate()
    {
        UpdateAttackCountDown();
        if (thePlantAttackCountDown > 0f) return;
        thePlantAttackCountDown = thePlantAttackInterval;
        if (anim != null) anim.SetBool("shooting", SearchZombie() != null || SearchBoss() != null);
    }

    protected override GameObject SearchZombie()
    {
        if (board == null || board.zombieArray == null) return null;
        float origin = shadow != null ? shadow.transform.position.x : transform.position.x;
        foreach (GameObject unit in board.zombieArray)
        {
            if (unit != null && unit.TryGetComponent<Zombie>(out var zombie) && IsCloudTarget(zombie, origin))
                return unit;
        }
        return null;
    }

    private bool IsCloudTarget(Zombie zombie, float origin)
    {
        if (zombie == null || zombie.theZombieRow != thePlantRow || zombie.isMindControlled
            || zombie.IsAwaitingVisibleEntrance || zombie.theStatus == (int)ZombieStatus.Dying)
            return false;
        float x = zombie.shadow != null ? zombie.shadow.transform.position.x : zombie.transform.position.x;
        return x > origin && IsLandStatus(zombie);
    }

    private static bool IsLandStatus(Zombie zombie)
    {
        switch ((ZombieStatus)zombie.theStatus)
        {
            case ZombieStatus.Pol_jump:
            case ZombieStatus.Snokle_inWater:
            case ZombieStatus.Dolphinrider_jump:
            case ZombieStatus.Flying:
            case ZombieStatus.Miner_digging:
            case ZombieStatus.Miner_rising:
            case ZombieStatus.Imp_fly:
            case ZombieStatus.Polo_bigJump:
            case ZombieStatus.Boss:
            case ZombieStatus.Bungi_down:
            case ZombieStatus.Bungi_up:
            case ZombieStatus.Bungi_awake:
                return false;
            default:
                return true;
        }
    }

    private void EnableParticle()
    {
        if (particle == null) return;
        if (particle.TryGetComponent<Renderer>(out var renderer))
            renderer.sortingLayerName = $"particle{board?.VisualRow(thePlantRow) ?? thePlantRow}";
        emission.enabled = true;
    }

    private void DisableParticle()
    {
        if (particle != null) emission.enabled = false;
    }

    protected override GameObject FireShot()
    {
        AttackZombie();
        return null;
    }

    protected override Bullet Shoot1()
    {
        AttackZombie();
        return null;
    }

    private void AttackZombie()
    {
        if (board == null || board.zombieArray == null) return;
        float origin = shadow != null ? shadow.transform.position.x : transform.position.x;
        int damage = attackDamage;
        var source = (MixData.PlantType)thePlantType;
        ShootCactusSpines(damage, source);
        foreach (GameObject unit in board.zombieArray)
        {
            if (unit != null && unit.TryGetComponent<Zombie>(out var zombie) && IsCloudTarget(zombie, origin))
                zombieList.Add(zombie);
        }

        bool hitTarget = zombieList.Count != 0;
        for (int i = zombieList.Count - 1; i >= 0; i--)
        {
            Zombie zombie = zombieList[i];
            if (zombie == null || zombie.isMindControlled || zombie.theStatus == (int)ZombieStatus.Dying)
                continue;
            zombie.TakeSourcedDamage(DamageType.IceAll, damage, source);
            zombie.AddfreezeLevel(20);
            TrySetMindControl(zombie, damage, source);
        }
        zombieList.Clear();
        if (hitTarget) GameAPP.PlaySound(Random.Range(0, 3));
    }

    private void ShootCactusSpines(int damage, MixData.PlantType source)
    {
        Transform muzzle = transform.Find("Shoot");
        if (muzzle == null || GameAPP.bulletPrefab[100] == null) return;
        Vector3 position = muzzle.position;
        int count = this.GetShootingLevel();
        for (int i = 0; i < count; i++)
        {
            float x = position.x + Random.Range(-0.2f, 0.2f);
            float y = position.y + Random.Range(-0.2f, 0.2f);
            var shot = Port41BulletHelper.SpawnBullet(x, y, thePlantRow, 100, 0, (int)(damage * 0.8f));
            if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
                bullet.fromType = source;
        }
    }

    private void TrySetMindControl(Zombie zombie, int damage, MixData.PlantType source)
    {
        if (zombie == null || zombie.theStatus == (int)ZombieStatus.Dying) return;
        float maximum = zombie.theMaxHealth + (float)zombie.theFirstArmorMaxHealth;
        if (maximum <= 0f) return;
        float healthFraction = (zombie.theHealth + (float)zombie.theFirstArmorHealth) / maximum;
        float threshold = Mathf.Max(0.75f, Mathf.Sqrt(Mathf.Clamp01(healthFraction / 0.4f)));
        if (Random.value < threshold) return;

        zombie.SetMindControl();
        SmallDoom(zombie, damage, source);
        GameAPP.PlaySound(70);
    }

    private void SmallDoom(Zombie origin, int damage, MixData.PlantType source)
    {
        Vector3 position = origin.shadow != null ? origin.shadow.transform.position : origin.transform.position;
        int blastDamage = (int)System.Math.Min(int.MaxValue, 3L * damage);
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(position, 1f, zombieLayer))
        {
            if (hit.TryGetComponent<Zombie>(out var target) && target.theZombieRow == origin.theZombieRow
                && !target.isMindControlled && !target.IsAwaitingVisibleEntrance)
                target.TakeSourcedDamage(DamageType.Explode, blastDamage, source);
        }
        CreateParticle.SetParticle(27, position + Vector3.up * 0.5f, board.VisualRow(origin.theZombieRow));
    }
}

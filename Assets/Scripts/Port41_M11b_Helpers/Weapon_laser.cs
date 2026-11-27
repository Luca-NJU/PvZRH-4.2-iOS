using System.Collections.Generic;
using UnityEngine;

public class Weapon_laser : PlayerWeapon
{
    public List<Zombie> targetZombies = new List<Zombie>();
    public List<Weapon_laser_light> weapon_Laser_Lights = new List<Weapon_laser_light>();

    private bool CheckZombie(Zombie z) => BulletHitFilter.CanHitGroundZombie(z) && !z.beforeDying;
    private bool CheckLightTarget(Zombie z) => CheckZombie(z) && targetZombies.Contains(z);

    private Weapon_laser_light GetFreeWeapon()
    {
        foreach (var w in weapon_Laser_Lights) if (w != null && w.zombie == null) return w;
        var go = new GameObject("LaserLight");
        go.transform.SetParent(transform, false);
        var light = go.AddComponent<Weapon_laser_light>();
        light.weapon_Laser = this;
        weapon_Laser_Lights.Add(light);
        return light;
    }

    private void SearchZombie()
    {
        targetZombies.RemoveAll(z => !CheckZombie(z));
        if (Board.Instance == null || Board.Instance.zombieArray == null) return;
        int maxTargets = Mathf.Clamp(shootCount, 1, 8);
        foreach (var go in Board.Instance.zombieArray)
        {
            if (targetZombies.Count >= maxTargets) break;
            if (go != null && go.TryGetComponent<Zombie>(out var z) && CheckZombie(z) && !targetZombies.Contains(z))
                targetZombies.Add(z);
        }
    }

    private void UpdateLaser()
    {
        foreach (var light in weapon_Laser_Lights)
        {
            if (light == null) continue;
            if (light.zombie != null && !CheckLightTarget(light.zombie)) light.zombie = null;
            light.OnUpdate();
        }
        foreach (var z in targetZombies)
        {
            bool assigned = false;
            foreach (var light in weapon_Laser_Lights) if (light != null && light.zombie == z) { assigned = true; break; }
            if (!assigned)
            {
                var free = GetFreeWeapon();
                if (free != null) free.zombie = z;
            }
        }
    }

    public override void OnUpdate() { SearchZombie(); UpdateLaser(); base.OnUpdate(); }

    protected override void Shoot()
    {
        if (targetZombies.Count == 0) SearchZombie();
        if (targetZombies.Count == 0) return;

        if (evolution > 0)
        {
            Zombie target = targetZombies.Find(CheckZombie);
            if (target == null) return;

            Vector3 center = (target.shadow != null ? target.shadow.transform.position : target.transform.position) + Vector3.up * 0.5f;
            int damage = (int)(AttackDamage * (1f + 2f * shootCount / 3f));
            var struck = new HashSet<Zombie>();
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, 2f, zombieLayer))
            {
                if (BulletHitFilter.TryResolveZombie(hit, out var victim)
                    && BulletHitFilter.CanHitGroundZombie(victim) && struck.Add(victim))
                    victim.TakeDamage((int)DamageType.Shieldless, damage);
            }
            CreateParticle.SetParticle(100, center, target.theZombieRow, setLayer: false);
            GameAPP.PlaySound(40, 0.5f, 1f);
            return;
        }

        int shotDamage = AttackDamage;
        foreach (var target in targetZombies)
        {
            if (!CheckZombie(target)) continue;
            target.TakeDamage((int)DamageType.Shieldless, shotDamage);
            ParticleManager.Instance?.SetParticle(ParticleType.LanternLaser, target.transform.position, target.theZombieRow);
        }
        GameAPP.PlaySound((int)SoundType.Laser, 0.45f, 1f);
    }

    private void OnDestroy()
    {
        foreach (var light in weapon_Laser_Lights) if (light != null) Destroy(light.gameObject);
        weapon_Laser_Lights.Clear();
    }
}

using System.Collections;
using UnityEngine;
using BulletType = CreateBullet.BulletType;

public class UltimateChomper : SuperChomper
{
    public override void AnimShoot()
    {
        if (board == null) return;
        Transform muzzle = transform.Find("Shoot");
        Vector3 pos = muzzle != null ? muzzle.position : transform.position + Vector3.right * 0.5f;
        var go = CreateBullet.Instance != null ? CreateBullet.Instance.SetBullet(pos.x, pos.y, thePlantRow, (int)BulletType.NormalTrack, 1) : null;
        if (go != null && go.TryGetComponent<Bullet>(out var b))
            b.theBulletDamage = Mathf.Max(120, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 120));
        GameAPP.PlaySound(UnityEngine.Random.Range(3, 5));
    }

    protected virtual void Bite(Zombie zombie)
    {
        if (zombie == null) return;
        int dmg = TypeMgr.IsBossZombie((ZombieType)zombie.theZombieType)
            ? Mathf.Max(200, Mathf.RoundToInt(zombie.theMaxHealth * 0.1f))
            : Mathf.Max(400, zombie.theMaxHealth);
        zombie.TakeDamage(0, dmg);
        if (Lawnf.TravelAdvanced(12032)) Summon();
        this.SetAttributeCountdown(Lawnf.TravelUltimate(10) ? 2f : 5f);
    }

    public override void BiteEvent()
    {
        if (zombie != null && zombie.TryGetComponent<Zombie>(out var target))
        {
            Bite(target);
            GameAPP.PlaySound(49);
            return;
        }
        Vector2 center = (Vector2)transform.position + Vector2.right * 0.8f;
        var cols = Physics2D.OverlapBoxAll(center, new Vector2(2f, 1.5f), 0f);
        foreach (var c in cols)
        {
            if (c != null && c.TryGetComponent<Zombie>(out var z) && !z.isMindControlled && z.theStatus != 1)
            {
                Bite(z);
                break;
            }
        }
        GameAPP.PlaySound(49);
    }

    protected virtual void LimHealth()
    {
        if (Lawnf.TravelAdvanced(12032))
            thePlantMaxHealth = Mathf.Max(thePlantMaxHealth, 8000);
        if (thePlantHealth > thePlantMaxHealth) thePlantHealth = thePlantMaxHealth;
        if (thePlantHealth < 0) thePlantHealth = 0;
    }

    protected virtual void OnAfterInitText()
    {
        if (thePlantMaxHealth < 4000) thePlantMaxHealth = 4000;
        if (thePlantHealth < thePlantMaxHealth) thePlantHealth = thePlantMaxHealth;
        LimHealth();
    }

    public virtual void Recover(float health, DamageType damageType = DamageType.Normal, bool particle = true, bool continuous = false)
    {
        int amt = Mathf.Max(1, Mathf.RoundToInt(health * (Lawnf.TravelUltimate(10) ? 1.5f : 1f)));
        base.Recover(amt);
        if (particle)
            CreateParticle.SetParticle((int)ParticleType.Health, transform.position, thePlantRow);
    }

    private void Summon()
    {
        if (CreateZombie.Instance == null) return;
        CreateZombie.Instance.SetZombieWithMindControl(thePlantColumn, thePlantRow, (int)ZombieType.Gargantuar, transform.position.x + 0.5f, false);
        CreateParticle.SetParticle((int)ParticleType.MindControl, transform.position + Vector3.right * 0.5f, thePlantRow);
        GameAPP.PlaySound(30);
    }

    private IEnumerator Shooting()
    {
        for (int i = 0; i < 3; i++)
        {
            AnimShoot();
            yield return new WaitForSeconds(0.15f);
        }
        FlashOnce();
    }

    public void SuperShoot()
    {
        if (board == null || CreateBullet.Instance == null) return;
        StartCoroutine(Shooting2());
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
    }

    private IEnumerator Shooting2()
    {
        Vector3 origin = Port41BulletHelper.GetShootOrigin(
            transform, transform.Find("Shoot"), Vector3.right * 0.5f);
        var fixedUpdate = new WaitForFixedUpdate();
        for (int volley = 0; volley < 5; volley++)
        {
            if (board == null || CreateBullet.Instance == null || thePlantHealth <= 0) yield break;
            for (int shot = 0; shot < 5; shot++)
            {
                float x = origin.x + Random.Range(-0.3f, 0.3f);
                float y = origin.y + Random.Range(-0.3f, 0.3f);
                GameObject projectile = CreateBullet.Instance.SetBullet(
                    x, y, thePlantRow, (int)BulletType.SuperCherry, (int)BulletMoveWay.Throw);
                if (projectile == null || !projectile.TryGetComponent<SuperCherryBullet>(out var cherry)) continue;
                float vx = Random.Range(6f, 10f);
                float vy = -vx * Random.Range(0.2f, 0.5f);
                cherry.parentPlant = gameObject;
                cherry.fromType = (MixData.PlantType)thePlantType;
                cherry.Damage = attackDamage * 3 / 10;
                cherry.SetBallisticVelocity(new Vector2(vx, vy));
            }
            yield return fixedUpdate;
        }
    }
}

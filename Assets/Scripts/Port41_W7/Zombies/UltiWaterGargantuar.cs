using UnityEngine;

public class UltiWaterGargantuar : DrownGargantuar
{
    private const int WeaponCapacity = 7;
    private const int ArmedStatus = (int)ZombieStatus.Gargantuar_withImp;

    protected override bool UsesLegacyImpThrow => false;
    protected override bool UsesLegacyRangedAttack => false;

    protected override void Awake()
    {
        base.Awake();
        attributeCountDown = 1.0f;
        attributeCount = WeaponCapacity;
    }

    protected override void Start()
    {
        base.Start();
        theStatus = ArmedStatus;
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1 || attributeCountDown <= 0f) return;
        attributeCountDown -= Time.deltaTime;
        if (attributeCountDown <= 0f) AttributeEvent();
    }

    public virtual void AttributeEvent()
    {
        attributeCountDown = 1f;
        if (theStatus != (int)ZombieStatus.Default) return;
        if (Lawnf.TravelDebuff(26)) attributeCountDown /= 3f;
        if (attributeCount >= WeaponCapacity) return;

        ++attributeCount;
        if (weapons != null)
        {
            for (int i = 0; i < Mathf.Min(attributeCount, weapons.Count); i++)
                if (weapons[i] != null && weapons[i].TryGetComponent<SpriteRenderer>(out var renderer))
                    renderer.enabled = true;
        }
        if (attributeCount == WeaponCapacity) theStatus = ArmedStatus;
    }

    protected override void BodyTakeDamage(int theDamage)
    {
        base.BodyTakeDamage(theDamage);
        if (theHealth <= 0f || theHealth >= theMaxHealth || theStatus != ArmedStatus || isMindControlled)
            return;
        theStatus = (int)ZombieStatus.Default;
        if (anim != null && anim.runtimeAnimatorController != null)
            anim.SetTrigger("throw");
        else
            AnimThrow();
    }
    public override long GetDamage(long theDamage, DamageType theDamageType, bool fix = false, MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        float damage = theDamage;
        if (!fix && board != null)
        {
            foreach (var zombieObject in board.zombieArray)
            {
                if (zombieObject != null && zombieObject.TryGetComponent<Zombie>(out var zombie)
                    && zombie.theStatus != 1 && TypeMgr.IsGargantuar(zombie.theZombieType))
                    damage *= 0.9f;
            }
        }
        return base.GetDamage((int)Mathf.Max(1f, damage), theDamageType, fix, fromType);
    }

    protected override int AdjustIncomingDamage(DamageType type, int damage) =>
        Lawnf.ToInt(GetDamage(damage, type));

    public virtual void GetDamage()
    {
        GetDamage(0, (DamageType)0, false, (MixData.PlantType)(-1));
    }

    public virtual void Grab()
    {
        if (theStatus == 1 || board == null) return;
        foreach (var p in Lawnf.Get1x1Plants(Lawnf.GetColumnFromX(transform.position.x), theZombieRow))
        {
            if (p != null) { p.TakeDamage(100); break; }
        }
    }

    public override Zombie AnimThrow()
    {
        if (isMindControlled || theStatus == 1 || attributeCount <= 0) return null;
        if (Lawnf.TravelDebuff(27)) Recover(((long)theMaxHealth + theFirstArmorMaxHealth) / 10L);

        var projectilePrefab = Resources.Load<GameObject>("zombies/zombie_drown/weapon");
        if (projectilePrefab == null || board == null || weapons == null) return null;
        foreach (var weapon in weapons)
        {
            if (weapon == null || !weapon.TryGetComponent<SpriteRenderer>(out var renderer)) continue;
            renderer.enabled = false;
            var projectileObject = Instantiate(projectilePrefab, (Vector2)weapon.transform.position, Quaternion.identity, board.transform);
            if (!projectileObject.TryGetComponent<DrownProjectile>(out var projectile))
            {
                projectile = projectileObject.AddComponent<DrownProjectile>();
                projectile.damage = 0;
            }
            projectile.SetGargantuarWeapon(theZombieRow);
        }
        attributeCount = 0;
        attributeCountDown = 1f;
        return null;
    }
}

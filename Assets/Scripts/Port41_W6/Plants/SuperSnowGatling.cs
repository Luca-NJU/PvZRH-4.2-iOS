using UnityEngine;

public class SuperSnowGatling : Shooter
{
    [SerializeField] private Transform shoot = null;
    [SerializeField] protected bool keepShooting;

    protected float timer;
    private static readonly int Shooting = Animator.StringToHash("shooting");

    protected virtual bool UsesNativeGatlingSequence => GetType() == typeof(SuperSnowGatling);

    protected bool CanRunGatling => board != null && GameAPP.theGameStatus == 0 &&
        this.IsPlantActive() && (anim == null || anim.speed != 0f);

    protected override void Awake()
    {
        base.Awake();
        if (transform.Find("Shoot") == null && transform.Find("shoot") == null && transform.Find("Shadow") == null)
        {
            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
        }
    }

    protected override void Start()
    {
        base.Start();
        EvolutionSnowSystem.RegisterSnowImmunePlant(this);
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive()) return;
        if (UsesNativeGatlingSequence || Lawnf.GetNearestZombie(transform.position, thePlantRow, 14f) != null)
            ShootingUpdate();
    }

    protected override void PlantShootUpdate()
    {
        if (!UsesNativeGatlingSequence || (timer == 0f && CanRunGatling)) base.PlantShootUpdate();
    }

    protected Vector3 GetGatlingMuzzle()
    {
        return Port41BulletHelper.GetShootOrigin(transform,
            shoot != null ? shoot : transform.Find("shoot"), new Vector3(0.45f, 0.35f, 0f));
    }

    protected GameObject FirePortBullet(int altOffsetY = 0)
    {
        if (board == null) return null;
        int damage = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20);
        Transform muzzle = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 position = muzzle != null ? muzzle.position :
            transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f);
        GameObject shot = Port41BulletHelper.SpawnBullet(position.x, position.y, thePlantRow, 1, 0, damage);
        Port41BulletHelper.SpawnBullet(position.x + 0.2f, position.y + 0.05f, thePlantRow, 1, 0, damage);
        GameAPP.PlaySound(Random.Range(3, 5));
        return shot;
    }

    public override GameObject AnimShoot() => FireGatlingNormalShot();

    public new virtual void Shoot1()
    {
        if (UsesNativeGatlingSequence)
        {
            FireGatlingNormalShot();
            return;
        }
        if (board == null || GameAPP.theGameStatus != 0) return;

        int damage = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform muzzle = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 position = muzzle != null ? muzzle.position : transform.position + new Vector3(0.45f, 0.35f, 0f);
        Port41BulletHelper.SpawnBullet(position.x, position.y, thePlantRow, 1, 0, damage);
        GameAPP.PlaySound(Random.Range(0, 100), 0.5f, 1f);
    }

    protected GameObject FireGatlingNormalShot()
    {
        if (!CanRunGatling) return null;
        int count = this.GetAttributeCount();
        int chance = Lawnf.TravelUltimate(50) ? 6 : 2;
        if (keepShooting || Random.Range(0, 100) < chance ||
            (board.boardTag.isShooting && count > 100f - this.GetAttributeFloat()))
        {
            SuperShoot();
            return null;
        }

        this.SetAttributeCount(count + 1);
        Vector3 origin = GetGatlingMuzzle();
        origin.x += 0.1f;
        int type = GetBulletType();
        int damage = attackDamage;
        if (type == 25) damage += 20;
        if (type == 153) damage += 10;
        GameObject shot = FireGatlingProjectile(origin, type, damage);
        if (shot != null) GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return shot;
    }

    protected GameObject FireGatlingProjectile(Vector3 position, int type, int damage,
        bool free = false, float angle = 0f, float speed = 6f)
    {
        if (GameAPP.bulletPrefab[type] == null) return null;
        GameObject shot;
        if (free)
        {
            float radians = angle * Mathf.Deg2Rad;
            var direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
            shot = Port41BulletHelper.SpawnDirectionalBullet(position.x, position.y, thePlantRow,
                direction, type, damage, speed, rotateRoot: true);
        }
        else
        {
            shot = Port41BulletHelper.SpawnBullet(position.x, position.y, thePlantRow, type, 0, damage);
        }

        if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
        {
            bullet.Damage = damage;
            bullet.fromType = (MixData.PlantType)thePlantType;
            bullet.FreeAim = free;
        }
        return shot;
    }

    protected virtual int GetBulletType()
    {
        foreach (Plant plant in Lawnf.Get3x3Plants(thePlantColumn, thePlantRow))
        {
            if (plant != null && plant.thePlantType == 241) return 97;
        }
        return 15;
    }

    public virtual void AttributeEvent()
    {
        if (!UsesNativeGatlingSequence)
        {
            if (board == null || GameAPP.theGameStatus != 0) return;
            attributeCountdown = 8f;
            ParticleManager.Instance?.SetParticle(11, transform.position, thePlantRow);
            foreach (Plant plant in Lawnf.Get3x3Plants(thePlantColumn, thePlantRow))
            {
                if (plant != null && plant.thePlantHealth < plant.thePlantMaxHealth) plant.Recover(40);
            }
            return;
        }

        if (!CanRunGatling) return;
        bool upgraded = Lawnf.TravelUltimate(51);
        int damage = upgraded ? attackDamage * 2 : attackDamage;
        int type = GetBulletType();
        Vector3 origin = GetGatlingMuzzle();
        for (int i = 0; i < 3; i++)
        {
            float angle = Random.Range(-15f, 15f);
            float speed = Random.Range(12f, 14f);
            Vector3 position = origin + new Vector3(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f));
            FireGatlingProjectile(position, type, damage, free: true, angle: angle, speed: speed);
        }
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        SetNextBurstShot();
    }

    protected void SetNextBurstShot()
    {
        bool shooting = timer > 0f || keepShooting;
        this.SetAttributeCountdown(shooting ? 0.02f : 0f);
        if (!shooting) SetShootingAnimation(false);
    }

    public virtual void ShootingUpdate()
    {
        if (!UsesNativeGatlingSequence)
        {
            ApplyLegacyCloseRangeDamage();
            return;
        }

        if (!CanRunGatling || timer <= 0f) return;
        if (!keepShooting)
            timer = Mathf.Max(0f, timer - Time.deltaTime);
        if (attributeCountdown <= 0f)
            AttributeEvent();
        if (timer <= 0f)
            SetShootingAnimation(false);
    }

    public virtual void SuperShoot()
    {
        if (UsesNativeGatlingSequence)
            SuperShoot2();
        else
            ApplyLegacyCloseRangeDamage();
    }

    public virtual void SuperShoot2()
    {
        if (!UsesNativeGatlingSequence)
        {
            ApplyLegacyCloseRangeDamage();
            return;
        }

        if (!CanRunGatling) return;
        timer = 5f;
        AttributeEvent();
        SetShootingAnimation(true);
        this.SetAttributeCount(0);
    }

    private void SetShootingAnimation(bool value)
    {
        if (anim == null) return;
        foreach (AnimatorControllerParameter parameter in anim.parameters)
        {
            if (parameter.nameHash == Shooting && parameter.type == AnimatorControllerParameterType.Bool)
            {
                anim.SetBool(Shooting, value);
                return;
            }
        }
    }

    public override void Crashed()
    {
        if (TravelRoguePlant.HasCrushProtection(this)) return;
        FlashOnce();
        Die();
    }

    private void ApplyLegacyCloseRangeDamage()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (Zombie zombie in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (zombie != null && Lawnf.InLandStatus(zombie) &&
                Mathf.Abs(zombie.transform.position.x - transform.position.x) <= 4f)
            {
                zombie.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                return;
            }
        }
    }
}

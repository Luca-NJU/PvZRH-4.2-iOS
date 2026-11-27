using UnityEngine;

public class SuperFurnace : AdvancedFurnuce
{
    private float shootTimer;

    protected override bool UsesLegacyFurnaceAttack => false;

    protected override void Awake()
    {
        base.Awake();
        isFly = true;
        Transform sh = transform.Find("Shoot");
        if (sh == null) sh = transform.Find("shoot");
        if (sh == null && transform.Find("Shadow") == null)
        {
            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
        }
    }

    protected override void Start()
    {
        base.Start();
        EvolutionSnowSystem.RegisterWarmthPlant(this, 1);
    }

    protected override void Update()
    {
        base.Update();
        if (board != null && GameAPP.theGameStatus == 0 && !(this is UltimateFurnace)) ShootUpdate();
    }

    public override void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        attributeCountdown = 8f;
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        foreach (var p in Lawnf.Get3x3Plants(thePlantColumn, thePlantRow))
        {
            if (p != null && p.thePlantHealth < p.thePlantMaxHealth) p.Recover(40);
        }
    }
    public virtual void GetShield()
    {
        Recover(25);
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
    }
    public virtual void MixUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }
    public virtual void Near()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }
    public virtual void OnMove()
    {
        if (board != null) board.EnsureGridSystem();
    }
    public virtual void ShootUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive() || anim == null) return;
        shootTimer -= Time.deltaTime;
        if (shootTimer >= 0f) return;
        shootTimer = 15f;
        anim.SetTrigger("shoot");
    }

    protected virtual void AnimShoot()
    {
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, transform.Find("water2"),
            new Vector3(0.45f, 0.35f, 0f));
        Bullet_iceBlock_recover.LaunchHome(this, origin, BulletStatus.Super);
    }
}

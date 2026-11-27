using System.Collections.Generic;
using UnityEngine;

public class AdvancedFurnuce : PineFurnace
{
    protected float _portAttackTimer;
    protected virtual bool UsesLegacyFurnaceAttack => true;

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
        EvolutionSnowSystem.RegisterSnowImmunePlant(this);
        EvolutionSnowSystem.RegisterWarmthPlant(this, 1);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        if (_portAuraTimer > 0f) _portAuraTimer -= Time.deltaTime;
        if (_portAuraTimer <= 0f)
        {
            _portAuraTimer = 0.5f;
            EvolutionSnowSystem.RegisterWarmthPlant(this, 1);
        }
        if (!UsesLegacyFurnaceAttack) return;

        float interval = thePlantAttackInterval > 0f ? thePlantAttackInterval : 1.5f;
        _portAttackTimer += Time.deltaTime;
        if (_portAttackTimer < interval) return;
        _portAttackTimer = 0f;
        if (FindNearestZombieInRange(14f, false) != null) FireFurnaceProjectile();
    }

    protected virtual void FireFurnaceProjectile()
    {
        int damage = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        Transform muzzle = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 origin = muzzle != null ? muzzle.position : transform.position + new Vector3(0.45f, 0.35f, 0f);
        Port41BulletHelper.SpawnBullet(origin.x, origin.y, thePlantRow, 0, 0, damage);
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
    }

    public override void AttributeEvent()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        base.AttributeEvent();
        if (CreateCoin.Instance != null)
        CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position);
    }
    public virtual void Grab()
    {
        var tz = FindNearestZombieInRange(4f, false);
        if (tz != null) tz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
    }
    public virtual void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }
}

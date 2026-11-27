using System.Collections.Generic;
using UnityEngine;

public class SolarCabbage : Thrower
{
    public GameObject solarBombPrefab;
    protected float _portProduceTimer;
    protected float _portAuraTimer;

    protected override void Awake()
    {
        base.Awake();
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
        EvolutionFogSystem.RegisterLightPlant(this, 1);
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        if (_portAuraTimer > 0f) _portAuraTimer -= Time.deltaTime;
        if (_portAuraTimer <= 0f)
        {
            _portAuraTimer = 0.5f;
            EvolutionFogSystem.RegisterLightPlant(this, 1);
        }
        _portProduceTimer += Time.deltaTime;
        float pInterval = thePlantProduceInterval > 0f ? thePlantProduceInterval : 18f;
        if (_portProduceTimer >= pInterval)
        {
            _portProduceTimer = 0f;
            { if (board != null && CreateCoin.Instance != null) { CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position); GameAPP.PlaySound(57, 0.4f, 1f); } }
        }
    }

    protected void ProducePortResource()
    {
        if (CreateCoin.Instance != null)
        {
            CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position);
        }
    }

    protected GameObject FirePortBullet(int altOffsetY = 0)
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        Zombie tz = FindNearestZombieInRange(14f, false) ?? FindNearestZombieInRange(16f, true);
        GameObject targetGo = tz != null ? tz.gameObject : null;
        GameObject go = Port41BulletHelper.SpawnLobbedBullet(pos.x, pos.y, thePlantRow, targetGo, 66, dmg, 1.8f, 0.75f);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot()
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform sTr = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 pos = sTr != null ? sTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 28, 0, dmg);
        GameAPP.PlaySound(57, 0.5f, 1f);
        return go;
    }

    public virtual void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        attributeCountdown = 8f;
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        foreach (var p in Lawnf.Get3x3Plants(thePlantColumn, thePlantRow))
        {
            if (p != null && p.thePlantHealth < p.thePlantMaxHealth) p.Recover(40);
        }
    }
    public virtual void OnCreate()
    {
        PotEffects.CabbagePotEffect(this);
    }
    public virtual void OnMove()
    {
        PotEffects.CabbagePotEffect(this);
    }
    public virtual void SuperEnd()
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
    public virtual bool SuperSkill()
    {
        if (!this.IsPlantActive() || board == null) return false;
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(69, transform.position, thePlantRow);
        GameAPP.PlaySound(66, 0.5f, 1f);
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
            if (z != null && Lawnf.InLandStatus(z)) z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 900));
        return true;
    }
    public virtual void SuperStart()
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
    public virtual void UniqueEffect()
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

    protected void DoPortExplosion(float radius = 2.5f)
    {
        if (board == null) return;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && z.theStatus != 1 && Vector2.Distance(z.transform.position, transform.position) <= radius)
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
        }
    }
}

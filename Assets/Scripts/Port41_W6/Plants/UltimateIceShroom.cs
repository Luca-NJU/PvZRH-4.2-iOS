using System.Collections.Generic;
using UnityEngine;

public class UltimateIceShroom : Plant
{
    private int cnt;
    private int limit;
    public GameObject spark;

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
        EvolutionSnowSystem.RegisterSnowImmunePlant(this);
        Invoke(nameof(AnimExplode), 0.75f);
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 1, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 1, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AnimExplode() { { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800); AoeDamage.MidBomb(transform.position, 2.5f, zombieLayer, thePlantRow, _portDmg, thePlantType); ParticleManager.Instance?.SetParticle(11, transform.position, Mathf.Clamp(thePlantRow, 0, 11)); GameAPP.PlaySound(40, 0.5f, 1f); } } }
    public virtual void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, 4.5f);
        Zombie target = null;
        foreach (var c in cols)
        {
            if (c != null && c.TryGetComponent<Zombie>(out var z) && Lawnf.InLandStatus(z))
            {
                target = z; break;
            }
        }
        if (spark != null && target != null)
        {
            spark.SetActive(true);
            spark.transform.position = target.transform.position;
        }
        attributeCountdown = Lawnf.TravelAdvanced(38) ? 1f : 2f;
    }
    public virtual void DieEvent()
    {
        new BoardAction(board).SetDoom(thePlantColumn, thePlantRow, false, position: transform.position, damage: 1800);
    }

    public virtual void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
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

    private float GetMultiplier(float a)
    {
        float m = 1.0f + this.GetAttributeCount() * 0.1f;
        return Lawnf.TravelAdvanced(24) ? m * a : m;
    }

    public virtual GameObject AnimShoot()
    {
        if (board == null) return null;
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800);
        float radius = Lawnf.TravelAdvanced(38) ? 5.5f : 4f;
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(85, transform.position, thePlantRow);
        foreach (var col in Physics2D.OverlapCircleAll(transform.position, radius))
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && Lawnf.InLandStatus(z))
            {
                z.AddfreezeLevel(40);
                z.TakeDamage(0, dmg);
            }
        }
        new BoardAction(board).SetDoom(thePlantColumn, thePlantRow, false, true, transform.position, dmg);
        return gameObject;
    }
}

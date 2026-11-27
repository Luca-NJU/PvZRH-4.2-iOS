using System.Collections.Generic;
using UnityEngine;

public class UltimateHugeNut : WallNut
{
    private float cd;
    private float temperMultiplier = 1f;

    protected override void Awake()
    {
        base.Awake();
        isNut = true;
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
        EventManager.RemoveListenerOnZombieTakeDamage(OnZombieTakeDamageHandler);
        EventManager.AddListenerOnZombieTakeDamage(OnZombieTakeDamageHandler, this);
        EventManager.AddListener_obj(GameEvent.OnPlantInjured, OnPlantTakeDamageObj, this);
        EventManager.AddListener_obj(GameEvent.OnPlantRecover, OnPlantRecoverObj, this);
    }

    private void OnZombieTakeDamageHandler(DamageInfo info) => GetEnergy();
    private void OnPlantTakeDamageObj(object obj) { GetEnergy(); GetValue(1); }
    private void OnPlantRecoverObj(object obj) => GetEnergy();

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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AttributeEvent()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 0, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } }
    }
    public virtual void CreateTemp()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        GameAPP.PlaySound(11);
        CreateParticle.SetParticle(11, transform.position, Mathf.Clamp(thePlantRow, 0, 5));
    }
    public virtual void DieEventMustExecute()
    {
        EventManager.RemoveOwner(this);
        if (board != null)
            AoeDamage.BigBomb(transform.position, 3.2f, LayerMask.GetMask("Zombie"), thePlantRow, 1800, thePlantType);
    }
    public virtual void GetEnergy()
    {
        CreateTemp();
    }

    public virtual void InfluenceByIceShroom()
    {
        GetMultiplier(0.25f);
    }
    public virtual void InfluenceByJalapeno()
    {
        GetMultiplier(0.25f);
    }
    public virtual void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }
    public virtual void OnFixedUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        cd = Mathf.Max(0f, cd - Time.fixedDeltaTime);
        if (cd <= 0f)
        {
            cd = 2.0f;
            GetEnergy();
        }
    }
    public virtual void OnPlantRecover()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        GetEnergy();
    }
    public virtual void OnPlantTakeDamage()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        GetEnergy();
        GetValue(1);
    }
    public virtual void OnZombieTakeDamage()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        GetEnergy();
    }
    public virtual void TryUseEnergy()
    {
        CreateTemp();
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

    public void GetMultiplier(float value)
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        if (GameAPP.theGameStatus != 0) return;
        temperMultiplier = Mathf.Max(1f, temperMultiplier + value);
    }

    private int GetValue(int value)
    {
        return Mathf.Max(1, value + Lawnf.GetPlantCount(thePlantType, board));
    }
}


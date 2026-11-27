using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class MelonNut : WallNut
{
    protected int savedDamage;
    protected float shieldCooldown;
    private Dictionary<Plant, int> observedPlantHealth;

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
        OnAfterInitText();
        if (board == null || !board.boardTag.rogueShooting) return;

        EventManager.AddListener_obj(GameEvent.OnPlantInjured, OnPlantInjured, this);
        EventManager.AddListener_obj(GameEvent.OnPlantPlace, RememberPlantHealth, this);
        EventManager.AddListener_obj(GameEvent.OnPlantRecover, RememberPlantHealth, this);
        EventManager.AddListener_obj(GameEvent.OnPlantDeath, ForgetPlantHealth, this);
        OnPlantInjured();
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus == 0) OnPlantInjured();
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        Zombie tz = FindNearestZombieInRange(14f, false) ?? FindNearestZombieInRange(16f, true);
        GameObject targetGo = tz != null ? tz.gameObject : null;
        GameObject go = Port41BulletHelper.SpawnLobbedBullet(pos.x, pos.y, thePlantRow, targetGo, 34, dmg, 1.8f, 0.75f);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual async void CheckBullet(Bullet originalBullet)
    {
        var token = this.GetCancellationTokenOnDestroy();
        await Cysharp.Threading.Tasks.UniTask.Yield(Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
        var allZ = Lawnf.GetAllZombies(board);
        if (allZ != null && allZ.Count > 0)
        {
            Zombie tz = allZ[Random.Range(0, allZ.Count)];
            if (tz != null && tz.theStatus != 1 && Lawnf.InLandStatus(tz.theStatus))
                Port41BulletHelper.SpawnLobbedBullet(transform.position.x, transform.position.y + 0.4f, thePlantRow, tz.gameObject, originalBullet != null ? originalBullet.theBulletType : 59, 120, 1.5f, 0.55f);
        }
    }
    public virtual void DieEventMustExecute()
    {
        CheckBullet(null);
    }
    public virtual int GetDamage(int damage)
    {
        if (damage <= 0) return 0;
        SaveDamage(damage);
        return Mathf.Max(1, damage);
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(GetDamage(damage));
    }

    public virtual void GetDamage()
    {
        GetDamage(0);
    }

    public virtual void GetTargetZombie()
    {
        var tz = Lawnf.GetNearestZombie(transform.position, thePlantRow, 8f);
        if (tz != null && tz.theStatus != 1) tz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 50));
    }
    private IEnumerator GetTempShield(int value)
    {
        shieldHealth += value;
        int decay = Mathf.Max(1, value / 10);
        var interval = new WaitForSeconds(0.5f);
        int remaining = value;
        while (remaining > 0 && shieldHealth > 0)
        {
            yield return interval;
            int expired = Mathf.Min(decay, remaining);
            shieldHealth = Mathf.Max(0, shieldHealth - expired);
            remaining -= expired;
        }
    }

    public virtual void GetTempShield()
    {
        StartCoroutine(GetTempShield(200));
    }

    public virtual void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.cyan, () => savedDamage.ToString());
    }

    public virtual void OnPlantInjured()
    {
        if (board == null || !board.boardTag.rogueShooting || board.plantArray == null || this.GetAttributeFloat() <= 0f)
            return;

        observedPlantHealth ??= new Dictionary<Plant, int>();
        foreach (GameObject unit in board.plantArray)
        {
            if (unit != null && unit.TryGetComponent<Plant>(out var plant) && plant != this)
                observedPlantHealth[plant] = plant.thePlantHealth;
        }
    }

    private void OnPlantInjured(object value)
    {
        if (observedPlantHealth == null || value is not Plant injured || injured == null || injured == this || injured.board != board)
            return;

        bool wasObserved = observedPlantHealth.TryGetValue(injured, out int previousHealth);
        observedPlantHealth[injured] = injured.thePlantHealth;
        if (wasObserved && previousHealth > injured.thePlantHealth)
            SaveDamage(Lawnf.Multiply(previousHealth - injured.thePlantHealth, this.GetAttributeFloat()));
    }

    private void RememberPlantHealth(object value)
    {
        if (observedPlantHealth != null && value is Plant plant && plant != null && plant != this && plant.board == board)
            observedPlantHealth[plant] = Mathf.Min(plant.thePlantHealth, plant.thePlantMaxHealth);
    }

    private void ForgetPlantHealth(object value)
    {
        if (value is Plant plant) observedPlantHealth?.Remove(plant);
    }

    protected static int GetDamageMultiplier(int damage)
    {
        if (damage > 1000) return 4;
        if (damage > 500) return 3;
        return damage > 100 ? 2 : 1;
    }

    protected void SetSavedDamage(int damage)
    {
        savedDamage = damage;
        this.SetAttributeCount(damage);
        UpdateText();
        OnAfterInitText();
    }

    protected virtual void SaveDamage(int damage)
    {
        if (board == null || damage <= 0) return;

        int multiplier = board.boardTag.rogueShooting ? 40 : GetDamageMultiplier(damage);
        double gain = damage * (double)multiplier * (this.GetShootingLevel() + 1) * 1.5;
        long cap = (long)thePlantMaxHealth * (board.boardTag.isShooting ? 4 : 1);
        SetSavedDamage((int)System.Math.Max(0d, System.Math.Min(System.Math.Min(cap, int.MaxValue), savedDamage + gain)));
    }

    public virtual void SaveDamage() => SaveDamage(50);

    public virtual void SearchUpdate()
    {
        if (board == null || this.GetPlantStatus() != PlantStatus.Default || FindLaunchTarget() == null) return;

        this.SetPlantStatus(PlantStatus.MelonNut_shoot);
        StartCoroutine(GetTempShield(savedDamage));
        if (anim != null) anim.SetTrigger("shoot");
        else AnimShoot();
    }

    private Zombie FindLaunchTarget()
    {
        Zombie closest = null;
        float originX = transform.position.x;
        float distance = float.PositiveInfinity;
        foreach (Zombie target in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (target == null || target.isMindControlled || target.IsAwaitingVisibleEntrance
                || !Lawnf.InPcLandStatus(target.theStatus)) continue;

            float delta = Mathf.Abs(target.transform.position.x - originX);
            if (delta >= distance) continue;

            closest = target;
            distance = delta;
        }

        return closest;
    }

    protected virtual int GetBulletType() => 59;

    protected void DoPortExplosion(float radius = 2.5f)
    {
        if (board == null) return;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && z.theStatus != 1 && Vector2.Distance(z.transform.position, transform.position) <= radius)
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
        }
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (this.IsPlantActive() && GameAPP.theGameStatus == 0 && savedDamage > 1000) SearchUpdate();
    }

    public virtual void AnimShoot()
    {
        int bulletType = GetBulletType();
        if (board == null || savedDamage <= 0 || !GameAPP.bulletPrefab.TryGetValue(bulletType, out _))
        {
            this.SetPlantStatus(PlantStatus.Default);
            return;
        }

        Transform muzzle = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, muzzle, new Vector3(0.45f, 0.5f, 0f));
        Zombie target = FindLaunchTarget();
        int damage = savedDamage;
        GameObject shot = Port41BulletHelper.SpawnLobbedBullet(origin.x, origin.y, thePlantRow,
            target != null ? target.gameObject : null, bulletType, damage, 1.8f, 1f);
        this.SetPlantStatus(PlantStatus.Default);
        if (shot == null || !shot.TryGetComponent<Bullet>(out var projectile)) return;

        projectile.Damage = damage;
        projectile.parentPlant = gameObject;
        projectile.fromType = (MixData.PlantType)thePlantType;
        SetSavedDamage(0);
        GameAPP.PlaySound(3, 5f, 1f);
        if (Lawnf.TravelAdvanced(0x2EF1)) CheckBullet(projectile);
    }
}

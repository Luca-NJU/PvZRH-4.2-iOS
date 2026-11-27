using System.Collections.Generic;
using UnityEngine;

public class UltimateWinterMelon : Shooter
{
    public GameObject stage2;
    public GameObject stage3_1;
    public GameObject stage3_2;
    public bool summoning;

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
    }

    protected override void PlantShootUpdate()
    {
        thePlantAttackCountDown -= Time.deltaTime;
        if (thePlantAttackCountDown > 0f) return;

        thePlantAttackCountDown = thePlantAttackInterval + Random.Range(-0.1f, 0.1f);
        if (anim != null && anim.runtimeAnimatorController != null)
            anim.SetBool("shooting", FindShootTarget(transform.position) != null);
        else
            AnimShoot();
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
        const int bulletType = 176;
        if (board == null || board != Board.Instance || GameAPP.theGameStatus != 0
            || !this.IsPlantActive() || !GameAPP.bulletPrefab.TryGetValue(bulletType, out var prefab) || prefab == null)
            return null;

        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, null, new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        Zombie target = FindShootTarget(origin);
        if (target == null) return null;

        var shot = Port41BulletHelper.SpawnLobbedBullet(origin.x, origin.y, target.theZombieRow,
            target.gameObject, bulletType, attackDamage, 1.8f, 0.75f);
        if (shot != null && shot.TryGetComponent<Bullet_winterMelon_ultimate>(out var melon))
        {
            melon.Damage = attackDamage;
            melon.fromType = (MixData.PlantType)thePlantType;
            melon.parentPlant = gameObject;
            EventManager.TriggerEvent(GameEvent.OnPlantShoot, this);
        }
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return shot;
    }

    private Zombie FindShootTarget(Vector3 origin)
    {
        Zombie target = null;
        float bestDistance = float.PositiveInfinity;
        foreach (Zombie candidate in Lawnf.GetAllZombies(board))
        {
            if (candidate.isMindControlled || candidate.IsAwaitingVisibleEntrance || candidate.theHealth <= 0f
                || !Lawnf.ThrowLandStatus(candidate.theStatus)) continue;
            float distance = ((Vector2)(candidate.transform.position - origin)).sqrMagnitude;
            if (distance >= bestDistance) continue;
            target = candidate;
            bestDistance = distance;
        }
        return target;
    }

    public override GameObject AnimShoot()
    {
        return FirePortBullet();
    }

    public virtual void AnimSummon()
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
    public virtual void CheckZombie()
    {
        var tz = FindNearestZombieInRange(4f, false);
        if (tz != null) tz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
    }
    public virtual void ExtraShoot()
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
    public virtual void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }
    public virtual void OnCreate()
    {
        PotEffects.MelonPotEffect(this);
    }
    public virtual void OnMove()
    {
        PotEffects.MelonPotEffect(this);
    }
    public virtual void Shoot1()
    {
        FirePortBullet();
    }

    public virtual void TrySummon()
    {
        var a = anim; if (a != null) a.SetTrigger("summon");
    }
    public virtual void UpdateStage()
    {
        int cnt = this.GetAttributeCount();
        if (cnt >= 60)
        {
            this.SetPlantStatus(PlantStatus.UltimateWinterMelon_starOcean);
            if (stage2 != null) stage2.SetActive(false);
            if (stage3_1 != null) stage3_1.SetActive(true);
            if (stage3_2 != null) stage3_2.SetActive(true);
        }
        else if (cnt >= 30)
        {
            this.SetPlantStatus(PlantStatus.UltimateWinterMelon_starCloud);
            if (stage2 != null) stage2.SetActive(true);
            if (stage3_1 != null) stage3_1.SetActive(false);
            if (stage3_2 != null) stage3_2.SetActive(false);
        }
        else
        {
            this.SetPlantStatus(PlantStatus.UltimateWinterMelon_starDust);
            if (stage2 != null) stage2.SetActive(false);
            if (stage3_1 != null) stage3_1.SetActive(false);
            if (stage3_2 != null) stage3_2.SetActive(false);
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

    protected virtual void FindUmbrella()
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
}

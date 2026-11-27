using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LanternPea : Shooter
{
    public class Target { public LanternPea owner; public Zombie zombie; public Target(LanternPea plant) { owner = plant; } }

    public LineRenderer laserPrefab;

    protected float _portAuraTimer;
    protected virtual int TargetCount => 1;

    private readonly List<LineRenderer> beamEffects = new List<LineRenderer>();
    private int activeBeams;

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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 10);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot()
    {
        StartShoot();
        return gameObject;
    }

    public virtual void ActionOnZombie()
    {
        var tz = Lawnf.GetNearestZombie(transform.position, thePlantRow, 8f);
        if (tz != null && tz.theStatus != 1) tz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 50));
    }
    private IEnumerator AttackZombie(Target target)
    {
        float t = 0f;
        LineRenderer lr = laserPrefab != null ? Instantiate(laserPrefab, transform) : null;
        if (lr != null)
        {
            beamEffects.Add(lr);
            lr.gameObject.SetActive(true);
        }
        while (t < 0.6f && target != null && CheckZombie(target.zombie))
        {
            if (lr != null)
            {
                lr.SetPosition(0, transform.position + new Vector3(0.35f, 0.35f, 0f));
                lr.SetPosition(1, target.zombie.transform.position + new Vector3(0f, 0.4f, 0f));
            }
            target.zombie.TakeSourcedDamage(DamageType.NormalAll, attackDamage, (MixData.PlantType)thePlantType);
            t += 0.2f;
            for (float elapsed = 0f; elapsed < 0.2f;)
            {
                yield return null;
                if (GameAPP.theGameStatus == 0) elapsed += Time.deltaTime;
            }
        }
        FinishBeam(lr);
    }
    public virtual void AttributeEvent()
    {
        StartShoot();
    }
    private IEnumerator ChargePlant(Plant plant)
    {
        float t = 0f;
        LineRenderer lr = laserPrefab != null ? Instantiate(laserPrefab, transform) : null;
        if (lr != null)
        {
            beamEffects.Add(lr);
            lr.gameObject.SetActive(true);
        }
        while (t < 0.6f && plant != null && plant.thePlantHealth > 0)
        {
            if (lr != null)
            {
                lr.SetPosition(0, transform.position + new Vector3(0.35f, 0.35f, 0f));
                lr.SetPosition(1, plant.transform.position);
            }
            plant.Recover(15);
            t += 0.2f;
            for (float elapsed = 0f; elapsed < 0.2f;)
            {
                yield return null;
                if (GameAPP.theGameStatus == 0) elapsed += Time.deltaTime;
            }
        }
        FinishBeam(lr);
    }
    public virtual bool CheckPlant(Plant plant)
    {
        if (plant == null || plant == this) return false;
        if (Mathf.Abs(plant.thePlantColumn - thePlantColumn) <= 1 && Mathf.Abs(plant.thePlantRow - thePlantRow) <= 1)
            return Lawnf.TravelAdvanced(3007) || plant.thePlantHealth < plant.thePlantMaxHealth;
        return false;
    }
    protected virtual bool CheckZombie(Zombie z)
    {
        if (z == null || z.board != board || z.theZombieRow != thePlantRow
            || z.beforeDying || !SearchUniqueZombie(z) || !Lawnf.InLandStatus(z)) return false;

        float x = z.shadow != null ? z.shadow.transform.position.x : z.transform.position.x;
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, null, Vector3.zero);
        return x > origin.x && x <= origin.x + 12f;
    }
    public virtual void EndShoot()
    {
        attributeCountdown = 1.2f;
        if (laserPrefab != null && laserPrefab.gameObject.activeSelf) laserPrefab.gameObject.SetActive(false);
    }
    public virtual Zombie GetNearestAvailableZombie(Target currentTarget)
    {
        Zombie best = null;
        float bestD = float.MaxValue;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (!CheckZombie(z)) continue;
            if (currentTarget != null && currentTarget.zombie == z) continue;
            float d = Vector2.Distance(transform.position, z.transform.position);
            if (d < bestD) { bestD = d; best = z; }
        }
        return best;
    }
    public virtual void HasAnyTarget()
    {
        var tz = Lawnf.GetNearestZombie(transform.position, thePlantRow, 8f);
        if (tz != null && tz.theStatus != 1) tz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 50));
    }
    public virtual void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }
    public virtual void OnClicked()
    {
        if (board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive()) return;
        ClearBeams();
        StartShoot();
    }

    public virtual bool Shootable()
    {
        if (board == null || activeBeams > 0) return false;
        foreach (Plant plant in Lawnf.Get3x3Plants(thePlantColumn, thePlantRow))
        {
            if (CheckPlant(plant)) return true;
        }
        return GetNearestAvailableZombie(null) != null;
    }

    public virtual void StartShoot()
    {
        if (board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive() || activeBeams > 0)
            return;

        var targets = new List<Zombie>();
        foreach (Zombie target in Lawnf.GetAllZombies(board))
        {
            if (CheckZombie(target)) targets.Add(target);
        }
        targets.Sort((left, right) => left.transform.position.x.CompareTo(right.transform.position.x));
        int count = Mathf.Min(TargetCount, targets.Count);
        if (count > 0)
        {
            activeBeams = count;
            for (int i = 0; i < count; i++)
            {
                var target = new Target(this) { zombie = targets[i] };
                StartCoroutine(AttackZombie(target));
            }
            return;
        }

        foreach (Plant plant in Lawnf.Get3x3Plants(thePlantColumn, thePlantRow))
        {
            if (!CheckPlant(plant)) continue;
            activeBeams = 1;
            StartCoroutine(ChargePlant(plant));
            return;
        }
    }

    private void FinishBeam(LineRenderer effect)
    {
        if (effect != null) Destroy(effect.gameObject);
        beamEffects.Remove(effect);
        activeBeams--;
        if (activeBeams == 0) EndShoot();
    }

    private void ClearBeams()
    {
        StopAllCoroutines();
        foreach (LineRenderer effect in beamEffects)
        {
            if (effect != null) Destroy(effect.gameObject);
        }
        beamEffects.Clear();
        activeBeams = 0;
    }

    private void OnDisable()
    {
        ClearBeams();
        EvolutionFogSystem.UnregisterLightPlant(this);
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

    protected override GameObject SearchZombie()
    {
        var z = GetNearestAvailableZombie(null);
        return z != null ? z.gameObject : null;
    }
}

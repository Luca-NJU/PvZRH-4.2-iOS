using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;

public class PineFurnace : Plant
{
    public static readonly Dictionary<MixData.PlantType, MixData.PlantType> mixDic = new Dictionary<MixData.PlantType, MixData.PlantType>();
    protected float _portAuraTimer;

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
            EvolutionSnowSystem.RegisterWarmthPlant(this, 1);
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        attributeCountdown = 3f;
        if (CreateItem.Instance != null)
            CreateItem.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position);
        foreach (var p in Lawnf.Get1x1Plants(thePlantColumn, thePlantRow))
        {
            if (p == null || p == this) continue;
            p.TakeDamage(0);
            if (mixDic.TryGetValue((MixData.PlantType)p.thePlantType, out var targetType) && CreatePlant.Instance != null)
            {
                var upgraded = CreatePlant.Instance.SetPlant(p.thePlantColumn, p.thePlantRow, (int)targetType, null, Vector2.zero, false, 0f);
                if (upgraded != null && upgraded.TryGetComponent<Plant>(out var up)) MixAward(up);
            }
        }
    }
    public virtual async void MixAward(Plant plant)
    {
        if (plant == null) return;
        var token = this.GetCancellationTokenOnDestroy();
        if (CreateItem.Instance != null)
            CreateItem.Instance.SetCoin(plant.thePlantColumn, plant.thePlantRow, 13, 0, plant.transform.position);
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        await UniTask.Delay(600, cancellationToken: token);
        if (plant != null && plant.thePlantHealth > 0) plant.Recover(100);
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

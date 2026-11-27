using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

public class FumePot : Pot
{
    private static readonly HashSet<MixData.PlantType> fumes = new HashSet<MixData.PlantType>();
    private HashSet<MixData.PlantType> fumeMixTargets = new HashSet<MixData.PlantType>();

    protected override void Awake()
    {
        base.Awake();
        isPot = true;
        isShort = true;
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
        fumeMixTargets = new HashSet<MixData.PlantType>(PlantMixTreeManager.GetAllMixablePlants((MixData.PlantType)7));
        EventManager.AddListener_obj(GameEvent.OnPlantShoot, OnPlantShootObj, this);
    }

    private void OnPlantShootObj(object obj)
    {
        if (isActiveAndEnabled && thePlantHealth > 0 && board != null
            && obj is Plant p && p != null && p.board == board
            && p.thePlantColumn == thePlantColumn && p.thePlantRow == thePlantRow)
        {
            GiveBuff((MixData.PlantType)p.thePlantType);
        }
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    private void OnDestroy()
    {
        EventManager.RemoveListener(GameEvent.OnPlantShoot, OnPlantShootObj);
    }

    public virtual void DieEventMustExecute()
    {
        EventManager.RemoveListener(GameEvent.OnPlantShoot, OnPlantShootObj);
    }
    public async void GiveBuff(MixData.PlantType plantType)
    {
        if (!isActiveAndEnabled || thePlantHealth <= 0 || board == null) return;

        LoadPlants();
        var token = this.GetCancellationTokenOnDestroy();
        var affected = new HashSet<Plant>();
        try
        {
            foreach (var plant in Lawnf.GetAllPlants(board))
            {
                if (plant == null || plant.board != board
                    || Mathf.Abs(plant.thePlantColumn - thePlantColumn) > 1
                    || Mathf.Abs(plant.thePlantRow - thePlantRow) > 1 || !affected.Add(plant))
                    continue;
                plant.ModifyDamage(0, 0.25f, true);
            }
            await UniTask.Delay(3000, cancellationToken: token).SuppressCancellationThrow();
        }
        finally
        {
            foreach (var plant in affected)
            {
                if (plant != null) plant.ModifyDamage(0, -0.25f, true);
            }
        }
    }

    public virtual void GiveBuff()
    {
        GiveBuff((MixData.PlantType)thePlantType);
    }

    public virtual void OnPlantShoot()
    {
        GiveBuff((MixData.PlantType)thePlantType);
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

    private static void LoadPlants()
    {
        if (fumes.Count > 0) return;
        foreach (var pt in PlantMixTreeManager.GetAllMixablePlants(MixData.PlantType.FumeShroom))
            fumes.Add(pt);
        fumes.Add(MixData.PlantType.FumeShroom);
    }
}

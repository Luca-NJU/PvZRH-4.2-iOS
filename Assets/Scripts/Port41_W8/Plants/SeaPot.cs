using System.Collections.Generic;
using UnityEngine;

public class SeaPot : Pot
{
    public List<BoardGrid> affectedGrids = new List<BoardGrid>();
    private bool lastWaterState;
    private BoardGrid waterOrigin;

    public GameObject waterObj;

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
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        OnUpdate();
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

    public virtual void AddWaterToSurrounding()
    {
        if (board == null) return;
        var gs = board.gridSystem ?? board.EnsureGridSystem();
        var origin = gs?.GetGrid(thePlantColumn, thePlantRow);
        if (origin == null) return;
        if (lastWaterState && waterOrigin != origin) RemoveWaterFromSurrounding();
        affectedGrids ??= new List<BoardGrid>();
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                var g = gs.GetGrid(thePlantColumn + dx, thePlantRow + dy);
                if (g != null && affectedGrids.TryAddUnique(g))
                {
                    g.waterLevel++;
                }
            }
        }
        waterOrigin = origin;
        lastWaterState = true;
    }

    public virtual void CheckSurroundingWater()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        var gridSystem = board.gridSystem ?? board.EnsureGridSystem();
        var origin = gridSystem?.GetGrid(thePlantColumn, thePlantRow);
        bool nearWater = origin != null && HasNearbyWater();
        if (waterObj != null && waterObj.activeSelf != nearWater)
            waterObj.SetActive(nearWater);
        if (lastWaterState && (!nearWater || waterOrigin != origin))
            RemoveWaterFromSurrounding();
        if (nearWater && !lastWaterState)
            AddWaterToSurrounding();
    }
    private bool HasNearbyWater()
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (board.GetBoxType(thePlantColumn + dx, thePlantRow + dy) == BoxType.Water)
                    return true;
            }
        }
        return false;
    }

    public override void DieEventMustExecute()
    {
        RemoveWaterFromSurrounding();
        EventManager.RemoveOwner(this);
        EvolutionFogSystem.UnregisterLightPlant(this);
        if (board != null)
            AoeDamage.SmallBomb(transform.position, 2.0f, LayerMask.GetMask("Zombie"), thePlantRow, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300), thePlantType);
    }
    public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
    {
        if (board != null)
        {
            PotEffects.CabbagePotEffect(this);
            PotEffects.MelonPotEffect(this);
        }
        Recover(20);
    }
    public virtual void OnUpdate()
    {
        CheckSurroundingWater();
    }

    public virtual void RemoveWaterFromSurrounding()
    {
        lastWaterState = false;
        waterOrigin = null;
        if (affectedGrids == null) return;
        foreach (var grid in affectedGrids)
        {
            if (grid != null && grid.waterLevel > 0) grid.waterLevel--;
        }
        affectedGrids.Clear();
    }

    private void OnDisable()
    {
        RemoveWaterFromSurrounding();
        if (waterObj != null)
            waterObj.SetActive(false);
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

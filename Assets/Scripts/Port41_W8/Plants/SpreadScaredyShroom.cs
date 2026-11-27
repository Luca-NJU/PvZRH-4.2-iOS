using System.Collections.Generic;
using UnityEngine;

public class SpreadScaredyShroom : Plant
{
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
        var factory = board?.createPlant;
        if (factory == null) return;

        const int puffSeed = (int)MixData.PlantType.SmallPuff;
        int puffCount = 1;
        Die();
        foreach (Plant plant in Lawnf.GetAllPlants(board))
        {
            if (plant.thePlantType != puffSeed || plant.thePlantColumn != thePlantColumn
                || plant.thePlantRow != thePlantRow)
                continue;
            puffCount++;
            plant.Die((int)DieReason.ByMix);
        }

        // Unsupported stacks still place the replacement without a spreading pattern.
        if (puffCount <= 3)
            SpreadPuffs(factory, puffSeed, puffCount);
        factory.SetPlant(thePlantColumn, thePlantRow, (int)MixData.PlantType.ScaredyShroom, isFreeSet: true);
    }

    private void SpreadPuffs(CreatePlant factory, int puffSeed, int puffCount)
    {
        int forwardCount = puffCount == 3 ? 2 : 1;
        for (int count = 0; count < forwardCount; count++)
            factory.SetPlant(thePlantColumn + 1, thePlantRow, puffSeed);
        for (int count = 1; count < puffCount; count++)
        {
            factory.SetPlant(thePlantColumn, thePlantRow + 1, puffSeed);
            factory.SetPlant(thePlantColumn, thePlantRow - 1, puffSeed);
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

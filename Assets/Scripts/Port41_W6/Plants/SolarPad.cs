using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class SolarPad : LilyPad
{
    protected float _portProduceTimer;
    protected float _portAuraTimer;

    protected override void Awake()
    {
        base.Awake();
        isLily = true;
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
        if (board != null && board == Board.Instance && this.IsPlantActive())
            EvolutionFogSystem.RegisterLightPlant(this, 1);
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || board != Board.Instance || !this.IsPlantActive() || GameAPP.theGameStatus != 0) return;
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void DieEventMustExecute()
    {
        // The fog queue is consumed on its next tick. A cell-wide removal here also removes other lights.
        Lawnf.SetDroppedCard(transform.position, (MixData.PlantType)thePlantType);
    }
    public virtual void MixUpdate()
    {
        if (board == null) return;
        var gs = GridSystem.GetOrCreate(board);
        var g = gs?.GetGrid(thePlantColumn, thePlantRow);
        if (g != null && g.plants != null)
        {
            foreach (var p in g.plants)
            {
                if (p != null && p != this && p.thePlantHealth < p.thePlantMaxHealth)
                    p.Recover(2);
            }
        }
    }
    public virtual void Produce()
    {
        if (CreateCoin.Instance != null) CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position);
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

    protected IEnumerator Bright()
    {
        FlashOnce();
        yield return new WaitForSeconds(0.4f);
        { if (board != null && CreateCoin.Instance != null) { CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position); GameAPP.PlaySound(57, 0.4f, 1f); } }
    }

    public override void ProducerUpdate()
    {
        if (GameAPP.theGameStatus != 0) return;
        thePlantProduceCountDown -= Time.deltaTime;
        if (thePlantProduceCountDown <= 0f)
        {
            thePlantProduceCountDown = Random.Range(22f, 25f);
            StartCoroutine(Bright());
        }
    }
}

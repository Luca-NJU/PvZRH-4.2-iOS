using System.Collections.Generic;
using UnityEngine;

public class SniperLily : LilyPad
{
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
        EventManager.AddListener_obj(GameEvent.OnPlantShoot, OnPlantShootObj, this);
    }

    private void OnPlantShootObj(object obj)
    {
        if (obj is Plant p && p != null && p.thePlantColumn == thePlantColumn && p.thePlantRow == thePlantRow)
            OnPlantShoot();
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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void DieEventMustExecute()
    {
        Lawnf.SetDroppedCard(transform.position, (MixData.PlantType)thePlantType);
        EventManager.RemoveListener(GameEvent.OnPlantShoot, OnPlantShootObj);
    }
    public virtual void MixUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        var gs = GridSystem.GetOrCreate(board);
        var g = gs?.GetGrid(thePlantColumn, thePlantRow);
        if (g == null || g.plants == null) return;
        foreach (var p in g.plants)
        {
            if (p != null && p != this && p.thePlantAttackCountDown > 0f)
                p.thePlantAttackCountDown = Mathf.Max(0f, p.thePlantAttackCountDown - Time.deltaTime * 0.25f);
        }
    }
    public virtual void OnPlantShoot()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 0, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } }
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

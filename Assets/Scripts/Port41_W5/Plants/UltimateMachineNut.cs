using System.Collections.Generic;
using UnityEngine;

public class UltimateMachineNut : WallNut
{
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
        EventManager.AddListener_obj(GameEvent.OnPlantRecover, OnPlantRecover, this);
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override void TakeDamage(int damage) => base.TakeDamage(Mathf.Min(damage, 1000));

    public override void Die(int reason = 0)
    {
        DieEventMustExecute();
        base.Die(reason);
    }

    public virtual void DieEventMustExecute()
    {
        EventManager.RemoveOwner(this);
    }

    protected override bool Instead(int damage) => false;

    public virtual void Instead()
    {
        Instead(0);
    }

    public virtual void LimHealth()
    {
        thePlantHealth = Mathf.Min(thePlantHealth, 1000000000);
    }

    public void OnPlantRecover(object obj)
    {
        if (board != null && obj is Plant plant && plant != null
            && plant.board == board && plant.thePlantRow == thePlantRow)
            OnPlantRecover();
    }
    public virtual void OnPlantRecover()
    {
        if (GameAPP.theGameStatus != 0 || thePlantHealth <= 0) return;
        this.GetShield(50f);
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

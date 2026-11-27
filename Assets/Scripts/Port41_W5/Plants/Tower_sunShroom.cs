using System.Collections.Generic;
using UnityEngine;

public class Tower_sunShroom : TowerProducer
{
    public float attackTimer;
    public float attackInterval;

    protected float _portAttackTimer;
    protected float _portProduceTimer;
    private bool grown;

    protected override void Awake()
    {
        base.Awake();
        attributeCountdown = 120f;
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

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus == 0 && this.IsPlantActive() && !grown && attributeCountdown <= 0f)
            Grow();
    }

    public virtual void AttributeEvent()
    {
        if (!grown)
            Grow();
    }

    public virtual void Grow()
    {
        if (grown) return;
        grown = true;
        if (anim != null) anim.SetTrigger("grow");
        GameAPP.PlaySound(56, 0.5f, 1f);
    }

    public override void Upgrade(TowerUpgradeType towerUpgradeType)
    {
        if (towerUpgradeType == TowerUpgradeType.Upgraded)
            SetSpeed(attackSpeed + 0.5f);
        else if (towerUpgradeType == TowerUpgradeType.BranchA)
        {
            Grow();
            ProduceSun();
        }
        base.Upgrade(towerUpgradeType);
    }

    public override void Upgrade() => Upgrade(TowerUpgradeType.Upgraded);

    protected void DoPortExplosion(float radius = 2.5f)
    {
        if (board == null) return;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && z.theStatus != 1 && Vector2.Distance(z.transform.position, transform.position) <= radius)
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
        }
    }

    protected override void ProduceSun()
    {
        var factory = CreateItem.Instance;
        if (GameAPP.theGameStatus != 0 || board == null || factory == null) return;

        var sun = grown ? ItemType.SmallSun : ItemType.LittleSun;
        factory.SetCoin(thePlantColumn, thePlantRow, (int)sun, 0);
        if (upgradeType == TowerUpgradeType.BranchB)
            factory.SetCoin(thePlantColumn, thePlantRow, (int)sun, 0);
        GameAPP.PlaySound(Random.Range(3, 5), 0.3f, 1f);
    }
}

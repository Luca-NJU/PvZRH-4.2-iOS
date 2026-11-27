using System.Collections.Generic;
using UnityEngine;

public class Tower_BigSunShroom : TowerProducer, ISunCollector
{
    public float attackTimer;
    public float attackInterval;
    public float amplifier = 0.3f;

    protected float _portAttackTimer;
    protected float _portProduceTimer;
    private int storedSun;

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
        OnAfterInitText();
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
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public void ChargeBySun(CoinSun sun)
    {
        if (GameAPP.theGameStatus != 0 || sun == null) return;
        sun.action -= SunAction;
        sun.action += SunAction;
    }
    public virtual void ChargeBySun()
    {
        if (GameAPP.theGameStatus != 0) return;
        amplifier += 0.25f;
    }
    public override string GetUniqueText()
    {
        return $"{amplifier * 100f:F2}%";
    }
    public virtual void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => storedSun.ToString());
    }
    public void SunAction(int value)
    {
        if (value > 0 && this != null)
            storedSun += (int)(value * (1f + amplifier));
    }
    public virtual void SunAction()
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
    public override void Upgrade(TowerUpgradeType towerUpgradeType)
    {
        switch (towerUpgradeType)
        {
            case TowerUpgradeType.Upgraded:
                SetSpeed(attackSpeed + 0.5f);
                break;
            case TowerUpgradeType.BranchA:
                SetSpeed(attackSpeed + 2f);
                break;
            case TowerUpgradeType.BranchB:
                amplifier += 0.3f;
                break;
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

    public void OnCollectSun(int value)
    {
        if (board != null) board.theSun += Mathf.Max(0, value);
    }

    protected override void ProduceSun()
    {
        var factory = CreateItem.Instance;
        if (GameAPP.theGameStatus != 0 || board == null || factory == null) return;

        factory.SetCoin(thePlantColumn, thePlantRow, (int)ItemType.NormalSun, 2);
        if (storedSun > 25)
        {
            do
            {
                factory.SetCoin(thePlantColumn, thePlantRow, (int)ItemType.NormalSun, 2);
                storedSun -= 25;
            }
            while (storedSun >= 25);
        }
        GameAPP.PlaySound(Random.Range(3, 5), 0.3f, 1f);
    }
}

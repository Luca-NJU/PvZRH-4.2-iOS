using System.Collections.Generic;
using UnityEngine;

public class GoldHypnoDoom : Plant
{
    protected float _portProduceTimer;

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
        if (thePlantProduceInterval <= 0f) thePlantProduceInterval = 18f;
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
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
        Port41ContentBootstrap.AddMoneySafe(25);
    }

    protected GameObject FirePortBullet(int altOffsetY = 0)
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 3600);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 24, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AttributeEvent()
    {
        new BoardAction(board).SetDoom(thePlantColumn, thePlantRow, false, position: transform.position, damage: 235);
    }
    public virtual void Effect()
    {
        var tz = FindNearestZombieInRange(14f, false);
        if (tz != null) TurnZombie(tz, (ZombieType)tz.theZombieType);
    }
    public virtual void TurnZombie(Zombie zombie, ZombieType zombieType)
    {
        if (zombie == null || zombie.theStatus == 1) return;
        if (TypeMgr.IsBigZombie(zombieType))
        {
            if (CreateItem.Instance != null)
            {
                for (int i = 0; i < 3; i++)
                    CreateItem.Instance.SetCoin(0, 0, 36, 0, zombie.transform.position);
            }
            GameAPP.PlaySound(117, 0.5f, 1f);
            zombie.SetMindControl();
        }
        else if (CreateZombie.Instance != null)
        {
            Vector3 p = zombie.transform.position;
            int r = zombie.theZombieRow;
            zombie.Die(2);
            var go = CreateZombie.Instance.SetZombie(r, (int)zombieType, p.x, false);
            if (go != null && go.TryGetComponent<Zombie>(out var nz)) nz.SetMindControl();
            CreateParticle.SetParticle(11, p, Mathf.Clamp(r, 0, 5));
        }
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

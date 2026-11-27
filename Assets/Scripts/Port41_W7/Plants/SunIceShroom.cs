using System.Collections.Generic;
using UnityEngine;

public class SunIceShroom : Producer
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
        EvolutionSnowSystem.RegisterSnowImmunePlant(this);
        if (thePlantProduceInterval <= 0f) thePlantProduceInterval = 18f;
        Invoke(nameof(AnimExplode), 0.75f);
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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 1, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    protected override void ProduceSun()
    {
        base.ProduceSun();
        if (board == null) return;
        int sunCols = 0;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && z.theStatus != 1 && !z.isMindControlled)
            {
                if (CreateItem.Instance != null)
                    CreateItem.Instance.SetCoin(z.Column, z.theZombieRow, 0, 0, z.transform.position);
                sunCols++;
            }
        }
        if (sunCols > 0 && Board.Instance != null)
        {
            new BoardAction(Board.Instance).CreateFreeze(transform.position, 4.0f, true);
        }
    }

    public virtual void AnimExplode()
    {
        if (board == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800);
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        new BoardAction(board).CreateCherryExplode(transform.position, thePlantRow, damage: dmg);
        GameAPP.PlaySound(57, 0.5f, 1f);
        ScreenShake.TriggerShake(0.08f);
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

    public override void ProducerUpdate()
    {
        if (GameAPP.theGameStatus != 0) return;
        thePlantProduceCountDown -= Time.deltaTime;
        if (thePlantProduceCountDown <= 0f)
        {
            thePlantProduceCountDown = Random.Range(18f, 24f);
            ProduceSun();
        }
    }
}

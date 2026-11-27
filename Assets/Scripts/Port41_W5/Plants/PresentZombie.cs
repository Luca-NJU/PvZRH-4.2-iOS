using System.Collections.Generic;
using UnityEngine;

public class PresentZombie : Plant
{
    private bool opened;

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
        if (anim != null) anim.Play("idle");
        if (Lawnf.TravelUltimate(29) && Random.Range(0, 10) == 0)
            Lawnf.SetDroppedCard(transform.position.Add(y: 0.7f), MixData.PlantType.UltimatePresentKelp);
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
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AnimEvent()
    {
        var spawner = board != null ? board.createZombie : null;
        if (opened || spawner == null || GameAPP.theGameStatus != 0) return;

        opened = true;
        Vector3 position = transform.position;
        int row = thePlantRow;
        BoxType terrain = board.GetBoxType(thePlantColumn, row);
        var pvp = PVPRandomManager.Instance;
        ZombieType spawn;
        if (terrain == BoxType.Water)
        {
            int roll = Random.Range(0, 3);
            spawn = roll == 0 ? ZombieType.NormalZombie
                : roll == 1 ? ZombieType.ConeZombie : ZombieType.BucketZombie;
        }
        else
        {
            spawn = pvp != null && pvp.board == board && Random.Range(0, 4) == 0
                ? ZombieType.DiamondRandomZombie : ZombieType.RandomPlusZombie;
        }

        CreateParticle.SetParticle(11, position + Vector3.up * 0.5f, row);
        Die();
        spawner.SpawnCombatZombie(row, (int)spawn, position.x, mindControlled: false);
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

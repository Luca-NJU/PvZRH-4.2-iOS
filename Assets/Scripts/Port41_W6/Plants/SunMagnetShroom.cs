using System.Collections.Generic;
using UnityEngine;

public class SunMagnetShroom : Producer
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

    protected override void ProduceSun()
    {
        base.ProduceSun();
    }

    public virtual void AnimProduce()
    {
        if (board == null) return;
        int sunAmt = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 50);
        if (CreateCoin.Instance != null)
            CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position);
        else if (CreateItem.Instance != null)
            CreateItem.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position);
        var cells = Lawnf.Get1x1Plants(thePlantColumn, thePlantRow);
        if (cells.Exists(p => p is HypnoMagnet) && ItemManager.Instance != null)
        {
            ItemManager.Instance.SetBucket(board, (BucketType)Random.Range(0, 4), transform.position);
        }
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        if (sunAmt >= 50) ProduceSun();
    }
    public virtual void AttributeEvent()
    {
        var a = anim; if (a != null) a.Play("AnimProduce");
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

    public virtual bool UseItem(BucketType type, Bucket bucket)
    {
        if (bucket != null) Destroy(bucket.gameObject);
        if (CreateCoin.Instance != null)
        {
            CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position);
        }
        return true;
    }
}


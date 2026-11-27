using System.Collections.Generic;
using UnityEngine;

public class UltimatePumpkin : SuperPumpkin
{
    protected LittleFly littleFly;
    protected LittleFly littleFly2;
    protected LittleFly littleFly3;

    public GameObject fly;

    protected override void Awake()
    {
        base.Awake();
        isPumpkin = true;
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 200);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 34, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 34, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void CreateFly()
    {
        if (GameAPP.theGameStatus != 0 || board == null) return;
        GameObject prefab = GetFly();
        if (prefab == null) return;
        if (littleFly == null)
        {
            Vector3 p = transform.position + new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(1.3f, 1.5f), 0f);
            var go = Instantiate(prefab, p, Quaternion.identity, board.transform);
            if (!go.TryGetComponent<LittleFly>(out littleFly))
                littleFly = go.AddComponent<LittleFly>();
            littleFly.parentPlant = this;
        }
        if (Lawnf.TravelUltimate(18) && littleFly2 == null)
        {
            Vector3 p = transform.position + new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(1.3f, 1.5f), 0f);
            var go = Instantiate(prefab, p, Quaternion.identity, board.transform);
            if (!go.TryGetComponent<LittleFly>(out littleFly2))
                littleFly2 = go.AddComponent<LittleFly>();
            littleFly2.parentPlant = this;
        }
    }
    public virtual void DieEventMustExecute()
    {
        if (fly != null) Destroy(fly);
    }
    public virtual GameObject GetFly()
    {
        if (fly != null) return fly;
        return Resources.Load<GameObject>("Bullets/Prefabs/LittleFly");
    }
    public virtual void Samer()
    {
        if (board == null || CreatePlant.Instance == null) return;
        var mag = MagnetSystem.GetPlants(this);
        foreach (var mp in mag)
        {
            if (mp != null && mp != this && mp.thePlantHealth < mp.thePlantMaxHealth)
                mp.Recover(30);
        }
        CreateParticle.SetParticle(11, transform.position, thePlantRow);
    }
    public void Supplement()
    {
        CreateFly();
        if (board != null && GetFly() != null && littleFly3 == null)
        {
            Vector3 p = transform.position + new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(1.3f, 1.5f), 0f);
            var go = Instantiate(GetFly(), p, Quaternion.identity, board.transform);
            if (!go.TryGetComponent<LittleFly>(out littleFly3))
                littleFly3 = go.AddComponent<LittleFly>();
            littleFly3.parentPlant = this;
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

    public virtual void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        Samer();
        var near = Lawnf.Get3x3Plants(thePlantColumn, thePlantRow);
        if (near.Count > 0 && CreatePlant.Instance != null)
        {
            foreach (var p in near)
            {
                if (p != null && p.thePlantHealth < p.thePlantMaxHealth) p.Recover(50);
            }
            CreateParticle.SetParticle(11, transform.position, thePlantRow);
        }
        attributeCountdown = 30f;
    }
}

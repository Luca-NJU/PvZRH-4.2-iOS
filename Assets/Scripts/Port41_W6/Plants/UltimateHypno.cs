using System.Collections.Generic;
using UnityEngine;

public class UltimateHypno : Shooter
{
    public GameObject mag1;
    public GameObject mag2;
    public GameObject mag3;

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
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        var st = this.GetPlantStatus();
        if (mag1 != null) mag1.SetActive(st == PlantStatus.UltimateHypno_Charge1);
        if (mag2 != null) mag2.SetActive(st == PlantStatus.UltimateHypno_Charge2);
        if (mag3 != null) mag3.SetActive(st == PlantStatus.UltimateHypno_Charge3);
        if (Lawnf.TravelUltimate(16) && st == PlantStatus.UltimateHypno_Charge3)
        {
            this.SetPlantStatus(PlantStatus.UltimateHypno_Charge2);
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 13, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 13, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot()
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform sTr = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 pos = sTr != null ? sTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 13, 0, dmg);
        GameAPP.PlaySound(57, 0.5f, 1f);
        return go;
    }

    public virtual void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        attributeCountdown = 8f;
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        foreach (var p in Lawnf.Get3x3Plants(thePlantColumn, thePlantRow))
        {
            if (p != null && p.thePlantHealth < p.thePlantMaxHealth) p.Recover(40);
        }
    }
    public virtual void Shoot1()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform sTr = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 pos = sTr != null ? sTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f));
        Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 13, 0, dmg);
        GameAPP.PlaySound(57, 0.5f, 1f);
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
        var st = this.GetPlantStatus();
        if (st == PlantStatus.Default)
            this.SetPlantStatus(PlantStatus.UltimateHypno_Charge1);
        else if (st == PlantStatus.UltimateHypno_Charge1)
            this.SetPlantStatus(PlantStatus.UltimateHypno_Charge2);
        else
            this.SetPlantStatus(PlantStatus.UltimateHypno_Charge3);
        this.SetAttributeCountdown(attributeCountdown + (Lawnf.TravelUltimate(16) ? 300f : 30f));
        return true;
    }

    protected override void PlantShootUpdate()
    {
        if (!this.IsPlantActive() || board == null || GameAPP.theGameStatus != 0) return;
        if (SearchZombie() != null && thePlantAttackCountDown <= 0f)
        {
            thePlantAttackCountDown = thePlantAttackInterval > 0f ? thePlantAttackInterval : 1.4f;
            if (anim != null) anim.SetTrigger("shoot");
            else AnimShoot();
        }
    }
}

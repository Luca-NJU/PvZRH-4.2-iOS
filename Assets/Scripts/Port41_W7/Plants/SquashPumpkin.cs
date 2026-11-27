using System.Collections.Generic;
using UnityEngine;

public class SquashPumpkin : Pumpkin
{
    public GameObject squashPrefab;
    public GameObject squashPrefab_jala;
    public GameObject squashPrefab_lour;
    public GameObject squashPrefab_melon;
    public GameObject squashPrefab_nuclear;
    public GameObject squashPrefab_corn;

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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 34, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AttributeEvent()
    {
        this.SetAttributeCountdown(2.5f);
        var z = FindNearestZombieInRange(4f, false);
        if (z == null) return;
        GameObject prefab = squashPrefab;
        var inside = Lawnf.Get1x1Plants(thePlantColumn, thePlantRow);
        if (inside != null)
        {
            foreach (var ip in inside)
            {
                if (ip == null || ip == this) continue;
                if (ip.thePlantType == 16 && squashPrefab_jala != null) prefab = squashPrefab_jala;
                else if (ip.thePlantType == 40 && squashPrefab_melon != null) prefab = squashPrefab_melon;
                else if (ip.thePlantType == 15 && squashPrefab_nuclear != null) prefab = squashPrefab_nuclear;
                else if (ip.thePlantType == 34 && squashPrefab_corn != null) prefab = squashPrefab_corn;
                else if (squashPrefab_lour != null && Random.Range(0, 4) == 0) prefab = squashPrefab_lour;
            }
        }
        if (prefab != null && board != null)
            Object.Instantiate(prefab, transform.position, Quaternion.identity, board.transform);
        else
            z.TakeDamage(0, 1800);
        CreateParticle.SetParticle(1, transform.position, Mathf.Clamp(thePlantRow, 0, 5));
        GameAPP.PlaySound(22, 0.5f, 1f);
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

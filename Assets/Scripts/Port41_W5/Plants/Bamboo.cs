using System.Collections.Generic;
using UnityEngine;

public class Bamboo : Plant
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

    public virtual void CrashWithZombie()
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
    public virtual void Instead()
    {
        if (thePlantHealth > 0) Recover(Mathf.Max(50, thePlantMaxHealth / 4));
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

    protected virtual void OnTriggerStay2D(Collider2D collision)
    {
        if (collision != null && collision.TryGetComponent<Zombie>(out var z) && z.theZombieRow == thePlantRow && Lawnf.InLandStatus(z))
        {
            if (thePlantAttackCountDown <= 0f)
            {
                thePlantAttackCountDown = 0.5f;
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40));
            }
        }
    }

    protected virtual void ReplaceSprite()
    {
        float ratio = (float)thePlantHealth / Mathf.Max(1, thePlantMaxHealth);
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child == null) continue;
            if (child.name.Contains("1")) child.gameObject.SetActive(ratio <= 0.66f);
            else if (child.name.Contains("2")) child.gameObject.SetActive(ratio <= 0.33f);
        }
    }
}

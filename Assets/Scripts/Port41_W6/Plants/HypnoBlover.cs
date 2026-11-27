using System.Collections.Generic;
using UnityEngine;

public class HypnoBlover : Blover
{
    private readonly float dragSpeed = 2.5f;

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
        EvolutionFogSystem.ClearFogTemporarily(30f);
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        DragZombieUpdate(false);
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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 13, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override void AnimBlow() { EvolutionFogSystem.ClearFogTemporarily(30f); }
    public virtual void DragZombieUpdate(bool dmg = false)
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        float destX = Mouse.Instance != null ? Mouse.Instance.GetBoxXFromColumn(thePlantColumn) : transform.position.x;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z == null || z.theStatus == 1 || z.isMindControlled) continue;
            var zt = (ZombieType)z.theZombieType;
            if (TypeMgr.IsAirZombie(zt) || TypeMgr.IsDriverZombie(zt) || TypeMgr.IsGargantuar(z.theZombieType))
                continue;
            if (z.HasBuff(2) || dmg)
            {
                z.transform.position = Vector3.MoveTowards(z.transform.position, new Vector3(destX, z.transform.position.y, z.transform.position.z), dragSpeed * Time.deltaTime);
                if (dmg) z.TakeDamage(0, 15);
            }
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

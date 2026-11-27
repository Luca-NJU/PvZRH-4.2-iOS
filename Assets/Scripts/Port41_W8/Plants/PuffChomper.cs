using System.Collections.Generic;
using UnityEngine;

public class PuffChomper : Plant
{
    public bool startJump;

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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void JumpEnd()
    {
        if (board == null) return;
        GameAPP.PlaySound(75, 0.5f, 1f);
        foreach (var col in Lawnf.GetBoxCollidersFromOrigin(transform.position, new Vector2(1.8f, 1.5f)))
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && Lawnf.InLandStatus(z))
                z.TakeDamage(11, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
        }
    }
    public virtual void JumpStart()
    {
        if (anim != null) anim.SetTrigger("jump");
    }
    public virtual void OnFixedUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var col in Lawnf.GetBoxCollidersFromOrigin(transform.position, new Vector2(1.6f, 1.2f)))
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && Lawnf.InLandStatus(z))
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 120));
                break;
            }
        }
    }
    public virtual void OnUpdate()
    {
        if (GameAPP.theGameStatus != 0) return;
        if (thePlantAttackCountDown <= 0f)
        {
            thePlantAttackCountDown = 1.5f;
            JumpEnd();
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

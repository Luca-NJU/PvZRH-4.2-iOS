using System.Collections.Generic;
using UnityEngine;

public class SuperCaltrop : Caltrop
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
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        if (board == null || board.zombieArray == null) return null;
        Zombie best = null;
        float bestDist = float.MaxValue;
        foreach (GameObject zGo in board.zombieArray)
        {
            if (zGo == null || !zGo.TryGetComponent<Zombie>(out var z)) continue;
            if (z.theStatus == 1 || z.isMindControlled) continue;
            if (!anyRow && z.theZombieRow != thePlantRow) continue;
            float dx = z.transform.position.x - transform.position.x;
            if (dx >= -1.2f && dx <= rangeX)
            {
                float d = Mathf.Abs(dx);
                if (d < bestDist) { bestDist = d; best = z; }
            }
        }
        return best;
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    protected override void AnimAttack()
    {
        if (board == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        foreach (var col in Physics2D.OverlapCircleAll(transform.position, 1.5f))
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && z.theZombieRow == thePlantRow && Lawnf.InLandStatus(z))
                z.TakeDamage(0, dmg);
        }
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
    }

    protected void DoPortExplosion(float radius = 2.5f)
    {
        if (board != null && board.zombieArray != null)
        {
            int dmg = Mathf.Max(300, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 900));
            var list = new List<GameObject>(board.zombieArray);
            foreach (GameObject zGo in list)
            {
                if (zGo == null || !zGo.TryGetComponent<Zombie>(out var z)) continue;
                if (z.theStatus == 1 || z.isMindControlled) continue;
                if (Vector2.Distance(z.transform.position, transform.position) <= radius)
                {
                    z.TakeDamage(10, dmg);
                }
            }
        }
        GameAPP.PlaySound(40);
    }

    public override void Crashed()
    {
        if (TravelRoguePlant.HasCrushProtection(this)) return;
        FlashOnce();
        Die();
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
}

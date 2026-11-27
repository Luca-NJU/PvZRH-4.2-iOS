using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;

public class IFVIronPuff : IronPuff
{
    public Transform shoot_pult;
    public Transform shoot_sniper;
    public SortingGroup heart;
    public Transform pult;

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
        if (attributeCountdown > 0f) attributeCountdown -= Time.deltaTime;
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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot()
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform sTr = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 pos = sTr != null ? sTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(57, 0.5f, 1f);
        return go;
    }

    public virtual void AnimShoot2()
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
    public virtual void AnimShoot3()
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

    public virtual void CheckZombie()
    {
        var tz = FindNearestZombieInRange(4f, false);
        if (tz != null) tz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
    }
    public virtual void ExtraShootUpdate()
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

    public virtual void PierceZombie()
    {
        var z = FindNearestZombieInRange(14f, true);
        Vector2 start = shoot_sniper != null ? (Vector2)shoot_sniper.position : (Vector2)transform.position;
        Vector2 dir = z != null ? ((Vector2)z.transform.position - start).normalized : Vector2.right;
        PierceZombieRecursive(start, dir, 14f, 4, DamageType.Normal, 0, 2, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
    }

    public virtual void PultUpdate()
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
    protected override Bullet Shoot1()
    {
        if (board == null || GameAPP.theGameStatus != 0) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform sTr = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 pos = sTr != null ? sTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        if (go != null && go.TryGetComponent<Bullet>(out var b)) b.theMovingWay = 0;
        GameAPP.PlaySound(57, 0.5f, 1f);
        return go != null ? go.GetComponent<Bullet>() : null;
    }
    public virtual void Shoot2()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform sTr = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 pos = sTr != null ? sTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f));
        Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(40, 0.5f, 1f);
    }
    public virtual void SniperSearch()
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
    public virtual void TryGetFlyingZombie()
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

    public virtual bool CheckAir(Zombie zombie)
    {
        return zombie != null && zombie.enabled && TypeMgr.IsAirborneZombie(zombie);
    }

    public virtual void FromTo(Vector2 from, Vector2 to)
    {
        if (GameAPP.theGameStatus != 0) return;
        Port41BulletHelper.SpawnDirectionalBullet(from.x, from.y, thePlantRow, (to - from).normalized, 0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 120), 12f, true);
    }

    public virtual void PierceZombieRecursive(Vector2 start, Vector2 direction, float remainingDistance, int remainingPierce, DamageType damageType, int currentBounceCount, int maxPierceForBounce, int originalDamage, int hitCount = 0)
    {
        if (GameAPP.theGameStatus != 0 || remainingPierce <= 0 || board == null) return;
        Vector2 dir = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
        RaycastHit2D[] hits = Physics2D.RaycastAll(start, dir, Mathf.Max(0.5f, remainingDistance), zombieLayer);
        foreach (var hit in hits)
        {
            if (hit.collider != null && hit.collider.TryGetComponent<Zombie>(out var z) && z.theStatus != 1 && !z.isMindControlled)
            {
                z.TakeDamage((int)damageType, Mathf.Max(20, originalDamage));
                remainingPierce--;
                if (remainingPierce <= 0) break;
            }
        }
    }

    public virtual bool PultSearch()
    {
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && z.theStatus != 1 && !z.isMindControlled && Vector2.Distance(z.transform.position, transform.position) <= 14f)
                return true;
        }
        return false;
    }
}


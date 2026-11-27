using System.Collections.Generic;
using UnityEngine;

public class UltimateCabbageCannon : CabbageCannon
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        Zombie tz = FindNearestZombieInRange(14f, false) ?? FindNearestZombieInRange(16f, true);
        GameObject targetGo = tz != null ? tz.gameObject : null;
        GameObject go = Port41BulletHelper.SpawnLobbedBullet(pos.x, pos.y, thePlantRow, targetGo, 66, dmg, 1.8f, 0.75f);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot() { if (board == null) return null; int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); var _portGo = Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 28, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); return _portGo; }

    protected override Bullet Shoot1()
    {
        Zombie primary = ThrowerSearchZombie();
        if (primary == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 260);
        int extraShots = Lawnf.TravelUltimate(36) ? 3 : 2;
        if (Lawnf.TravelUltimate(37) && Random.Range(0, 10) == 0 && board != null)
        {
            new BoardAction(board).CreateCherryExplode(primary.transform.position, primary.theZombieRow, damage: dmg * 2);
            new BoardAction(board).CreateFireLine(primary.theZombieRow, dmg);
        }
        GameAPP.PlaySound(145, 0.5f, 1f);
        Bullet first = null;
        Vector3 origin = GetPositon((Vector2)transform.position);
        var allZ = Lawnf.GetAllZombies(board);
        for (int i = 0; i < extraShots; i++)
        {
            Zombie target = (i == 0 || allZ.Count == 0) ? primary : allZ[Random.Range(0, allZ.Count)];
            if (target == null || target.theStatus == 1) target = primary;
            GameObject go = Port41BulletHelper.SpawnLobbedBullet(origin.x, origin.y, thePlantRow, target.gameObject, GetBulletType(), dmg, 2.2f, flightTime);
            if (go != null && go.TryGetComponent<Bullet>(out var b))
            {
                if (first == null) first = b;
            }
        }
        if (Lawnf.TravelAdvanced(0x2EF4))
        {
            InGameText.Instance?.ShowText("究极卷心菜蓄力连射", 1.5f);
        }
        return first;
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

    public virtual Zombie ThrowerSearchZombie()
    {
        Zombie best = null;
        float bestX = -999f;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && Thrower.ThrowSearchZombie(z) && z.transform.position.x > bestX)
            {
                bestX = z.transform.position.x;
                best = z;
            }
        }
        return best;
    }
}



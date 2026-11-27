using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class SuperSeaShroom : Shooter
{
    public SortingGroup handGroup;
    public GameObject hand;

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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot()
    {
        Bullet b = Shoot1();
        return b != null ? b.gameObject : null;
    }

    public virtual void AnimGrab()
    {
        if (board == null) return;
        var z = FindNearestZombieInRange(3.2f, false);
        if (z != null && !TypeMgr.IsBossZombie(z.theZombieType))
        {
            Lawnf.SetWaterSplat(z.transform.position, z.theZombieRow);
            GameAPP.PlaySound(24, 0.5f, 1f);
            z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 900));
        }
    }
    public virtual void AttributeEvent()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 9, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } }
    }
    public virtual void GrabUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var col in Physics2D.OverlapCircleAll(transform.position, 3f))
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && Lawnf.InLandStatus(z) && !TypeMgr.IsDriverZombie((ZombieType)z.theZombieType))
            {
                if (hand != null)
                {
                    hand.transform.position = Vector3.MoveTowards(hand.transform.position, z.transform.position, Time.deltaTime * 6f);
                    if (handGroup != null) handGroup.sortingLayerName = $"zombie{z.theZombieRow}";
                }
                break;
            }
        }
    }
    public virtual Bullet Shoot1()
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        var go = Port41BulletHelper.SpawnBullet(transform.position.x + 0.4f, transform.position.y + 0.3f, thePlantRow, 9, 0, dmg);
        return go != null ? go.GetComponent<Bullet>() : null;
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

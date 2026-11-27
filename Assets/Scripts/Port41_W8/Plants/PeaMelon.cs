using System.Collections.Generic;
using UnityEngine;
using PlantType = MixData.PlantType;

public class PeaMelon : Melonpult
{
    public int BounceCount;
    public float PeaHorizontalSpeed;
    public Transform PeaHead;
    public float flightTime = 1.1f;

    protected override void Awake()
    {
        base.Awake();
        if (BounceCount <= 0) BounceCount = 2;
        if (PeaHorizontalSpeed <= 0f) PeaHorizontalSpeed = 7.5f;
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 60);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        Zombie tz = FindNearestZombieInRange(14f, false) ?? FindNearestZombieInRange(16f, true);
        GameObject targetGo = tz != null ? tz.gameObject : null;
        GameObject go = Port41BulletHelper.SpawnLobbedBullet(pos.x, pos.y, thePlantRow, targetGo, 34, dmg, 1.8f, 0.75f);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    protected override int GetBulletType() => 34;

    public override GameObject AnimShoot() { if (board == null) return null; int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); var _portGo = Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 34, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); return _portGo; }

    public virtual void AnimBounceOver()
    {
        BounceCount = Mathf.Max(1, BounceCount);
        if (anim != null) anim.SetTrigger("idle");
    }

    public virtual void AnimFirePea()
    {
        if (!this.IsPlantActive() || board == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        Vector3 origin = PeaHead != null ? PeaHead.position : transform.position + Vector3.right * 0.4f;
        Port41BulletHelper.SpawnBullet(origin.x, origin.y, thePlantRow, GetBulletType(), 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
    }

    public virtual void AnimThrowHead()
    {
        if (!this.IsPlantActive() || board == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 160);
        Zombie tz = FindNearestZombieInRange(14f, false);
        if (tz != null)
            Port41BulletHelper.SpawnLobbedBullet(transform.position.x, transform.position.y + 0.5f, thePlantRow, tz.gameObject, GetHeadBulletType(), dmg, 1.8f, flightTime);
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
    }

    public virtual PlantType GetBasePlantType() => (PlantType)thePlantType;

    public virtual int GetHeadBulletType() => 34;

    public virtual void OnHeadImpact()
    {
        if (board == null || board.createPlant == null) return;
        ParticleManager.Instance?.SetParticle(11, transform.position, Mathf.Clamp(thePlantRow, 0, 11));
        this.ModifyDamage(0, 1.1f, true);
        this.ModifySpeed(0, 0.1f, true);
    }

    public virtual void SetHeadTrajectory()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        Vector3 pos = PeaHead != null ? PeaHead.position : (transform.position + new Vector3(0.35f, 0.45f, 0f));
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Zombie tz = FindNearestZombieInRange(14f, false) ?? FindNearestZombieInRange(16f, true);
        Port41BulletHelper.SpawnLobbedBullet(pos.x, pos.y, thePlantRow, tz != null ? tz.gameObject : null, GetHeadBulletType(), dmg, 1.9f, 0.75f);
    }

    public virtual void SetPeaTrajectory()
    {
        if (board == null || GameAPP.theGameStatus != 0 || CreateBullet.Instance == null) return;
        Vector3 pos = transform.position + new Vector3(0.4f, 0.35f, 0f);
        var bGo = CreateBullet.Instance.SetBullet(pos.x, pos.y, thePlantRow, 0, 0);
        if (bGo != null && bGo.TryGetComponent<Bullet>(out var b))
        {
            b.theBulletDamage = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 30);
            b.Vx = PeaHorizontalSpeed > 0f ? PeaHorizontalSpeed : 7.5f;
        }
    }

    public virtual void Shoot1() { { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 34, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } } }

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

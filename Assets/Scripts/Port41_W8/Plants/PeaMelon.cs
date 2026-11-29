using System.Collections.Generic;
using UnityEngine;
using PlantType = MixData.PlantType;

public class PeaMelon : Melonpult
{
    public int BounceCount;
    public float PeaHorizontalSpeed;
    public Transform PeaHead;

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

    protected override int GetBulletType() => 264;

    protected override Bullet Shoot1()
    {
        if (board == null || !this.IsPlantActive()) return null;
        MelonShoot();
        return null;
    }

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

    public virtual PlantType GetBasePlantType() => PlantType.Melonpult;

    public virtual int GetHeadBulletType() => 265;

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
        int dmg = attackDamage;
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

}

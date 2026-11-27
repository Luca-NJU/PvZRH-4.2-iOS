using System.Collections.Generic;
using UnityEngine;

public class UltimateCannon : CobCannon
{
    private float _subTimer = 1.5f;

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

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        _subTimer -= Time.deltaTime;
        if (_subTimer <= 0f)
        {
            _subTimer = Random.Range(0.95f, 1.05f) * 1.5f;
            SubShootUpdate();
        }
    }

    public virtual void AnimSubShoot()
    {
        if (board != null && CreateBullet.Instance != null)
        {
            var bGo = CreateBullet.Instance.SetBullet(transform.position.x + 0.4f, transform.position.y + 0.3f, thePlantRow, 5, 0);
            if (bGo != null && bGo.TryGetComponent<Bullet>(out var b)) b.theBulletDamage = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        }
        GameAPP.PlaySound(5);
    }
    public override void FirstLoad()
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
    public override void Shoop()
    {
        if (GameAPP.theGameStatus != 0) return;
    }
    public override void ShootSound() => base.ShootSound();
    public override void StartShoot()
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
    public virtual void SubShootUpdate()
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

    protected override void AnimShoot()
    {
        LaunchVariantShot(84);
    }
}

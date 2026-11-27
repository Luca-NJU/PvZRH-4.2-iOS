using System.Collections.Generic;
using UnityEngine;

public class UltimateFootballDrownZombie : FootballDrown
{
    public GameObject weapon;
    public GameObject w;

    protected float _portActionTimer = 2.5f;
    private DrownProjectile activeWeapon;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        _portActionTimer -= Time.deltaTime;
        if (_portActionTimer <= 0f && theFreezeCountDown <= 0f)
        {
            _portActionTimer = 3.2f;
            AnimShoot();
        }
    }

    public virtual void AnimShoot()
    {
        if (CreateBullet.Instance != null && Board.Instance != null)
        {
            var bGo = CreateBullet.Instance.SetBullet(transform.position.x - 0.5f, transform.position.y + 0.4f, theZombieRow, 0, 0);
            if (bGo != null && bGo.TryGetComponent<Bullet>(out var b)) { b.isZombieBullet = true; b.theBulletDamage = Mathf.Max(20, theAttackDamage); }
        }
    }
    public virtual void AttackEffect(Plant plant)
    {
        if (plant == null) return;
        plant.FlashOnce();
        plant.TakeDamage(Mathf.Min(300, Mathf.Max(60, plant.thePlantHealth / 4)));
        GameAPP.PlaySound(11, 0.5f, 1f);
        EffectManager.SetEffect(plant, EffectType.Cold, 3f);
    }
    public virtual void AttributeEvent()
    {
        if (CreateZombie.Instance != null)
        {
            var go = CreateZombie.Instance.SetZombie(theZombieRow, 202, transform.position.x, false);
            if (go != null && go.TryGetComponent<Zombie>(out var nz) && board != null)
                board.SetHealthInTravel(nz);
        }
    }
    public virtual void ChangeArmSpirte()
    {
        Lawnf.ChangeSprite(theHealth, Mathf.Max(1f, theMaxHealth), gameObject);
    }

    protected override void LaunchDrownWeapon(Vector2 shadowPosition, Plant target)
    {
        GetDrownWeapon();
    }

    public virtual DrownProjectile GetDrownWeapon()
    {
        Transform origin = transform.Find("Shoot");
        if (board == null || weapon == null || origin == null) return null;
        if (w != null) Destroy(w);

        var projectile = Instantiate(weapon, origin.position, Quaternion.Euler(0f, 0f, -17f), board.transform);
        var drown = projectile.GetComponent<DrownProjectile>();
        if (drown == null)
        {
            Destroy(projectile);
            return null;
        }

        activeWeapon = drown;
        drown.SetBigDrownWeapon(board, theZombieRow, Lawnf.ToInt(TotalAllHealth));
        return drown;
    }

    protected override void DieEvent()
    {
        if (activeWeapon != null) activeWeapon.Die();
        base.DieEvent();
    }
    public override void KnockBack(float distance = 1f, int reason = 0)
    {
        AdjustPosition();
    }

    protected void SpawnBossReinforcement()
    {
        if (CreateZombie.Instance != null && Board.Instance != null)
        {
            int row = Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            int[] pool = new int[] { 0, 2, 4, 24, 35 };
            int zid = pool[Random.Range(0, pool.Length)];
            if (GameAPP.zombiePrefab[zid] != null) CreateZombie.Instance.SetZombie(9, row, zid, 7.5f, false);
        }
    }

    protected void TriggerBossCrush()
    {
        if (Board.Instance != null && Board.Instance.plantArray != null)
        {
            int row = Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            var plist = new List<GameObject>(Board.Instance.plantArray);
            foreach (var pGo in plist)
            {
                if (pGo != null && pGo.TryGetComponent<Plant>(out var p) && p.thePlantRow == row && p.thePlantColumn >= 6)
                    p.TakeDamage(500);
            }
        }
        GameAPP.PlaySound(74);
    }

    public virtual long GetDamage(long theDamage, DamageType theDamageType, bool fix = false, MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        if (theHealth <= 0) return 0;
        return theDamage;
    }

    protected override void Start()
    {
        base.Start();
        attributeCount = Random.Range(2, 4);
    }
}

using System.Collections.Generic;
using UnityEngine;

public class CobCannon : Plant
{
    public bool avaliable;
    public bool firstLoad;

    private Vector2 aimPosition;
    private bool shotPending;
    private bool IsClassicCannon => thePlantType == (int)MixData.PlantType.CobCannon;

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
        if (IsClassicCannon)
        {
            firstLoad = true;
            avaliable = false;
            FirstLoad();
        }
        else if (!firstLoad)
        {
            this.SetAttributeCountdown(thePlantAttackInterval > 0f ? thePlantAttackInterval : 15f);
        }
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        bool charging = attributeCountdown > 0f;
        base.Update();
        if (IsClassicCannon && board != null && GameAPP.theGameStatus == 0
            && thePlantHealth > 0 && charging && attributeCountdown <= 0f)
            AttributeEvent();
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        Zombie tz = FindNearestZombieInRange(14f, false) ?? FindNearestZombieInRange(16f, true);
        GameObject targetGo = tz != null ? tz.gameObject : null;
        GameObject go = Port41BulletHelper.SpawnLobbedBullet(pos.x, pos.y, thePlantRow, targetGo, 28, dmg, 1.8f, 0.75f);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AttributeEvent()
    {
        if (IsClassicCannon)
        {
            if (anim != null && anim.runtimeAnimatorController != null)
                anim.SetTrigger("charge");
            else
                Invoke(nameof(Shoop), 1.3f);
        }
        else if (anim != null)
            anim.Play("charge");
    }
    public virtual void FirstLoad()
    {
        if (IsClassicCannon)
        {
            attributeCountdown = 5f;
            return;
        }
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
    public virtual void Shoop()
    {
        if (IsClassicCannon)
        {
            avaliable = true;
            GameAPP.PlaySound(108, 0.5f, 1f);
        }
        else
            GameAPP.PlaySound(3);
    }

    public virtual void ShootSound()
    {
        GameAPP.PlaySound(107, 0.5f, 1f);
    }

    internal bool TryAimAndShoot(Vector2 target)
    {
        if (!IsClassicCannon || !avaliable || shotPending || board == null
            || GameAPP.theGameStatus != 0 || thePlantHealth <= 0 || !this.IsPlantActive())
            return false;

        aimPosition = target;
        shotPending = true;
        StartShoot();
        return true;
    }
    public virtual void StartShoot()
    {
        if (IsClassicCannon)
        {
            if (!shotPending) return;
            avaliable = false;
            attributeCountdown = thePlantAttackInterval;
            if (anim != null && anim.runtimeAnimatorController != null)
                anim.SetTrigger("shoot");
            else
            {
                Invoke(nameof(ShootSound), 1.2833333f);
                Invoke(nameof(AnimShoot), 1.7333333f);
            }
            return;
        }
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
        if (board == null) return;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && z.theStatus != 1 && Vector2.Distance(z.transform.position, transform.position) <= radius)
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
        }
    }

    protected virtual void AnimShoot()
    {
        if (board == null) return;
        if (IsClassicCannon)
        {
            if (!shotPending) return;
            shotPending = false;
            if (thePlantHealth <= 0 || GameAPP.bulletPrefab[65] == null) return;

            int row = board.SceneLayout != null ? board.SceneLayout.NearestRow(aimPosition)
                : Lawnf.GetRowFromY(aimPosition.y);
            if (row < 0 || row >= board.roadNum) return;
            Vector3 muzzle = transform.childCount > 0 ? transform.GetChild(0).position : transform.position;
            var shot = Port41BulletHelper.SpawnBullet(muzzle.x, muzzle.y + 0.24f, row, 65, -1, attackDamage);
            if (shot != null && shot.TryGetComponent<Bullet_cannon>(out var cannon))
            {
                cannon.Damage = attackDamage;
                cannon.fromType = (MixData.PlantType)thePlantType;
                cannon.parentPlant = gameObject;
                cannon.LaunchAt(aimPosition, board.roadNum);
            }
            return;
        }
        LaunchVariantShot(65);
    }

    protected void LaunchVariantShot(int bulletType)
    {
        if (board == null || board != Board.Instance || thePlantHealth <= 0 || GameAPP.theGameStatus != 0
            || GameAPP.bulletPrefab[bulletType] == null) return;

        Zombie target = FindNearestZombieInRange() ?? FindNearestZombieInRange(14f, true);
        if (target == null || target.board != board) return;
        int row = target.theZombieRow;
        if (row < 0 || row >= board.roadNum) return;

        Vector3 muzzle = Port41BulletHelper.GetShootOrigin(transform, null, new Vector3(0.45f, 0.35f, 0f));
        Vector2 position = target.shadow != null ? target.shadow.transform.position : target.transform.position;
        var shot = Port41BulletHelper.SpawnBullet(muzzle.x, muzzle.y + 0.24f, row, bulletType,
            (int)BulletMoveWay.Cannon, attackDamage);
        if (shot == null || !shot.TryGetComponent<Bullet_cannon>(out var cannon)) return;

        cannon.fromType = (MixData.PlantType)thePlantType;
        cannon.parentPlant = gameObject;
        cannon.LaunchAt(position, board.roadNum);
    }
}

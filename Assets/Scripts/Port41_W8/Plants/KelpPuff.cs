using System.Collections;
using UnityEngine;

public class KelpPuff : Plant
{
    public SpriteRenderer r;
    public Sprite gold;

    private bool burstRequested;
    private bool burstCompleted;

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
        if (board == null) return;
        var plantsA = Lawnf.GetPlants((int)MixData.PlantType.UltimateKelp, board);
        var plantsB = Lawnf.GetPlants((int)MixData.PlantType.UltimatePresentKelp, board);
        if ((plantsA != null && plantsA.Count > 0) || (plantsB != null && plantsB.Count > 0))
        {
            if (r != null && gold != null) r.sprite = gold;
            this.SetPlantStatus(PlantStatus.Raised);
        }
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
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AnimExplode()
    {
        if (board == null || burstCompleted) return;
        burstCompleted = true;

        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, null, Vector3.up * 0.4f);
        int bulletType = this.GetPlantStatus() == PlantStatus.Raised
            ? 115 : (int)CreateBullet.BulletType.Tangkelp;
        if (GameAPP.bulletPrefab[bulletType] != null)
        {
            for (int i = 0; i < 30; i++)
            {
                Vector2 offset = Random.insideUnitCircle * 0.25f;
                GameObject shot = Port41BulletHelper.SpawnBullet(origin.x + offset.x, origin.y + offset.y,
                    thePlantRow, bulletType, (int)BulletMoveWay.Throw, attackDamage);
                if (shot == null || !shot.TryGetComponent<Bullet>(out var bullet)) continue;

                bullet.fromType = (MixData.PlantType)thePlantType;
                bullet.Vx = Random.Range(-3f, 3f);
                bullet.Vy = Random.Range(2f, 6f);
                bullet.originY = origin.y - 0.5f;
                bullet.StartCoroutine(FlyUntilLanding(bullet));
            }
        }

        CreateParticle.SetParticle(108, origin, thePlantRow);
        GameAPP.PlaySound(75, 0.5f, 1f);
        Die();
    }

    private static IEnumerator FlyUntilLanding(Bullet bullet)
    {
        var movement = new MoveWay_throw { bullet = bullet };
        while (!bullet.isLand)
        {
            yield return null;
            if (GameAPP.theGameStatus == 0) movement.PositionUpdate();
        }
        bullet.HitLand();
    }

    public virtual void OnCrash() => AnimExplode();

    public override void Crashed()
    {
        if (uncrashable || TravelRoguePlant.HasCrushProtection(this)
            || this.TryProtectByCaltropPumpkin(currentCrashAttacker)) return;
        OnCrash();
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

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (burstRequested || burstCompleted || !this.IsPlantActive() || board == null
            || GameAPP.theGameStatus != 0) return;

        Vector2 origin = shadow != null ? shadow.transform.position : transform.position;
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(origin, 1f, zombieLayer))
        {
            if (!hit.TryGetComponent<Zombie>(out var target) || target.board != board
                || target.theZombieRow != thePlantRow || target.beforeDying || !SearchUniqueZombie(target)
                || !Lawnf.ThrowLandStatus(target)) continue;

            burstRequested = true;
            if (anim != null && anim.runtimeAnimatorController != null)
                anim.SetTrigger("shoot");
            else
                AnimExplode();
            break;
        }
    }
}

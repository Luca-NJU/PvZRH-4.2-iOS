using UnityEngine;
using System.Collections;

public class FloatingFumeShroom : FumeShroom
{
    private const int SporeBullet = 263;
    private const float FumeRange = 7f;
    private uint rainGeneration;

    public int RainCount;
    public float RainDuration;

    protected override void Awake()
    {
        base.Awake();
        isFly = true;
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot()
    {
        if (board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive()) return null;
        ShootFumes(19);
        SporeRain();
        return null;
    }

    protected override void AttackZombie()
    {
        if (board == null) return;

        float originX = shadow != null ? shadow.transform.position.x : transform.position.x;
        bool hit = false;
        foreach (Zombie target in Lawnf.GetAllZombies(board))
        {
            if (!SearchUniqueZombie(target) || target.theZombieRow != thePlantRow
                || target.theStatus != (int)ZombieStatus.Flying) continue;

            float x = target.shadow != null ? target.shadow.transform.position.x : target.transform.position.x;
            if (x <= originX || x >= originX + FumeRange) continue;

            DamageFumeTarget(target);
            hit = true;
        }
        if (hit) GameAPP.PlaySound(Random.Range(0, 3));
    }

    public virtual void Shoot1() => AnimShoot();

    private IEnumerator SporeRain(float startX, float cloudY, int row, int damage, uint generation)
    {
        int total = RainCount > 0 ? RainCount : 12;
        float delay = (RainDuration > 0f ? RainDuration : 0.45f) / total;
        for (int i = 0; i < total; i++)
        {
            if (generation != rainGeneration || board == null) yield break;
            float x = startX + Random.Range(0.1f, FumeRange);
            float ground = board.SceneLayout?.HeightAtX(row, x) ?? Lawnf.GetBoxYFromRow(row);
            float y = Mathf.Max(ground + 0.6f, cloudY + Random.Range(-0.2f, 0.2f));
            GameObject shot = Port41BulletHelper.SpawnBullet(x, y, row, SporeBullet, (int)BulletMoveWay.Throw, damage);
            if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
            {
                bullet.fromType = (MixData.PlantType)thePlantType;
                bullet.originY = ground;
                bullet.Vy = -1.2f;
                bullet.g = 2.125f;
                bullet.StartCoroutine(FallUntilLanding(bullet));
            }
            for (float elapsed = 0f; elapsed < delay;)
            {
                yield return null;
                if (GameAPP.theGameStatus == 0) elapsed += Time.deltaTime;
            }
        }
    }

    private static IEnumerator FallUntilLanding(Bullet bullet)
    {
        var movement = new MoveWay_throw { bullet = bullet };
        while (!bullet.isLand)
        {
            yield return null;
            if (GameAPP.theGameStatus == 0) movement.PositionUpdate();
        }
        bullet.HitLand();
    }

    public virtual void SporeRain()
    {
        if (board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive()
            || GameAPP.bulletPrefab[SporeBullet] == null) return;

        Vector3 shootOrigin = Port41BulletHelper.GetShootOrigin(transform, null, Vector3.up * 0.5f);
        float startX = shadow != null ? shadow.transform.position.x : transform.position.x;
        StartCoroutine(SporeRain(startX, shootOrigin.y, thePlantRow, Mathf.Max(1, attackDamage / 4), rainGeneration));
    }

    private void OnDisable()
    {
        rainGeneration++;
        StopAllCoroutines();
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

    protected override bool SearchUniqueZombie(Zombie target)
    {
        if (target == null || target.isMindControlled || target.beforeDying || target.IsAwaitingVisibleEntrance)
            return false;
        return base.SearchUniqueZombie(target) || target.theStatus == (int)ZombieStatus.Flying;
    }
}

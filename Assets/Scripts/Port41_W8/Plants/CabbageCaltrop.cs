using UnityEngine;

public class CabbageCaltrop : Caltrop
{
    private int supplyBulletType = -1;
    private int supplyDamage;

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
        EventManager.AddListener_obj(GameEvent.OnBulletHitLand, OnBulletHitObj, this);
    }

    private void OnBulletHitObj(object obj)
    {
        if (!(obj is Bullet bullet) || bullet == null || bullet.isZombieBullet || board == null
            || !isActiveAndEnabled || !this.IsPlantActive() || GameAPP.theGameStatus != 0
            || bullet.theBulletRow != thePlantRow || (int)bullet.fromType == thePlantType
            || (bullet.GetComponentInParent<Board>() ?? Board.Instance) != board)
            return;

        supplyBulletType = bullet.theBulletType;
        supplyDamage = bullet.theBulletDamage;
        OnBulletHitLand();
    }

    private void OnDestroy()
    {
        EventManager.RemoveListener(GameEvent.OnBulletHitLand, OnBulletHitObj);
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
        Zombie tz = FindNearestZombieInRange(14f, false) ?? FindNearestZombieInRange(16f, true);
        GameObject targetGo = tz != null ? tz.gameObject : null;
        GameObject go = Port41BulletHelper.SpawnLobbedBullet(pos.x, pos.y, thePlantRow, targetGo, 27, dmg, 1.8f, 0.75f);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    protected override void AnimAttack()
    {
        if (board == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        foreach (var col in Physics2D.OverlapCircleAll(transform.position, 1.5f))
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && z.theZombieRow == thePlantRow && Lawnf.InLandStatus(z))
                z.TakeDamage(0, dmg);
        }
        GameAPP.PlaySound(57, 0.5f, 1f);
    }
    public virtual void AnimSupply()
    {
        int bulletType = supplyBulletType;
        supplyBulletType = -1;
        if (bulletType < 0 || GameAPP.bulletPrefab[bulletType] == null || board == null
            || board != Board.Instance || !this.IsPlantActive() || GameAPP.theGameStatus != 0)
            return;

        Vector3 origin = transform.position + new Vector3(0.4f, 0.3f);
        var target = FindNearestZombieInRange();
        var shot = Port41BulletHelper.SpawnLobbedBullet(origin.x, origin.y, thePlantRow,
            target != null ? target.gameObject : null, bulletType, supplyDamage);
        if (shot == null || !shot.TryGetComponent<Bullet>(out var bullet)) return;
        bullet.theBulletDamage = supplyDamage;
        bullet.parentPlant = gameObject;
        bullet.fromType = (MixData.PlantType)thePlantType;
        GameAPP.PlaySound(Random.Range(3, 5));
    }

    public virtual void DieEventMustExecute()
    {
        EventManager.RemoveOwner(this);
        EvolutionFogSystem.UnregisterLightPlant(this);
        if (board != null)
            AoeDamage.SmallBomb(transform.position, 2.0f, LayerMask.GetMask("Zombie"), thePlantRow, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300), thePlantType);
    }
    public virtual void OnBulletHitLand()
    {
        var a = anim; if (a != null) a.SetTrigger("supply");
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

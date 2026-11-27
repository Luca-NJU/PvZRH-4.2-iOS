using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;

public class UltimateJalaGatling : Shooter
{
    private bool IsEntering => flashCountDown > 0f;
    private readonly float FanAngle = 18f;
    private readonly float NormalBulletSpeed = 6f;
    private readonly float DragonBulletSpeed = 9f;
    private bool dragonMode;
    public SpriteRenderer back;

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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 107, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 107, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot()
    {
        Bullet b = Shoot1();
        return b != null ? b.gameObject : null;
    }

    public virtual async void BulletUpdate(Bullet bullet)
    {
        if (bullet == null) return;
        var token = this.GetCancellationTokenOnDestroy();
        while (bullet != null && bullet.gameObject.activeInHierarchy)
        {
            if (await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow()) return;
            if (bullet == null || !bullet.gameObject.activeInHierarchy) return;
            if (bullet.TryGetComponent<Rigidbody2D>(out var rb))
            {
                float r = rb.rotation + (dragonMode ? 15f : 0f) * Time.fixedDeltaTime;
                rb.rotation = r;
            }
        }
    }
    protected virtual BulletMoveWay GetBulletMoveWay()
    {
        return dragonMode ? BulletMoveWay.Free : BulletMoveWay.MoveRight;
    }
    public virtual void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }
    public virtual void OnClicked()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 107, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } }
        var a = anim; if (a != null) a.SetTrigger("shoot");
    }
    public virtual Bullet Shoot1()
    {
        if (board == null || IsEntering) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, dragonMode ? 90 : 45);
        int bType = GetBulletType();
        BulletMoveWay way = GetBulletMoveWay();
        Transform shootTr = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 origin = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f));
        Bullet first = null;
        int pellets = Lawnf.TravelAdvanced(0x2EFD) ? 5 : 4;
        float spread = dragonMode ? 24f : FanAngle;
        float speed = dragonMode ? DragonBulletSpeed : NormalBulletSpeed;
        for (int i = 0; i < pellets; i++)
        {
            float angle = -spread * 0.5f + (pellets > 1 ? spread * i / (pellets - 1) : 0f);
            Quaternion rot = Quaternion.Euler(0f, 0f, angle);
            Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            GameObject go = Port41BulletHelper.SpawnDirectionalBullet(origin.x, origin.y, thePlantRow, dir, bType, dmg, speed, false);
            if (go != null && go.TryGetComponent<Bullet>(out var b))
            {
                b.transform.rotation = rot;
                if (b.TryGetComponent<Rigidbody2D>(out var rb)) rb.rotation = angle;
                b.theBulletDamage = dmg;
                b.theMovingWay = (int)way;
                BulletUpdate(b);
                if (first == null) first = b;
            }
        }
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        if (dragonMode) GameAPP.PlaySound(156, 0.45f, 1.1f);
        if (back != null) back.color = new Color(back.color.r, back.color.g, back.color.b, dragonMode ? 1f : 0.6f);
        return first;
    }
    protected virtual void UpdateAttackCountDown()
    {
        if (thePlantAttackCountDown > 0f)
        {
            float mult = dragonMode ? 1.5f : 1f;
            thePlantAttackCountDown -= Time.deltaTime * Mathf.Max(0.1f, thePlantSpeed) * mult;
        }
        if (back != null)
        {
            var c = back.color;
            c.a = Mathf.Lerp(c.a, dragonMode ? 1f : 0.35f, Time.deltaTime * 4f);
            back.color = c;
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

    protected override void PlantShootUpdate()
    {
        if (IsEntering) return;
        base.PlantShootUpdate();
    }

    protected virtual int GetBulletType()
    {
        return Lawnf.TravelAdvanced(0x2EFC) ? 105 : 24;
    }
}

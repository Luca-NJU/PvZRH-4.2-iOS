using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

public class UltimateSniperGatling : Shooter
{
    public GameObject changeSprite;
    public Transform shoot3;
    public Sprite wallnutSprite;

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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 107, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 107, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot() { if (board == null) return null; int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); var _portGo = Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 107, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); return _portGo; }

    public virtual void AnimShoot2() { { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 107, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } } }
    public virtual void CheckZombie()
    {
        var tz = FindNearestZombieInRange(4f, false);
        if (tz != null) tz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
    }
    public virtual Bullet Shoot1()
    {
        Zombie z = Lawnf.GetNearestZombie(transform.position, -1, 18f);
        if (z == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 600);
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, shoot3 != null ? shoot3 : transform.Find("Shoot"), new Vector3(0.45f, 0.45f, 0f));
        GameObject go = Port41BulletHelper.SpawnDirectionalBullet(origin.x, origin.y, thePlantRow, (z.transform.position - origin).normalized, 0, dmg, 12f, true);
        GameAPP.PlaySound(40, 0.3f, 1f);
        return go != null ? go.GetComponent<Bullet>() : null;
    }
    public virtual Bullet Shoot2()
    {
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 180);
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, transform.Find("Shoot"), new Vector3(0.45f, 0.45f, 0f));
        Bullet first = null;
        for (int i = 0; i < 4; i++)
        {
            GameObject go = Port41BulletHelper.SpawnBullet(origin.x + i * 0.1f, origin.y, thePlantRow, 0, 0, dmg);
            if (go != null && go.TryGetComponent<Bullet>(out var b) && first == null) first = b;
        }
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return first;
    }
    public virtual async void SuperShoot()
    {
        var token = this.GetCancellationTokenOnDestroy();
        for (int i = 0; i < 3 && !token.IsCancellationRequested; i++)
        {
            Shoot1();
            if (await UniTask.Delay(180, cancellationToken: token).SuppressCancellationThrow()) return;
        }
        if (board != null && board.createPlant != null)
        {
            board.createPlant.SetPlant(thePlantColumn, thePlantRow, 255, isFreeSet: true);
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

    protected override GameObject SearchZombie()
    {
        if (this == null) return default;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        Zombie z = Lawnf.GetNearestZombie(transform.position, -1, 18f);
        return z != null ? z.gameObject : null;
    }
}

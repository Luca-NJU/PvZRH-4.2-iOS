using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class SniperCattail : CattailPlant
{
    public SortingGroup ac;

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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 500);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot() { if (board == null) return null; int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); var _portGo = Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 0, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); return _portGo; }

    public virtual void CheckZombie()
    {
        var tz = FindNearestZombieInRange(4f, false);
        if (tz != null) tz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
    }
    public virtual async void HeadShot(Zombie zombie)
    {
        var token = this.GetCancellationTokenOnDestroy();
        if (await UniTask.Delay(System.TimeSpan.FromSeconds(0.12f), cancellationToken: token).SuppressCancellationThrow()) return;
        if (zombie == null || zombie.theStatus == 1) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 400);
        var go = Port41BulletHelper.SpawnDirectionalBullet(transform.position.x, transform.position.y + 0.4f, thePlantRow, (zombie.transform.position - transform.position).normalized, 253, dmg, 14f, true);
        if (go != null && go.TryGetComponent<Bullet>(out var b)) b.Damage = dmg;
    }



    protected virtual void OnUpdate()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        var z = Lawnf.GetNearestZombie(transform.position, -1, 18f);
        if (ac != null) ac.gameObject.SetActive(z != null);
    }
    public virtual Bullet Shoot1()
    {
        Zombie z = Lawnf.GetNearestZombie(transform.position, -1, 18f);
        if (z == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 400);
        if (Lawnf.TravelUltimate(50) || Lawnf.TravelUltimate(51)) dmg = Mathf.RoundToInt(dmg * 1.6f);
        GameAPP.PlaySound(40, 0.35f, 1f);
        HeadShot(z);
        return null;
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

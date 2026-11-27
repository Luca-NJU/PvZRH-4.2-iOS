using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;

public class UmbrellaFume : CornUmbrella
{
    private bool locked;

    protected float _portAuraTimer;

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
        ShootUpdate();
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        if (_portAuraTimer > 0f) _portAuraTimer -= Time.deltaTime;
        if (_portAuraTimer <= 0f)
        {
            _portAuraTimer = 0.5f;
        }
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

    protected virtual void DamageHealth(int count)
    {
        locked = true;
        if (count > 0 && thePlantHealth > 0) TakeDamage(count);
        locked = false;
    }

    public virtual void DamageHealth()
    {
        DamageHealth(10);
    }

    public virtual async void ShootUpdate()
    {
        var token = this.GetCancellationTokenOnDestroy();
        while (!token.IsCancellationRequested && this != null)
        {
            float interval = Mathf.Max(0.8f, thePlantAttackInterval > 0f ? thePlantAttackInterval : 1.5f);
            if (await UniTask.Delay(System.TimeSpan.FromSeconds(interval), cancellationToken: token).SuppressCancellationThrow()) return;
            if (GameAPP.theGameStatus != 0 || board == null) continue;
            var rowZ = Lawnf.GetZombiesByRow(thePlantRow);
            if (rowZ != null && rowZ.Exists(z => z != null && Lawnf.InLandStatus(z) && z.transform.position.x > transform.position.x - 1f))
            {
                AnimShoot();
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

    protected override void BlockEffect(Zombie zombie)
    {
        if (zombie == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        zombie.TakeDamage(0, dmg);
        zombie.KnockBack(1.25f, 0);
        if (this.IsPlantActive() && board != null) AnimShoot();
    }

    public virtual async void AnimShoot()
    {
        if (board == null) return;
        var token = this.GetCancellationTokenOnDestroy();
        CreateParticle.SetParticle(161, transform.position + new Vector3(0.5f, 0.35f, 0f), thePlantRow);
        GameAPP.PlaySound(58, 0.5f, 1f);
        if (await UniTask.Delay(180, cancellationToken: token).SuppressCancellationThrow()) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 75);
        var rowZ = Lawnf.GetZombiesByRow(thePlantRow);
        if (rowZ != null)
        {
            foreach (var z in rowZ)
            {
                if (z != null && Lawnf.InLandStatus(z) && z.transform.position.x >= transform.position.x - 0.6f && z.transform.position.x <= transform.position.x + 5.5f)
                {
                    z.TakeDamage(0, dmg);
                    z.KnockBack(0.45f, 0);
                }
            }
        }
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
    }
}

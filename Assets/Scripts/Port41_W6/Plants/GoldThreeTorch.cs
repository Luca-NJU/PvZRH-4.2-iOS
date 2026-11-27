using Cysharp.Threading.Tasks;
using System.Threading;
using BulletType = CreateBullet.BulletType;
using System.Collections.Generic;
using UnityEngine;

public class GoldThreeTorch : TorchWood
{
    protected float _portProduceTimer;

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
        EvolutionSnowSystem.RegisterWarmthPlant(this, 1);
        if (thePlantProduceInterval <= 0f) thePlantProduceInterval = 18f;
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        if (board == null || board.zombieArray == null) return null;
        Zombie best = null;
        float bestDist = float.MaxValue;
        foreach (GameObject zGo in board.zombieArray)
        {
            if (zGo == null || !zGo.TryGetComponent<Zombie>(out var z)) continue;
            if (z.theStatus == 1 || z.isMindControlled) continue;
            if (!anyRow && z.theZombieRow != thePlantRow) continue;
            float dx = z.transform.position.x - transform.position.x;
            if (dx >= -1.2f && dx <= rangeX)
            {
                float d = Mathf.Abs(dx);
                if (d < bestDist) { bestDist = d; best = z; }
            }
        }
        return best;
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        _portProduceTimer += Time.deltaTime;
        float pInterval = thePlantProduceInterval > 0f ? thePlantProduceInterval : 18f;
        if (_portProduceTimer >= pInterval)
        {
            _portProduceTimer = 0f;
            { if (board != null && CreateCoin.Instance != null) { CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position); GameAPP.PlaySound(57, 0.4f, 1f); } }
        }
    }

    protected void ProducePortResource()
    {
        Port41ContentBootstrap.AddMoneySafe(25);
    }

    protected GameObject FirePortBullet(int altOffsetY = 0)
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 2, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 2, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    protected void DoPortExplosion(float radius = 2.5f)
    {
        if (board != null && board.zombieArray != null)
        {
            int dmg = Mathf.Max(300, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 900));
            var list = new List<GameObject>(board.zombieArray);
            foreach (GameObject zGo in list)
            {
                if (zGo == null || !zGo.TryGetComponent<Zombie>(out var z)) continue;
                if (z.theStatus == 1 || z.isMindControlled) continue;
                if (Vector2.Distance(z.transform.position, transform.position) <= radius)
                {
                    z.TakeDamage(10, dmg);
                }
            }
        }
        GameAPP.PlaySound(40);
    }

    public virtual void FireBullet(Bullet bullet)
    {
        if (bullet == null || GameAPP.theGameStatus != 0) return;
        int baseDmg = Mathf.Max(40, bullet.theBulletDamage);
        bullet.Die();
        float bonus = 1.0f;
        if (Lawnf.TravelAdvanced(20))
        {
            bonus += 0.5f;
        }
        int finalDmg = Mathf.RoundToInt(baseDmg * bonus);
        for (int dr = -1; dr <= 1; dr++)
        {
            int r = thePlantRow + dr;
            if (r >= 0 && r < 6)
            {
                Port41BulletHelper.SpawnBullet(transform.position.x + 0.4f, transform.position.y + dr * 0.25f, r, 2, 0, finalDmg);
            }
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null || !collision.TryGetComponent<Bullet>(out var b) || b.isZombieBullet || b.torchWood == gameObject)
            return;
        b.torchWood = gameObject;
        int dmg = Mathf.RoundToInt(Mathf.Max(20, b.theBulletDamage) * (Lawnf.TravelAdvanced(20) ? 3f : 2f));
        SetBullet(Mathf.Max(0, thePlantRow - 1), BulletType.FirePea_red, dmg, 6f, BulletMoveWay.MoveRight, -1f);
        SetBullet(thePlantRow, BulletType.FirePea_red, dmg, 6f, BulletMoveWay.MoveRight, 0f);
        SetBullet(Mathf.Min(5, thePlantRow + 1), BulletType.FirePea_red, dmg, 6f, BulletMoveWay.MoveRight, 1f);
        b.Die();
    }

    private async void SetBullet(int theRow, BulletType theBulletType, float theDamage, float speed, BulletMoveWay theMoveWay, float offset = 0f)
    {
        if (board == null) return;
        var token = this.GetCancellationTokenOnDestroy();
        if (await UniTask.Delay(60, cancellationToken: token).SuppressCancellationThrow()) return;
        float y = Mouse.Instance != null ? Mouse.Instance.GetBoxYFromRow(theRow) : (transform.position.y + offset * 0.5f);
        GameObject go = Port41BulletHelper.SpawnBullet(transform.position.x + 0.35f, y, theRow, (int)theBulletType, (int)theMoveWay, Mathf.RoundToInt(theDamage));
        if (go != null && go.TryGetComponent<Bullet>(out var nb))
        {
            nb.torchWood = gameObject;
            nb.theBulletDamage = Mathf.RoundToInt(theDamage);
        }
    }
}

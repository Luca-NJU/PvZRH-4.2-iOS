using System.Collections.Generic;
using UnityEngine;

public class EmeraldUmbrella : SuperUmbrella
{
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

    public virtual void AdjustBulletSpeed()
    {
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
    public virtual void ConvertUpdate()
    {
        if (GameAPP.theGameStatus != 0) return;
        Collider2D[] cols = Physics2D.OverlapCircleAll((Vector2)transform.position + new Vector2(0f, 0.5f), 2.0f, zombieLayer);
        foreach (var col in cols)
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && z.theStatus != 1 && !z.isMindControlled && !TypeMgr.IsDriverZombie((ZombieType)z.theZombieType))
            {
                z.TakeDamage(0, 40);
                break;
            }
        }
    }
    public override void ConvertZombie()
    {
        if (GameAPP.theGameStatus != 0) return;
        base.ConvertZombie();
        ConvertUpdate();
    }

    public virtual void ReinforceBullet(Bullet bullet, int theRow)
    {
        if (bullet == null) return;
        int mult = Lawnf.TravelAdvanced(20) ? 4 : 2;
        bullet.theBulletDamage = Mathf.Max(bullet.theBulletDamage, 1) * mult;
        if (CreateCoin.Instance != null)
        {
            CreateCoin.Instance.SetCoin(thePlantColumn, theRow, 0, 0, bullet.transform.position);
        }
    }

    public virtual int GetDamage(int damage)
    {
        return Mathf.Max(0, damage);
    }

    public virtual Zombie UmbrellaSearchZombie()
    {
        Zombie best = null;
        float bestDist = float.MaxValue;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && Thrower.ThrowSearchZombie(z))
            {
                float d = Vector2.Distance(z.transform.position, transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = z;
                }
            }
        }
        return best;
    }

    public virtual Plant GetEmeraldUmbrella()
    {
        GridSystem gs = board != null ? board.EnsureGridSystem() : null;
        if (gs != null)
        {
            var g = gs.GetGrid(thePlantColumn, thePlantRow);
            if (g != null && g.plants != null)
            {
                foreach (var p in g.plants)
                {
                    if (p is EmeraldUmbrella && p != this) return p;
                }
            }
        }
        return this;
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (!this.IsPlantActive() || board == null || GameAPP.theGameStatus != 0) return;
        foreach (var col in Physics2D.OverlapCircleAll(transform.position, 2.2f))
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && z.theZombieRow == thePlantRow && Lawnf.InLandStatus(z))
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20));
                break;
            }
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.TryGetComponent<Bullet>(out var b) && !b.isZombieBullet && b.torchWood != gameObject)
        {
            b.torchWood = gameObject;
            b.theBulletDamage = Mathf.RoundToInt(b.theBulletDamage * 1.5f);
            if (board != null) board.boardAction.FirePeas(b, this, b.theBulletDamage, 27);
        }
    }
}

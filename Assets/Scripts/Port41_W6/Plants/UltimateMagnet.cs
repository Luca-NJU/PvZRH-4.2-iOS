using System.Collections.Generic;
using UnityEngine;

public class UltimateMagnet : LanternMagnet
{
    public class AttrackedBucket { public GameObject obj; public Bucket bucket; public BucketType type; public float angle; public float angularSpeed = 120f; }
    private readonly List<AttrackedBucket> buckets = new List<AttrackedBucket>();
    private readonly List<AttrackedBucket> bullets = new List<AttrackedBucket>();
    private float period = 1.5f;
    private float _shootCd;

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
        BucketsUpdate();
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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void BucketsUpdate()
    {
        if (GameAPP.theGameStatus != 0) return;
        _shootCd -= Time.deltaTime;
        if (_shootCd <= 0f)
        {
            _shootCd = Mathf.Max(0.5f, period);
            SearchZombieWithIron();
            if (FindNearestZombieInRange(14f, true) != null) Shoot();
        }
    }
    public virtual void DieEventMustExecute()
    {
        EventManager.RemoveOwner(this);
        MagnetSystem.MagnetSystemUpdate();
    }

    public virtual void SearchZombieWithIron()
    {
        if (GameAPP.theGameStatus != 0 || board == null) return;
        float range = Lawnf.TravelAdvanced(27) ? 7.5f : attrackRange;
        Collider2D[] cols = Physics2D.OverlapCircleAll((Vector2)transform.position + new Vector2(0f, 0.5f), range, zombieLayer);
        foreach (var col in cols)
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && z.theStatus != 1 && !z.isMindControlled)
            {
                if (Mathf.Abs(z.theZombieRow - thePlantRow) <= rangeRow && MoreAttrack(z))
                {
                    this.SetAttributeCountdown(0.5f);
                    break;
                }
            }
        }
    }
    protected override void SetRange()
    {
        base.SetRange();
        if (Lawnf.TravelAdvanced(27)) attrackRange *= 1.5f;
    }
    public virtual void Shoot()
    {
        if (board == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 120);
        Port41BulletHelper.SpawnBullet(transform.position.x + 0.4f, transform.position.y + 0.35f, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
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

    protected virtual bool MoreAttrack(Zombie zombie)
    {
        if (zombie == null || zombie.theStatus == 1 || zombie.isMindControlled) return false;
        this.SetAttributeCountdown(Lawnf.TravelAdvanced(27) ? 0.5f : 1.0f);
        if (zombie.theSecondArmor != null && zombie.theSecondArmorType == 2 && zombie.theSecondArmorHealth > 0)
        {
            zombie.TakeDamage(0, zombie.theSecondArmorHealth);
            return true;
        }
        if (zombie.theFirstArmor != null && zombie.theFirstArmorType == 2 && zombie.theFirstArmorHealth > 0)
        {
            zombie.TakeDamage(4, zombie.theFirstArmorHealth);
            return true;
        }
        return false;
    }

    protected override Bucket AttrackItem(GameObject item, int theRow)
    {
        Bucket b = base.AttrackItem(item, theRow);
        if (b != null)
        {
            var ab = new AttrackedBucket { obj = item, bucket = b, type = BucketType.Bucket };
            buckets.Add(ab);
            AddToBullets(ab);
            this.SetAttributeCountdown(0.5f);
        }
        return b;
    }

    private void AddToBullets(AttrackedBucket bucket)
    {
        if (bucket == null) return;
        if (bullets.Count < 8) bullets.Add(bucket);
    }

    public virtual void BulletUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0 || board.bulletArray == null) return;
        float dt = Time.deltaTime;
        for (int i = 0; i < board.bulletArray.Count; i++)
        {
            var go = board.bulletArray[i];
            if (go == null || !go.TryGetComponent<Bullet>(out var b) || !b.isZombieBullet) continue;
            if (Vector2.Distance(b.transform.position, transform.position) <= 4.5f)
            {
                Vector3 dir = (transform.position - b.transform.position).normalized;
                b.transform.Translate(dir * dt * 6f, Space.World);
                if (Vector2.Distance(b.transform.position, transform.position) <= 0.6f)
                {
                    b.Die();
                    new BoardAction(board).CreateCherryExplode(transform.position, thePlantRow, damage: 120);
                }
            }
        }
    }
}

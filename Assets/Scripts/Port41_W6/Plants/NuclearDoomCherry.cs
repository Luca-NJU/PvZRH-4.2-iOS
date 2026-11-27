using System.Collections.Generic;
using UnityEngine;

public class NuclearDoomCherry : Plant
{
    public GameObject radiationPrefab;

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
        Invoke(nameof(AnimExplode), 0.75f);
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 3600);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 3, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AnimExplode() { DoPortExplosion(2.5f); }
    public virtual void AttributeEvent()
    {
        if (GameAPP.theGameStatus != 0) return;
        Board b = board != null ? board : Board.Instance;
        int dmg = Mathf.Max(1800, attackDamage);
        if (b != null)
        {
            new BoardAction(b).SetDoom(thePlantColumn, thePlantRow, false, position: transform.position, damage: dmg);
            Doom.SetDoom(b, transform.position, DoomType.Nuclear);
        }
        if (radiationPrefab != null && b != null)
        {
            Instantiate(radiationPrefab, transform.position, Quaternion.identity, b.transform);
        }
        Vector3 shootPos = transform.position + new Vector3(0f, 0.5f, 0f);
        for (int i = 0; i < 8; i++)
        {
            float rad = i * 45f * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            Port41BulletHelper.SpawnDirectionalBullet(shootPos.x, shootPos.y, thePlantRow, dir, 3, dmg, 8f, true);
        }
    }

    protected void DoPortExplosion(float radius = 2.5f)
    {
        if (board != null && board.zombieArray != null)
        {
            int dmg = Mathf.Max(300, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 3600));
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
        Die(0);
    }
}

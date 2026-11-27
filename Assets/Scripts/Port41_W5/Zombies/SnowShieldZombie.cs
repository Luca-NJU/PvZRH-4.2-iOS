using System.Collections.Generic;
using UnityEngine;

public class SnowShieldZombie : ArmorZombie
{
    private bool bounding = true;
    protected LayerMask bulletLayer;
    protected override void Awake()
    {
        base.Awake();
        bulletLayer = LayerMask.GetMask("Bullet");
        theStatus = 26;
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        if (anim != null) anim.speed = theFreezeCountDown > 0f ? 0f : (theButterCountDown > 0f ? 0f : 1f);
    }

    public virtual void AnimRebound()
    {
        if (board != null && CreateBullet.Instance != null)
        {
            var bGo = CreateBullet.Instance.SetBullet(transform.position.x - 0.4f, transform.position.y + 0.3f, theZombieRow, 1, 0);
            if (bGo != null && bGo.TryGetComponent<Bullet>(out var b)) { b.isZombieBullet = true; b.theBulletDamage = Mathf.Max(20, theAttackDamage); }
        }
        GameAPP.PlaySound(1);
    }
    public virtual void ChangeArmSpirte()
    {
        Lawnf.ChangeSprite(theHealth, Mathf.Max(1f, theMaxHealth), gameObject);
    }
    public virtual void GetCollider2Ds()
    {
        GetReboundCenter();
        if (theStatus != 1 && board != null)
        {
            foreach (var p in Lawnf.Get1x1Plants(Lawnf.GetColumnFromX(transform.position.x), theZombieRow))
                if (p != null) { p.TakeDamage(235); break; }
        }
    }
    public Vector2 GetReboundCenter(float range)
    {
        var col = GetComponent<Collider2D>();
        if (col != null)
        {
            Bounds b = col.bounds;
            return new Vector2(b.center.x + (this.GetExtraState().towards == 1 ? -range : range), b.center.y);
        }
        return transform.position;
    }

    public virtual void GetReboundCenter()
    {
        if (GameAPP.theGameStatus != 0) return;
        GetReboundCenter(1f);
    }
    public virtual void PlayEatSound2() { GameAPP.PlaySound(Random.Range(0, 3)); }
    public virtual void ReboundUpdate()
    {
        if (theSecondArmorHealth <= 0) return;
        Vector2 center = GetReboundCenter(1.2f);
        Collider2D[] cols = Physics2D.OverlapCircleAll(center, 1.1f);
        foreach (var c in cols)
        {
            if (c != null && c.TryGetComponent<Bullet>(out var b) && !b.isZombieBullet && b.theBulletRow == theZombieRow)
            {
                b.isZombieBullet = true;
                b.theMovingWay = 1;
                b.theBulletDamage = Mathf.Min(25, b.theBulletDamage);
            }
        }
    }

    protected void SpawnBossReinforcement()
    {
        if (CreateZombie.Instance != null && Board.Instance != null)
        {
            int row = Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            int[] pool = new int[] { 0, 2, 4, 24, 35 };
            int zid = pool[Random.Range(0, pool.Length)];
            if (GameAPP.zombiePrefab[zid] != null) CreateZombie.Instance.SetZombie(9, row, zid, 7.5f, false);
        }
    }

    protected void TriggerBossCrush()
    {
        if (Board.Instance != null && Board.Instance.plantArray != null)
        {
            int row = Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            var plist = new List<GameObject>(Board.Instance.plantArray);
            foreach (var pGo in plist)
            {
                if (pGo != null && pGo.TryGetComponent<Plant>(out var p) && p.thePlantRow == row && p.thePlantColumn >= 6)
                    p.TakeDamage(500);
            }
        }
        GameAPP.PlaySound(74);
    }

    protected override void SecondArmorBroken()
    {
        if (theSecondArmor != null && Lawnf.ValueBetween(theSecondArmorHealth, 0f, Mathf.Max(1f, theSecondArmorMaxHealth) * 0.5f))
            Lawnf.ChangeSprite(theSecondArmorHealth, Mathf.Max(1, theSecondArmorMaxHealth), theSecondArmor);
    }

    protected override void SecondArmorFall()
    {
        bounding = false;
        if (theSecondArmor != null)
        {
            foreach (Transform t in theSecondArmor.transform)
                if (t != null) t.gameObject.SetActive(false);
        }
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        ReboundUpdate();
    }
}

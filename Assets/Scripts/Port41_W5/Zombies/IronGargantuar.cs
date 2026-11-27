using System.Collections.Generic;
using UnityEngine;

public class IronGargantuar : Zombie
{
    protected float _portSmashCooldown;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        if (_portSmashCooldown > 0f) _portSmashCooldown -= Time.deltaTime;
    }

    public override void AddPoisonLevel()
    {
        RemoveBuff(4);
    }
    public override void Buttered(float time = 4f, bool sprite = true)
    {
        theButterCountDown = 0f;
    }
    public virtual void EatGarlic(Plant plant, float time = 1f, bool withSound = true)
    {
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
    }
    public virtual void Garliced(bool playSound = false, bool certainRow = false)
    {
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
    }
    public virtual void LoseIronHead()
    {
        if (GameAPP.theGameStatus != 0) return;
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null && sr.name.ToLowerInvariant().Contains("iron")) sr.enabled = false;
        }
    }
    public override void SetCold(float time) { }
    public override void SetFreeze(float time) { }
    public override void SetJalaed() { }
    public override void SetEmbered(bool ulti = false) { }
    public override void SetPoison(float time = 10f)
    {
        RemoveBuff(4);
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

    protected override void BodyTakeDamage(int theDamage)
    {
        base.BodyTakeDamage(theDamage);
        float maxHp = Mathf.Max(1f, theMaxHealth);
        if (Lawnf.ValueBetween(theHealth, 0f, maxHp * 0.67f))
        {
            for (int i = 0; i < Mathf.Min(transform.childCount, 2); i++)
            {
                var c = transform.GetChild(i);
                if (c != null && c.TryGetComponent<Renderer>(out var r) && c.name.Contains("arm"))
                    r.enabled = false;
            }
        }
        if (Lawnf.ValueBetween(theHealth, 0f, maxHp * 0.33f))
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                var c = transform.GetChild(i);
                if (c != null && c.name.Contains("outer"))
                    c.gameObject.SetActive(false);
            }
        }
    }

    public override void DestoryZombie()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        GameAPP.PlaySound(43, 0.5f, 1f);
        Destroy(gameObject);
    }

    protected override void DieEvent()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        GameAPP.PlaySound(43, 0.5f, 1f);
        Lawnf.ZombieExplode(transform.position, 2f, 300, false, false);
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.TryGetComponent<Plant>(out var p) && p.thePlantRow == theZombieRow)
        {
            p.FlashOnce();
            p.TakeDamage(Random.Range(80, 120));
        }
    }
}

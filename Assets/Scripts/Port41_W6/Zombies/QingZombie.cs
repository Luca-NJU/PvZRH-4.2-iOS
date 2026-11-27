using System.Collections.Generic;
using UnityEngine;

public class QingZombie : Zombie
{
    private ParticleSystem particle;

    public bool quickmove;

    protected override void Awake()
    {
        base.Awake();
        attributeCountDown = Random.Range(4.4f, 7.54f);
        if (Lawnf.TravelDebuff(1002)) attributeCountDown *= 0.25f;
        if (transform.childCount > 0 && transform.GetChild(0).childCount > 0)
        {
            particle = transform.GetChild(0).GetChild(0).GetComponent<ParticleSystem>();
        }
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public virtual void AttackPlants()
    {
        if (theStatus != 1 && board != null)
        {
            foreach (var p in Lawnf.Get1x1Plants(Lawnf.GetColumnFromX(transform.position.x), theZombieRow))
                if (p != null) { p.TakeDamage(14); break; }
        }
    }
    public virtual void AttributeEvent()
    {
        var a = anim; if (a != null) a.Play("quickMove");
    }
    public virtual void ChangeArmSpirte()
    {
        Lawnf.ChangeSprite(theHealth, Mathf.Max(1f, theMaxHealth), gameObject);
    }

    public virtual void QuickMoveOver()
    {
        if (theStatus == 1 || GameAPP.theGameStatus != 0) return;
        if (theHealth > 0f) theSpeed = Mathf.Max(0.35f, theSpeed);
    }
    public virtual void StartQuickMove()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        GameAPP.PlaySound(42, 0.3f, 1.6f);
        theOriginSpeed = Mathf.Max(theOriginSpeed, 2.5f);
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

    public virtual void QuickDamage(Collider2D collision)
    {
        if (collision == null || GameAPP.theGameStatus != 0 || theStatus == (int)ZombieStatus.Dying) return;
        if (collision.TryGetComponent<Plant>(out var plant))
        {
            if (!isMindControlled && plant.thePlantRow == theZombieRow && !plant.isPumpkin)
            {
                plant.FlashOnce();
                plant.TakeDamage(Mathf.Max(20, theAttackDamage));
            }
        }
        else if (collision.TryGetComponent<Zombie>(out var other) && other.isMindControlled != isMindControlled && other.theZombieRow == theZombieRow && other.theStatus != 1)
        {
            other.TakeDamage(0, Mathf.Max(20, theAttackDamage));
        }
    }

    protected override void Start()
    {
        base.Start();
        if (Lawnf.TravelDebuff(14)) theOriginSpeed *= 1.25f;
    }

    protected override void OnTriggerExit2D(Collider2D collision)
    {
        QuickDamage(collision);
        base.OnTriggerExit2D(collision);
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        QuickDamage(collision);
    }

    public override void DestoryZombie()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        CreateParticle.SetParticle(36, transform.position, theZombieRow);
        GameAPP.PlaySound(40, 0.5f, 1f);
        Destroy(gameObject);
    }
}

using System.Collections.Generic;
using UnityEngine;

public class UltimateLevatation : Zombie
{
    protected override void Awake()
    {
        base.Awake();
        theStatus = 10;
        attributeCountDown = 1.0f;
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public virtual void AttributeEvent()
    {
        foreach (var col in Physics2D.OverlapCircleAll(transform.position, 3f))
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && Lawnf.ThrowLandStatus(z))
                z.ModifyArmor(400f);
        }
    }
    public override bool CanAttack(IDamageable target) => false;

    protected override void OnTriggerStay2D(Collider2D collision) { }

    public virtual void CanAttack()
    {
        var a = anim; if (a != null) a.SetBool("isAttacking", false); // 4.1 non-biting guard
    }
    private bool CheckPlant(Plant plant)
    {
        if (plant == null) return false;
        return plant.thePlantRow == theZombieRow && !isMindControlled;
    }

    public virtual void CheckPlant()
    {
        foreach (var p in Lawnf.Get1x1Plants(Column, theZombieRow))
        {
            if (CheckPlant(p)) { p.TakeDamage(50); break; }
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

    protected override void BodyTakeDamage(int theDamage)
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        base.BodyTakeDamage(theDamage);
        Lawnf.ChangeSprite(theHealth, Mathf.Max(1f, theMaxHealth), gameObject);
    }

    public override void DestoryZombie()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        GameAPP.PlaySound(43, 0.5f, 1f);
        CreateParticle.SetParticle(34, transform.position, theZombieRow);
        Destroy(gameObject);
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        foreach (var col in Physics2D.OverlapCircleAll(transform.position, 2.5f))
        {
            if (col != null && col.TryGetComponent<Plant>(out var p)) p.TakeDamage(5);
        }
    }
}

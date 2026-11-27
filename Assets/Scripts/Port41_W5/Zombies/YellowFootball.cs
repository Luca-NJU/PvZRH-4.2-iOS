using System.Collections.Generic;
using UnityEngine;

public class YellowFootball : Zombie
{
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public virtual void CanAttack()
    {
        theAttackTarget = null;
        isAttacking = false;
        anim?.SetBool("isAttacking", false);
    }
    public override bool CanAttack(IDamageable target) => false;

    protected override void OnTriggerStay2D(Collider2D collision)
    {
        if (isAttacking || theAttackTarget != null) CanAttack();
    }

    public virtual void ChangeArmSpirte() { }

    protected override void ChangeArmSpirte(GameObject arm) { }

    protected override int FirstArmorTakeDamage(int damage)
    {
        if (damage < theFirstArmorHealth)
        {
            theFirstArmorHealth -= damage;
            FirstArmorBroken();
            return 0;
        }

        int overflow = damage - theFirstArmorHealth;
        Destroy(theFirstArmor);
        FirstArmorFall();
        theFirstArmorHealth = 0;
        theFirstArmorType = 0;
        theFirstArmor = null;
        return overflow;
    }

    protected override void FirstArmorFall()
    {
        AddBodyPartCollisionPlane(ZombieArmorCrackVisual.ShowFall(this));
    }

    public virtual void FirstArmorBroken()
    {
        ZombieArmorCrackVisual.Apply(theFirstArmor, theFirstArmorHealth, theFirstArmorMaxHealth);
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
}

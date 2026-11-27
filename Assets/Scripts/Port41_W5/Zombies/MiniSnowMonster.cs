using System.Collections.Generic;
using UnityEngine;

public class MiniSnowMonster : Zombie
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
        var a = anim; if (a != null) a.SetBool("isAttacking", false); // 4.1 non-biting guard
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

    public override bool CanAttack(IDamageable target) => false;

    public override void SetCold(float time) { }

    public override void SetFreeze(float time) { }

    public override void TakeDamage(int theDamageType, int theDamage)
    {
        if (Random.Range(0, 3) != 0)
            base.TakeDamage(theDamageType, theDamage);
    }

    protected override void BodyTakeDamage(int theDamage)
    {
        theHealth -= theDamage;
    }

    protected override void OnTriggerStay2D(Collider2D collision)
    {
        if (GameAPP.theGameStatus != 0 || theStatus == 1 || isMindControlled || theHealth <= 0f
            || collision == null || !collision.TryGetComponent<Plant>(out var plant)
            || plant.thePlantRow != theZombieRow || plant.isFly || TypeMgr.IsCaltrop(plant.thePlantType)
            || plant is Bamboo)
            return;

        GameAPP.PlaySound(7, 0.5f, 1f);
        plant.FlashOnce();
        int damage = (int)System.Math.Min(int.MaxValue, (double)theHealth);
        plant.TakeDamage(damage);
        Die();
    }
}

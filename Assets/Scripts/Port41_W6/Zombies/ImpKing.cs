using System.Collections.Generic;
using UnityEngine;

public class ImpKing : ImpZombie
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

    public virtual void AnimPop()
    {
        if (Board.Instance != null && Board.Instance.plantArray != null)
        {
            var plist = new List<GameObject>(Board.Instance.plantArray);
            foreach (var pGo in plist)
            {
                if (pGo != null && pGo.TryGetComponent<Plant>(out var p) && Vector2.Distance(p.transform.position, transform.position) <= 1.8f)
                    p.TakeDamage(300);
            }
        }
        GameAPP.PlaySound(40);
    }
    public virtual void BeSmall(float scale = 0.5f) { transform.localScale = Vector3.one * scale; }
    public override void Buttered(float time = 4f, bool sprite = true)
    {
        theButterCountDown = 0f;
    }
    public virtual void CanAttack()
    {
        var a = anim; if (a != null) a.SetBool("isAttacking", false); // 4.1 non-biting guard
    }

    public override void KnockBack(float distance = 1f, int reason = 0)
    {
        AdjustPosition();
    }
    public virtual void OverRangeDie()
    {
        if (CreateZombie.Instance != null && Board.Instance != null)
        {
            var go = CreateZombie.Instance.SpawnCombatZombie(theZombieRow, 234, transform.position.x, isMindControlled);
            if (go != null && go.TryGetComponent<Zombie>(out var z)) Board.Instance.SetHealthInTravel(z);
        }
        Die();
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

    public virtual long GetDamage(long theDamage, DamageType theDamageType, bool fix = false, MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        if (theHealth <= 0) return 0;
        if (fix) return theDamage;
        float mult = 1f;
        foreach (var lt in TypeMgr.LeaderZombies)
        {
            if (lt != (ZombieType)theZombieType && CheckExist(lt))
            {
                mult *= 0.8f;
            }
        }
        return (long)Mathf.Max(1f, theDamage * mult);
    }

    public override void TakeDamage(int theDamageType, int theDamage)
    {
        int scaled = (int)GetDamage(theDamage, (DamageType)theDamageType, false, (MixData.PlantType)(-1));
        base.TakeDamage(theDamageType, scaled);
    }

    public new void Land()
    {
        base.Land();
        ChangeStatus(0);
    }
}

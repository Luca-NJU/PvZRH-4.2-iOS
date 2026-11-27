using System.Collections.Generic;
using UnityEngine;

public class ObsidianImpZombie : Zombie
{
    protected override void Awake()
    {
        base.Awake();
        theStatus = 16;
        attributeCountDown = 1.0f;
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public virtual void AttributeEvent()
    {
        if (!Lawnf.TravelAdvanced(2005) || !isMindControlled) return;
        attributeCountDown = 1.0f;
        int selfCost = Mathf.Max(1, theMaxHealth / 20);
        if (theHealth > selfCost)
        {
            TakeDamage(0, selfCost);
        }
    }
    public virtual void BeSmall(float scale = 0.5f) { transform.localScale = Vector3.one * scale; }
    public virtual void CanAttack()
    {
        if (theStatus == 1 || board == null) return;
        if (anim != null && isAttacking) anim.SetBool("isAttacking", true);
    }
    public virtual void SetParticle()
    {
        CreateParticle.SetParticle(14, transform.position, Mathf.Clamp(theZombieRow, 0, 5));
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

    public override void PlayEatSound()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        if (Lawnf.TravelAdvanced(19) && board != null)
        new BoardAction(board).SetDoom(Column, theZombieRow, false, position: transform.position, damage: 900);
        base.PlayEatSound();
    }
}

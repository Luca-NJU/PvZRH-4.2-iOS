using System.Collections.Generic;
using UnityEngine;

public class CoachPaper : PaperZombie
{
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        ZombieUpdate();
    }

    public virtual void ChangeArmSpirte()
    {
        Lawnf.ChangeSprite(theHealth, Mathf.Max(1f, theMaxHealth), gameObject);
    }
    public virtual void ZombieUpdate()
    {
        if (GameAPP.theGameStatus != 0 || theStatus == 1 || isMindControlled)
        {
            return;
        }

        float push = theStatus == 6 ? -1.125f : -0.5f;
        foreach (var zombie in Lawnf.GetZombiesByRow(theZombieRow))
        {
            if (zombie is PolevaulterZombie polevaulter && polevaulter.theStatus == 3)
            {
                polevaulter.AddCoachPush(push);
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

    public new virtual void AngrySound()
    {
        base.AngrySound();
        if (theStatus == 1 || isMindControlled || CreateZombie.Instance == null || board == null)
        {
            return;
        }

        GameObject spawned = CreateZombie.Instance.SpawnCombatZombie(theZombieRow, 3, 9.9f, mindControlled: false);
        if (spawned != null && spawned.TryGetComponent<PolevaulterZombie>(out var polevaulter))
        {
            polevaulter.theOriginSpeed *= 2f;
        }
    }
}

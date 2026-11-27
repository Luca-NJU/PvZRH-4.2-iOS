using System.Collections.Generic;
using UnityEngine;

public class BucketPaper : PaperZombie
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

    public virtual void ChangeArmSpirte()
    {
        Lawnf.ChangeSprite(theHealth, Mathf.Max(1f, theMaxHealth), gameObject);
    }
    protected override void FirstArmorBroken()
    {
        if (theFirstArmor != null) Lawnf.ChangeSprite(theFirstArmorHealth, Mathf.Max(1, theFirstArmorMaxHealth), theFirstArmor);
    }
    public new void ReinforcePaper(float value)
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        foreach (var z in Lawnf.GetZombiesByRow(theZombieRow))
        if (z != null && z.theStatus != 1) z.ModifyArmor(value);
    }
    public virtual void ReinforcePaper()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        ReinforcePaper(400f);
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

    public virtual void AngrySound()
    {
        GameAPP.PlaySound(Random.Range(45, 47), 0.5f, 1f);
        ReinforcePaper(400f);
    }
}

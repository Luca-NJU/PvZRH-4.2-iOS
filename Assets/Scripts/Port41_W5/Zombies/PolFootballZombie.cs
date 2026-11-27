using System.Collections.Generic;
using UnityEngine;

public class PolFootballZombie : PolevaulterZombie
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

    public new virtual void FindAndReplaceArmUpperSprite(GameObject obj)
    {
        if (theStatus == (int)ZombieStatus.Default)
            base.FindAndReplaceArmUpperSprite(obj);
    }

    protected override void ChangeArmSpirte(GameObject arm)
    {
        FindAndReplaceArmUpperSprite(arm);
    }

    public virtual void FirstArmorBroken()
    {
        if (theFirstArmor == null) return;

        Transform helmet = theFirstArmor.transform;
        if (helmet.childCount != 2 || !theFirstArmor.TryGetComponent<SpriteRenderer>(out var intact))
        {
            Lawnf.ChangeSprite(theFirstArmorHealth, theFirstArmorMaxHealth, theFirstArmor);
            return;
        }

        CrackStatus stage = Lawnf.GetCrackStatus(theFirstArmorHealth, theFirstArmorMaxHealth);
        intact.enabled = stage == CrackStatus.Good;
        helmet.GetChild(0).gameObject.SetActive(stage == CrackStatus.Normal);
        helmet.GetChild(1).gameObject.SetActive(stage == CrackStatus.Bad);
    }

    protected override int FirstArmorTakeDamage(int damage)
    {
        if (damage < theFirstArmorHealth)
        {
            theFirstArmorHealth -= damage;
            FirstArmorBroken();
            return 0;
        }

        int remaining = damage - theFirstArmorHealth;
        FirstArmorFall();
        Destroy(theFirstArmor);
        theFirstArmorHealth = 0;
        theFirstArmorType = 0;
        theFirstArmor = null;
        return remaining;
    }

    public override void JumpOver()
    {
        base.JumpOver();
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

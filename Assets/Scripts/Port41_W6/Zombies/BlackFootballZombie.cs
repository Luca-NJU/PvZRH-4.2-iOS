using System.Collections.Generic;
using UnityEngine;

public class BlackFootballZombie : TallNutFootballZ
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

    public new virtual void AttackEffect(Plant plant) => base.AttackEffect(plant);

    protected override void FirstArmorBroken()
    {
        if (theFirstArmor == null || !theFirstArmor.TryGetComponent<SpriteRenderer>(out var helmet))
            return;

        int stage = theFirstArmorHealth < theFirstArmorMaxHealth / 3
            ? 2
            : theFirstArmorHealth < theFirstArmorMaxHealth * 2 / 3 ? 1 : 0;
        if (stage <= theFirstArmorBroken) return;

        theFirstArmorBroken = stage;
        Sprite cracked = GameAPP.spritePrefab[60 + stage];
        if (cracked != null) helmet.sprite = cracked;
    }

    public virtual void LoseHeadEvent()
    {
        // The PC override leaves head-loss handling to the inherited zombie lifecycle.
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

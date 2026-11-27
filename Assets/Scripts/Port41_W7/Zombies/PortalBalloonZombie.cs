using System.Collections.Generic;
using UnityEngine;

public class PortalBalloonZombie : IronBalloonZombie
{
    public bool fake;
    public PortalBalloonZombie fakeTarget;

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
    public virtual GameObject DropArmor()
    {
        if (theFirstArmor != null)
        {
            GameObject a = theFirstArmor;
            a.transform.SetParent(null);
            theFirstArmor = null;
            return a;
        }
        return null;
    }

    protected override void SetLandedArmor()
    {
        if (fake) return;
        theFirstArmorType = 3;
        theFirstArmorMaxHealth /= 3;
        theFirstArmorHealth = theFirstArmorMaxHealth;
    }

    protected override void FirstArmorBroken()
    {
        if (theFirstArmor != null) Lawnf.ChangeSprite(theFirstArmorHealth, Mathf.Max(1, theFirstArmorMaxHealth), theFirstArmor);
    }
    public virtual void OnFixedUpdate()
    {
        if (theStatus == 1 || GameAPP.theGameStatus != 0) return;
        if (theHealth > 0f) { theSpeed = Mathf.Max(0.35f, theSpeed); transform.position += Vector3.left * (theSpeed * Time.deltaTime); }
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

    protected override void Start()
    {
        base.Start();
        if (CreateZombie.Instance != null && Board.Instance != null && Random.Range(0, 2) == 0)
        {
            CreateZombie.Instance.SpawnCombatZombie(theZombieRow, 0, transform.position.x + 0.8f, isMindControlled);
        }
    }
}

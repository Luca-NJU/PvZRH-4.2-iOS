using System.Collections.Generic;
using UnityEngine;

public class SuperJackboxZombie : JackboxZombie
{
    protected float _portActionTimer = 2.5f;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        _portActionTimer -= Time.deltaTime;
        if (_portActionTimer <= 0f && transform.position.x < 5.5f && transform.position.x > -7f)
        {
            _portActionTimer = 99f;
            AnimPop();
        }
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
    public virtual void FirstArmorBroken()
    {
        if (theFirstArmor != null) Lawnf.ChangeSprite(theFirstArmorHealth, Mathf.Max(1, theFirstArmorMaxHealth), theFirstArmor);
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

    protected virtual void FirstArmorFall()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        if (theFirstArmor != null) Destroy(theFirstArmor);
    }

    public virtual void AnimExplode()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        Lawnf.ZombieExplode(transform.position, 3f, 1800, true, false);
        Die();
    }

    protected override void DieEvent()
    {
        base.DieEvent();
        Lawnf.ZombieExplode(transform.position, 2.5f, 900, true, false);
        if (CreateZombie.Instance != null && Board.Instance != null)
            CreateZombie.Instance.SpawnCombatZombie(theZombieRow, 24, transform.position.x, isMindControlled);
    }
}

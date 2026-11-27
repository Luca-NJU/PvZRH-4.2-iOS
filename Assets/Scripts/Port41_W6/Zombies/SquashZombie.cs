using System.Collections.Generic;
using UnityEngine;

public class SquashZombie : Zombie
{
    public Transform squashHead;
    public GameObject squashPrefab;

    private bool detached;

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
    public virtual void Progress1()
    {
        if (GameAPP.theGameStatus != 0) return;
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

    protected override void OnTriggerStay2D(Collider2D collision)
    {
        if (detached || GameAPP.theGameStatus != 0 || board == null || board != Board.Instance
            || theStatus == (int)ZombieStatus.Dying || beforeDying || theHealth <= 0f || isMindControlled
            || squashHead == null || squashPrefab == null || !squashPrefab.TryGetComponent<ZombieSquash>(out var prefab)
            || collision == null || !collision.TryGetComponent<Plant>(out var plant)
            || plant.board != board || plant.thePlantRow != theZombieRow || plant.thePlantHealth <= 0
            || TypeMgr.BigNut(plant.thePlantType))
            return;

        detached = true;
        anim?.CrossFade("idle", 0.1f);
        ZombieSquash head = Instantiate(prefab, squashHead.position, Quaternion.identity, board.transform);
        head.Initialize(this, plant.thePlantColumn, plant.thePlantRow);
        squashHead.gameObject.SetActive(false);
        theHealth = Mathf.Min(theHealth, theMaxHealth / 3f);
    }
}

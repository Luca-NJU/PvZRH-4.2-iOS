using System.Collections.Generic;
using UnityEngine;

public class UltimateChomperZombie : Zombie
{
    public UCZAnimEvent link;
    public Animator chomperAnim;

    protected override void Awake()
    {
        base.Awake();
        if (chomperAnim != null)
        {
            link = chomperAnim.GetComponent<UCZAnimEvent>();
            if (link != null) link.zombie = this;
        }
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public virtual void AnimBite()
    {
        foreach (var col in Lawnf.GetBoxCollidersFromOrigin(transform.position + Vector3.left * 0.6f, new Vector2(1.4f, 1.2f)))
        {
            if (col != null && col.TryGetComponent<Plant>(out var p) && p.thePlantRow == theZombieRow)
                p.TakeDamage(600);
        }
    }
    public virtual void AnimShoot()
    {
        if (CreateBullet.Instance != null && Board.Instance != null)
        {
            var bGo = CreateBullet.Instance.SetBullet(transform.position.x - 0.5f, transform.position.y + 0.4f, theZombieRow, 0, 0);
            if (bGo != null && bGo.TryGetComponent<Bullet>(out var b)) { b.isZombieBullet = true; b.theBulletDamage = Mathf.Max(20, theAttackDamage); }
        }
    }
    public virtual void AttackUpdate()
    {
        if (theStatus == 1 || GameAPP.theGameStatus != 0) return;
        if (theHealth > 0f) { theSpeed = Mathf.Max(0.35f, theSpeed); transform.position += Vector3.left * (theSpeed * Time.deltaTime); }
    }
    public override void KnockBack(float distance = 1f, int reason = 0)
    {
        AdjustPosition();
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

    protected virtual void MoveUpdate()
    {
        if (GameAPP.theGameStatus == 0 && theStatus != 1) AdjustPosition();
    }

    protected override void DieEvent()
    {
        GameAPP.PlaySound(43, 0.5f, 1f);
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, theZombieRow);
    }
}

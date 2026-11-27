using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class SuperHorse : Zombie
{
    public List<SortingGroup> attackEnergys;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public virtual void AnimDestoryHorse()
    {
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, theZombieRow);
    }
    public virtual void AnimFlagUp()
    {
        if (board != null && board.createZombie != null)
            board.createZombie.SpawnCombatZombie(theZombieRow, 69, transform.position.x, isMindControlled);
    }
    public virtual void AnimRevive()
    {
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(121, transform.position, theZombieRow);
        ScreenShake.TriggerShake(0.1f);
        GameAPP.PlaySound(40, 0.5f, 1f);
        Recover(theMaxHealth * 0.4f);
    }
    public virtual void AnimShoot()
    {
        if (CreateBullet.Instance != null && Board.Instance != null)
        {
            var bGo = CreateBullet.Instance.SetBullet(transform.position.x - 0.5f, transform.position.y + 0.4f, theZombieRow, 0, 0);
            if (bGo != null && bGo.TryGetComponent<Bullet>(out var b)) { b.isZombieBullet = true; b.theBulletDamage = Mathf.Max(20, theAttackDamage); }
        }
    }
    public virtual void AttributeEvent()
    {
        var a = anim; if (a != null) a.Play("shoot");
    }
    public override void KnockBack(float distance = 1f, int reason = 0)
    {
        AdjustPosition();
    }
    public virtual void ReviveZombie()
    {
        if (board != null && board.createZombie != null)
            board.createZombie.SpawnCombatZombie(theZombieRow, 225, transform.position.x, isMindControlled);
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
        AdjustPosition();
    }

    protected override void BodyTakeDamage(int theDamage)
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        base.BodyTakeDamage(theDamage);
        Lawnf.ChangeSprite(theHealth, Mathf.Max(1f, theMaxHealth), gameObject);
    }

    public override void DestoryZombie()
    {
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(120, transform.position, theZombieRow);
        GameAPP.PlaySound(142, 0.5f, 1f);
        Destroy(gameObject);
    }
}

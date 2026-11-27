using System.Collections.Generic;
using UnityEngine;

public class Driver_a : Zombie
{
    public GameObject smoke;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public override void SetCold(float time) { }
    public override void SetFreeze(float time) { }

    public override void Buttered(float time = 4f, bool sprite = true)
    {
        theButterCountDown = 0f;
    }
    public virtual void CanAttack()
    {
        var a = anim; if (a != null) a.SetBool("isAttacking", false); // 4.1 non-biting guard
    }

    public override bool CanAttack(IDamageable target) => false;

    protected override void OnTriggerStay2D(Collider2D collision)
    {
        if (board == null || GameAPP.theGameStatus != 0 || theStatus == 1 || beforeDying || collision == null) return;
        CrashEntity(collision);
    }

    protected override Plant CrashEntity(Collider2D collision, bool inWater = false, float knockBack = 1f)
    {
        return CrashLandVehicle(collision, knockBack, KillByCaltrop);
    }

    public virtual void DieAndExplode() { Lawnf.ZombieExplode(transform.position, 2.2f, 500, true, false); }
    public virtual void DieParticle()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        GameAPP.PlaySound(43, 0.5f, 1f);
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, theZombieRow);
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
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        base.Start();
        GameAPP.PlaySound(76, 1f, 1f);
    }

    protected override void BodyTakeDamage(int theDamage)
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        theHealth -= theDamage;
        Lawnf.ChangeSprite(theHealth, Mathf.Max(1f, theMaxHealth), gameObject);
        if (theHealth < theMaxHealth / 3f && smoke != null && !smoke.activeSelf)
        {
            smoke.SetActive(true);
            anim?.SetTrigger("shake");
        }
    }

    public virtual void KillByCaltrop()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        TakeDamage(0, Mathf.CeilToInt(theHealth) + 999);
        Die();
    }

    public override void Die(int reason = 0) => base.Die(reason == 1 ? 1 : 2);

    protected virtual ZombieType DismountedZombieType => ZombieType.JacksonZombie;

    protected override void DieEvent()
    {
        DieParticle();
        if (DeathReason == 1 || (DeathReason == 2 && IsOutsideBoardBounds()) ||
            isMindControlled || board == null || board.createZombie == null) return;

        float x = shadow != null ? shadow.transform.position.x : transform.position.x;
        board.createZombie.SpawnCombatZombie(theZombieRow, (int)DismountedZombieType, x, false);
    }
}

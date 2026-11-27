using System.Collections.Generic;
using UnityEngine;

public class SnowMonsterRider : Zombie
{
    [SerializeField] private List<Transform> changeSprites = new List<Transform>();

    protected override void Awake()
    {
        base.Awake();
        theStatus = (int)ZombieStatus.Raised;
    }

    public override void SetFreeze(float time) { }

    public virtual void CanAttack()
    {
        var a = anim; if (a != null) a.SetBool("isAttacking", false); // 4.1 non-biting guard
    }
    public virtual void CrashEntity()
    {
        if (theStatus == 1 || board == null) return;
        foreach (var p in Lawnf.Get1x1Plants(Lawnf.GetColumnFromX(transform.position.x), theZombieRow))
        {
            if (p != null) { p.TakeDamage(77); break; }
        }
    }
    public virtual void CrashPlant()
    {
        if (theStatus == 1 || board == null) return;
        foreach (var p in Lawnf.Get1x1Plants(Lawnf.GetColumnFromX(transform.position.x), theZombieRow))
        {
            if (p != null) { p.TakeDamage(235); break; }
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

    protected override void BodyTakeDamage(int theDamage)
    {
        theHealth -= theDamage;
        if (theStatus == (int)ZombieStatus.Raised && theHealth < theMaxHealth / 2)
        {
            ChangeStatus((int)ZombieStatus.Default);
            anim?.SetTrigger("jump");
        }

        foreach (Transform sprites in changeSprites)
        {
            if (sprites != null) Lawnf.ChangeSprite(theHealth, theMaxHealth, sprites.gameObject);
        }
    }

    protected override void DieEvent()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        GameAPP.PlaySound(43, 0.5f, 1f);
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, theZombieRow);
    }
}

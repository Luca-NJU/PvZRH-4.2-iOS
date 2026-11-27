using System.Collections.Generic;
using UnityEngine;

public class CherrySubmarine : Zombie
{
    public GameObject body1;
    public GameObject body2;

    protected override void OnTriggerStay2D(Collider2D collision)
    {
        if (GameAPP.theGameStatus != 0 || board == null || theStatus == 1 || isMindControlled || collision == null ||
            !collision.TryGetComponent<Plant>(out var plant) || TypeMgr.IsCaltrop(plant.thePlantType))
        {
            return;
        }

        CrashEntity(collision, inWater: true, knockBack: 0.3f);
    }

    public override bool CanAttack(IDamageable target)
    {
        return false;
    }

    public override void Die(int reason = 0)
    {
        base.Die(reason == 1 ? 1 : 2);
    }

    public override void SetKelped(float time = 4f, bool land = false)
    {
        base.SetKelped(time, land);
        if (attributeCount > 15) attributeCount = 15;
    }

    public virtual void SetKelped()
    {
        SetKelped(4f, false);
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
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        base.BodyTakeDamage(theDamage);
        Lawnf.ChangeSprite(theHealth, Mathf.Max(1f, theMaxHealth), gameObject);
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

using System.Collections.Generic;
using UnityEngine;

public class MoneyZombie : Zombie
{
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        var st = this.GetExtraState();
        st.existTime += Time.deltaTime;
        if (st.existTime > 15.0f) Die(2);
    }

    public virtual void CanAttack()
    {
        var a = anim; if (a != null) a.SetBool("isAttacking", false); // 4.1 non-biting guard
    }
    public override void EatGarlic(Plant plant, float time = 1f, bool withSound = true)
    {
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
    }
    public override void Garliced(bool playSound = false, bool certainRow = false)
    {
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
    }
    public override bool CanAttack(IDamageable target) => false;

    protected override void OnTriggerStay2D(Collider2D collision) { }

    public override void SetMindControl(bool mustControl = false) { }

    protected override void OnAnimatorMove()
    {
        if (anim != null && GameAPP.theGameStatus == 0 && !isStopped && !isFrozen)
        {
            Vector3 delta = anim.deltaPosition;
            if (Mathf.Abs(delta.x) > 0f)
                transform.position += new Vector3(delta.x, 0f, 0f);
        }
        MoveYUpdate();
    }
    public virtual void PositionUpdate()
    {
        if (theStatus == 1 || GameAPP.theGameStatus != 0) return;
        if (theHealth > 0f) { theSpeed = Mathf.Max(0.35f, theSpeed); transform.position += Vector3.left * (theSpeed * Time.deltaTime); }
    }
    public override void SetPoison(float time = 10f)
    {
        RemoveBuff(4);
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

    protected override void DieEvent()
    {
        CreateParticle.SetParticle(11, transform.position, theZombieRow);
        if (CreateItem.Instance != null)
        {
            for (int i = 0; i < 3; i++)
                CreateItem.Instance.SetCoin(0, 0, 36, 0, transform.position + new Vector3(Random.Range(-0.3f, 0.3f), 0f, 0f));
        }
        GameAPP.PlaySound(43, 0.5f, 1f);
    }
}

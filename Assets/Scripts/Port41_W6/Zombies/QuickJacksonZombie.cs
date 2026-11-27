using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class QuickJacksonZombie : ZombieJackson
{
    private ParticleSystem particle;
    private bool isMoonWalkFinish;

    public SortingGroup particleGroup;

    protected override void Awake()
    {
        base.Awake();
        if (transform.childCount > 0 && transform.GetChild(0).childCount > 0)
        {
            particle = transform.GetChild(0).GetChild(0).GetComponent<ParticleSystem>();
        }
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

    protected virtual ZombieType GetZombieType()
    {
        return Lawnf.TravelDebuff(1006) ? ZombieType.QuickJacksonZombie : (ZombieType)theZombieType;
    }
    protected override void OnAnimatorMove()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        if (GameAPP.theGameStatus == 0 && theStatus != 1 && !isStopped && !isFrozen)
        {
            float dir = isMindControlled ? 1f : -1f;
            transform.position += new Vector3(dir * theSpeed * Time.deltaTime * 0.5f, 0f, 0f);
        }
        MoveYUpdate();
    }
    public virtual void StopMoonWalk()
    {
        if (theStatus != 1 && GameAPP.theGameStatus == 0 && TryGetComponent<Rigidbody2D>(out var _rb)) _rb.velocity = new Vector2(-Mathf.Max(0.4f, theSpeed), 0f);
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

    public virtual long GetDamage(long theDamage, DamageType theDamageType, bool fix = false, MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        if (theHealth <= 0) return 0;
        if (!isMoonWalkFinish && !fix && theDamage > 0)
            return theDamage;
        return theDamage;
    }

    protected override void Start()
    {
        base.Start();
        AdjustPosition();
    }
}

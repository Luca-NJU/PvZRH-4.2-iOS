using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

public class UltimateEndoflameZombie : Zombie
{
    public GameObject zombieFertilize;
    public List<SpriteRenderer> z;
    public List<SpriteRenderer> p;
    public List<Transform> stems;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public virtual void AnimOpenFire()
    {
        if (theStatus == 1 || GameAPP.theGameStatus != 0) return;
        Lawnf.ZombieExplode(transform.position, 2.5f, Mathf.Max(60, theAttackDamage), false, false);
        CreateParticle.SetParticle((int)ParticleType.Fire, transform.position, Mathf.Clamp(theZombieRow, 0, 5));
    }
    public virtual void AnimOpenFire2()
    {
        ParticleManager.Instance?.SetParticle(159, transform.position + Vector3.up * 0.4f, Mathf.Clamp(theZombieRow, 0, 11));
        GameAPP.PlaySound(Random.Range(59, 61), 0.5f, 1f);
    }
    public virtual void AttributeEvent()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        GameAPP.PlaySound(66, 0.5f, 1f);
        ParticleManager.Instance?.SetParticle(159, transform.position, Mathf.Clamp(theZombieRow, 0, 11));
    }
    public override void Buttered(float time = 4f, bool sprite = true) { }

    public override void SetMindControl(bool mustControl = false) { }

    public override void SetFreeze(float time) { }

    public override void Charred() => TakeDamage((int)DamageType.Explode, 1800);
    public override bool CanAttack(IDamageable target) => false;

    public override void SetCold(float time) { }
    public override long GetDamage(long theDamage, DamageType theDamageType, bool fix = false, MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        long damage = base.GetDamage(theDamage, theDamageType, fix, fromType);
        return theDamageType == DamageType.MaxDamage ? System.Math.Min(damage, 5000L) : damage;
    }

    protected override int AdjustIncomingDamage(DamageType type, int damage) =>
        Lawnf.ToInt(GetDamage(damage, type));

    public virtual void GetDamage()
    {
        GetDamage(0, (DamageType)0, false, (MixData.PlantType)(-1));
    }

    private float GetKnockBack(float damage)
    {
        if (damage >= 300.0f) return Mathf.Min(10.0f, damage * 0.02f);
        return Mathf.Clamp(damage * 0.03f + 0.02f, 0.02f, 1.0f);
    }

    public virtual void GetKnockBack()
    {
        KnockBack(GetKnockBack(100f), 0);
    }

    public override void KnockBack(float distance = 1f, int reason = 0) { }
    public virtual void UpdateColor()
    {
        if (theStatus == 1 || GameAPP.theGameStatus != 0) return;
        if (theHealth > 0f) theSpeed = Mathf.Max(0.35f, theSpeed);
    }
    public virtual void ZombieUpdate()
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
        if (anim != null) anim.Play("walk");
    }

    public virtual void 花苞形态() => 渐变到植物();

    public virtual void 僵尸形态() => 渐变到僵尸();

    public virtual async Cysharp.Threading.Tasks.UniTaskVoid 渐变到植物()
    {
        var token = this.GetCancellationTokenOnDestroy();
        this.ChangeStatus(3);
        float t = 0f;
        while (t < 0.6f && !token.IsCancellationRequested)
        {
            t += Time.deltaTime;
            float a = Mathf.Clamp01(t / 0.6f);
            foreach (var sr in p) if (sr != null) sr.color = new Color(1f, 1f, 1f, a);
            foreach (var sr in z) if (sr != null) sr.color = new Color(1f, 1f, 1f, 1f - a);
            await Cysharp.Threading.Tasks.UniTask.Yield(Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
        }
    }

    public virtual async Cysharp.Threading.Tasks.UniTaskVoid 渐变到僵尸()
    {
        var token = this.GetCancellationTokenOnDestroy();
        this.ChangeStatus(0);
        float t = 0f;
        while (t < 0.6f && !token.IsCancellationRequested)
        {
            t += Time.deltaTime;
            float a = Mathf.Clamp01(t / 0.6f);
            foreach (var sr in z) if (sr != null) sr.color = new Color(1f, 1f, 1f, a);
            foreach (var sr in p) if (sr != null) sr.color = new Color(1f, 1f, 1f, 1f - a);
            await Cysharp.Threading.Tasks.UniTask.Yield(Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
        }
    }

    protected override void DieEvent()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        if (board != null && board.createPlant != null)
        board.createPlant.SetPlant(this.GetColumn(), theZombieRow, 254, isFreeSet: true);
        base.DieEvent();
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.TryGetComponent<Bullet>(out var b) && !b.isZombieBullet)
        {
            ApplyDamage(DamageType.Normal, b.Damage);
            ParticleManager.Instance?.SetParticle(33, b.transform.position, Mathf.Clamp(theZombieRow, 0, 11));
            GameAPP.PlaySound(Random.Range(59, 61), 0.5f, 1f);
            b.Die();
        }
    }
}

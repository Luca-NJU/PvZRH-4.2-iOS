using System.Collections.Generic;
using UnityEngine;

public class UltimateSwordZombie : Zombie
{
    public GameObject hammerPrefab;
    public GameObject glovePrefab;
    public GameObject shovelPrefab;
    public Transform center1;

    private float _skillTimer = 4f;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        _skillTimer -= Time.deltaTime;
        if (_skillTimer <= 0f)
        {
            _skillTimer = 5f;
            AttributeEvent();
        }
    }

    public override void AddPoisonLevel() { }

    public virtual void AnimHammer()
    {
        GameAPP.PlaySound(74, 0.5f, 1f);
        ScreenShake.TriggerShake(0.12f);
        foreach (var p in Lawnf.GetAllPlants(board))
        {
            if (p != null && Mathf.Abs(p.thePlantRow - theZombieRow) <= 1 && Vector2.Distance(p.transform.position, transform.position) <= 2.2f)
                p.TakeDamage(400);
        }
    }

    public virtual void AttributeEvent()
    {
        var a = anim; if (a != null) a.Play("skill");
        int pick = Random.Range(0, 3);
        if (pick == 0) UseHammer();
        else if (pick == 1) UseGlove();
        else UseShovel();
    }

    public override void Buttered(float time = 4f, bool sprite = true) { }

    public override void EatGarlic(Plant plant, float time = 1f, bool withSound = true) { }

    public virtual void Explode()
    {
        if (board == null) return;
        CreateParticle.SetParticle((int)ParticleType.Pow, transform.position, Mathf.Clamp(theZombieRow, 0, 5));
        GameAPP.PlaySound((int)SoundType.Sword);
        foreach (var p in Lawnf.GetAllPlants(board))
        {
            if (p != null && p.thePlantHealth > 0 && Vector2.Distance(p.transform.position, transform.position) <= 2.6f)
                p.TakeDamage(450);
        }
    }

    public virtual void Exploding()
    {
        Explode();
    }

    public override void Garliced(bool playSound = false, bool certainRow = false) { }

    public virtual void GetDamage()
    {
        if (theHealth <= 0) return;
        if (theHealth < theMaxHealth * 0.4f && anim != null) anim.SetTrigger("to2");
    }

    public override void ChangeRow(int targetRow) { }

    public override void KnockBack(float distance = 1f, int reason = 0) { }

    public override void RealKnockBack(float x) { }

    public override void SetMindControl(bool mustControl = false) { }

    public override void Charred() => TakeDamage((int)DamageType.Explode, 1800);

    public override long GetDamage(long theDamage, DamageType theDamageType, bool fix = false, MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        long damage = base.GetDamage(theDamage, theDamageType, fix, fromType);
        return theDamageType == DamageType.MaxDamage ? System.Math.Min(damage, 5000L) : damage;
    }

    protected override int AdjustIncomingDamage(DamageType type, int damage) =>
        Lawnf.ToInt(GetDamage(damage, type));

    public override void SetFreeze(float time) { }

    public override void SetPoison(float time = 10f) { }

    public virtual void UseGlove()
    {
        GameAPP.PlaySound(23);
        if (board == null) return;
        foreach (var z in Lawnf.GetZombiesByRow(theZombieRow))
        {
            if (z != null && z != this && z.theStatus != 1 && !z.isMindControlled)
            {
                z.transform.position += Vector3.left * 1.4f;
                break;
            }
        }
    }

    public virtual void UseHammer()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        Plant best = null;
        float bestDist = float.MaxValue;
        foreach (var p in Lawnf.GetAllPlants(board))
        {
            if (p == null || p.thePlantHealth <= 0 || p.thePlantRow != theZombieRow) continue;
            float d = Vector2.Distance(p.transform.position, transform.position);
            if (d < bestDist) { bestDist = d; best = p; }
        }
        if (best != null)
        {
            best.TakeDamage(600);
            CreateParticle.SetParticle((int)ParticleType.Pow, best.transform.position, Mathf.Clamp(theZombieRow, 0, 5));
        }
    }

    public virtual void UseShovel()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        Plant target = null;
        float bestScore = -1f;
        foreach (var p in Lawnf.GetAllPlants(board))
        {
            if (p == null || p.thePlantHealth <= 0) continue;
            float score = p.thePlantMaxHealth - Vector2.Distance(p.transform.position, transform.position) * 50f;
            if (score > bestScore) { bestScore = score; target = p; }
        }
        if (target != null)
        {
            GameAPP.PlaySound((int)SoundType.Shovel);
            target.TakeDamage(Mathf.Max(900, target.thePlantHealth / 2));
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

    protected override void Start()
    {
        base.Start();
        if (anim != null) anim.Play("walk");
        AdjustPosition();
    }

    protected override void DieEvent()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        Explode();
        Lawnf.SetDroppedCard(transform.position, 0);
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
}

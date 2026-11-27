using System.Collections.Generic;
using UnityEngine;

public class JacksonDriverBoss : Zombie
{
    [SerializeField] private List<Transform> changeSprites = new List<Transform>();

    protected override void Awake()
    {
        base.Awake();
        theMaxHealth = Mathf.Max(theMaxHealth, 40000);
        theHealth = theMaxHealth;
        attributeCountDown = 10f;
    }

    protected override void Start()
    {
        base.Start();
        GameAPP.PlaySound(69, 0.5f, 1f);
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        attributeCountDown -= Time.deltaTime;
        if (attributeCountDown <= 0f) AttributeEvent();
    }

    public virtual void AnimRv() => ReverseIfAtBoundary();
    public virtual void AnimSpawn() => AttributeEvent();

    public virtual void AttributeEvent()
    {
        if (theStatus != 1) attributeCountDown = 5f;
    }

    public override void AddPoisonLevel() { }
    public override void Buttered(float time = 4f, bool sprite = true) { }
    public override void SetMindControl(bool mustControl = false) { }
    public override void SetFreeze(float time) { }
    public override void KnockBack(float distance = 1f, int reason = 0) { }
    public override void Charred() => TakeDamage((int)DamageType.Carred, 1800);

    public override long GetDamage(long theDamage, DamageType theDamageType, bool fix = false, MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        long damage = base.GetDamage(theDamage, theDamageType, fix, fromType);
        return theDamageType == DamageType.MaxDamage ? System.Math.Min(damage, 5000L) : damage;
    }

    public override void TakeDamage(int theDamageType, int theDamage)
    {
        if (Lawnf.TravelDebuff(3005)) theDamage = Mathf.Max(1, theDamage / 2);
        base.TakeDamage(theDamageType, theDamage);
    }

    protected override int AdjustIncomingDamage(DamageType type, int damage) => Lawnf.ToInt(GetDamage(damage, type));
    public virtual void GetDamage() => GetDamage(0, (DamageType)0, false, (MixData.PlantType)(-1));
    public virtual void KnockBack() => KnockBack(1f, 0);

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        OnFixedUpdate();
    }

    public new virtual void OnFixedUpdate()
    {
        if (GameAPP.theGameStatus == 0 && theStatus != 1 && !IsAwaitingVisibleEntrance)
            ReverseIfAtBoundary();
    }

    private void ReverseIfAtBoundary()
    {
        if (board == null || theStatus == 1) return;
        if (Column <= 5)
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        else if (Position.x >= (board.SceneLayout?.Bounds.xMax ?? 8.2f))
            transform.rotation = Quaternion.identity;
    }

    public override void SetPoison(float time = 10f) => ApplyStatusDamage(theHealth, 1f);
    public virtual void SetPoison() => SetPoison(10f);
    public virtual void KillByCaltrop() => ApplyStatusDamage(theMaxHealth, 1f);
    public override void SetCold(float time) => ApplyStatusDamage(theHealth, 1f);
    public override void SetJalaed() => ApplyStatusDamage(theHealth, 4f);

    private void ApplyStatusDamage(float health, float percent)
    {
        if (theStatus == 1 || health <= 0f) return;
        TakeDamage((int)DamageType.Normal, Lawnf.ToInt(Lawnf.MultiplyPercent((long)health, percent)));
    }

    protected override void OnTriggerStay2D(Collider2D collision)
    {
        if (GameAPP.theGameStatus != 0 || theStatus == 1 || collision == null || IsAwaitingVisibleEntrance) return;
        if (collision.TryGetComponent<Plant>(out var plant) && plant.thePlantRow == theZombieRow && !plant.isFly)
        {
            Plant pumpkin = plant.thePlantType == 1048 ? plant.GetProtectingPumpkin() : null;
            if (pumpkin != null && pumpkin.thePlantType == 1464)
            {
                pumpkin.TakeDamage(36);
                transform.Translate(Vector3.right, Space.Self);
            }
            else
                plant.Crashed(this);
        }
        else if (collision.TryGetComponent<Zombie>(out var zombie) && zombie.theZombieRow == theZombieRow &&
            zombie.isMindControlled && zombie.theStatus != 1 && !TypeMgr.IsAirborneZombie(zombie))
            zombie.Die();
    }

    protected override void DieEvent()
    {
        GameAPP.PlaySound(43, 0.5f, 1f);
        ParticleManager.Instance?.SetParticle(36, transform.position + Vector3.up * 0.6f, theZombieRow);
    }

    protected override void BodyTakeDamage(int theDamage)
    {
        theHealth -= theDamage;
        UpdateDamageSprites();
    }
    private void UpdateDamageSprites()
    {
        if (changeSprites == null) return;
        foreach (var part in changeSprites)
            if (part != null) Lawnf.ChangeSprite(theHealth, theMaxHealth, part.gameObject);
    }
}

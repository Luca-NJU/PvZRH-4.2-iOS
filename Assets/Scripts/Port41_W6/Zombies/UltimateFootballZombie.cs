using System.Collections.Generic;
using UnityEngine;

public class UltimateFootballZombie : BlackFootballZombie
{
    private SpriteRenderer firstSpriteRenderer;

    protected override void Awake()
    {
        base.Awake();
        if (theFirstArmor != null)
            firstSpriteRenderer = theFirstArmor.GetComponent<SpriteRenderer>();
        attributeCountDown = 3.0f;
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public virtual void AttackEffect()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        if (CreateZombie.Instance != null && Board.Instance != null)
        CreateZombie.Instance.SpawnCombatZombie(theZombieRow, 204, transform.position.x - 0.5f, isMindControlled);
    }
    public virtual void AttributeEvent()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        if (Lawnf.TravelDebuff(3007))
        {
        foreach (var p in Lawnf.GetPlantsByRow(theZombieRow))
        if (p != null) p.TakeDamage(50);
        }
    }
    protected override void FirstArmorBroken()
    {
        if (theFirstArmor != null) Lawnf.ChangeSprite(theFirstArmorHealth, Mathf.Max(1, theFirstArmorMaxHealth), theFirstArmor);
    }

    public virtual void Instead()
    {
        if (theHealth > 0) theHealth = Mathf.Min(theMaxHealth, theHealth + 50f);
    }
    public override void SetMindControl(bool mustControl = false) { }

    public override void SetMindControl(int controlLevel) { }

    public override void KnockBack(float distance = 1f, int reason = 0) { }

    public override long GetDamage(long theDamage, DamageType theDamageType, bool fix = false,
        MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        long damage = base.GetDamage(theDamage, theDamageType, fix, fromType);
        return theDamageType == DamageType.MaxDamage ? System.Math.Min(damage, 5000L) : damage;
    }

    protected override int AdjustIncomingDamage(DamageType type, int damage)
    {
        return Lawnf.ToInt(GetDamage(damage, type));
    }

    public override void Charred()
    {
        TakeDamage((int)DamageType.Explode, 1800);
    }

    public virtual void AttackEffect(Plant plant)
    {
        if (plant != null) CreateParticle.SetParticle(11, plant.transform.position, plant.thePlantRow);
        if (CreateZombie.Instance != null && Board.Instance != null)
            CreateZombie.Instance.SpawnCombatZombie(theZombieRow, 204, transform.position.x - 0.5f, isMindControlled);
    }
}

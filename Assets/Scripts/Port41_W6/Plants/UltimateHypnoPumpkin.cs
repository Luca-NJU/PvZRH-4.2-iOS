using UnityEngine;

public class UltimateHypnoPumpkin : HypnoPumpkin
{
    public GameObject c1;
    public GameObject c2;

    private float pulseTimer;
    private Plant boostedHypno;
    private int Charge => this.GetAttributeCount() >= 100 && Lawnf.TravelUltimate(17) ? 3
        : this.GetAttributeCount() >= 50 ? 2 : 1;

    protected override void Start()
    {
        base.Start();
        pulseTimer = 15f;
        this.SetAttributeCountdown(1f);
        GetEnergy(0);
    }

    public override bool OnEat(Zombie eater)
    {
        if (eater == null || eater.isMindControlled) return false;
        eater.SetMindControl();
        return true;
    }

    protected override void OnUpdate()
    {
        pulseTimer -= Time.deltaTime;
        if (pulseTimer > 0f) return;
        int charge = Charge;
        pulseTimer = charge == 3 ? 6f : charge == 2 ? 10f : 15f;
        float bonus = .6f * charge;
        Hypnotize(thePlantColumn, thePlantRow, bonus, shadow.transform.position);
        foreach (var plant in MagnetSystem.GetPlants(this))
        {
            if (plant == null || plant.board != board || plant.thePlantType is not (911 or 922)) continue;
            Hypnotize(plant.thePlantColumn, plant.thePlantRow, bonus, plant.shadow.transform.position);
        }
    }

    private void Hypnotize(int column, int row, float bonus, Vector2 origin)
    {
        var hits = Physics2D.OverlapCircleAll(origin + Vector2.up * .5f, 2.25f, zombieLayer);
        foreach (var collider in hits)
        {
            if (!BulletHitFilter.TryResolveZombie(collider, out var target) || !SearchUniqueZombie(target)
                || !Lawnf.InPcLandStatus(target.theStatus)) continue;
            target.SetMindControl();
            if (!target.isMindControlled) continue;
            ParticleManager.Instance?.SetParticle(99, origin, row);
            foreach (var plant in Lawnf.Get1x1Plants(column, row))
                if (plant != null && plant.thePlantType != 924)
                    plant.ModifyTempDamage(PlantDamageAdder.UltimateHypnoPumpkin, bonus, 1f, false);
            break;
        }
    }

    public override void AttributeEvent()
    {
        this.SetAttributeCountdown(1f);
        if (m_zombie != null && m_zombie.isMindControlled && m_zombie.theStatus != 1)
        {
            float ratio = Lawnf.TravelUltimate(18) ? .05f : .1f;
            m_zombie.TakeSourcedDamage(DamageType.Shieldless, Mathf.Max(1, (int)((m_zombie.theMaxHealth + m_zombie.theFirstArmorMaxHealth) * ratio)),
                (MixData.PlantType)thePlantType);
            GetEnergy(4);
        }
        GetEnergy(Charge == 1 ? -1 : -2);

        Plant next = null;
        foreach (var plant in Lawnf.Get1x1Plants(thePlantColumn, thePlantRow))
            if (plant != null && plant.thePlantType == 924) { next = plant; break; }
        if (boostedHypno != null && boostedHypno != next)
            boostedHypno.ModifyDamage(PlantDamageAdder.UltimateHypnoPumpkin, 0f);
        boostedHypno = next;
        if (boostedHypno != null)
            boostedHypno.ModifyDamage(PlantDamageAdder.UltimateHypnoPumpkin, Charge * .6f);
    }

    public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
    {
        ClearBoost();
        base.OnMove(originalColumn, originalRow, newColumn, newRow);
    }

    public override void DieEventMustExecute(DieReason reason = DieReason.Default)
    {
        ClearBoost();
        if (reason == DieReason.ByShovel)
            Lawnf.SetDroppedCard(shadow.transform.position, 924);
        base.DieEventMustExecute(reason);
    }

    private void ClearBoost()
    {
        if (boostedHypno != null) boostedHypno.ModifyDamage(PlantDamageAdder.UltimateHypnoPumpkin, 0f);
        boostedHypno = null;
    }

    private void GetEnergy(int value)
    {
        this.SetAttributeCount(Mathf.Clamp(this.GetAttributeCount() + value, 0, 100));
        if (c1 != null) c1.SetActive(Charge >= 2);
        if (c2 != null) c2.SetActive(Charge >= 3);
    }
}

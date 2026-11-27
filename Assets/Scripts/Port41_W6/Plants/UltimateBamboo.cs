using System.Collections.Generic;
using UnityEngine;

public class UltimateBamboo : Bamboo
{
    public int storedDamage;

    protected override void Awake()
    {
        base.Awake();
        Transform sh = transform.Find("Shoot");
        if (sh == null) sh = transform.Find("shoot");
        if (sh == null && transform.Find("Shadow") == null)
        {
            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
        }
    }

    protected override void Start()
    {
        base.Start();
        EvolutionSnowSystem.RegisterSnowImmunePlant(this);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
    }

    public virtual void AttributeEvent()
    {
        Recover(Mathf.Max(20, thePlantMaxHealth / 20));
    }
    public virtual void Charge()
    {
        int delta = Mathf.Max(10, Mathf.RoundToInt(thePlantMaxHealth * 0.01f));
        storedDamage += delta;
        Recover(delta);
    }
    public override void CrashWithZombie()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }

    public virtual void InfluenceByIceShroom()
    {
        Recover(100);
        theFreezeCountDown = 0f;
    }

    public virtual void GetShield(float value)
    {
        if (Lawnf.TravelUltimate(12)) value *= 1.5f;
        ((Plant)this).GetShield(value);
    }

    protected virtual void TakeDamage()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }
}

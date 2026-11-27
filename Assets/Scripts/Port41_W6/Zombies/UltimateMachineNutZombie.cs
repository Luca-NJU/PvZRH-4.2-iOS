using System.Collections.Generic;
using UnityEngine;

public class UltimateMachineNutZombie : SuperMachineNutZombie
{
    private int level = 1;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public virtual void Instead() { }

    public override void SetMindControl(bool mustControl = false) { }

    public override void SetMindControl(int controlLevel) { }

    public override long GetDamage(long theDamage, DamageType theDamageType, bool fix = false,
        MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        long damage = base.GetDamage(theDamage, theDamageType, fix, fromType);
        return System.Math.Min(damage, level * 300L);
    }

    protected override int AdjustIncomingDamage(DamageType type, int damage)
    {
        return Lawnf.ToInt(GetDamage(damage, type));
    }

    public override void Charred()
    {
        TakeDamage((int)DamageType.Explode, 1800);
    }
}

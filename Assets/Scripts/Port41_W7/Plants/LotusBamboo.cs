using System.Collections.Generic;
using UnityEngine;

public class LotusBamboo : Bamboo
{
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
        Recover(50);
    }
    protected virtual void CrashWithZombie(Zombie zombie, float x)
    {
        int near = Lawnf.Get3x3Plants(thePlantColumn, thePlantRow).Count;
        float mult = 1.0f + near * 0.3f;
        if (zombie != null && zombie.theStatus != 1)
        {
            zombie.TakeDamage(0, Mathf.RoundToInt(Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 100) * mult));
        }
        base.CrashWithZombie();
    }

    public override void CrashWithZombie()
    {
        CrashWithZombie(FindNearestZombieInRange(3.0f), transform.position.x);
    }

}

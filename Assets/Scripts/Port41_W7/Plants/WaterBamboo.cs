using System.Collections.Generic;
using UnityEngine;

public class WaterBamboo : Bamboo
{
    public GameObject ice;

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

    protected virtual void CrashWithZombie(Zombie zombie, float x)
    {
        int attr = this.GetAttributeCount();
        if (attr <= 0 && zombie != null && zombie.HasBuff(2))
        {
            this.SetAttributeCount(Mathf.Max(0, attr - 1));
            zombie.SetFreeze(3.0f);
        }
        if (zombie != null && zombie.theStatus != 1)
            zombie.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 120));
        base.CrashWithZombie();
    }

    public override void CrashWithZombie()
    {
        CrashWithZombie(FindNearestZombieInRange(3.0f), transform.position.x);
    }

    public virtual void Grab()
    {
        var tz = Lawnf.GetNearestZombie(transform.position, -1, 3f);
        if (tz != null) tz.TakeDamage(0, 80);
    }
    public virtual void InfluenceByIceShroom()
    {
        Recover(100);
        theFreezeCountDown = 0f;
    }
    public virtual void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }
    public override void UpdateText()
    {
        base.UpdateText();
        if (ice != null) ice.SetActive(this.GetAttributeCount() > 0);
    }
}

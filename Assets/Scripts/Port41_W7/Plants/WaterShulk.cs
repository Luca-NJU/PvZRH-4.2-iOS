using System.Collections.Generic;
using UnityEngine;

public class WaterShulk : Shulkflower
{
    public SpriteRenderer leaf;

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
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
    }

    public override GameObject AnimShoot()
    {
        AttackEffect(Lawnf.GetZombiesByRow(thePlantRow));
        return gameObject;
    }

    public virtual void AttackEffect(List<Zombie> zombies)
    {
        if (zombies == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 90);
        foreach (var z in zombies)
        {
            if (z == null || z.theStatus == 1) continue;
            z.AddfreezeLevel(25);
            z.TakeDamage(0, dmg);
            int pId = Random.Range(0, 3) == 0 ? 32 : 24;
            if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(pId, z.transform.position, z.theZombieRow);
        }
    }
    public virtual void Grab()
    {
        var tz = Lawnf.GetNearestZombie(transform.position, -1, 3f);
        if (tz != null) tz.TakeDamage(0, 80);
    }
    public virtual void InfluenceByIceShroom()
    {
        Recover(100);
        AttackEffect(Lawnf.GetZombiesByRow(thePlantRow));
    }
    public virtual void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }
    public override void UpdateText()
    {
        base.UpdateText();
        bool active = this.GetAttributeCount() > 0;
        if (leaf != null)
        {
            leaf.enabled = active;
            if (leaf.transform.childCount > 0)
                leaf.transform.GetChild(0).gameObject.SetActive(active);
        }
    }
}

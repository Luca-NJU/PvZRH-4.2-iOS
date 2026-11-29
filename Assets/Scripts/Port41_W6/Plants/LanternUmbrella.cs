using System.Collections.Generic;
using UnityEngine;

public class LanternUmbrella : CornUmbrella
{
    private float recoverEnergyTimer;

    public int maxEnergy;

    protected float _portAuraTimer;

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
        if (attributeCountdown <= 0f) attributeCountdown = 5f;
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        if (_portAuraTimer > 0f) _portAuraTimer -= Time.deltaTime;
        if (_portAuraTimer <= 0f)
        {
            _portAuraTimer = 0.5f;
            EvolutionFogSystem.RegisterLightPlant(this, 1);
        }
    }

    public override void DieEventMustExecute(DieReason reason = DieReason.Default)
    {
        EventManager.RemoveOwner(this);
        EvolutionFogSystem.UnregisterLightPlant(this);
        if (board != null)
            AoeDamage.SmallBomb(transform.position, 2.0f, LayerMask.GetMask("Zombie"), thePlantRow, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300), thePlantType);
    }
    public virtual void GetDamage()
    {
        UseEnergy(1);
    }
    protected override void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }
    public override void OnCreate(int theColumn, int theRow)
    {
        if (board != null) board.EnsureGridSystem();
    }
    public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
    {
        if (board != null) board.EnsureGridSystem();
    }
    public virtual void RecoverEnergyUpdate()
    {
        if (GameAPP.theGameStatus != 0) return;
        recoverEnergyTimer -= Time.deltaTime;
        if (recoverEnergyTimer <= 0f)
        {
            recoverEnergyTimer = 5.0f;
            int cap = maxEnergy > 0 ? maxEnergy : 10;
            this.SetAttributeCount(Mathf.Min(cap, this.GetAttributeCount() + 1));
        }
    }

    public void UseEnergy(int cost)
    {
        int energy = Mathf.Max(0, this.GetAttributeCount() - cost);
        this.SetAttributeCount(energy);
        recoverEnergyTimer = 5.0f;
        if (maxEnergy > 0 && energy > maxEnergy) this.SetAttributeCount(maxEnergy);
        FlashOnce();
    }
}

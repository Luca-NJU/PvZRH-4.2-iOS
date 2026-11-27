using System.Collections.Generic;
using UnityEngine;

public class UltimatePlantern : Plantern
{
    public GameObject laserPrefab;
    public SpriteRenderer ultimateLight;

    private const float PulseInterval = 3f;
    private readonly List<BoardGrid> litTiles = new List<BoardGrid>();
    private readonly HashSet<Zombie> pulseTargets = new HashSet<Zombie>();
    private BoardGrid lightCenter;
    private bool deathStarted;
    private bool deathEffectStarted;

    protected override void Update()
    {
        base.Update();
        if (deathStarted || board == null) return;

        RefreshLight();
        if (GameAPP.theGameStatus == 0 && this.IsPlantActive() && attributeCountdown <= 0f)
            AttributeEvent();
    }

    public void AttributeEvent()
    {
        if (board == null) return;
        attributeCountdown = PulseInterval;

        Vector2 origin = (shadow != null ? shadow.transform.position : transform.position) + Vector3.up * 0.5f;
        int damage = attackDamage * (Mathf.Max(0, this.GetLightLevel()) + 1);
        if (Lawnf.TravelUltimate(11)) damage *= 3;

        pulseTargets.Clear();
        foreach (var hit in Physics2D.OverlapCircleAll(origin, 3.2f, zombieLayer != 0 ? zombieLayer : ~0))
        {
            if (hit == null || !hit.TryGetComponent(out Zombie target) || target.board != board ||
                !Lawnf.InLandStatus(target) || target.IsAwaitingVisibleEntrance ||
                target.theStatus == (int)ZombieStatus.Miner_digging ||
                Mathf.Abs(target.theZombieRow - thePlantRow) > 1 || !pulseTargets.Add(target))
                continue;

            target.AddfreezeLevel(30);
            target.SetCold(5f);
            target.TakeSourcedDamage(DamageType.MaxDamage, damage, (MixData.PlantType)thePlantType);
        }

        if (pulseTargets.Count == 0) return;
        pulseTargets.Clear();
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        ParticleManager.Instance?.SetParticle((int)ParticleType.IceBallExplode, origin, thePlantRow);
    }

    public override void Die(int reason = 0)
    {
        if (deathStarted) return;
        deathStarted = true;
        RemoveLight();
        if (reason != (int)DieReason.ByMix) DieEvent();
        base.Die(reason);
    }

    public virtual void DieEvent()
    {
        if (board == null || deathEffectStarted) return;
        deathEffectStarted = true;
        Vector3 origin = shadow != null ? shadow.transform.position : transform.position;
        board.boardAction.CreateFreeze(origin + Vector3.up * 0.5f);
        board.TempAddLightLevel(10f, Lawnf.TravelUltimate(10) ? 30 : 10);
    }

    public void Shrink()
    {
        if (GameAPP.theGameStatus != 0) return;
        if (anim != null) anim.SetTrigger("shrink");
        AttributeEvent();
        GameAPP.PlaySound((int)SoundType.LightFill);
    }
    public virtual void OnSuperCharge()
    {
        if (ultimateLight != null)
            ultimateLight.enabled = this.GetAttributeCount() > 10000;
    }

    public void ResetLightLevel1()
    {
        if (ultimateLight != null) ultimateLight.color = new Color(1f, 0.95f, 0.7f, 0.75f);
    }

    public void ResetLightLevel2()
    {
        if (ultimateLight != null) ultimateLight.color = new Color(1f, 1f, 0.85f, 1f);
    }

    public void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }

    protected override void Awake()
    {
        base.Awake();
        if (thePlantMaxHealth <= 0) thePlantMaxHealth = 300;
        if (thePlantHealth <= 0) thePlantHealth = thePlantMaxHealth;
    }

    protected override void Start()
    {
        base.Start();
        attributeCountdown = PulseInterval;
        if (lanternLight != null) lanternLight.SetActive(true);
        RefreshLight();
    }

    private void OnDisable() => RemoveLight();

    private void RefreshLight()
    {
        GridSystem grid = board != null ? board.gridSystem ?? board.EnsureGridSystem() : null;
        BoardGrid center = grid?.GetGrid(thePlantColumn, thePlantRow);
        if (center == lightCenter) return;

        RemoveLight();
        if (center == null) return;
        lightCenter = center;
        for (int column = thePlantColumn - 1; column <= thePlantColumn + 1; column++)
        {
            for (int row = thePlantRow - 1; row <= thePlantRow + 1; row++)
            {
                BoardGrid tile = grid.GetGrid(column, row);
                if (tile == null) continue;
                tile.lightLevel++;
                litTiles.Add(tile);
            }
        }
    }

    private void RemoveLight()
    {
        foreach (var tile in litTiles)
            tile.lightLevel--;
        litTiles.Clear();
        lightCenter = null;
    }
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Pot : Plant
{
    public bool carry;
    public bool lowerPot;

    private float _spawnGrace = 0.5f;
    private static readonly ConditionalWeakTable<Plant, Pot> IntervalOwners =
        new ConditionalWeakTable<Plant, Pot>();
    private readonly Dictionary<Plant, (float original, float applied)> _buffedPlants =
        new Dictionary<Plant, (float original, float applied)>();
    private readonly List<Plant> _leavingPlants = new List<Plant>();

    protected override void Awake()
    {
        base.Awake();
        isPot = true;
        isShort = true;
        _spawnGrace = 0.5f;
    }

    public override void TryBeDisable(float duration = 5f, bool force = false)
    {
        if (GameAPP.theGameStatus != 0 && !force) return;
        attributeCountdown = Mathf.Max(attributeCountdown, Mathf.Max(0.5f, duration));
    }

    public override void TakeDamage(int damage)
    {
        if (_spawnGrace > 0f)
        {
            return;
        }
        base.TakeDamage(damage);
    }

    public override void Crashed()
    {
        if (_spawnGrace > 0f)
        {
            return;
        }
        base.Crashed();
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (_spawnGrace > 0f)
        {
            _spawnGrace = Mathf.Max(0f, _spawnGrace - Time.fixedDeltaTime);
        }
        if (thePlantType != 1112 || board == null || board.plantArray == null || thePlantHealth <= 0)
        {
            ResetCabbagePotInterval();
            return;
        }

        foreach (Plant plant in _buffedPlants.Keys)
            if (!IsSupportedOccupant(plant))
                _leavingPlants.Add(plant);
        foreach (Plant plant in _leavingPlants)
            ResetCabbagePotInterval(plant);
        _leavingPlants.Clear();

        foreach (GameObject entry in board.plantArray)
        {
            if (entry == null || !entry.TryGetComponent<Plant>(out var plant) || !IsSupportedOccupant(plant)
                || _buffedPlants.ContainsKey(plant))
                continue;

            if (IntervalOwners.TryGetValue(plant, out var previous))
                previous.ResetCabbagePotInterval(plant);

            float original = plant.thePlantAttackInterval;
            float applied = Mathf.Max(0.4f, original * 0.67f);
            IntervalOwners.Add(plant, this);
            _buffedPlants.Add(plant, (original, applied));
            plant.thePlantAttackInterval = applied;
        }
    }

    private bool IsSupportedOccupant(Plant plant)
    {
        return plant != null && plant.board == board && plant.thePlantHealth > 0
            && !plant.isPot && !plant.isPumpkin
            && plant.thePlantColumn == thePlantColumn && plant.thePlantRow == thePlantRow
            && (plant is Cabbage || plant is Cornpult || plant is Melonpult);
    }

    public void ResetCabbagePotInterval(Plant plant = null)
    {
        if (!ReferenceEquals(plant, null))
        {
            RestoreInterval(plant);
            _buffedPlants.Remove(plant);
            return;
        }

        foreach (Plant occupant in _buffedPlants.Keys)
            RestoreInterval(occupant);
        _buffedPlants.Clear();
    }

    private void RestoreInterval(Plant plant)
    {
        if (!_buffedPlants.TryGetValue(plant, out var change)) return;
        IntervalOwners.Remove(plant);
        // Preserve interval writes made by another effect while the plant occupied this pot.
        if (plant != null && plant.thePlantAttackInterval == change.applied)
            plant.thePlantAttackInterval = change.original;
    }

    private void OnDisable()
    {
        ResetCabbagePotInterval();
    }

    public override void Die(int reason = 0)
    {
        ResetCabbagePotInterval();
        base.Die(reason);
    }

    public virtual void UniqueEffect(int theColumn, int theRow)
    {
        var grid = Board.Instance?.EnsureGridSystem()?.GetGrid(theColumn, theRow);
        if (grid != null && Lawnf.TravelAdvanced(33))
        {
            var here = Lawnf.Get1x1Plants(theColumn, theRow);
            if (here != null)
            {
                foreach (var p in here)
                    if (p != null && p != this) p.GetShield(50f);
            }
        }
    }

    public virtual void OnCreate(int theColumn, int theRow)
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        UniqueEffect(theColumn, theRow);
    }

    public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        ResetCabbagePotInterval();
        UniqueEffect(newColumn, newRow);
    }

    public virtual void DieEventMustExecute()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        ResetCabbagePotInterval();
    }
}

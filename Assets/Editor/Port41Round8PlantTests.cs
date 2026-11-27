using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using static Port41EngineeringTests;

public static class Port41Round8PlantTests
{
    public static IEnumerator RunLive()
    {
        using var world = new Port41Round8BattleFixture();
        var legion = world.Place(4000, 2, 0) as Leigon;
        var snowBird = world.Place(4001, 2, 1) as Plant_snowBird;
        var furnace = world.Place(5004, 2, 4) as UltimateFurnace;
        var dragonPot = world.Place(5005, 7, 3) as DragonPot;
        Require(legion != null && snowBird != null && furnace != null && dragonPot != null,
            "E12 flagship plant IDs must create their authored scripts.");

        var blackElephant = world.Spawn(254, 0, 4f) as BlackElephantZombie;
        var elephant = world.Spawn(336, 1, 4f) as ElephantZombie_a;
        var trident = world.Spawn(339, 4, 5f) as UltimateFootballDrownBoss;
        Require(blackElephant != null && elephant != null && trident != null,
            "E12 battle targets must be actual elite and boss units.");
        Require(furnace.isFly && world.Board.roadType[furnace.thePlantRow] == 1
            && dragonPot.isPot && dragonPot.isShort,
            "E12 the furnace must retain its flying layer over water and DragonPot its pot layer.");
        // The normal coordinator applies manifest stats on the first player frame.
        yield return null;
        yield return null;

        furnace.thePlantHealth = furnace.thePlantMaxHealth - 150;
        int furnaceDamagedHealth = furnace.thePlantHealth;
        bool furnaceSpawnedRecovery = false;
        var lanes = new[]
        {
            new Encounter(legion, blackElephant, 0, 50),
            new Encounter(snowBird, elephant, 1, 200)
        };
        float deadline = Time.realtimeSinceStartup + 8f;
        while (Time.realtimeSinceStartup < deadline
            && (lanes.Any(lane => !lane.WasFired || !lane.TookDamage)
                || !furnaceSpawnedRecovery
                || furnace.thePlantHealth < furnaceDamagedHealth + 100))
        {
            yield return null;
            foreach (var lane in lanes)
                lane.Observe(world.Board);
            furnaceSpawnedRecovery |= world.Board.bulletArray.Any(bullet => bullet != null && !bullet.isZombieBullet
                && bullet.theBulletRow == furnace.thePlantRow && bullet.theBulletType == 137);
        }

        foreach (var lane in lanes)
        {
            Require(lane.WasFired && lane.TookDamage,
                $"E12 plant {lane.Plant.thePlantType} versus {lane.Target.theZombieType}: "
                + $"projectile={lane.WasFired}, health={lane.Target.theHealth:F0}, initial={lane.InitialHealth:F0}.");
        }
        Require(furnaceSpawnedRecovery && furnace.thePlantHealth >= furnaceDamagedHealth + 100,
            $"E12 UltimateFurnace 5004 must lob recovery bullet 137 and heal 3x3 allies: "
            + $"projectile={furnaceSpawnedRecovery}, before={furnaceDamagedHealth}, after={furnace.thePlantHealth}.");
        foreach (var plant in new Plant[] { legion, snowBird, furnace, dragonPot })
        {
            Require(plant.shadow != null && plant.TryGetComponent<Animator>(out var animator) && animator.isInitialized
                && animator.runtimeAnimatorController != null
                && animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0f
                && plant.GetComponentsInChildren<SpriteRenderer>().Any(renderer => renderer.enabled && renderer.sprite != null),
                $"E12 plant {plant.thePlantType} must retain an active animation, a visible sprite and a shadow after combat.");
        }

        // Drive the known boss crush entry point for the pot in the outer columns.
        var dragonObject = dragonPot.gameObject;
        int dragonSlot = Array.IndexOf(world.Board.plantArray, dragonObject);
        int dragonHealth = dragonPot.thePlantHealth;
        UseRandomLane(dragonPot.thePlantRow, world.Board.roadNum, trident.AnimRv);
        Require(dragonPot.thePlantHealth == dragonHealth - 500,
            $"E12 DragonPot must take the boss's 500 damage after its spawn grace. "
            + $"before={dragonHealth}, after={dragonPot.thePlantHealth}.");
        float deathDeadline = Time.realtimeSinceStartup + 1f;
        while (dragonObject != null && Time.realtimeSinceStartup < deathDeadline)
            yield return null;
        Require(dragonSlot >= 0 && dragonObject == null && ReferenceEquals(world.Board.plantArray[dragonSlot], null),
            $"E12 the defeated pot must leave the live board. Slot={dragonSlot}, destroyed={dragonObject == null}.");

        Debug.Log("[E12 PLANTS LIVE PASS] Legions, snow birds and flying furnaces fired against live elite/boss targets; "
            + "DragonPot kept its rig and layer, received a boss hit and retired from the board.");
    }

    private static void UseRandomLane(int row, int roadCount, Action action)
    {
        UnityEngine.Random.State previous = UnityEngine.Random.state;
        try
        {
            for (int seed = 0; seed < 128; seed++)
            {
                UnityEngine.Random.InitState(seed);
                UnityEngine.Random.State candidate = UnityEngine.Random.state;
                if (UnityEngine.Random.Range(0, roadCount) != row)
                    continue;
                UnityEngine.Random.state = candidate;
                action();
                return;
            }
            throw new InvalidOperationException($"E12 could not arrange a deterministic boss hit for row {row}.");
        }
        finally
        {
            UnityEngine.Random.state = previous;
        }
    }

    private sealed class Encounter
    {
        private readonly int bulletType;
        private readonly int damage;
        public readonly Plant Plant;
        public readonly Zombie Target;
        public readonly float InitialHealth;
        public bool WasFired { get; private set; }
        public bool TookDamage { get; private set; }

        public Encounter(Plant plant, Zombie target, int bulletType, int damage)
        {
            Plant = plant;
            Target = target;
            InitialHealth = target.theHealth;
            this.bulletType = bulletType;
            this.damage = damage;
        }

        public void Observe(Board board)
        {
            WasFired |= board.bulletArray.Any(bullet => bullet != null && !bullet.isZombieBullet
                && bullet.theBulletRow == Plant.thePlantRow && bullet.theBulletType == bulletType
                && bullet.theBulletDamage == damage);
            TookDamage |= Target != null && Target.theHealth < InitialHealth;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

public class SuperKirov : KirovAirship
{
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public override void BombUpdate()
    {
        ThrowLoadedBomb();
    }

    protected void SpawnBossReinforcement()
    {
        if (CreateZombie.Instance != null && Board.Instance != null)
        {
            int row = Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            int[] pool = new int[] { 0, 2, 4, 24, 35 };
            int zid = pool[Random.Range(0, pool.Length)];
            if (GameAPP.zombiePrefab[zid] != null) CreateZombie.Instance.SetZombie(9, row, zid, 7.5f, false);
        }
    }

    protected void TriggerBossCrush()
    {
        if (Board.Instance != null && Board.Instance.plantArray != null)
        {
            int row = Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            var plist = new List<GameObject>(Board.Instance.plantArray);
            foreach (var pGo in plist)
            {
                if (pGo != null && pGo.TryGetComponent<Plant>(out var p) && p.thePlantRow == row && p.thePlantColumn >= 6)
                    p.TakeDamage(500);
            }
        }
        GameAPP.PlaySound(74);
    }

    public override void CreateBomb()
    {
        if (CreateZombie.Instance == null || board == null || shadow == null) return;

        var spawned = CreateZombie.Instance.SpawnCombatZombie(theZombieRow,
            (int)ZombieType.SuperBombThrower, Position.x, isMindControlled);
        if (!isMindControlled && spawned != null && spawned.TryGetComponent<Zombie>(out var bombThrower)
            && Lawnf.TravelDebuff(7))
            Lawnf.SetZombieHealth(bombThrower, 50f);
    }
}

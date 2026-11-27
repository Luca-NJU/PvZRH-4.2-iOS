using System.Collections.Generic;
using UnityEngine;

public class DiamondRandomZombie : RandomZombie
{
    public bool leader;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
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

    protected override GameObject SetRandomZombie(Vector3 pos)
    {
        if (CreateZombie.Instance == null || Board.Instance == null) return null;
        int row = theZombieRow;
        bool inWater = Board.Instance.GetBoxType(Column, row) == BoxType.Water;
        var candidates = new List<int>();
        foreach (int i in GameAPP.zombiePrefab.GetRegisteredIds())
        {
            if (GameAPP.zombiePrefab[i] == null) continue;
            var zt = (ZombieType)i;
            if (TypeMgr.BannedInRandomZombies(zt)) continue;
            if (TypeConfiguration.HasZombieCategory(i, ZombieCategory.UselessHypnoZombie)) continue;
            if (inWater != TypeMgr.WaterZombie(zt)) continue;
            if (TypeMgr.UltiZombie_level(zt) || TypeMgr.IsLeaderZombie(i)) candidates.Add(i);
        }
        int chosen = candidates.Count > 0 ? candidates[Random.Range(0, candidates.Count)] : 17;
        GameObject zGo = isMindControlled
            ? CreateZombie.Instance.SetZombieWithMindControl(0, row, chosen, pos.x, false)
            : CreateZombie.Instance.SetZombie(0, row, chosen, pos.x, false);
        if (zGo != null && zGo.TryGetComponent<Zombie>(out var z)) RandomEvent(z);
        return zGo;
    }
}

using System.Collections.Generic;
using UnityEngine;

public class SuperPolevaulter : PolevaulterZombie
{
    protected override void Awake()
    {
        base.Awake();
    }

    private float charge;
    private float chargeSpeedMultiplier = 1f;

    protected override void Update()
    {
        base.Update();
        if (theStatus == (int)ZombieStatus.Dying || chargeSpeedMultiplier == 1f) return;
        theSpeed *= chargeSpeedMultiplier;
        UnitVisualEffectBridge.GetOrAdd(gameObject).SetPlaybackSpeed(theSpeed);
    }

    protected override void JumpFail()
    {
        if (charge < 0.8f) base.JumpFail();
    }

    public override void JumpOver()
    {
        base.JumpOver();
        chargeSpeedMultiplier = 1f;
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

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (GameAPP.theGameStatus != 0 || theStatus != (int)ZombieStatus.Pol_run || theSpeed == 0f)
            return;

        charge = Mathf.Min(1f, charge + 0.1f * Time.fixedDeltaTime);
        chargeSpeedMultiplier = 1f + charge;
    }
}

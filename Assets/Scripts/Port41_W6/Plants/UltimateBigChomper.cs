using System.Collections.Generic;
using UnityEngine;

public class UltimateBigChomper : BigChomper
{
    private bool add;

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
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        float bonus = Mathf.Min(1.0f, Mathf.Max(0, this.GetLightLevel()) * 0.3f);
        this.GetExtraState().attributeSpeed = 1.0f + bonus;
    }

    public override void Chomp(Zombie zombie)
    {
        base.Chomp(zombie);
        if (!add && Lawnf.TravelUltimate(10) && CreatePlant.Instance != null)
        {
            CreatePlant.Instance.AdjustLightLevel(thePlantColumn, thePlantRow, 1, 2);
            add = true;
        }
    }

    public override void Chomp()
    {
        Chomp(Lawnf.GetNearestZombie(transform.position, thePlantRow, 2.5f));
    }

    public virtual void OnMove()
    {
        if (board != null) board.EnsureGridSystem();
    }
    public override void SwallowEvent()
    {
        base.SwallowEvent();
        float r = Lawnf.TravelAdvanced(0x2EE9) ? 4f : 3f;
        foreach (var col in Physics2D.OverlapCircleAll(transform.position, r))
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && z.theStatus != 1 && !z.isMindControlled)
            {
                if (!TypeMgr.IsDriverZombie((ZombieType)z.theZombieType) && !TypeMgr.IsBossZombie(z.theZombieType))
                {
                    z.TakeDamage(11, 2400);
                    Recover(150);
                }
            }
        }
    }
}

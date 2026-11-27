using System.Collections.Generic;
using UnityEngine;

public class UltimateGargantuar : SuperGargantuar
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

    public override void SetImps()
    {
        if (CreateZombie.Instance == null || Board.Instance == null) return;
        int impCount = Lawnf.TravelAdvanced(0x2EF9) ? 3 : 2;
        for (int i = 0; i < impCount; i++)
        {
            int r = Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            int zType = Lawnf.TravelAdvanced(19) && Random.Range(0, 4) == 0 ? 44 : 213;
            Vector3 p = transform.position + new Vector3(Random.Range(-1f, 0.5f), 0f, 0f);
            if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, p, r);
            GameObject go = isMindControlled
                ? CreateZombie.Instance.SetZombieWithMindControl(0, r, zType, p.x, false)
                : CreateZombie.Instance.SetZombie(0, r, zType, p.x, false);
            if (go != null && go.TryGetComponent<Zombie>(out var iz))
            {
                Board.Instance.SetHealthInTravel(iz);
                Lawnf.SetZombieHealth(iz, 1.5f);
            }
        }
    }

    protected override void Start()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        base.Start();
        foreach (var z in Lawnf.GetAllZombies(board))
        {
        if (z != null && z != this && z.theStatus != 1) z.ModifyArmor(500f);
        }
    }

    public virtual Zombie AnimThrow()
    {
        if (this == null) return default;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        SetImps();
        return null;
    }

    protected override void DieEvent()
    {
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && z.theStatus != 1) z.ModifyArmor(300f);
        }
        if (!isMindControlled && CreateZombie.Instance != null && Board.Instance != null)
            CreateZombie.Instance.SpawnCombatZombie(theZombieRow, 44, transform.position.x, mindControlled: false);
    }

    public virtual void AnimCrash()
    {
        foreach (var c in Physics2D.OverlapCircleAll(transform.position, 2.2f))
        {
            if (c != null && c.TryGetComponent<Zombie>(out var z) && Lawnf.InLandStatus(z) && isMindControlled)
                z.TakeDamage(0, 1200);
        }
        TriggerBossCrush();
    }
}

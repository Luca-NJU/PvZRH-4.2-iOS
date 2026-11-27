using UnityEngine;

public class MagnetBlover : Magnetshroom
{
    private float _lifeTimer = 10f;
    private float _tickTimer = 1f;

    protected override void Start()
    {
        base.Start();
        attrackRange = 12f;
        rangeRow = 6f;
        attrackMaxTime = 1f;
        Blover.BlowAllAirborne();
        if (anim != null) anim.SetTrigger("blow");
    }

    public void AnimBlow()
    {
        Blover.BlowAllAirborne();
    }

    public void DelayDie()
    {
        Die();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0) return;
        _lifeTimer -= Time.deltaTime;
        if (_lifeTimer <= 0f)
        {
            Die();
        }
    }

    protected virtual void BlowZombie()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        foreach (var z in Lawnf.GetAllZombies(board))
        {
        if (z != null && !z.isMindControlled && z.theStatus != 1)
        z.KnockBack(0.6f, 0);
        }
    }

    protected virtual void ConsumeIron()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }

    protected override void MoveIronItem()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }

    protected override void SearchZombieWithIron()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }
}

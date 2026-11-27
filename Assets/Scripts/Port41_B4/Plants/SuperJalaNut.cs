using UnityEngine;

public class SuperJalaNut : WallNut
{
    protected override void Awake()
    {
        base.Awake();
        isNut = true;
    }

    protected override void ReplaceSprite()
    {
        if (transform.childCount < 3) return;
        base.ReplaceSprite();
    }

    public override void TakeDamage(int damage)
    {
        int capped = Mathf.Min(damage, 50);
        if (board != null && board.theSun >= 25 && thePlantHealth < thePlantMaxHealth)
        {
            board.theSun -= 25;
            Recover(300);
        }
        base.TakeDamage(capped);
    }

    public void AttributeEvent()
    {
        if (board != null) board.CreateFireLine(thePlantRow);
    }

    protected virtual void SummonAndRecover()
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

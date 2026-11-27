using UnityEngine;

public class LadderZombie : DoorZombie
{
    protected Plant ladderTarget;

    protected override void Awake()
    {
        base.Awake();
        if (theSecondArmorMaxHealth <= 0)
        {
            theSecondArmorMaxHealth = 720;
            theSecondArmorHealth = 720;
        }
        theSecondArmorType = 2;
        theStatus = (int)ZombieStatus.WithLadder;
    }

    protected override void GetHand()
    {
    }

    public virtual void AnimSetLadder()
    {
        InstallLadder(out _);
    }

    protected GridLadder InstallLadder(out Plant target)
    {
        target = ladderTarget;
        ladderTarget = null;
        if (theStatus != (int)ZombieStatus.WithLadder)
            return null;
        if (target == null || target.thePlantHealth <= 0 || board == null || board.HasClimbingLadder(target))
        {
            anim?.SetTrigger("back");
            return null;
        }

        GridItem item = GridItem.SetGridItem(target.thePlantColumn, target.thePlantRow, GridItemType.Ladder);
        if (item == null)
        {
            anim?.SetTrigger("back");
            return null;
        }
        RemoveCarriedLadder("ladderOver");
        return item as GridLadder;
    }

    public void LoseLadder()
    {
        RemoveCarriedLadder("loseLadder");
    }

    private void RemoveCarriedLadder(string trigger)
    {
        ladderTarget = null;
        if (theStatus == (int)ZombieStatus.WithLadder)
            theStatus = (int)ZombieStatus.Default;
        if (theSecondArmor != null)
            Destroy(theSecondArmor);
        theSecondArmor = null;
        theSecondArmorHealth = 0;
        theSecondArmorType = 0;
        anim?.SetTrigger(trigger);
    }

    protected override void ChangeArmSpirte(GameObject arm)
    {
        if (arm != null && arm.TryGetComponent<Renderer>(out var renderer))
            renderer.enabled = false;
    }

    protected override void SecondArmorBroken()
    {
        if (theSecondArmor == null || theSecondArmorHealth >= theSecondArmorMaxHealth * 2 / 3)
            return;
        if (theSecondArmor.TryGetComponent<Renderer>(out var renderer))
            renderer.enabled = false;
        Transform armor = theSecondArmor.transform;
        bool heavilyDamaged = theSecondArmorHealth < theSecondArmorMaxHealth / 3;
        if (armor.childCount > 0)
            armor.GetChild(0).gameObject.SetActive(!heavilyDamaged);
        if (armor.childCount > 1)
            armor.GetChild(1).gameObject.SetActive(heavilyDamaged);
    }

    protected override void SecondArmorFall()
    {
        LoseLadder();
    }

    protected override void OnTriggerStay2D(Collider2D collision)
    {
        if (collision != null && !TryStartLadderPlacement(collision) && ladderTarget == null)
            base.OnTriggerStay2D(collision);
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null)
            return;
        TryStartLadderPlacement(collision);
        base.OnTriggerEnter2D(collision);
    }

    private bool TryStartLadderPlacement(Collider2D collision)
    {
        if (GameAPP.theGameStatus != 0 || theStatus != (int)ZombieStatus.WithLadder || isMindControlled || beforeDying
            || board == null || !collision.TryGetComponent<Plant>(out var plant) || plant.thePlantRow != theZombieRow
            || plant.thePlantHealth <= 0 || !TypeMgr.IsNut(plant.thePlantType) || TypeMgr.BigNut(plant.thePlantType)
            || board.HasClimbingLadder(plant))
            return false;
        if (ladderTarget == null)
        {
            ladderTarget = plant;
            anim?.SetTrigger("ladder");
        }
        return true;
    }
}

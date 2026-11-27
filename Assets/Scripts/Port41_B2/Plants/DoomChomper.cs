using System.Collections;
using UnityEngine;

public class DoomChomper : Chomper
{
    public Transform shoot;
    public Transform shoot2;

    protected override void Awake()
    {
        base.Awake();
        swallowMaxCountDown = 60f;
    }

    public override void BiteEvent()
    {
        bool chomped = false;
        if (zombie != null && zombie.TryGetComponent<Zombie>(out var target))
        {
            if (target is Gargantuar || TypeConfiguration.HasZombieCategory(target.theZombieType, ZombieCategory.IsGargantuar))
                target.TakeSourcedDamage(DamageType.Shieldless, 40, (MixData.PlantType)thePlantType);
            else if (target.theStatus != 1 && target.theStatus != 2 && target.theStatus != 3 &&
                     !target.isMindControlled && target.theHealth > 0)
            {
                var multiplier = this.GetMaLiangDamageMultiplier();
                if (multiplier >= 1f) target.Die(2);
                else target.TakeDamage((int)DamageType.Explode, Mathf.RoundToInt(target.theMaxHealth * multiplier));
                attributeCountdown = swallowMaxCountDown;
                canToChew = true;
                chomped = true;
            }
        }
        zombie = null;
        if (!chomped) anim?.SetTrigger("back");
        GameAPP.PlaySound(49, 0.5f, 1f);

        if (board == null) return;
        if (chomped)
        {
            if (board.boardTag.rogueShooting)
                StartCoroutine(Explode());
            else if (thePlantColumn + 1 < board.columnNum)
                board.boardAction.SetDoom(thePlantColumn + 1, thePlantRow, true,
                    damage: attackDamage, fromType: thePlantType);
        }
        if (Lawnf.TravelAdvanced(12004))
            StartCoroutine(Explode());
    }

    private IEnumerator Explode()
    {
        int offset = 0;
        int count = this.GetAttributeCount() + 1;
        for (int i = 0; i < count && board != null; i++)
        {
            if (thePlantColumn + offset >= board.columnNum)
                offset = thePlantColumn + 1 < board.columnNum ? 1 : 0;
            board.boardAction.SetDoom(thePlantColumn + offset, thePlantRow, false,
                damage: attackDamage, fromType: thePlantType);
            offset++;
            yield return new WaitForSeconds(0.2f);
        }
    }
}

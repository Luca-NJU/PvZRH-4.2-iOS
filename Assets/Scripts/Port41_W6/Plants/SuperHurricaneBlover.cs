using System.Linq;
using UnityEngine;

public class SuperHurricaneBlover : HurricaneBlover
{
    protected override void Awake()
    {
        base.Awake();
        SetAttributeCountdown(10f);
    }

    public override void AttributeEvent()
    {
        if (board == null || board.createPlant == null) return;
        if (board.createPlant.SetPlant(thePlantColumn + 1, thePlantRow, (int)MixData.PlantType.Blover) == null)
            Blow();
        SetAttributeCountdown(Lawnf.TravelAdvanced(43) ? 3f : 10f);
    }

    protected override GameObject SearchZombie() => Candidates().FirstOrDefault()?.gameObject;

    private System.Collections.Generic.IEnumerable<Zombie> Candidates() =>
        Lawnf.GetAllZombies(board).Where(z => SearchUniqueZombie(z)
            && Mathf.Abs(z.theZombieRow - thePlantRow) <= 1 && z.Position.x >= shadow.transform.position.x)
            .OrderBy(z => z.Position.x).Take(15);

    public override void BlowUpdate()
    {
        foreach (Zombie target in Candidates())
        {
            float push = target.theStatus == (int)ZombieStatus.Flying || target.HasBuff(EffectType.Launch) ? 2f : 1f;
            if (TypeMgr.IsGargantuar(target.theZombieType) || TypeMgr.IsDriverZombie(target.theZombieType)
                || TypeMgr.IsAirShipZombie((ZombieType)target.theZombieType)) push *= .33f;
            target.KnockBack(push * Time.fixedDeltaTime, 1);
        }
    }
}

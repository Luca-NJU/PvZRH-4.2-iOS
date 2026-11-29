using UnityEngine;

public class UltimateTallNut : TallNutFootball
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
        if (Lawnf.TravelAdvanced(3000) && damage > 0)
        {
            var allies = GetUltimateTallNuts();
            if (allies.Count > 1) damage = Mathf.Max(1, damage / allies.Count);
        }
        FlashOnce();
        base.TakeDamage(damage);
    }

    public override void AttributeEvent()
    {
        Recover(500);
    }

    public override void Crashed()
    {
        if (TravelRoguePlant.HasCrushProtection(this) || Lawnf.TravelAdvanced(0x2EF8)) return;
        base.Crashed();
    }

    public System.Collections.Generic.List<Plant> GetUltimateTallNuts()
    {
        var list = new System.Collections.Generic.List<Plant>();
        if (board != null && board.plantArray != null)
        {
            foreach (var go in board.plantArray)
                if (go != null && go.TryGetComponent<UltimateTallNut>(out var utn)) list.Add(utn);
        }
        return list;
    }
}

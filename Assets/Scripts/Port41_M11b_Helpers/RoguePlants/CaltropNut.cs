using UnityEngine;

public class CaltropNut : WallNut
{
    public virtual void Crashed(int level = 0, int soundID = 0, Zombie zombie = null)
    {
        if (this.TryProtectByCaltropPumpkin(zombie))
        {
            FlashOnce();
            return;
        }
        if (level > 1 && TryGetComponent<Collider2D>(out _))
        {
            base.Crashed();
            return;
        }
        GameAPP.PlaySound(soundID > 0 ? soundID : 28);
        FlashOnce();
    }

    protected override int GetDamage(int damage)
    {
        int reduced = Mathf.Max(1, Mathf.RoundToInt(damage * 0.5f));
        foreach (var p in Lawnf.Get1x1Plants(thePlantColumn, thePlantRow))
        {
            if (p != null && p != this && p.isCaltrop)
                reduced = Mathf.Max(1, reduced / 2);
        }
        return base.GetDamage(reduced);
    }
}

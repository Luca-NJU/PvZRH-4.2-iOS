using UnityEngine;

public class Melonpult : Cabbage
{
    public override GameObject AnimShoot()
    {
        GameObject shot = base.AnimShoot();
        if (thePlantType != (int)MixData.PlantType.Melonpult || shot == null
            || !shot.TryGetComponent<Bullet_melon>(out var melon))
            return shot;

        var plot = board?.gridSystem?.GetGrid(thePlantColumn, thePlantRow);
        bool hasMelonPot = false;
        if (plot != null)
        {
            foreach (var plant in plot.plants)
            {
                if (plant == null || plant.thePlantType != (int)MixData.PlantType.MelonPot) continue;
                hasMelonPot = true;
                break;
            }
        }
        melon.MelonPotAtLaunch = hasMelonPot;
        return shot;
    }

    protected override int GetBulletType()
    {
        return 59;
    }
}

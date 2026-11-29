using System.Collections.Generic;
using UnityEngine;

public class MagnetPumpkin : Pumpkin
{
    protected override void Start()
    {
        base.Start();
        attributeCountdown = 6f;
    }

    public override void AttributeEvent()
    {
        if (board == null || !this.IsPlantActive() || GameAPP.theGameStatus != 0)
        {
            return;
        }
        attributeCountdown = 6f;
        int links = 1;
        if (board.plantArray != null)
        {
            foreach (GameObject pGo in board.plantArray)
            {
                if (pGo != null && pGo.TryGetComponent<Plant>(out var p) && (p.thePlantType == 25 || p.thePlantType == 1092))
                {
                    links++;
                }
            }
        }
        int dmg = 20 * Mathf.Max(1, links);
        var cells = board.boxType;
        if (cells != null && thePlantColumn >= 0 && thePlantColumn < cells.GetLength(0)
            && thePlantRow >= 0 && thePlantRow < cells.GetLength(1) && cells[thePlantColumn, thePlantRow] == 1)
        {
            dmg *= 2;
        }

        var hit = new HashSet<Zombie>();
        foreach (var contact in Physics2D.OverlapCircleAll(transform.position, 4.5f, zombieLayer))
        {
            if (BulletHitFilter.TryResolveZombie(contact, out var z) && BulletHitFilter.CanHitGroundZombie(z)
                && board.zombieArray != null && board.zombieArray.Contains(z.gameObject)
                && (z.theFirstArmorType == 2 || z.theSecondArmorType == 2) && hit.Add(z))
            {
                z.TakeDamage(0, dmg);
            }
        }
    }
}

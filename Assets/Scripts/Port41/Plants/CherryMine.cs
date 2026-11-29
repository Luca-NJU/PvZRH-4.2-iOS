using UnityEngine;

public class CherryMine : ContactMine
{
    protected override void ExplodeOnContact()
    {
        Vector3 origin = shadow.transform.position;
        AoeDamage.SmallBombPotato(origin, 1f, zombieLayer, thePlantRow,
            this.ScaleMaLiangDamage(1800), thePlantType);
        ParticleManager.Instance?.SetParticle(ParticleType.PotaoExplode, origin);
        GameAPP.PlaySound(47);
        ScreenShake.TriggerShake(.15f);

        for (int column = Mathf.Max(0, thePlantColumn - 1); column <= Mathf.Min(board.columnNum - 1, thePlantColumn + 1); column++)
        for (int row = Mathf.Max(0, thePlantRow - 1); row <= Mathf.Min(board.roadNum - 1, thePlantRow + 1); row++)
        {
            var seed = board.createPlant.SetPlant(column, row, (int)MixData.PlantType.PotatoMine, isFreeSet: true);
            if (seed != null && seed.TryGetComponent(out PotatoMine mine))
                mine.SetAttributeCountdown(1f);
        }
    }
}

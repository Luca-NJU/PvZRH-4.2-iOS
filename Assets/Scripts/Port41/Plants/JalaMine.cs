using UnityEngine;

public class JalaMine : ContactMine
{
    protected override void ExplodeOnContact()
    {
        if (board == null) return;
        Vector3 position = shadow != null ? shadow.transform.position : transform.position;
        AoeDamage.SmallBombPotato(position, 1f, zombieLayer, thePlantRow, 1800, thePlantType);
        ParticleManager.Instance?.SetParticle(ParticleType.PotaoExplode, position, board.VisualRow(thePlantRow));
        GameAPP.PlaySound(47, .5f);
        ScreenShake.TriggerShake(.15f);
        int columns = board.SceneLayout?.Columns ?? board.boxType.GetLength(0);
        int remaining = 7;
        for (int distance = 1; distance < columns && remaining > 0; distance++)
        {
            foreach (int column in new[] { thePlantColumn + distance, thePlantColumn - distance })
            {
                if (remaining == 0 || column < 0 || column >= columns) continue;
                var unit = board.createPlant.SetPlant(column, thePlantRow, 4, isFreeSet: true);
                if (unit == null || !unit.TryGetComponent<PotatoMine>(out var mine)) continue;
                mine.attributeCountdown = 5f;
                remaining--;
            }
        }
    }
}

using UnityEngine;

public class LanternPumpkin : Pumpkin
{
    private const float HealInterval = 15f;
    private float healTimer = HealInterval;
    private GridSystem lightGrid;
    private BoardGrid lightCenter;
    private Vector2Int lightCell;

    protected override void Start()
    {
        base.Start();
        RefreshBoardLight();
    }

    public void AttributeEvent()
    {
        healTimer = HealInterval;
        int light = this.GetLightLevel();
        if (light > 1) Recover(150 * (light - 1));
    }

    protected override void PlantUpdate()
    {
        base.PlantUpdate();
        if (thePlantHealth <= 0) return;
        RefreshBoardLight();
        if (GameAPP.theGameStatus != 0) return;

        healTimer -= Time.deltaTime * this.GetAttributeSpeed();
        if (healTimer <= 0f) AttributeEvent();
    }

    public override void Die(int reason = 0)
    {
        RemoveBoardLight();
        base.Die(reason);
    }

    private void OnDisable() => RemoveBoardLight();

    private void RefreshBoardLight()
    {
        GridSystem grid = board != null ? board.gridSystem ?? board.EnsureGridSystem() : null;
        var cell = new Vector2Int(thePlantColumn, thePlantRow);
        BoardGrid center = grid?.GetGrid(cell.x, cell.y);
        if (center == lightCenter) return;

        RemoveBoardLight();
        if (center == null) return;
        lightGrid = grid;
        lightCenter = center;
        lightCell = cell;
        AdjustLight(1);
    }

    private void RemoveBoardLight()
    {
        if (lightCenter != null && lightGrid.GetGrid(lightCell.x, lightCell.y) == lightCenter)
            AdjustLight(-1);
        lightGrid = null;
        lightCenter = null;
    }

    private void AdjustLight(int delta)
    {
        for (int column = lightCell.x - 1; column <= lightCell.x + 1; column++)
            for (int row = lightCell.y - 1; row <= lightCell.y + 1; row++)
            {
                BoardGrid cell = lightGrid.GetGrid(column, row);
                if (cell != null) cell.lightLevel += delta;
            }
    }
}

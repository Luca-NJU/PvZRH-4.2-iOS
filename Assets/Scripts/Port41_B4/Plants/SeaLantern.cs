using UnityEngine;

public class SeaLantern : Plantern
{
    private bool isGrowen;
    private float growTimer = 30f;
    private GridSystem lightGrid;
    private BoardGrid lightCenter;
    private Vector2Int lightCell;
    private int lightRadius;

    protected override void Start()
    {
        base.Start();
        GameAPP.PlaySound(SoundType.Pattern);
        RefreshLight();
    }

    protected override void Update()
    {
        base.Update();
        if (thePlantHealth <= 0) return;

        RefreshLight();
        if (isGrowen || GameAPP.theGameStatus != 0 || !this.IsPlantActive()) return;
        growTimer -= Time.deltaTime;
        if (growTimer <= 0f) AttributeEvent();
    }

    public void AttributeEvent() { Grow(); }

    public void Grow()
    {
        if (!isGrowen)
        {
            isGrowen = true;
            if (anim != null) anim.SetTrigger("grow");
            GameAPP.PlaySound(SoundType.PlantGrow);
            RefreshLight();
        }
    }

    public override void Die(int reason = 0)
    {
        DieEventMustExecute();
        base.Die(reason);
    }

    protected override void DieEventMustExecute()
    {
        ReleaseLight();
        EventManager.RemoveOwner(this);
    }

    private void OnDisable()
    {
        ReleaseLight();
    }

    private void RefreshLight()
    {
        GridSystem grid = board != null ? board.gridSystem ?? board.EnsureGridSystem() : null;
        var cell = new Vector2Int(thePlantColumn, thePlantRow);
        BoardGrid center = grid?.GetGrid(cell.x, cell.y);
        int radius = isGrowen ? 2 : 1;
        if (center == lightCenter && radius == lightRadius) return;

        ReleaseLight();
        if (center == null) return;

        lightGrid = grid;
        lightCenter = center;
        lightCell = cell;
        lightRadius = radius;
        AdjustLight(1);
    }

    private void ReleaseLight()
    {
        if (lightCenter != null && lightGrid.GetGrid(lightCell.x, lightCell.y) == lightCenter)
            AdjustLight(-1);
        lightGrid = null;
        lightCenter = null;
        lightRadius = 0;
    }

    private void AdjustLight(int delta)
    {
        for (int column = lightCell.x - lightRadius; column <= lightCell.x + lightRadius; column++)
        {
            for (int row = lightCell.y - lightRadius; row <= lightCell.y + lightRadius; row++)
            {
                BoardGrid cell = lightGrid.GetGrid(column, row);
                if (cell != null) cell.lightLevel += delta;
            }
        }
    }
}

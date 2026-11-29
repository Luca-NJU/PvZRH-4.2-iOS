using UnityEngine;

public class BloverPumpkin : Pumpkin
{
    protected override void Start()
    {
        base.Start();
        attributeCountdown = 30f;
    }

    public override void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        attributeCountdown = 30f;
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        foreach (var plant in Lawnf.GetAllPlants(board))
        {
            if (plant != null && plant.thePlantHealth < plant.thePlantMaxHealth
                && Mathf.Abs(plant.thePlantColumn - thePlantColumn) <= 1
                && Mathf.Abs(plant.thePlantRow - thePlantRow) <= 1)
                plant.Recover(40);
        }
    }
}

using UnityEngine;

public class BloverPumpkin : Pumpkin
{
    private float _blowTimer = 1.5f;

    protected override void Start()
    {
        base.Start();
        _blowTimer = 1.5f;
    }

    public virtual void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        attributeCountdown = 8f;
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        foreach (var plant in Lawnf.GetAllPlants(board))
        {
            if (plant != null && plant.thePlantHealth < plant.thePlantMaxHealth
                && Mathf.Abs(plant.thePlantColumn - thePlantColumn) <= 1
                && Mathf.Abs(plant.thePlantRow - thePlantRow) <= 1)
                plant.Recover(40);
        }
    }

    protected override void PlantUpdate()
    {
        base.PlantUpdate();
        if (GameAPP.theGameStatus != 0)
        {
            return;
        }
        _blowTimer -= Time.deltaTime;
        if (_blowTimer <= 0f)
        {
            _blowTimer = 30f;
            AttributeEvent();
        }
    }
}

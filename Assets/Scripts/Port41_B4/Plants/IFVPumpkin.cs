using UnityEngine;

public class IFVPumpkin : Pumpkin
{
    public bool temp;
    private float _supportTimer = 5f;
    private bool _retired;

    protected override void Start()
    {
        base.Start();
        if (attributeCountdown <= 0f) attributeCountdown = 5f;
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected override void PlantUpdate()
    {
        base.PlantUpdate();
        if (_retired || !this.IsPlantActive() || board == null || board != Board.Instance ||
            GameAPP.theGameStatus != 0) return;
        _supportTimer -= Time.deltaTime;
        if (_supportTimer <= 0f)
        {
            _supportTimer = 6f;
            Blover.BlowAllAirborne();
            if (thePlantHealth > 0 && thePlantHealth < thePlantMaxHealth) Recover(150);
        }
    }

    public override void Die(int reason = 0)
    {
        if (_retired) return;
        _retired = true;
        base.Die(reason);
    }

    public override void DieEventMustExecute(DieReason reason = DieReason.Default)
    {
        EventManager.RemoveOwner(this);
        if (temp && board != null && board == Board.Instance && GameAPP.theGameStatus == 0)
            Lawnf.SetDroppedCard(transform.position, MixData.PlantType.IFVStar);
    }
}

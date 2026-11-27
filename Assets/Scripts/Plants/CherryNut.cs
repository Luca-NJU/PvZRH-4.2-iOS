using UnityEngine;

public class CherryNut : WallNut
{
    private bool deathStarted;

    public override void Die(int reason = 0)
    {
        if (deathStarted) return;
        deathStarted = true;
        if (reason != (int)DieReason.ByFreeze && reason != (int)DieReason.Hid && reason != (int)DieReason.Wheel)
            DieEvent((DieReason)reason);
        base.Die(reason);
    }

    protected virtual void DieEvent(DieReason reason = DieReason.Default)
    {
        if (board == null) return;
        Vector3 position = shadow != null ? shadow.transform.position : transform.position;
        position.y += 0.5f;
        new BoardAction(board).CreateCherryExplode(position, thePlantRow, CherryBombType.Normal, 1800, thePlantType);
        ScreenShake.TriggerShake(0.15f);
        GameAPP.PlaySound(40);
    }
}

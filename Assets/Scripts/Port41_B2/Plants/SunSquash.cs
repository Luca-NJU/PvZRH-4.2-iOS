using UnityEngine;

public class SunSquash : Squash
{
    public Transform shoot;
    public Transform shoot2;
    private bool _retired;

    public override void Die(int reason = 0)
    {
        if (_retired) return;
        _retired = true;
        if (reason == 0 && board != null && !board.isIZ && board.theSun >= 50 && board.createPlant != null)
        {
            int col = thePlantColumn;
            int row = thePlantRow;
            Board b = board;
            base.Die(reason);
            b.theSun -= 50;
            if (b.createPlant.SetPlant(col, row, 1351) == null)
            {
                b.theSun += 50;
            }
            return;
        }
        base.Die(reason);
    }

    protected virtual void DieEvent()
    {
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        GameAPP.PlaySound(57, 0.5f, 1f);
        if (board != null) new BoardAction(board).CreateCherryExplode(transform.position, thePlantRow, damage: 900);
    }
}

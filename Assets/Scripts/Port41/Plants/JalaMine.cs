using UnityEngine;

public class JalaMine : Plant
{
    public Transform shoot;
    public Transform shoot2;
    private bool _exploded;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (_exploded || board == null) return;
        if (!collision.CompareTag("Zombie")) return;
        if (collision.TryGetComponent<PolevaulterZombie>(out var pv) && pv.polevaulterStatus != 2) return;
        Zombie z = collision.GetComponent<Zombie>();
        if (z != null && z.theZombieRow == thePlantRow && z.theStatus != 1 && !z.isMindControlled)
        {
            ExplodeOnContact();
        }
    }

    protected virtual void ExplodeOnContact()
    {
        if (_exploded) return;
        _exploded = true;
        board.CreateFireLine(thePlantRow);
        for (int c = 0; c < 9; c++)
        {
            if (c == thePlantColumn || board.createPlant == null) continue;
            GameObject pm = board.createPlant.SetPlant(c, thePlantRow, 4);
            if (pm != null && pm.TryGetComponent<PotatoMine>(out var comp))
            {
                comp.attributeCountdown = 5f;
            }
        }
        Die();
    }
}

using UnityEngine;

public class CherryMine : Plant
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
        Vector2 pos = shadow != null ? (Vector2)shadow.transform.position : (Vector2)transform.position;
        board.CreateExplode(pos + new Vector2(0f, 0.4f), thePlantRow);
        Collider2D[] hits = Physics2D.OverlapCircleAll(pos, 1.5f);
        foreach (Collider2D col in hits)
        {
            if (col.CompareTag("Zombie") && col.TryGetComponent<Zombie>(out var z) && !z.isMindControlled)
            {
                z.TakeDamage(10, 1800);
            }
        }
        // Seed fast PotatoMines in empty adjacent 3x3 tiles
        for (int dc = -1; dc <= 1; dc++)
        {
            for (int dr = -1; dr <= 1; dr++)
            {
                if (dc == 0 && dr == 0) continue;
                int c = thePlantColumn + dc;
                int r = thePlantRow + dr;
                if (c >= 0 && c < board.columnNum && r >= 0 && r < board.roadNum && board.createPlant != null)
                {
                    GameObject pm = board.createPlant.SetPlant(c, r, 4);
                    if (pm != null && pm.TryGetComponent<PotatoMine>(out var comp))
                    {
                        comp.attributeCountdown = 5f;
                    }
                }
            }
        }
        Die();
    }
}

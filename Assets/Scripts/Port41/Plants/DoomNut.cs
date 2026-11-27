using UnityEngine;

public class DoomNut : WallNut
{
    public Transform shoot;
    public Transform shoot2;
    private float _healScanTimer;

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || board == null) return;
        _healScanTimer -= Time.deltaTime;
        if (_healScanTimer <= 0f)
        {
            _healScanTimer = 1f;
        }
    }

    public override void Die(int reason = 0)
    {
        if (board != null && reason == 0)
        {
            Vector2 pos = shadow != null ? new Vector2(shadow.transform.position.x, shadow.transform.position.y + 0.4f) : (Vector2)transform.position;
            board.SetDoom(thePlantColumn, thePlantRow, false, pos);
            Collider2D[] hits = Physics2D.OverlapCircleAll(pos, 3.5f);
            foreach (Collider2D col in hits)
            {
                if (col.CompareTag("Zombie") && col.TryGetComponent<Zombie>(out var z) && !z.isMindControlled)
                {
                    z.TakeDamage(10, 1800);
                }
            }
        }
        base.Die(reason);
    }
}

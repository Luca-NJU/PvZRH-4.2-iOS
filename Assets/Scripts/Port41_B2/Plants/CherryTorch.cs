using UnityEngine;

public class CherryTorch : SquashTorch
{
    public Transform shoot;
    public Transform shoot2;
    public GameObject cherryFlyPrefab;
    private bool dying;

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (board == null || board != Board.Instance || !AdvancedTorchWood.TryGetBullet(collision, this, out var bullet)) return;
        if (bullet.theBulletType == 3)
        {
            if (!SummonPlant(300)) return;
            foreach (var hitbox in bullet.GetComponentsInChildren<Collider2D>())
                hitbox.enabled = false;
            bullet.Die();
            return;
        }
        if (bullet.theBulletType != 0 && bullet.theBulletType != 7) return;
        if (GameAPP.bulletPrefab[25] != null && CreateBullet.Instance != null && board.YellowFirePea(bullet, this) &&
            ++fireTimes >= 30 && SummonPlant(300))
            fireTimes = 0;
    }

    protected virtual bool SummonPlant(int dmg = 300)
    {
        if (cherryFlyPrefab == null || board == null || !cherryFlyPrefab.TryGetComponent<CherryLittleFly>(out var template))
            return false;
        var fly = Instantiate(template, transform.position + Vector3.up, Quaternion.identity, board.transform);
        fly.dmg = dmg;
        fly.row = thePlantRow;
        return true;
    }

    public override void Die(int reason = 0)
    {
        if (dying) return;
        dying = true;
        if (reason == 0 && board != null)
        {
            Vector2 pos = shadow != null ? (Vector2)shadow.transform.position : (Vector2)transform.position;
            board.CreateExplode(pos + new Vector2(0f, 0.4f), thePlantRow);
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

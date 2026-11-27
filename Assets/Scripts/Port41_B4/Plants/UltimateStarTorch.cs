using BulletType = CreateBullet.BulletType;
using UnityEngine;

public class UltimateStarTorch : StarTorch
{
    private float _spawnStarTimer = 18f;

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0) return;
        _spawnStarTimer -= Time.deltaTime;
        if (_spawnStarTimer <= 0f)
        {
            _spawnStarTimer = 20f;
            SummonPlant();
        }
    }

    public void SummonPlant()
    {
        if (Board.Instance == null) return;
        Vector3 origin = transform.position + new Vector3(0f, 0.5f, 0f);
        for (int i = 0; i < 12; i++)
        {
            float rad = i * 30f * Mathf.Deg2Rad;
            Port41BulletHelper.SpawnDirectionalBullet(origin.x, origin.y, thePlantRow, new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)), 104, 100, 7f, false);
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null || !collision.TryGetComponent<Bullet>(out var b) || b.isZombieBullet || b.torchWood == gameObject)
            return;
        if (b is Bullet_star)
        {
            FireStar(b);
            return;
        }
        if ((b.theMovingWay == 2 || b.theBulletRow == thePlantRow) && (b.theBulletType == 0 || b.theBulletType == 7) && board != null)
        {
            b.torchWood = gameObject;
            int dmg = Mathf.RoundToInt(Mathf.Max(20, b.theBulletDamage) * (Lawnf.TravelUltimate(6) ? 3f : 2f));
            board.boardAction.FirePeas(b, this, dmg, (int)BulletType.FirePea_red);
        }
    }

    public virtual void FireStar(Bullet bullet)
    {
        if (bullet == null) return;
        bullet.torchWood = gameObject;
        int dmg = Mathf.RoundToInt(Mathf.Max(25, bullet.theBulletDamage) * (Lawnf.TravelUltimate(6) ? 2.5f : 1.75f));
        Vector2 vel = bullet.TryGetComponent<Rigidbody2D>(out var rb) ? rb.velocity : Vector2.right * 6f;
        if (vel.sqrMagnitude < 0.01f) vel = Vector2.right * 6f;
        GameObject go = Port41BulletHelper.SpawnDirectionalBullet(bullet.transform.position.x, bullet.transform.position.y, bullet.theBulletRow, vel.normalized, 104, dmg, vel.magnitude, false);
        if (go != null && go.TryGetComponent<Bullet_star>(out var bs))
        {
            bs.transform.rotation = bullet.transform.rotation;
            bs.InheritBackwardShot(true);
            bs.theMovingWay = bullet.theMovingWay;
        }
        GameAPP.PlaySound(61, 0.5f, 1f);
        bullet.Die();
    }
}

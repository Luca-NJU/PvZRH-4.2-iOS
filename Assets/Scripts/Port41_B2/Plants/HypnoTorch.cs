using UnityEngine;

public class HypnoTorch : TorchWood
{
    public Transform shoot;
    public Transform shoot2;
    private int _peaCounter;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (board == null || board != Board.Instance || CreateBullet.Instance == null
            || !collision.TryGetComponent<Bullet>(out var b) || b.hasHitTarget
            || b.torchWood == gameObject || b.isZombieBullet) return;
        if (b.theMovingWay != 2 && b.theBulletRow != thePlantRow) return;

        if (b.theBulletType == 153)
        {
            var prefab = GameAPP.bulletPrefab[154];
            if (prefab == null || !prefab.TryGetComponent<Bullet_hypnoPea_fire>(out _)) return;

            Vector3 p = b.transform.position;
            var converted = Port41BulletHelper.SpawnBullet(p.x, p.y, b.theBulletRow, 154, b.theMovingWay, 60);
            if (converted == null || !converted.TryGetComponent<Bullet_hypnoPea_fire>(out var firePea)) return;

            firePea.torchWood = gameObject;
            b.hasHitTarget = true;
            b.Die();
            OnFirePea(4);
        }
        else if (b.theBulletType == 0)
        {
            if (board.YellowFirePea(b, this))
            {
                OnFirePea(1);
            }
        }
    }

    private void OnFirePea(int count)
    {
        _peaCounter += count;
        if (_peaCounter >= 60 && board != null && board.createZombie != null)
        {
            _peaCounter = 0;
            float x = shadow != null ? shadow.transform.position.x : transform.position.x;
            board.createZombie.SetZombieWithMindControl(thePlantColumn, thePlantRow, 0, x, true);
            GameAPP.PlaySound(63, 0.5f);
        }
    }
}

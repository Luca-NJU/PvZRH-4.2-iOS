using UnityEngine;

public class StarTorch : TorchWood
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null || !collision.TryGetComponent<Bullet_star>(out var star)
            || star.torchWood == gameObject || star.isZombieBullet || star.hasHitTarget || CreateBullet.Instance == null)
            return;

        switch (star.theBulletType)
        {
            case 42:
            case 43:
            case 104:
            case 144:
            case 146:
            case 147:
            case 190:
            case 191:
                return;
            case 189:
                FireStar(star, 191);
                return;
            default:
                FireStar(star, 104);
                return;
        }
    }

    private void FireStar(Bullet_star original, int bulletType)
    {
        Vector3 position = original.transform.position;
        bool homing = original.track || original.theMovingWay == 11;
        original.TryGetComponent<Port41DirectionalBulletMover>(out var mover);
        GameObject shot = mover != null && !homing
            ? Port41BulletHelper.SpawnDirectionalBullet(position.x, position.y, original.theBulletRow,
                mover.direction, bulletType, original.Damage + 20, mover.speed)
            : CreateBullet.Instance.SetBullet(position.x, position.y, original.theBulletRow, bulletType,
                homing ? -1 : original.theMovingWay);
        if (shot == null || !shot.TryGetComponent<Bullet_star>(out var replacement)) return;

        replacement.transform.rotation = original.transform.rotation;
        replacement.Damage = original.Damage + 20;
        replacement.fromType = original.fromType;
        replacement.torchWood = gameObject;
        replacement.track = homing;
        replacement.zombie = original.zombie;
        if (original.TryGetComponent<Rigidbody2D>(out var body) && replacement.TryGetComponent<Rigidbody2D>(out var newBody))
            newBody.velocity = body.velocity;
        replacement.InheritBackwardShot(mover != null && mover.direction.x < -0.01f);
        original.Die();
        GameAPP.PlaySound(61);
    }
}

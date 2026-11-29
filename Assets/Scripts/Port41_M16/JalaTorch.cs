using UnityEngine;

public class JalaTorch : TorchWood
{
    private bool dying;

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (!TryGetBullet(collision, this, out Bullet bullet)) return;

        switch (TorchBulletType(bullet))
        {
            case 0: // Pea
            case 7: // Potato
            case 25: // Yellow fire pea
                ConvertBullet(bullet, this, 26, 30);
                break;
            case 15: // Snow pea
                ConvertBullet(bullet, this, 0, 0);
                break;
        }
    }

    public override void DieEvent(DieReason reason = DieReason.Default)
    {
        if (dying) return;
        dying = true;
        board?.boardAction.CreateFireLine(thePlantRow, 1800, fromType: thePlantType);
        base.DieEvent(reason);
    }

    internal static bool TryGetBullet(Collider2D collision, Plant torch, out Bullet bullet)
    {
        bullet = null;
        return collision != null && collision.enabled && collision.TryGetComponent(out bullet) &&
            bullet.torchWood != torch.gameObject && !bullet.isZombieBullet &&
            (bullet.theBulletRow == torch.thePlantRow || bullet.theMovingWay is 3 or 5 or 12 or 16 || bullet.FreeAim);
    }

    internal static int TorchBulletType(Bullet bullet)
    {
        if (bullet.theBulletType != 0) return bullet.theBulletType;
        // The original bullet factory stores a yellow fire pea as Pea.
        return bullet.fireLevel >= 1 ? 24 + Mathf.Min(bullet.fireLevel, 3) : 0;
    }

    internal static bool ConvertBullet(Bullet original, Plant torch, int type, int bonus, int? moveWay = null)
    {
        if (GameAPP.bulletPrefab[type] == null) return false;

        Vector3 position = original.transform.position;
        GameObject spawned = Port41BulletHelper.SpawnBullet(position.x, position.y, original.theBulletRow,
            type, moveWay ?? original.theMovingWay);
        if (spawned == null || !spawned.TryGetComponent(out Bullet replacement)) return false;

        replacement.transform.SetPositionAndRotation(position, original.transform.rotation);
        replacement.theBulletDamage = original.theBulletDamage + bonus;
        replacement.torchWood = torch.gameObject;
        replacement.parentPlant = original.parentPlant;
        replacement.fromType = original.fromType;
        replacement.FreeAim = original.FreeAim;
        replacement.currentDireciton = original.currentDireciton;
        replacement.zombie = original.zombie;
        replacement.StraightSpeed = original.StraightSpeed == 0f ? 6f : original.StraightSpeed;
        replacement.theExistTime = original.theExistTime;
        replacement.Vx = original.Vx;
        replacement.Vy = original.Vy;
        replacement.Y = original.Y;
        replacement.originY = original.originY;
        replacement.firstLand = original.firstLand;

        if (replacement is Bullet_star toStar)
        {
            if (original is Bullet_star fromStar) toStar.InheritBackwardShot(fromStar);
            if (moveWay == (int)BulletMoveWay.Track) toStar.track = true;
        }

        if (type >= 25 && type <= 27)
        {
            replacement.fireLevel = type - 24;
            replacement.isHot = true;
        }

        if (original.TryGetComponent(out Rigidbody2D incomingBody) &&
            replacement.TryGetComponent(out Rigidbody2D outgoingBody))
        {
            outgoingBody.velocity = incomingBody.velocity;
            outgoingBody.angularVelocity = incomingBody.angularVelocity;
        }
        if (moveWay == null && original.TryGetComponent(out Port41DirectionalBulletMover oldMover) && oldMover.enabled)
        {
            Port41DirectionalBulletMover mover = replacement.GetComponent<Port41DirectionalBulletMover>();
            if (mover == null) mover = spawned.AddComponent<Port41DirectionalBulletMover>();
            mover.direction = oldMover.direction;
            mover.speed = oldMover.speed;
            mover.enabled = true;
        }
        foreach (Collider2D collider in original.GetComponentsInChildren<Collider2D>())
            collider.enabled = false;

        GameAPP.PlaySound(61, 0.5f, 1f);
        original.OnFire(torch);
        original.Die();
        return true;
    }
}

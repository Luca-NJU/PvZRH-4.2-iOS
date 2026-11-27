using UnityEngine;

public class TorchWood : Plant
{
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (board == null || collision == null || !collision.TryGetComponent<Bullet>(out var bullet)
			|| bullet.torchWood == gameObject || bullet.isZombieBullet
			|| (bullet.theMovingWay != 2 && bullet.theBulletRow != thePlantRow))
			return;

		bool standardPea = bullet.theBulletType == (int)CreateBullet.BulletType.Pea;
		if (!standardPea && bullet.theBulletType != (int)CreateBullet.BulletType.Potato)
			return;

		int incomingDamage = bullet.Damage;
		if (board.YellowFirePea(bullet, this) && standardPea)
			bullet.Damage = incomingDamage + 20;
	}
}

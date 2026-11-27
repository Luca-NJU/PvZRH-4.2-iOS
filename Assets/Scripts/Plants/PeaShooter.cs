using UnityEngine;

public class PeaShooter : Shooter
{
	public override GameObject AnimShoot()
	{
		Vector3 position = base.transform.Find("Shoot").transform.position;
		float theX = position.x + 0.1f;
		float y = position.y;
		int theRow = thePlantRow;
		GameObject obj = board.GetComponent<CreateBullet>().SetBullet(theX, y, theRow, 0, 0);
		if (obj != null && obj.TryGetComponent<Bullet>(out var bullet))
		{
			bullet.Damage = attackDamage;
			bullet.fromType = (MixData.PlantType)thePlantType;
		}
		GameAPP.PlaySound(Random.Range(3, 5));
		return obj;
	}
}

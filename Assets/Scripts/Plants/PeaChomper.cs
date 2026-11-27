using UnityEngine;

public class PeaChomper : Chomper
{
	protected override void Update()
	{
		base.Update();
		if (attributeCountdown > 0f)
		{
			PlantShootUpdate();
		}
	}

	protected override void Swallow()
	{
		base.Swallow();
		this.SetPlantStatus(PlantStatus.Default);
	}

	public GameObject AnimShoot()
	{
		Transform muzzle = transform.Find("Shoot");
		if (board == null || CreateBullet.Instance == null || muzzle == null) return null;
		Vector3 position = muzzle.position;
		// The Live mover uses 1 for rolling projectiles. PC's PeaNut mode also routes through RollingUpdate.
		GameObject shot = CreateBullet.Instance.SetBullet(position.x, position.y, thePlantRow,
			(int)CreateBullet.BulletType.ZombieBlock1, 1);
		if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
		{
			bullet.Damage = attackDamage;
			bullet.fromType = (MixData.PlantType)thePlantType;
		}
		GameAPP.PlaySound(Random.Range(3, 5));
		return shot;
	}
}

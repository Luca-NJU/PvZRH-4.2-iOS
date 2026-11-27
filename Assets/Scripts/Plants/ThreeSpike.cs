using UnityEngine;

public class ThreeSpike : Caltrop
{
	private float shootTime;

	private float shootMaxTime = 1.5f;

	protected override void Update()
	{
		base.Update();
		if (GameAPP.theGameStatus == 0)
		{
			PlantShootUpdate();
		}
	}

	protected override void PlantShootUpdate()
	{
		shootTime -= Time.deltaTime;
		if (shootTime < 0f)
		{
			shootTime = shootMaxTime;
			shootTime += Random.Range(-0.1f, 0.1f);
			if (SearchZombie() != null)
			{
				anim.SetTrigger("shoot");
			}
		}
	}

	private void AnimShoot()
	{
		if (board == null || CreateBullet.Instance == null) return;

		Vector3 origin = (transform.Find("Shoot") ?? transform).position;
		float x = origin.x + 0.1f;
		LaunchSpike(x, origin.y, thePlantRow, BulletMoveWay.MoveRight);
		GameAPP.PlaySound(Random.Range(3, 5));

		if (Lawnf.EveBalaced())
		{
			LaunchSpike(x - 0.2f, origin.y, thePlantRow, BulletMoveWay.MoveRight);
			LaunchSpike(x + 0.2f, origin.y, thePlantRow, BulletMoveWay.MoveRight);
			return;
		}

		if (thePlantRow < board.roadNum - 1) LaunchSideSpike(x, origin.y, thePlantRow + 1);
		if (thePlantRow > 0) LaunchSideSpike(x, origin.y, thePlantRow - 1);
		if (thePlantRow == 0 || thePlantRow == board.roadNum - 1) Invoke(nameof(ExtraBullet), 0.2f);
	}

	private void LaunchSideSpike(float x, float y, int row)
	{
		if (board.GetBoxType(thePlantColumn, row) != BoxType.Water)
			LaunchSpike(x, y, row, BulletMoveWay.MoveRight_threePeater);
	}

	private void LaunchSpike(float x, float y, int row, BulletMoveWay moveWay)
	{
		GameObject shot = CreateBullet.Instance?.SetBullet(x, y, row, 12, (int)moveWay);
		if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
			bullet.Damage = 5;
	}

	private void ExtraBullet()
	{
		Vector3 origin = (transform.Find("Shoot") ?? transform).position;
		LaunchSpike(origin.x, origin.y, thePlantRow, BulletMoveWay.MoveRight);
	}

	protected override GameObject SearchZombie()
	{
		foreach (GameObject item in GameAPP.board.GetComponent<Board>().zombieArray)
		{
			if (item != null)
			{
				Zombie component = item.GetComponent<Zombie>();
				if (Mathf.Abs(component.theZombieRow - thePlantRow) <= 1 && component.shadow.transform.position.x < 9.2f && component.shadow.transform.position.x > shadow.transform.position.x && SearchUniqueZombie(component))
				{
					return item;
				}
			}
		}
		return null;
	}
}

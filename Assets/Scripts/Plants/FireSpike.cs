using UnityEngine;

public class FireSpike : Plant
{
	protected override void Update()
	{
		base.Update();
		if (GameAPP.theGameStatus == 0 && this.IsPlantActive() && board != null && shadow != null)
			FireUpdate();
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (GameAPP.theGameStatus == 0 && this.IsPlantActive() && board != null
			&& collision.TryGetComponent<Bullet>(out var component) && component.torchWood != gameObject
			&& !component.hasHitTarget && !component.isZombieBullet
			&& (component.theMovingWay == 2 || component.theBulletRow == thePlantRow) && component.theBulletType == 10)
		{
			board.FirePuffPea(component, this);
		}
	}

	private void FireUpdate()
	{
		if (thePlantAttackCountDown > 0f)
		{
			thePlantAttackCountDown -= Time.deltaTime;
			if (thePlantAttackCountDown <= 0f)
			{
				SummonFire();
				thePlantAttackCountDown = thePlantAttackInterval;
			}
		}
	}

	private void SummonFire()
	{
		Collider2D[] array = Physics2D.OverlapBoxAll(shadow.transform.position, new Vector2(1f, 1f), 0f);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].TryGetComponent<Zombie>(out var component) && component.board == board && component.theZombieRow == thePlantRow && !component.isMindControlled
				&& component.theStatus != 1 && !component.IsAwaitingVisibleEntrance)
			{
				GameAPP.PlaySound(Random.Range(59, 61));
				int theZombieType = component.theZombieType;
				if ((theZombieType == 16 || theZombieType == 18 || theZombieType == 201) && component is DriverZombie driver)
				{
					driver.KillByCaltrop();
					thePlantHealth = 0;
					return;
				}
				else
				{
					component.TakeDamage(1, 20);
					component.Warm();
				}
			}
		}
	}
}

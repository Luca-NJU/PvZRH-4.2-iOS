using System.Collections.Generic;
using UnityEngine;

public class PotatoMine : Plant
{
	private bool isAready;
	private GameObject nearestZombie;
	private float flashInterval = 3f;
	private float flashTime;
	private bool riseRequested;
	private bool exploded;

	private bool IsCoreMine => thePlantType == (int)MixData.PlantType.PotatoMine
		|| thePlantType == (int)MixData.PlantType.SunMine;

	protected override void Awake()
	{
		base.Awake();
		attributeCountdown = Random.Range(14f, 16f);
	}

	protected override void Update()
	{
		base.Update();
		if (exploded || GameAPP.theGameStatus != 0 || !this.IsPlantActive()
			|| thePlantSpeed <= 0f || anim == null || anim.speed == 0f)
			return;

		if (!riseRequested && attributeCountdown <= 0f)
		{
			attributeCountdown = 0f;
			riseRequested = true;
			anim.SetTrigger("rise");
		}
		SetFlash();
		if (!isAready) return;

		flashTime += Time.deltaTime;
		if (flashTime > flashInterval)
		{
			flashTime = 0f;
			anim.Play("flash");
		}
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
		if (!isAready || exploded || !collision.TryGetComponent<Zombie>(out var zombie)
			|| zombie.theZombieRow != thePlantRow)
			return;
		if (IsCoreMine)
		{
			if (PotatoSearchZombie(zombie)) Explode();
		}
		else if (collision.CompareTag("Zombie") && !zombie.isMindControlled && zombie.theStatus != 1
			&& (zombie is not PolevaulterZombie polevaulter || polevaulter.polevaulterStatus == 2))
		{
			ExplodeLegacyMine();
		}
	}

	private static bool PotatoSearchZombie(Zombie zombie)
	{
		if (zombie.beforeDying || zombie.isMindControlled) return false;
		if (zombie is PolevaulterZombie polevaulter && polevaulter.polevaulterStatus != 2)
			return false;
		return (ZombieStatus)zombie.theStatus switch
		{
			ZombieStatus.Dying or ZombieStatus.Pol_run or ZombieStatus.Pol_jump
				or ZombieStatus.Flying or ZombieStatus.Polo_jump or ZombieStatus.Imp_fly => false,
			_ => true,
		};
	}

	public override void Crashed()
	{
		if (uncrashable || exploded) return;
		if (isAready && IsCoreMine)
			Explode();
		else
			base.Crashed();
	}

	public void AnimStartRise()
	{
		if (isAshy || exploded) return;
		riseRequested = true;
		GameAPP.PlaySound(48);
		isAshy = true;
		Invoke(nameof(AnimRiseOver), 1f);
		Object.Instantiate(GameAPP.particlePrefab[9], transform.position + Vector3.up * 0.5f,
			Quaternion.identity, board.transform);
	}

	public void AnimRiseOver()
	{
		isAready = true;
	}

	public virtual void AnimMeshed()
	{
		Invoke("Die", 2f);
	}

	private void Explode()
	{
		exploded = true;
		Vector3 axis = shadow != null ? shadow.transform.position : transform.position;
		int damage = attackDamage > 0 ? attackDamage : this.CalculateAttackDamage(1800);
		Die();

		var hitZombies = new HashSet<Zombie>();
		foreach (Collider2D hit in Physics2D.OverlapCircleAll(axis, 1f, zombieLayer))
		{
			if (!hit.TryGetComponent<Zombie>(out var zombie) || zombie.board != board
				|| zombie.isMindControlled || zombie.theZombieRow != thePlantRow
				|| zombie.theStatus == (int)ZombieStatus.Dying
				|| zombie.theStatus == (int)ZombieStatus.Flying
				|| zombie.theStatus == (int)ZombieStatus.Imp_fly
				|| !hitZombies.Add(zombie))
				continue;

			zombie.TakeSourcedDamage(DamageType.Explode, damage, (MixData.PlantType)thePlantType);
		}
		CreateParticle.SetParticle(ParticleType.PotaoExplode, axis, thePlantRow);
		GameAPP.PlaySound(47);
		ScreenShake.TriggerShake(0.15f);
	}

	// Fusion mines that still use this base trigger retain their legacy detonation.
	private void ExplodeLegacyMine()
	{
		exploded = true;
		int damage = this.ScaleMaLiangDamage(1800);
		foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, 1f))
		{
			if (hit.CompareTag("Zombie") && hit.TryGetComponent<Zombie>(out var zombie)
				&& zombie.theZombieRow == thePlantRow && !zombie.isMindControlled)
				zombie.TakeDamage((int)DamageType.Explode, damage);
		}
		Object.Instantiate(GameAPP.particlePrefab[8], transform.position + Vector3.up,
			Quaternion.LookRotation(Vector3.up), board.transform);
		GameAPP.PlaySound(47);
		ScreenShake.TriggerShake();
		Invoke(nameof(DelayDie), 0.2f);
	}

	private void DelayDie()
	{
		Die();
	}

	private void SetFlash()
	{
		GameObject target = GetNearestZombie();
		if (target == null)
		{
			flashInterval = 6f;
			return;
		}

		float distance = target.transform.position.x - transform.position.x;
		if (distance > 6f)
			flashInterval = 6f;
		else if (distance < 1f)
			flashInterval = 0.2f;
		else
			flashInterval = distance / 2f;
	}

	protected virtual GameObject GetNearestZombie()
	{
		nearestZombie = null;
		float nearestDistance = float.MaxValue;
		foreach (GameObject entry in board.zombieArray)
		{
			if (entry == null || entry.transform.position.x < transform.position.x
				|| !entry.TryGetComponent<Zombie>(out var zombie) || zombie.isMindControlled
				|| zombie.theZombieRow != thePlantRow || zombie.theStatus == (int)ZombieStatus.Dying)
				continue;

			float distance = Vector3.Distance(entry.transform.position, transform.position);
			if (distance < nearestDistance)
			{
				nearestDistance = distance;
				nearestZombie = entry;
			}
		}
		return nearestZombie;
	}
}

using System.Collections.Generic;
using UnityEngine;

public class RandomZombie : ConeZombie
{
	private bool hasRolledReplacement;

	protected override int FirstArmorTakeDamage(int damage)
	{
		base.FirstArmorTakeDamage(damage);
		return 0;
	}

	protected override void FirstArmorFall()
	{
		if (hasRolledReplacement || theStatus == 1 || board == null)
			return;

		hasRolledReplacement = true;
		Vector3 position = shadow != null ? shadow.transform.position : transform.position;
		GameObject replacement = null;
		for (int attempt = 0; replacement == null && attempt < 64; attempt++)
		{
			replacement = SetRandomZombie(position);
		}
		if (replacement != null && replacement.TryGetComponent<Zombie>(out var zombie))
		{
			if (isMindControlled && !zombie.isMindControlled)
				zombie.SetMindControl(mustControl: true);

			RandomEvent(zombie);
		}
		ParticleManager.Instance?.SetParticle(ParticleType.RandomCloud, position + Vector3.up, board.VisualRow(theZombieRow));
		Die(2);
	}

	protected virtual GameObject SetRandomZombie(Vector3 pos)
	{
		var factory = board.createZombie;
		if (factory == null)
			return null;

		if (board.isEveStarted || (GameAPP.theBoardType == 1 && GameAPP.theBoardLevel == 39))
		{
			return GetEveZombie(pos, factory);
		}
		if (Random.Range(0, 36) < 24)
		{
			return factory.SpawnCombatZombie(theZombieRow, Random.Range(0, 24), pos.x, isMindControlled);
		}
		return factory.SpawnCombatZombie(theZombieRow, Random.Range(100, 112), pos.x, isMindControlled);
	}

	private GameObject GetEveZombie(Vector3 pos, CreateZombie factory)
	{
		List<int> candidates = GameAPP.zombiePrefab.GetRegisteredIds();
		while (candidates.Count > 0)
		{
			int index = Random.Range(0, candidates.Count);
			int id = candidates[index];
			if (GameAPP.zombiePrefab[id] != null)
			{
				return factory.SpawnCombatZombie(theZombieRow, id, pos.x, isMindControlled);
			}
			candidates.RemoveAt(index);
		}
		return null;
	}

	protected virtual void RandomEvent(Zombie zombie)
	{
		if (board.isEveStarted && zombie.theZombieType == 200)
		{
			switch (zombie.theZombieType)
			{
			case 20:
				zombie.theHealth *= 2f;
				zombie.theMaxHealth *= 2;
				break;
			case 200:
				zombie.theMaxHealth = 8000;
				zombie.theHealth = 8000f;
				break;
			}
		}
		float num = (float)Random.Range(1, 6) / 5f;
		zombie.theHealth *= num;
		zombie.theMaxHealth = (int)((float)zombie.theMaxHealth * num);
		zombie.theFirstArmorHealth = (int)((float)zombie.theFirstArmorHealth * num);
		zombie.theFirstArmorMaxHealth = (int)((float)zombie.theFirstArmorMaxHealth * num);
		zombie.theSecondArmorHealth = (int)((float)zombie.theSecondArmorHealth * num);
		zombie.theSecondArmorMaxHealth = (int)((float)zombie.theSecondArmorMaxHealth * num);
	}

	protected override void FirstArmorBroken()
	{
		if (theFirstArmorHealth < theFirstArmorMaxHealth * 2 / 3 && theFirstArmorBroken < 1)
		{
			theFirstArmorBroken = 1;
			theFirstArmor.GetComponent<SpriteRenderer>().sprite = GameAPP.spritePrefab[12];
		}
		if (theFirstArmorHealth < theFirstArmorMaxHealth / 3 && theFirstArmorBroken < 2)
		{
			theFirstArmorBroken = 2;
			theFirstArmor.GetComponent<SpriteRenderer>().sprite = GameAPP.spritePrefab[13];
		}
	}
}

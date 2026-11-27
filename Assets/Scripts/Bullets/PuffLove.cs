using System.Collections.Generic;
using UnityEngine;

public class PuffLove : Bullet
{
	protected override void HitZombie(GameObject zombie)
	{
		if (IsDestructionRequested || zombie == null || !zombie.TryGetComponent<Zombie>(out var component)) return;
		component.TakeDamage(0, theBulletDamage);
		PlaySound(component);
		SetFume();
		Die();
	}

	private void SetFume()
	{
		var effect = CreateParticle.SetParticle(ParticleType.FumeColorful2, transform.position, theBulletRow, setLayer: false);
		if (effect != null && effect.TryGetComponent<ParticleSystemRenderer>(out var renderer))
		{
			renderer.sortingLayerName = $"particle{theBulletRow}";
		}
		AttackZombie();
	}

	private void AttackZombie()
	{
		var owner = GetComponentInParent<Board>();
		var hit = new HashSet<Zombie>();
		foreach (Collider2D contact in Physics2D.OverlapBoxAll(transform.position, new Vector2(3f, 3f), 0f))
		{
			if (!BulletHitFilter.TryResolveZombie(contact, out var target) || target.theStatus == 1
				|| (owner != null && target.board != owner) || Mathf.Abs(target.theZombieRow - theBulletRow) > 1
				|| target.isMindControlled || (target is PolevaulterZombie pole && pole.polevaulterStatus == 1)
				|| !hit.Add(target))
				continue;
			TrySetMindControl(target);
		}
	}

	private void TrySetMindControl(Zombie zombie)
	{
		float num = zombie.theFirstArmorMaxHealth + zombie.theMaxHealth;
		float num2 = ((float)zombie.theFirstArmorHealth + zombie.theHealth) / num;
		num2 = ((!((double)num2 > 0.5)) ? (num2 / 0.5f) : 1f);
		num2 = Mathf.Sqrt(num2);
		float num3 = 0.75f;
		if (num2 < num3)
		{
			num2 = num3;
		}
		if (Random.value >= num2)
		{
			zombie.SetMindControl();
		}
		else
		{
			zombie.TakeDamage(1, 40);
		}
	}
}

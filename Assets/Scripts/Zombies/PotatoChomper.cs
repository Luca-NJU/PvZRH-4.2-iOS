using UnityEngine;

public class PotatoChomper : Chomper
{
	private bool deathExplosionStarted;

	public override void Die(int reason = 0)
	{
		if (deathExplosionStarted) return;
		deathExplosionStarted = true;
		DieEvent((DieReason)reason);
		base.Die(reason);
	}

	protected override void Swallow()
	{
		anim.SetTrigger("swallow");
		anim.SetBool("chew", false);
		Invoke("ResetCount", 1.5f);
		Invoke(nameof(CreateMine), 0.5f);
	}

	private void CreateMine()
	{
		GameObject mine = CreatePlant.Instance?.SetPlant(thePlantColumn + 1, thePlantRow, 4);
		if (mine != null && mine.TryGetComponent<PotatoMine>(out var component))
			component.attributeCountdown = 0f;
	}

	protected override void SetAttackRange()
	{
		pos = new Vector2(shadow.transform.position.x + 0.5f, shadow.transform.position.y + 0.5f);
		range = new Vector2(0.5f, 1f);
	}

	protected virtual void DieEvent(DieReason reason = DieReason.Default)
	{
		Vector3 origin = shadow != null ? shadow.transform.position : transform.position;
		AoeDamage.SmallBombPotato(origin, 1f, zombieLayer, thePlantRow, 1800, thePlantType);
		ParticleManager.Instance?.SetParticle(ParticleType.PotaoExplode, origin, 11);
		GameAPP.PlaySound(47);
		ScreenShake.TriggerShake(0.15f);
	}
}

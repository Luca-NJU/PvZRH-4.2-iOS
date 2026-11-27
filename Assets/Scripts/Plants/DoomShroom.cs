using UnityEngine;

public class DoomShroom : Plant
{
	private bool detonated;

	protected override void Start()
	{
		base.Start();
		anim.Play("explode");
		GameAPP.PlaySound(39);
	}

	public virtual void AnimExplode()
	{
		Detonate(iceDoom: false);
	}

	protected void Detonate(bool iceDoom)
	{
		if (detonated || board == null) return;
		detonated = true;

		Board owner = board;
		int damage = attackDamage > 0 ? attackDamage : this.CalculateAttackDamage(1800);
		Die();
		owner.boardAction.SetDoom(thePlantColumn, thePlantRow, setPit: true,
			iceDoom: iceDoom, damage: damage, effect: iceDoom ? 1 : 0, fromType: thePlantType);
	}

	public override void Crashed()
	{
		if (thePlantType == (int)MixData.PlantType.DoomShroom || thePlantType == (int)MixData.PlantType.IceDoom)
		{
			if (!uncrashable) AnimExplode();
			return;
		}
		base.Crashed();
	}
}

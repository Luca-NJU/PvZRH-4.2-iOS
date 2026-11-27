public class Jalapeno : Plant
{
	private bool detonated;

	protected override void Start()
	{
		base.Start();
		anim.Play("explode");
		GameAPP.PlaySound(39);
	}

	public void AnimExplode()
	{
		if (detonated || board == null) return;
		detonated = true;

		int damage = attackDamage > 0 ? attackDamage : this.CalculateAttackDamage(1800);
		board.boardAction.CreateFireLine(thePlantRow, damage, fromType: thePlantType);
		board.ApplyGridHeat(thePlantRow, damage);
		Die();
	}

	public override void Crashed()
	{
		if (thePlantType == (int)MixData.PlantType.Jalapeno)
		{
			if (!uncrashable) AnimExplode();
			return;
		}
		base.Crashed();
	}
}

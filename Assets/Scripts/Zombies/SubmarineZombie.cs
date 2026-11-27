using PlantType = MixData.PlantType;
using UnityEngine;

public class SubmarineZombie : Zombie
{
	private Vector3 startPos;

	protected override void Start()
	{
		base.Start();
		inWater = true;
		AdjustPosition();
		startPos = base.transform.position;
		startPos.x = Mathf.Min(startPos.x, 9f);
		if (Lawnf.TravelDebuff(TravelDebuff.机鱼加速))
			theOriginSpeed *= 2f;
	}

	protected override void Update()
	{
		base.Update();
		if (theZombieType == 200 && Lawnf.EveBalaced())
			transform.position = startPos;
	}

	protected override void BodyTakeDamage(int theDamage)
	{
		theHealth -= theDamage;
		if (theHealth >= (float)(theMaxHealth * 2) / 3f)
		{
			base.transform.GetChild(0).gameObject.SetActive(value: true);
			base.transform.GetChild(1).gameObject.SetActive(value: false);
			base.transform.GetChild(2).gameObject.SetActive(value: false);
			base.transform.GetChild(3).gameObject.SetActive(value: true);
			base.transform.GetChild(4).gameObject.SetActive(value: false);
			base.transform.GetChild(5).gameObject.SetActive(value: false);
		}
		if (theHealth >= (float)theMaxHealth / 3f && theHealth < (float)(theMaxHealth * 2) / 3f)
		{
			base.transform.GetChild(0).gameObject.SetActive(value: false);
			base.transform.GetChild(1).gameObject.SetActive(value: true);
			base.transform.GetChild(2).gameObject.SetActive(value: false);
			base.transform.GetChild(3).gameObject.SetActive(value: false);
			base.transform.GetChild(4).gameObject.SetActive(value: true);
			base.transform.GetChild(5).gameObject.SetActive(value: false);
		}
		if (theHealth < (float)theMaxHealth / 3f)
		{
			base.transform.GetChild(0).gameObject.SetActive(value: false);
			base.transform.GetChild(1).gameObject.SetActive(value: false);
			base.transform.GetChild(2).gameObject.SetActive(value: true);
			base.transform.GetChild(3).gameObject.SetActive(value: false);
			base.transform.GetChild(4).gameObject.SetActive(value: false);
			base.transform.GetChild(5).gameObject.SetActive(value: true);
		}
		if (theHealth <= 0f)
		{
			Die(2);
		}
	}

	public override bool CanAttack(IDamageable target) => false;

	public override void Die(int reason = 0) => base.Die(reason == 1 ? 1 : 2);

	protected override void DieEvent() => Submarine_a.ShowExplosion(this);

	protected override void OnTriggerStay2D(Collider2D collision) => Submarine_a.CrushContact(this, collision);

	public override long GetDamage(long theDamage, DamageType theDamageType, bool fix = false, PlantType fromType = (PlantType)(-1))
	{
		if (!fix && Lawnf.TravelDebuff(TravelDebuff.机鱼减伤))
		{
			theDamage /= 2L;
			if (theDamage == 0L) theDamage = 1L;
		}
		return base.GetDamage(theDamage, theDamageType, fix, fromType);
	}
}

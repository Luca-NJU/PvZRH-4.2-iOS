using UnityEngine;

public class HyponoEmperor : Plant
{
	public int restHealth = 5;
	public System.Action<Zombie> onSummon;

	[SerializeField]
	private float summonZombieTime = 30f;

	private static readonly int[] LandZombies = { 15, 118, 35, 104 };
	private static readonly int[] VeteranLandZombies = { 204, 225, 233, 203 };
	private static readonly int[] EliteLandZombies = { 305, 306, 302, 212, 220, 223 };

	private bool dying;

	protected override void Start()
	{
		base.Start();
		if (thePlantType == (int)MixData.PlantType.HyponoEmperor)
			ResetSummonTimer();
	}

	protected override void Update()
	{
		base.Update();
		if (dying || board == null) return;
		if (restHealth <= 0)
		{
			Die();
			return;
		}
		if (GameAPP.theGameStatus != 0 || !this.IsPlantActive() || thePlantSpeed <= 0f
			|| anim == null || anim.speed == 0f)
			return;

		summonZombieTime -= Time.deltaTime * this.GetAttributeSpeed();
		if (summonZombieTime > 0f) return;

		if (thePlantType == (int)MixData.PlantType.HyponoEmperor)
			ResetSummonTimer();
		else
			summonZombieTime = 30f;
		anim.SetTrigger("summon");
		GameAPP.PlaySound(83);
	}

	private void ResetSummonTimer()
	{
		summonZombieTime = Lawnf.TravelAdvanced(AdvBuff.撒豆成兵) || board.boardTag.isShooting ? 10f : 30f;
	}

	private void Summon()
	{
		if (GameAPP.theGameStatus != 0 || board == null || board.roadNum <= 0
			|| CreateZombie.Instance == null || dying)
			return;
		if (board.isEveStarted && Lawnf.EveBalaced())
		{
			SpawnSummon(105, thePlantRow);
			return;
		}

		bool veteran = Lawnf.TravelAdvanced(AdvBuff.精兵强将) || this.GetLevel() >= 3;
		int waterZombie = veteran ? 200 : 14;
		int[] landZombies = veteran ? VeteranLandZombies : LandZombies;
		if (Lawnf.TravelAdvanced(AdvBuff.Shooting_魅帝菇质变))
			landZombies = EliteLandZombies;

		if (board.boardTag.rogueShooting)
		{
			SetZombie(waterZombie, landZombies, thePlantRow - 1);
			SetZombie(waterZombie, landZombies, thePlantRow + 1);
		}
		SetZombie(waterZombie, landZombies, thePlantRow);
		for (int i = 0; i < this.GetShootingLevel(); i++)
			SetZombie(waterZombie, landZombies, thePlantRow);
	}

	private void SetZombie(int waterZombie, int[] landZombies, int row)
	{
		row = Mathf.Clamp(row, 0, board.roadNum - 1);
		bool water = board.GetBoxType(thePlantColumn, row) == BoxType.Water;
		int type = water ? waterZombie : landZombies[Random.Range(0, landZombies.Length)];
		Zombie zombie = SpawnSummon(type, row);
		if (zombie == null || water) return;

		if (type == 104 || type == 203)
			zombie.TakeDamage(0, zombie.theSecondArmorMaxHealth);
		onSummon?.Invoke(zombie);
	}

	private Zombie SpawnSummon(int type, int row)
	{
		float x = shadow != null ? shadow.transform.position.x : transform.position.x;
		var creator = CreateZombie.Instance;
		GameObject spawned = x == 0f
			? creator.SpawnCombatZombie(row, type, x, mindControlled: true)
			: creator.SetZombieWithMindControl(thePlantColumn, row, type, x, withEffect: true);
		if (x == 0f && spawned != null && spawned.TryGetComponent<Zombie>(out var centeredZombie))
		{
			GameAPP.PlaySound(62);
			GameAPP.PlaySound(63);
			CreateParticle.SetParticle(ParticleType.MindControl, centeredZombie.Position + Vector2.up * 1.5f, row);
		}
		return spawned != null && spawned.TryGetComponent<Zombie>(out var zombie) ? zombie : null;
	}

	private void Summon_skin()
	{
		Summon();
		Vector3 axis = shadow != null ? shadow.transform.position : transform.position;
		CreateParticle.SetParticle(ParticleType.HypnoEmperorSkinCloud, axis + Vector3.up * 0.5f, thePlantRow);
	}

	public override void Die(int reason = 0)
	{
		if (dying) return;
		dying = true;
		base.Die(reason);
		if (board == null || thePlantType != (int)MixData.PlantType.HyponoEmperor
			|| reason == (int)DieReason.ByFreeze || reason == (int)DieReason.Hid || reason == (int)DieReason.Wheel)
			return;

		foreach (Plant plant in Lawnf.Get3x3Plants(thePlantColumn, thePlantRow))
		{
			if (plant == null || plant.thePlantType != (int)MixData.PlantType.HypnoQueen
				|| !plant.TryGetComponent<Animator>(out var animator))
				continue;

			animator.SetTrigger("summon");
			GameAPP.PlaySound(83);
		}
	}
}

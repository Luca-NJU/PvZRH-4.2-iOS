using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Squashtang : Plant
{
	protected Zombie TargetZombie;

	private Collider2D[] colliders;

	private Vector2 range = new Vector2(2f, 2f);

	private float existTime;

	private readonly float floatStrength = 0.05f;

	private readonly float frequency = 1.2f;

	protected GameObject grab;

	private bool grabbing;

	private bool sinking;

	private readonly HashSet<Zombie> impactTargets = new HashSet<Zombie>();

	private void CreateParticle()
	{
		GameAPP.PlaySound(75);
		Vector2 vector = shadow.transform.position;
		vector = new Vector2(vector.x, vector.y - 0.7f);
		SetWaterSplat(vector, new Vector2(0.7f, 0.7f));
	}

	protected override void Awake()
	{
		base.Awake();
		grab = base.transform.Find("Grab").gameObject;
	}

	protected override void Update()
	{
		base.Update();
		PostionUpdate();
	}

	private void PostionUpdate()
	{
		existTime += Time.deltaTime;
		float num = Mathf.Sin(existTime * frequency) * floatStrength;
		base.transform.position = startPos + Vector3.up * num;
	}

	public override void Die(int reason = 0)
	{
		if (grabbing && TargetZombie != null && TargetZombie.theStatus != (int)ZombieStatus.Dying)
		{
			Vector2 vector = TargetZombie.shadow.transform.position;
			vector = new Vector2(vector.x, vector.y - 0.3f);
			int theZombieType = TargetZombie.theZombieType;
			if (theZombieType == 14 || theZombieType == 200)
			{
				SetWaterSplat(new Vector2(vector.x, vector.y - 0.2f), new Vector2(1f, 1f));
			}
			else
			{
				SetWaterSplat(new Vector2(vector.x, vector.y + 0.2f), new Vector2(0.27f, 0.27f));
			}
			TargetZombie.Die(2);
		}
		base.Die(reason);
	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		if (TargetZombie != null || anim == null || anim.speed == 0f || shadow == null) return;
		colliders = Physics2D.OverlapBoxAll(shadow.transform.position, range, 0f, zombieLayer);
		Collider2D[] array = colliders;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].TryGetComponent<Zombie>(out var component) && AbleToAttack(component))
			{
				TargetZombie = component;
				anim.SetTrigger("searchzombie");
				break;
			}
		}
	}

	private void StartGrab()
	{
		if (!grabbing && TargetZombie != null && AbleToAttack(TargetZombie))
		{
			grabbing = true;
			TargetZombie.theOriginSpeed = 0f;
			if (TargetZombie.TryGetComponent(out Collider2D targetCollider))
				targetCollider.enabled = false;
			anim.SetTrigger("grab");
			SetLayer();
			Vector2 vector = TargetZombie.shadow.transform.position;
			grab.transform.position = new Vector3(vector.x - 0.75f, vector.y + 0.25f);
			GameAPP.PlaySound(62);
			Vector2 position = new Vector2(vector.x, vector.y - 0.2f);
			int theZombieType = TargetZombie.theZombieType;
			if (theZombieType != 14 && theZombieType != 200)
			{
				SetWaterSplat(position, new Vector2(0.27f, 0.27f));
			}
			GameAPP.PlaySound(71);
		}
		else if (!grabbing)
		{
			TargetZombie = null;
		}
	}

	private void Grab()
	{
		if (!grabbing || sinking || TargetZombie == null) return;
		sinking = true;
		Vector2 vector = TargetZombie.shadow.transform.position;
		GameAPP.PlaySound(71);
		if (TargetZombie.theZombieType == 14)
		{
			vector = new Vector2(vector.x, vector.y - 0.3f);
			SetWaterSplat(vector, new Vector2(1f, 1f));
		}
		else
		{
			vector = new Vector2(vector.x, vector.y - 0.1f);
			SetWaterSplat(vector, new Vector2(0.27f, 0.27f));
		}
		grab.transform.GetChild(0).localPosition = new Vector3(0f, 0f, 0f);
		StartCoroutine(SinkTarget(TargetZombie, grab.transform.GetChild(0)));
	}

	private void CrashZombie()
	{
		if (board == null || shadow == null) return;
		impactTargets.Clear();
		Collider2D[] hits = Physics2D.OverlapCircleAll(shadow.transform.position, 1f, zombieLayer);
		foreach (Collider2D hit in hits)
		{
			if (hit.TryGetComponent(out Zombie target) && target.board == board && target != TargetZombie &&
				!target.isMindControlled && target.theStatus != (int)ZombieStatus.Dying &&
				target.theZombieRow == thePlantRow && impactTargets.Add(target))
				target.TakeSourcedDamage(DamageType.NormalAll, 600, (MixData.PlantType)thePlantType);
		}
	}

	private void SetLayer()
	{
		foreach (Transform item in grab.transform.GetChild(0).transform)
		{
			item.GetComponent<SpriteRenderer>().sortingLayerName = $"zombie{thePlantRow}";
			item.GetComponent<SpriteRenderer>().sortingOrder = TargetZombie.baseLayer + 29;
		}
		SpriteMask component = grab.transform.GetChild(1).gameObject.GetComponent<SpriteMask>();
		component.frontSortingOrder = TargetZombie.baseLayer + 40;
		component.frontSortingLayerID = SortingLayer.NameToID($"zombie{thePlantRow}");
		component.backSortingOrder = TargetZombie.baseLayer;
		component.backSortingLayerID = SortingLayer.NameToID($"zombie{thePlantRow}");
	}

	private IEnumerator SinkTarget(Zombie target, Transform grabVisual)
	{
		for (float time = 0f; time < 0.5f; time += Time.deltaTime)
		{
			Vector3 offset = Vector3.down * Time.deltaTime;
			if (target != null) target.transform.position += offset;
			grabVisual.position += offset;
			yield return null;
		}

		TargetZombie = null;
		if (target != null && target.theStatus != (int)ZombieStatus.Dying) target.Die(2);
		SetWaterSplat((Vector2)shadow.transform.position - Vector2.up * 0.2f, Vector2.one * 0.4f);
		Die();
	}

	private GameObject SetWaterSplat(Vector2 position, Vector2 scale)
	{
		GameObject gameObject = Object.Instantiate(Resources.Load<GameObject>("Particle/Anim/Water/WaterSplashPrefab"), position, Quaternion.identity, GameAPP.board.transform);
		SetParticleLayer(gameObject);
		gameObject.transform.localScale = scale;
		Object.Instantiate(GameAPP.particlePrefab[32], position, Quaternion.identity, GameAPP.board.transform);
		return gameObject;
	}

	private void SetParticleLayer(GameObject particle)
	{
		foreach (Transform item in particle.transform)
		{
			item.GetComponent<SpriteRenderer>().sortingLayerName = $"particle{thePlantRow}";
		}
	}

	private bool AbleToAttack(Zombie zombie)
	{
		if (board == null || zombie.board != board || zombie.shadow == null ||
			zombie.theZombieRow != thePlantRow || zombie.beforeDying || !AttackUniqueZombie(zombie) ||
			TypeMgr.IsGargantuar(zombie.theZombieType) || TypeMgr.IsBossZombie(zombie.theZombieType))
			return false;

		switch ((ZombieStatus)zombie.theStatus)
		{
			case ZombieStatus.Dying:
			case ZombieStatus.Flying:
			case ZombieStatus.Miner_digging:
			case ZombieStatus.Imp_fly:
			case ZombieStatus.Polo_bigJump:
			case ZombieStatus.Boss:
			case ZombieStatus.Bungi_wating:
			case ZombieStatus.Bungi_down:
			case ZombieStatus.Bungi_up:
			case ZombieStatus.Bungi_awake:
				return false;
		}

		float x = zombie.shadow.transform.position.x;
		int column = board.SceneLayout?.NearestColumn(x) ?? Lawnf.GetColumnFromX(x);
		return board.GetBoxType(column, thePlantRow) == BoxType.Water;
	}
}

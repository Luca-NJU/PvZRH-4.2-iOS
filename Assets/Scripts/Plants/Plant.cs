using System.Collections.Generic;
using UnityEngine;

public partial class Plant : MonoBehaviour
{
	public Board board;

	public int thePlantColumn;

	public int thePlantRow;

	public int thePlantType;

	public int thePlantMaxHealth = 300;

	public int thePlantHealth = 300;

	public float thePlantSpeed = 1f;

	public float attackSpeedAdder
	{
		get => this.GetExtraState().attackSpeedAdder;
		set => this.GetExtraState().attackSpeedAdder = value;
	}

	internal float? SpeedBeforeSnow { get; set; }

	protected float theConstSpeed;

	public float thePlantAttackInterval;

	public float thePlantAttackCountDown;

	public float thePlantProduceInterval;

	public float thePlantProduceCountDown;

	public float attributeCountdown;

	public float flashCountDown;

	public Vector3 startPos;

	public bool isPot;

	public bool isLily;

	public bool isPumpkin;

	public bool isFly;

	public bool isAshy;

	public bool isNut;

	protected Animator anim;

	private bool alwaysLightUp;

	public GameObject shadow;

	public int baseLayer;

	private float brightness = 1f;

	private bool isFlashing;

	public int place;

	public bool isShort;

	public bool isFromWheat;

	public float wheatTime;

	public bool adjustPosByLily;

	protected bool isCrashed;

	public bool uncrashable;

	public bool starUp;

	public int shieldHealth;

	public int attackDamage => this.TryGetBaseAttackDamage(out var overrideDamage)
		? this.CalculateAttackDamage(overrideDamage)
		: (thePlantType >= 0 && thePlantType < PlantData.plantData.Length
			? this.CalculateAttackDamage(PlantData.plantData[thePlantType].attackDamage)
			: 20);

	protected List<Zombie> zombieList = new List<Zombie>();

	protected Zombie targetZombie;

	public int zombieLayer;

	protected virtual void Awake()
	{
		if (base.transform.Find("Shadow") != null)
		{
			shadow = base.transform.Find("Shadow").gameObject;
		}
		else
		{
			Debug.LogError("Failed to find shadow." + base.gameObject);
		}
		anim = GetComponent<Animator>();
		theConstSpeed = Random.Range(0.9f, 1.1f);
		zombieLayer = LayerMask.GetMask("Zombie");
	}

	protected virtual void Start()
	{
	}

	protected virtual void Update()
	{
		PlantUpdate();
		if (GameAPP.theGameStatus != 0 || thePlantHealth <= 0) return;

		var effects = this.GetEffects();
		if (effects.TryGetValue(EffectType.Fragile_plant, out var fragile))
			fragile.OnUpdate();
		if (effects.TryGetValue(EffectType.CherryFastShoot, out var fastShoot))
			fastShoot.OnUpdate();
		if (effects.TryGetValue(EffectType.Curse, out var curse))
			curse.OnUpdate();
	}

	protected virtual void FixedUpdate()
	{
		MouseFixedUpdate();
		FlashUpdate();
	}

	private void FlashUpdate()
	{
		if (flashCountDown > 0f)
		{
			if (flashCountDown > 0.2f)
			{
				SetBrightness(base.gameObject, -30f * flashCountDown + 10f);
			}
			else if (flashCountDown > 0f)
			{
				SetBrightness(base.gameObject, 15f * flashCountDown + 1f);
			}
			flashCountDown = Mathf.Max(0f, flashCountDown - 0.02f);
			if (flashCountDown == 0f)
			{
				SetBrightness(base.gameObject, 1f);
			}
		}
	}

	private void MouseFixedUpdate()
	{
		if (!alwaysLightUp && !isFlashing && brightness != 1f)
		{
			SetBrightness(base.gameObject, 1f);
		}
		if (Mouse.Instance.theItemOnMouse == null)
		{
			alwaysLightUp = false;
			return;
		}
		RaycastHit2D[] array = Physics2D.RaycastAll(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit2D raycastHit2D = array[i];
			if (!raycastHit2D.collider.CompareTag("Plant") || !(raycastHit2D.collider.gameObject == base.gameObject))
			{
				continue;
			}
			if (Mouse.Instance.theItemOnMouse.name == "Shovel")
			{
				if (brightness != 2.5f)
				{
					SetBrightness(base.gameObject, 2.5f);
				}
				alwaysLightUp = true;
				return;
			}
			if (Mouse.Instance.theItemOnMouse.name == "Glove")
			{
				if (brightness != 2.5f)
				{
					SetBrightness(base.gameObject, 2.5f);
				}
				alwaysLightUp = true;
				return;
			}
		}
		if (Mouse.Instance.theItemOnMouse.CompareTag("Preview") && !board.isIZ && MixData.data[thePlantType, Mouse.Instance.thePlantTypeOnMouse] != 0)
		{
			if (brightness != 2.5f)
			{
				SetBrightness(base.gameObject, 2.5f);
			}
			alwaysLightUp = true;
		}
		else
		{
			alwaysLightUp = false;
		}
	}

	protected virtual void PlantUpdate()
	{
		if (thePlantHealth <= 0)
		{
			EventManager.TriggerEvent(GameEvent.PlantZeroHealth, this);
			Die();
		}
		float playbackSpeed = this is Shooter && GameAPP.theGameStatus == 0
			? thePlantSpeed * EvolutionModeDirector.OdysseyAttackMultiplier : thePlantSpeed;
		UnitVisualEffectBridge.GetOrAdd(gameObject).SetPlaybackSpeed(playbackSpeed);
		if (isFromWheat && board.theCurrentNumOfZombieUncontroled > 0)
		{
			WheatUpdate();
		}
		if (GameAPP.theGameStatus == 0 && attributeCountdown > 0f)
		{
			attributeCountdown -= Time.deltaTime;
		}
	}

	public virtual void TakeDamage(int damage)
	{
		if (damage > 0)
		{
			var tm = TravelMgr.Instance;
			if (tm != null)
			{
				if (Lawnf.TravelInvest(2000) && tm.LuckyStrike > 0f && Random.value < tm.LuckyStrike * 0.3f)
					damage = 1;
				else if (tm.damageReduction > 0f)
					damage = Mathf.Max(1, Mathf.RoundToInt(damage * Mathf.Max(0.01f, 1f - tm.damageReduction)));
			}
			if (shieldHealth > 0)
			{
				int absorbed = Mathf.Min(shieldHealth, damage);
				shieldHealth -= absorbed;
				damage -= absorbed;
			}
		}
		if (TravelRogueManager.IsLevel && damage > 0)
		{
			var trPlant = GetComponent<TravelRoguePlant>();
			if (trPlant != null) damage = trPlant.FilterDamage(damage);
			if (damage > 0 && TravelRoguePlant.HasEnergyShield(this))
				TravelRogueEquipmentRuntime.TryRedirectShieldDamage(this, ref damage);
			if (damage <= 0) return;
		}
		thePlantHealth -= damage;
		if (damage > 0)
			EventManager.TriggerEvent(GameEvent.OnPlantInjured, this);
	}

	private void WheatUpdate()
	{
		wheatTime += Time.deltaTime;
		if (wheatTime > 31f)
		{
			Die(1);
			int num = Random.Range(0, 20);
			if (board.isEveStarted && num == 10)
			{
				GameObject obj = board.createPlant.SetPlant(thePlantColumn, thePlantRow, Random.Range(901, 905));
				if (obj == null || !obj.TryGetComponent<Plant>(out var replacement)) return;
				replacement.wheatTime = 20f;
				replacement.isFromWheat = true;
				Vector2 vector = shadow.transform.position;
				Object.Instantiate(position: new Vector2(vector.x, vector.y + 0.5f), original: GameAPP.particlePrefab[11], rotation: Quaternion.identity, parent: board.transform);
			}
			else
			{
				var obj = board.SetEvePlants(thePlantColumn, thePlantRow, fromWheat: true);
				if (obj != null && obj.TryGetComponent<Plant>(out var replacement))
					replacement.isFromWheat = true;
			}
		}
	}

	public void FlashOnce()
	{
		if (!alwaysLightUp)
		{
			flashCountDown = 0.3f;
		}
	}

	public virtual void Die(int reason = 0)
	{
		if (Mouse.Instance != null && Mouse.Instance.thePlantOnGlove == base.gameObject)
		{
			Object.Destroy(Mouse.Instance.theItemOnMouse);
			Mouse.Instance.theItemOnMouse = null;
			Mouse.Instance.thePlantTypeOnMouse = -1;
			Mouse.Instance.thePlantOnGlove = null;
		}
		if (board != null && board.isIZ && !board.isEveStarted && reason == 0)
		{
			GiveSunInIZ();
		}
		EventManager.TriggerEvent((GameEvent)19, this);
		TryRemoveFromList();
		Object.Destroy(base.gameObject);
	}

	protected bool TryRemoveFromList()
	{
		if (board == null || board.plantArray == null) return false;
		board.boardEntity?.plantHead?.Remove(this);
		for (int i = 0; i < board.plantArray.Length; i++)
		{
			if (board.plantArray[i] == base.gameObject)
			{
				board.plantArray[i] = null;
				return true;
			}
		}
		return false;
	}

	public void RemoveFromList()
	{
		TryRemoveFromList();
	}

	public virtual void UpdateText()
	{
	}

	protected virtual GameObject SearchZombie()
	{
		if (board == null || board.zombieArray == null) return null;
		float entrance = IOSDisplayAdapter.UsesLetterbox
			? Mathf.Max(9.2f, CreateZombie.GetDefaultEntranceX(board) + 0.05f) : 9.2f;
		float origin = shadow != null ? shadow.transform.position.x : transform.position.x;
		foreach (GameObject item in board.zombieArray)
		{
			if (item == null || !item.TryGetComponent<Zombie>(out var target) || target.theZombieRow != thePlantRow)
				continue;
			float targetX = target.shadow != null ? target.shadow.transform.position.x : target.transform.position.x;
			if (targetX < entrance && targetX > origin && SearchUniqueZombie(target))
				return item;
		}
		return null;
	}

	protected virtual void PlantShootUpdate()
	{
		thePlantAttackCountDown -= Time.deltaTime;
		if (thePlantAttackCountDown < 0f)
		{
			thePlantAttackCountDown = thePlantAttackInterval;
			thePlantAttackCountDown += Random.Range(-0.1f, 0.1f);
			if (SearchZombie() != null || (board.isScaredyDream && thePlantType == 9))
			{
				if (this is Shooter shooter && UnitVisualEffectBridge.GetOrAdd(gameObject).TryPlaySpineAttack())
					shooter.AnimShoot();
				else
					anim?.SetTrigger("shoot");
				EventManager.TriggerEvent(GameEvent.OnPlantShoot, this);
			}
		}
	}

	public virtual void ProducerUpdate()
	{
	}

	protected void SetBrightness(GameObject obj, float b)
	{
		brightness = b;
		UnitVisualEffectBridge.GetOrAdd(obj).SetBrightness(b);
	}

	public virtual void Recover(int health)
	{
		if (TravelRogueManager.IsLevel && TravelRogueEquipmentRuntime.Instance != null && health > 0)
			health = Mathf.Max(0, Mathf.RoundToInt(health * TravelRogueEquipmentRuntime.Instance.HealingMultiplier(this)));
		thePlantHealth += health;
		if (TravelRogueManager.IsLevel && health > 0)
			EventManager.TriggerEvent(GameEvent.OnPlantRecover, this);
		if (thePlantHealth > thePlantMaxHealth)
		{
			thePlantHealth = thePlantMaxHealth;
		}
		if (shadow != null && board != null && GameAPP.particlePrefab != null && GameAPP.particlePrefab[16] != null)
		{
			Vector3 position = shadow.transform.position;
			position = new Vector3(position.x, position.y + 0.7f, 1f);
			Object.Instantiate(GameAPP.particlePrefab[16], board.transform).transform.position = position;
		}
	}

	public virtual void Crashed()
	{
		if (TravelRoguePlant.HasCrushProtection(this) || this.TryProtectByCaltropPumpkin(currentCrashAttacker))
		{
			return;
		}
		if (isCrashed)
		{
			return;
		}
		isCrashed = true;
		if (TypeMgr.IsPotatoMine(thePlantType) && isAshy && thePlantType != 1015 && thePlantType != 1010)
		{
			return;
		}
		switch (thePlantType)
		{
		case 2:
			GetComponent<CherryBomb>().Bomb();
			break;
		case 1002:
			GetComponent<SunBomb>().Bomb();
			break;
		case 10:
			board.CreateFreeze(shadow.transform.position);
			Die();
			break;
		case 11:
			GetComponent<DoomShroom>().AnimExplode();
			Die();
			break;
		case 1040:
			GetComponent<IceDoom>().AnimExplode();
			Die();
			break;
		case 16:
			GetComponent<Jalapeno>().AnimExplode();
			break;
		case 906:
		case 1060:
		case 1074:
		case 1075:
		case 1487:
			if (currentCrashAttacker != null && (currentCrashAttacker.theZombieType == 44 || currentCrashAttacker.theZombieType == 46))
			{
				break;
			}
			TakeDamage(50);
			if (thePlantHealth <= 0)
			{
				Die();
			}
			return;
		case 13:
		case 15:
		case 17:
		case 1049:
		case 1050:
		case 1051:
		case 1054:
		case 1057:
		case 1066:
			return;
		case 1003:
		case 1010:
		case 1015:
		case 1052:
		case 1053:
			Die();
			break;
		}
		if (board.boxType[thePlantColumn, thePlantRow] == 1)
		{
			Die();
			return;
		}
		if (board.isIZ && !board.isEveStarted)
		{
			GiveSunInIZ();
		}
		Object.Destroy(anim);
		Vector3 position = shadow.transform.position;
		Vector3 originalScale = transform.localScale;
		transform.localScale = new Vector3(originalScale.x, 0.3f * originalScale.y, originalScale.z);
		Vector3 position2 = shadow.transform.position;
		Vector3 vector = position - position2;
		base.transform.position += vector;
		shadow.SetActive(value: false);
		if (Mouse.Instance.thePlantOnGlove == base.gameObject)
		{
			Object.Destroy(Mouse.Instance.theItemOnMouse);
			Mouse.Instance.theItemOnMouse = null;
			Mouse.Instance.thePlantTypeOnMouse = -1;
			Mouse.Instance.thePlantOnGlove = null;
		}
		TryRemoveFromList();
		Collider2D[] components = GetComponents<Collider2D>();
		for (int i = 0; i < components.Length; i++)
		{
			Object.Destroy(components[i]);
		}
		Object.Destroy(base.gameObject, 3f);
		Object.Destroy(this);
	}

	private void GiveSunInIZ()
	{
		if (thePlantType != 4)
		{
			CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0);
			CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0);
			CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0);
			CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0);
		}
	}

	protected virtual bool SearchUniqueZombie(Zombie zombie)
	{
		if (zombie == null || zombie.IsAwaitingVisibleEntrance)
		{
			return false;
		}
		if (zombie.isMindControlled)
		{
			return false;
		}
		int theStatus = zombie.theStatus;
		if (theStatus == 1 || theStatus == 3 || theStatus == 9)
		{
			return false;
		}
		if (thePlantType == 1004)
		{
			return true;
		}
		if (zombie.theStatus == 7)
		{
			return false;
		}
		return true;
	}

	protected bool AttackUniqueZombie(Zombie zombie)
	{
		if (zombie == null || zombie.IsAwaitingVisibleEntrance)
		{
			return false;
		}
		if (zombie.isMindControlled)
		{
			return false;
		}
		int theStatus = zombie.theStatus;
		if (theStatus == 3 || theStatus == 9)
		{
			return false;
		}
		return true;
	}

	public void SetColor(GameObject obj, Color color)
	{
		UnitVisualEffectBridge.GetOrAdd(obj).SetTintColor(color);
	}

	public virtual void TryBeDisable(float timer = 0f, bool force = false)
	{
		if (GameAPP.theGameStatus != 0 && !force) return;
		attributeCountdown = Mathf.Max(attributeCountdown, Mathf.Max(0.5f, timer));
	}

	public virtual void StarUp()
	{
		starUp = true;
		this.SetPlantStatus(PlantStatus.Solar_super);
	}
}

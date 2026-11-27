using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public partial class Board : MonoBehaviour
{
	public static Board Instance;

	public GameObject[] plantArray = new GameObject[256];

	public List<Bullet> bulletArray = new List<Bullet>();

	public List<GameObject> zombieArray = new List<GameObject>();

	public GameObject[] coinArray = new GameObject[1024];

	public GameObject[] griditemArray = new GameObject[256];

	public GameObject[] mowerArray = new GameObject[6];

	public GameObject[] fireLineArray = new GameObject[6];

	public float[] iceRoadX = new float[6] { 15f, 15f, 15f, 15f, 15f, 15f };

	public float[] iceRoadFadeTime = new float[6];

	public int[] roadType = new int[6];

	public int[,] boxType = new int[10, 6];

	public int theSun = 500;

	public int theCurrentNumOfZombieUncontroled;

	public int theTotalNumOfZombie;

	public int theTotalNumOfCoin;

	public float time;

	public float theFallingSunCountDown = 7.5f;

	public float newZombieWaveCountDown = 15f;

	public float nextZombieWaveCountDown = 30f;

	private float hugeWaveCountDown;

	private bool isHugeWave;

	public int theWave;

	public int theMaxWave;

	public int theSurvivalMaxRound;

	public int lockedDifficulty = -1;

	public UnityEngine.Events.UnityEvent DieEvent = new UnityEngine.Events.UnityEvent();

	public int showPlantHealth;

	public bool fallSun = true;

	private bool randomMixReady;

	public void UpdateRandomData(bool showText = false)
	{
		MixData.UpdateRandomMix();
		randomMixReady = true;
		if (showText)
			InGameText.Instance?.ShowText("配方已更新", 5f, -400f);
	}

	public int theCurrentSurvivalRound;

	public bool isEndless;

	public bool isTravel;

	public int currentBulletNum;

	public float zombieTotalHealth;

	public float zombieCurrentHealth;

	public float zombieHealthUpdater;

	public int musicType;

	public float holdOnTime;

	public float iceDoomFreezeTime;

	public bool isIZ;

	public bool isNight;

	public int roadNum = 5;

	public GameObject theInGameUI;

	public CreateZombie createZombie;

	public CreatePlant createPlant;

	public bool droppedAwardOrOver;

	public bool freeCD;

	public bool isEveStart;

	public bool isEveStarted;

	private float eveCountDown;

	private float eveCurrentTime;

	public bool[] disAllowSetZombie = new bool[5];

	public bool isAutoEve;

	public bool isScaredyDream;

	public bool isTowerDefense;

	public GridSystem gridSystem;

	public GameLevel.Scene.BoardSceneLayout SceneLayout { get; private set; }

	public bool IsPool => SceneLayout?.IsPool ?? System.Array.IndexOf(roadType, 1) >= 0;

	internal void ApplySceneLayout(GameLevel.Scene.BoardSceneLayout layout)
	{
		SceneLayout = layout;
		roadNum = layout.Rows;
		boxType = new int[layout.Columns, layout.Rows];
		roadType = new int[layout.Rows];
		mowerArray = new GameObject[layout.Rows];
		fireLineArray = new GameObject[layout.Rows];
		iceRoadX = new float[layout.Rows];
		iceRoadFadeTime = new float[layout.Rows];
		disAllowSetZombie = new bool[layout.Rows];
		for (int row = 0; row < layout.Rows; row++)
		{
			iceRoadX[row] = ClearedIceRoadX;
			roadType[row] = layout.LaneType(row);
			for (int column = 0; column < layout.Columns; column++)
				boxType[column, row] = layout.LegacyTileAt(column, row);
		}

		isNight = boardTag.isNight = layout.IsNight;
		boardTag.isRoof = layout.IsRoof;
		boardTag.isBigMap = layout.Columns > 10 || layout.Rows > 6 || layout.Type == SceneType.BigPool;
		boardTag.freeCamera = layout.HorizontalPan;
		boardTag.isTowerDefence = layout.Type == SceneType.ClassicTowerLawn || layout.Type == SceneType.ClassicTowerLawn2;
		if (layout.IsPool)
			theSun = 250;
		else if (layout.IsNight)
			theSun = 150;
	}

	internal int VisualRow(int row)
	{
		int rows = SceneLayout != null ? SceneLayout.Rows : roadNum;
		return rows <= 6
			? Mathf.Clamp(row, 0, 5)
			: Mathf.Clamp(Mathf.RoundToInt(row * 5f / (rows - 1)), 0, 5);
	}

	internal float ClearedIceRoadX => SceneLayout == null ? 15f : Mathf.Max(15f, SceneLayout.Bounds.xMax + 2f);


	public int globalLightLevel;

	public GridSystem EnsureGridSystem()
	{
		gridSystem = GridSystem.GetOrCreate(this);
		return gridSystem;
	}

	public void AddLightLevel(int delta)
	{
		globalLightLevel += delta;
	}

	public void AddLightLevel(int column, int row, int delta)
	{
		GridSystem gs = EnsureGridSystem();
		BoardGrid g = gs != null ? gs.GetGrid(column, row) : null;
		if (g != null)
		{
			g.lightLevel += delta;
		}
	}

	public void TempAddLightLevel(float duration, int delta = 1)
	{
		if (duration <= 0f || delta == 0) return;
		AddLightLevel(delta);
		if (gameObject.activeInHierarchy)
			StartCoroutine(TempLightLevelRoutine(duration, delta));
	}

	private System.Collections.IEnumerator TempLightLevelRoutine(float duration, int delta)
	{
		yield return new WaitForSeconds(duration);
		AddLightLevel(-delta);
	}

	internal static void TrackInstance(ref GameObject[] instances, GameObject instance)
	{
		for (int i = 0; i < instances.Length; i++)
		{
			if (instances[i] == null)
			{
				instances[i] = instance;
				return;
			}
		}

		int index = instances.Length;
		System.Array.Resize(ref instances, Mathf.Max(1, checked(index * 2)));
		instances[index] = instance;
	}

	private void Awake()
	{
		ModeLifecycle.Attach(this);
		Instance = this;
		if (GameAPP.developerMode)
		{
			freeCD = true;
		}
		createZombie = this.AddComponent<CreateZombie>();
		createPlant = this.AddComponent<CreatePlant>();
		this.AddComponent<CreateCoin>();
		this.AddComponent<CreateBullet>();
		this.AddComponent<Mouse>();
		this.AddComponent<CreateMower>();
		this.AddComponent<PoolMgr>();
		EnsureDamageReporter();
		if (GameLevel.LevelManager.TryGetLevelData(out var levelDataAwake) && levelDataAwake != null)
		{
			this.sceneType = levelDataAwake.SceneType;
			MapData_cs.SceneSettings(this, this.sceneType);
			levelDataAwake.OnBoardAwake(this);
		}
		InGameText.EnsureToastHost();
		if (SceneLayout != null)
		{
			EnsureGridSystem();
			return;
		}
		int sceneType = UIMgr.GetSceneType(GameAPP.theBoardType, GameAPP.theBoardLevel);
		Object.Instantiate(Resources.Load<GameObject>("UI/InGameMenu/Tutor"), GameAPP.canvasUp.transform).name = "Tutor";
		switch (sceneType)
		{
		case 6:
			roadNum = 6;
			break;
		case 7:
			theSun = 150;
			isNight = true;
			roadNum = 6;
			break;
		case 1:
			theSun = 150;
			isNight = true;
			break;
		case 2:
		{
			theSun = 250;
			roadNum = 6;
			roadType[2] = 1;
			roadType[3] = 1;
			for (int i = 0; i < boxType.GetLength(0); i++)
			{
				boxType[i, 2] = 1;
				boxType[i, 3] = 1;
			}
			break;
		}
		}
		if (GameAPP.theBoardType == 1)
		{
			switch (GameAPP.theBoardLevel)
			{
			case 25:
			case 26:
				isScaredyDream = true;
				break;
			case 35:
			case 36:
				TowerMgr.SetBox(GameAPP.theBoardLevel);
				isTowerDefense = true;
				roadNum = 6;
				break;
			}
		}
		if (GameAPP.theBoardType == 2)
		{
			isNight = true;
		}
		EnsureGridSystem();
	}

	private void Start()
	{
		ModeLifecycle.Ready(this);
		if (boardTag.isRandomMix2 && !randomMixReady)
			UpdateRandomData();
		if (SceneLayout != null)
		{
			SetPrePlants();
			if (GameLevel.LevelManager.TryGetLevelData(out var ldScene) && ldScene != null)
			{
				ldScene.OnBoardStart(this);
				return;
			}
		}
		if (isScaredyDream)
		{
			TrySetPrePlant(0, 3, 9);
		}
		if (isIZ)
		{
			theSun = 1000;
			if (GameAPP.theBoardLevel == 1)
			{
				if (!isAutoEve)
				{
					for (int i = 0; i < 5; i++)
					{
						for (int j = 0; j < 5; j++)
						{
							SetEvePlants(i, j);
						}
					}
				}
			}
			else
			{
				MixData.SetPlants(GameAPP.theBoardLevel);
			}
		}
		SetPrePlants();
		if (GameLevel.LevelManager.TryGetLevelData(out var ldStart) && ldStart != null)
		{
			ldStart.OnBoardStart(this);
		}
	}

	private void OnDestroy()
	{
		DieEvent?.Invoke();
		ModeLifecycle.OnBoardDestroyed(this);
		if (Instance == this) Instance = null;
		if (GameAPP.board == gameObject) GameAPP.board = null;
		ReleaseBoardService(ref CreatePlant.Instance);
		ReleaseBoardService(ref CreateZombie.Instance);
		ReleaseBoardService(ref CreateBullet.Instance);
		ReleaseBoardService(ref CreateCoin.Instance);
		ReleaseBoardService(ref Mouse.Instance);
		ReleaseBoardService(ref InitBoard.Instance);
	}

	private void ReleaseBoardService<T>(ref T service) where T : Component
	{
		if (service == null || service.gameObject == gameObject) service = null;
	}

	private void Update()
	{
		time += Time.deltaTime;
		if (GameAPP.theBoardLevel != -1 && GameAPP.theGameStatus == 0)
		{
			IceRoadUpdate();
			if (isIZ && isEveStart && !EveManager.ControlsRounds(this))
			{
				EveUpdate();
			}
			else if (!isIZ && !over)
			{
				LevelUpdate();
			}
			if (controlPlants.Count > 0)
			{
				ControledPlantUpdate();
			}
			TravelMgr.Instance?.OnUpdate();
			if (!over)
			{
				boardVicotry?.OnUpdate(this);
			}
		}
		if (GameAPP.developerMode)
		{
			theSun = 10000;
		}
	}

	private void EveUpdate()
	{
		eveCountDown -= Time.deltaTime;
		eveCurrentTime += Time.deltaTime;
		if (eveCountDown < 0f)
		{
			SetRandomZombies();
			if (eveCurrentTime < 120f)
			{
				eveCountDown = 8f;
			}
			else if (eveCurrentTime < 240f)
			{
				eveCountDown = 7f;
			}
			else if (eveCurrentTime < 360f)
			{
				eveCountDown = 6f;
			}
			else if (eveCurrentTime < 480f)
			{
				eveCountDown = 5f;
			}
			else if (eveCurrentTime < 600f)
			{
				eveCountDown = 4f;
			}
			else if (eveCurrentTime < 720f)
			{
				eveCountDown = 3f;
			}
			else
			{
				eveCountDown = 2f;
			}
		}
	}

	private void SetRandomZombies()
	{
		for (int i = 0; i < 5; i++)
		{
			if (!disAllowSetZombie[i])
			{
				createZombie.SetZombie(0, i, 105);
			}
		}
	}

	public GameObject SetEvePlants(int i, int j, bool fromWheat = false)
	{
		while (true)
		{
			int num = Random.Range(998, 1076);
			switch (num)
			{
			case 1:
			case 1002:
			case 1009:
			case 1022:
			case 1030:
			case 1031:
			case 1033:
			case 1036:
			case 1040:
			case 1041:
			case 1043:
			case 1044:
			case 1045:
			case 1048:
			case 1054:
			case 1057:
			case 1058:
			case 1059:
				continue;
			}
			if (i == 0)
			{
				while (true)
				{
					num = Random.Range(998, 1076);
					switch (num)
					{
					case 1:
					case 18:
					case 1002:
					case 1003:
					case 1006:
					case 1009:
					case 1010:
					case 1011:
					case 1012:
					case 1013:
					case 1014:
					case 1015:
					case 1016:
					case 1021:
					case 1022:
					case 1027:
					case 1028:
					case 1029:
					case 1030:
					case 1031:
					case 1033:
					case 1036:
					case 1039:
					case 1040:
					case 1041:
					case 1043:
					case 1044:
					case 1045:
					case 1048:
					case 1052:
					case 1053:
					case 1054:
					case 1055:
					case 1057:
					case 1058:
					case 1059:
					case 1060:
					case 1073:
						continue;
					}
					break;
				}
			}
			if (num == 999)
			{
				num = 253;
			}
			if (num == 998)
			{
				num = 900;
			}
			if (!CreatePlant.Instance.IsWaterPlant(num) && (!fromWheat || !createPlant.IsPuff(num)))
			{
				if (createPlant.IsPuff(num))
				{
					createPlant.SetPlant(i, j, num);
					createPlant.SetPlant(i, j, num);
				}
				GameObject gameObject = createPlant.SetPlant(i, j, num, null, default(Vector2), isFreeSet: true);
				if (gameObject != null && gameObject.TryGetComponent<PotatoMine>(out var component))
				{
					component.attributeCountdown = 0f;
				}
				return gameObject;
			}
		}
	}

	private void LevelUpdate()
	{
		zombieHealthUpdater += Time.deltaTime;
		if (zombieHealthUpdater > 1f)
		{
			zombieHealthUpdater = 0f;
			UpdateZombieHealth();
		}
		if (boardTag.isSeedRain)
		{
			SeedRainUpdate();
		}
		if (!isNight && !boardTag.isNight && !isTowerDefense
			&& !boardTag.isIndestructible && !boardTag.isConvey && !boardTag.isSeedRain
			&& !boardTag.disableNormalSun && !boardTag.is2048 && !boardTag.isSingle && fallSun)
		{
			SunUpdate();
		}
		MeteoriteUpdate();
		if (boardTag.isHappyRandom || boardTag.ultimateEndless)
		{
			LevelUpUpdate();
		}
		if (boardTag.isSingle)
		{
			SinglePresentUpdate();
		}
		if (boardTag.isRandomMix2)
		{
			UpdateRandomMix2Timer();
		}
		SurvivalPunish();
		if (iceDoomFreezeTime == 0f)
		{
			if (!boardTag.disableSummonZombie)
			{
				NewZombieUpdate();
			}
			return;
		}
		iceDoomFreezeTime -= Time.deltaTime;
		if (iceDoomFreezeTime <= 0f)
		{
			iceDoomFreezeTime = 0f;
		}
	}

	private void IceRoadUpdate()
	{
		for (int i = 0; i < iceRoadFadeTime.Length; i++)
		{
			if (iceRoadFadeTime[i] > 0f)
			{
				iceRoadFadeTime[i] -= Time.deltaTime;
				continue;
			}
			iceRoadFadeTime[i] = 0f;
			iceRoadX[i] = ClearedIceRoadX;
		}
	}

	private void UpdateZombieHealth()
	{
		int num = 0;
		foreach (GameObject item in zombieArray)
		{
			if (item != null)
			{
				Zombie component = item.GetComponent<Zombie>();
				if (!component.isMindControlled)
				{
					num += (int)component.theHealth + component.theFirstArmorHealth + component.theSecondArmorHealth;
				}
			}
		}
		zombieCurrentHealth = num;
	}

	private void SunUpdate()
	{
		theFallingSunCountDown -= Time.deltaTime;
		if (!(theFallingSunCountDown < 0f))
		{
			return;
		}
		int theColumn = Random.Range(3, 9);
		if (GameAPP.theBoardType == 1)
		{
			int theBoardLevel = GameAPP.theBoardLevel;
			if (theBoardLevel == 15 || theBoardLevel == 17 || theBoardLevel == 39)
			{
				CreateCoin.Instance.SetCoin(theColumn, -1, 0, 1);
				CreateCoin.Instance.SetCoin(theColumn, -1, 0, 1);
				CreateCoin.Instance.SetCoin(theColumn, -1, 0, 1);
			}
		}
		CreateCoin.Instance.SetCoin(theColumn, -1, 0, 1);
		theFallingSunCountDown = 7.5f;
	}

	private void NewZombieUpdate()
	{
		if (boardTag.disableSummonZombie || theWave >= theMaxWave)
		{
			return;
		}
		newZombieWaveCountDown -= Time.deltaTime;
		holdOnTime += Time.deltaTime;
		if (zombieCurrentHealth < zombieTotalHealth / Random.Range(3.5f, 4f) && theWave > 0 && holdOnTime > 6f)
		{
			newZombieWaveCountDown = -1f;
			holdOnTime = 0f;
		}
		if (!(newZombieWaveCountDown < 0f))
		{
			return;
		}
		if (theWave == 0)
		{
			InGameUIMgr.Instance.LevProgress.SetActive(value: true);
			InGameUIMgr.Instance.LevelName2.SetActive(value: false);
			InGameUIMgr.Instance.LevelName3.SetActive(value: true);
		}
		if ((theWave + 1) % 10 == 0)
		{
			if (!isHugeWave)
			{
				isHugeWave = true;
				GameAPP.PlaySound(32);
				GameObject gameObject = Resources.Load<GameObject>("Board/RSP/HugeWavePrefab");
				if (gameObject == null)
				{
					Debug.LogError("hugeWavePrefab预制体加载错误");
				}
				GameObject obj = Object.Instantiate(gameObject);
				obj.name = gameObject.name;
				obj.transform.SetParent(base.transform);
			}
			hugeWaveCountDown += Time.deltaTime;
			if (hugeWaveCountDown > 5f)
			{
				hugeWaveCountDown = 0f;
			}
		}
		if (hugeWaveCountDown != 0f)
		{
			return;
		}
		theWave++;
		EventManager.TriggerEvent(GameEvent.BoardWaveAdd);
		isHugeWave = false;
		if (theWave == 1)
		{
			GameAPP.PlaySound(34);
		}
		if (theWave == theMaxWave)
		{
			GameAPP.PlaySound(33);
			GameObject gameObject2 = Resources.Load<GameObject>("Board/RSP/FinalWavePrefab");
			if (gameObject2 == null)
			{
				Debug.LogError("finalWavePrefab预制体加载错误");
			}
			GameObject obj2 = Object.Instantiate(gameObject2);
			obj2.name = gameObject2.name;
			obj2.transform.SetParent(base.transform);
		}
		if (theWave % 10 == 0)
		{
			GameAPP.PlaySound(35);
		}
		zombieTotalHealth = 0f;
		if (GameLevel.LevelManager.TryGetLevelData(out var ldWave) && ldWave != null && ldWave.CustomSpawn(this))
		{
			EventManager.TriggerEvent(GameEvent.SpawnOver);
			if (TravelRogueManager.IsLevel) TravelRogueManager.Instance?.OnWaveStarted();
			zombieCurrentHealth += zombieTotalHealth;
			newZombieWaveCountDown = nextZombieWaveCountDown;
			return;
		}
		bool usesTowerData = GameAPP.theBoardType == 9
			|| (GameAPP.theBoardType == 3 && (GameAPP.theBoardLevel == 11 || GameAPP.theBoardLevel == 31 || GameAPP.theBoardLevel == 32));
		if (usesTowerData || isTowerDefense)
		{
			int count = 0;
			for (int i = 0; i < InitZombieList.zombieList.GetLength(0); i++)
			{
				if (InitZombieList.zombieList[i, theWave] != -1) count++;
			}
			int[] rows = PickUniqueRandomNumbers(0, roadNum - 1, count);
			int nextRow = 0;
			for (int j = 0; j < InitZombieList.zombieList.GetLength(0); j++)
			{
				if (InitZombieList.zombieList[j, theWave] == -1) continue;
				int num2 = InitZombieList.zombieList[j, theWave];
				int row = rows[nextRow++];
				if (usesTowerData)
				{
					row = Mathf.Clamp(TowerData.GetRow(GameAPP.theBoardLevel, theWave, (ZombieType)num2), 0, Mathf.Max(0, Mathf.Min(roadNum, roadType.Length) - 1));
					num2 = (int)TowerData.GetZombieTypeInRow(GameAPP.theBoardLevel, row, (ZombieType)num2);
					if (roadType[row] == 1 && !CreateZombie.CanSpawnOnWater(num2))
					{
						int safeLand = -1;
						int limit = Mathf.Min(roadNum, roadType.Length);
						for (int r = 0; r < limit; r++)
							if (roadType[r] != 1) { safeLand = r; break; }
						if (safeLand >= 0) row = safeLand;
					}
				}
				else
				{
					row = Mathf.Clamp(TowerMgr.GetZombieRow(GameAPP.theBoardLevel, theWave), 0, Mathf.Max(0, Mathf.Min(roadNum, roadType.Length) - 1));
				}
				SpawnAndCountWaveZombie(num2, row);
			}
			if (EvolutionModeDirector.ExtendedWavesEnabled)
				SpawnExtendedWaveZombies();
			zombieCurrentHealth += zombieTotalHealth;
		}
		else
		{
			boardSpawner.SummonZombies(theWave);
			if (EvolutionModeDirector.ExtendedWavesEnabled)
			{
				float beforeExtended = zombieTotalHealth;
				SpawnExtendedWaveZombies();
				zombieCurrentHealth += Mathf.Max(0f, zombieTotalHealth - beforeExtended);
			}
		}
		EventManager.TriggerEvent(GameEvent.SpawnOver);
		if (TravelRogueManager.IsLevel) TravelRogueManager.Instance?.OnWaveStarted();
		newZombieWaveCountDown = nextZombieWaveCountDown;
	}

	private void SpawnExtendedWaveZombies()
	{
		foreach (int id in InitZombieList.GetExtendedWaveCandidates(theWave, theMaxWave))
		{
			if (!Port41ContentBootstrap.TryGetZombieEntry(id, out _) || GameAPP.zombiePrefab[id] == null)
				continue;

			bool extendedWater = (id == 14 || id == 17 || id == 19 || id == 200 || id == 51
				|| TypeMgr.WaterZombie((ZombieType)id)) && !TypeConfiguration.ToLand.ContainsKey(id);
			int row = FindExtendedWaveRow(id, extendedWater);
			if (row >= 0)
				SpawnAndCountWaveZombie(id, row, ignoreTerrain: id == 51);
		}
	}

	private int FindExtendedWaveRow(int id, bool needsWater)
	{
		int rowCount = Mathf.Min(roadNum, roadType.Length);
		bool canEnterWater = CreateZombie.CanSpawnOnWater(id) || (id == 51 && EvolutionModeDirector.ExtendedWavesEnabled);
		if (GameAPP.theBoardType == 9
			|| (GameAPP.theBoardType == 3 && (GameAPP.theBoardLevel == 11 || GameAPP.theBoardLevel == 31 || GameAPP.theBoardLevel == 32)))
		{
			int row = TowerData.GetRow(GameAPP.theBoardLevel, theWave, (ZombieType)id);
			int converted = (int)TowerData.GetZombieTypeInRow(GameAPP.theBoardLevel, row, (ZombieType)id);
			return row >= 0 && row < rowCount && IsExtendedWaveRowAllowed(row, needsWater, CreateZombie.CanSpawnOnWater(converted)) ? row : -1;
		}
		if (isTowerDefense)
		{
			int row = TowerMgr.GetZombieRow(GameAPP.theBoardLevel, theWave);
			return row >= 0 && row < rowCount && IsExtendedWaveRowAllowed(row, needsWater, canEnterWater) ? row : -1;
		}

		int selectedRow = -1;
		int eligibleCount = 0;
		for (int row = 0; row < rowCount; row++)
		{
			if (IsExtendedWaveRowAllowed(row, needsWater, canEnterWater) && Random.Range(0, ++eligibleCount) == 0)
				selectedRow = row;
		}
		return selectedRow;
	}

	private bool IsExtendedWaveRowAllowed(int row, bool needsWater, bool canEnterWater)
	{
		return roadType[row] == 1 ? canEnterWater : !needsWater;
	}

	internal void SpawnAndCountWaveZombie(int id, int row, bool ignoreTerrain = false)
	{
		GameObject unit = SpawnWaveZombieCore(id, row, ignoreTerrain);
		if (unit == null) return;
		Zombie component = unit.GetComponent<Zombie>();
		if (isTowerDefense)
		{
			float multiplier = 1f + theWave / 10f;
			component.theHealth *= multiplier;
			component.theFirstArmorHealth = (int)(component.theFirstArmorHealth * multiplier);
			component.theSecondArmorHealth = (int)(component.theSecondArmorHealth * multiplier);
			component.theMaxHealth = (int)component.theHealth;
			component.theFirstArmorMaxHealth = component.theFirstArmorHealth;
			component.theSecondArmorMaxHealth = component.theSecondArmorHealth;
		}
		zombieTotalHealth += (int)component.theHealth + component.theFirstArmorHealth + component.theSecondArmorHealth;
	}

	internal GameObject SpawnWaveZombie(int id, int row) => SpawnWaveZombieCore(id, row, ignoreTerrain: false);

	private GameObject SpawnWaveZombieCore(int id, int row, bool ignoreTerrain)
	{
		if (id == 45)
		{
			foreach (var item in plantArray)
			{
				if (item == null || !item.activeSelf || !item.TryGetComponent<Plant>(out var target)
					|| target.thePlantRow != row || target.thePlantHealth <= 0)
					continue;

				var unit = createZombie.SetZombie(0, row, id);
				if (unit != null)
				{
					// The drop checks proximity from the body. Keep its separate Shadow at lawn height.
					var shadow = unit.GetComponent<Zombie>().shadow.transform;
					var landing = target.transform.position;
					var groundPosition = shadow.position + Vector3.right * (landing.x - unit.transform.position.x);
					unit.transform.position = new Vector3(landing.x, landing.y, unit.transform.position.z);
					shadow.position = groundPosition;
				}
				return unit;
			}
		}
		return ignoreTerrain
			? createZombie.SetZombie(0, row, id, 0f, false, true)
			: createZombie.SetZombie(0, row, id);
	}

	private int GetRandomLandRow() => boardSpawner.GetRandomLandRow();

	private int[] PickUniqueRandomNumbers(int min, int max, int count)
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < count; i++)
		{
			if (i % (max + 1) == 0 && i != 0)
			{
				list2.Clear();
			}
			int item;
			do
			{
				item = Random.Range(min, max + 1);
			}
			while (list2.Contains(item));
			list2.Add(item);
			list.Add(item);
		}
		return list.ToArray();
	}

	public bool IsPlantingBlocked(int column, int row) => IsPlantingBlocked(column, row, -1);

	public bool IsPlantingBlocked(int column, int row, int seedType)
	{
		foreach (var entry in griditemArray)
			if (entry != null && entry.TryGetComponent<GridItem>(out var item)
				&& item.theItemColumn == column && item.theItemRow == row && !item.CanPlant(seedType))
				return true;
		return false;
	}

	public bool HasClimbingLadder(Plant plant)
	{
		if (plant == null || (!plant.isPumpkin && !TypeMgr.IsNut(plant.thePlantType)))
			return false;
		foreach (var entry in griditemArray)
			if (entry != null && entry.TryGetComponent<GridLadder>(out var ladder)
				&& ladder.theItemColumn == plant.thePlantColumn && ladder.theItemRow == plant.thePlantRow)
				return true;
		return false;
	}

	public void ApplyGridHeat(int row, int heat = 500)
	{
		if (row < 0 || row >= roadNum || row >= iceRoadX.Length || heat <= 0)
			return;
		iceRoadX[row] = ClearedIceRoadX;
		iceRoadFadeTime[row] = 0f;
		foreach (var entry in griditemArray)
		{
			if (entry == null || !entry.TryGetComponent<GridItem>(out var item) || item.theItemRow != row)
				continue;
			if (item is FreezedPlant ice)
				ice.ApplyHeat(heat);
			else if (item is Crater crater)
				crater.RecoverFromAsh(heat >= 2000 ? 180f : 45f);
		}
	}

	public void SetDoom(int theColumn, int theRow, bool setPit, Vector2 position)
		=> SetDoom(theColumn, theRow, setPit, position, 1f);

	internal void SetDoom(int theColumn, int theRow, bool setPit, Vector2 position, float damageMultiplier)
	{
		var effect = Object.Instantiate(GameAPP.particlePrefab[25], position, Quaternion.identity, base.transform);
		if (effect.TryGetComponent<Doom>(out var doom)) doom.maLiangDamageMultiplier = damageMultiplier;
		ScreenShake.TriggerShake();
		GameAPP.PlaySound(41);
		if (!setPit)
		{
			return;
		}
		if (boxType[theColumn, theRow] != 1)
		{
			if (isNight)
			{
				GridItem.CreateGridItem(theColumn, theRow, 1);
			}
			else
			{
				GridItem.CreateGridItem(theColumn, theRow, 0);
			}
		}
		GameObject[] array = plantArray;
		foreach (GameObject gameObject in array)
		{
			if (gameObject != null)
			{
				Plant component = gameObject.GetComponent<Plant>();
				if (component.thePlantRow == theRow && component.thePlantColumn == theColumn)
				{
					component.Die();
				}
			}
		}
	}

	public void CreateExplode(Vector2 v, int theRow)
	{
		GameObject gameObject = GameAPP.particlePrefab[2];
		GameObject obj = Object.Instantiate(gameObject, v, Quaternion.identity, base.transform);
		obj.name = gameObject.name;
		obj.GetComponent<BombCherry>().bombRow = theRow;
		ScreenShake.TriggerShake();
		GameAPP.PlaySound(40);
	}

	public void CreateFreeze(Vector2 pos) => CreateFreeze(pos, 1f);

	internal void CreateFreeze(Vector2 pos, float damageMultiplier)
	{
		ZombieBall.RemoveCounteredBalls(this, Obstacle.ObstacleType.FireBall);
		UltimateFurnace.AddIceShroomEssence(this);
		List<Zombie> list = new List<Zombie>();
		foreach (GameObject item in zombieArray)
		{
			if (item != null)
			{
				Zombie component = item.GetComponent<Zombie>();
				if (component.theStatus != 1 && !component.isMindControlled)
				{
					list.Add(component);
				}
			}
		}
		foreach (Zombie item2 in list)
		{
			item2.SetFreeze(4f);
			item2.TakeDamage(1, Mathf.RoundToInt(20 * damageMultiplier));
		}
		GameAPP.PlaySound(67);
		Object.Instantiate(Resources.Load<GameObject>("Particle/Prefabs/IceShroomExplode"), pos, Quaternion.identity, base.transform);
	}

	public void CreateFireLine(int row) => CreateFireLine(row, 1f);

	internal void CreateFireLine(int row, float damageMultiplier)
	{
		ZombieBall.RemoveCounteredBalls(this, Obstacle.ObstacleType.IceBall, row);
		GameAPP.PlaySound(42);
		ScreenShake.TriggerShake();
		if (fireLineArray[row] == null)
		{
			GameObject original = Resources.Load<GameObject>("Particle/Anim/FineLine/FireLine");
			float num = SceneLayout != null ? SceneLayout.HeightAtX(row, 0f)
				: base.transform.Find("floor" + row).transform.position.y + 0.3f;
			num = ((roadNum != 5) ? (2.2f - 1.45f * (float)row) : (1.9f - 1.7f * (float)row));
			Vector2 vector = new Vector2(-6f, num);
			GameObject obj = Object.Instantiate(original, vector, Quaternion.identity, base.transform);
			obj.GetComponent<FireLineMgr>().theFireRow = row;
			foreach (Transform item in obj.transform)
			{
				item.GetComponent<SpriteRenderer>().sortingLayerName = $"particle{row}";
				item.GetComponent<SpriteRenderer>().sortingOrder += 1000;
			}
		}
		else
		{
			Object.Destroy(fireLineArray[row]);
			fireLineArray[row] = null;
			CreateFireLine(row, damageMultiplier);
		}
		List<Zombie> list = new List<Zombie>();
		foreach (GameObject item2 in zombieArray)
		{
			if (item2 != null)
			{
				Zombie component = item2.GetComponent<Zombie>();
				if (component.theZombieRow == row && !component.isMindControlled)
				{
					list.Add(component);
				}
			}
		}
		foreach (Zombie item3 in list)
		{
			int theZombieType = item3.theZombieType;
			if ((theZombieType == 16 || theZombieType == 18 || theZombieType == 201) && damageMultiplier >= 1f)
			{
				item3.Die(2);
				continue;
			}
			item3.Warm();
			int damage = Mathf.RoundToInt(1800 * damageMultiplier);
			if (item3.theHealth > damage)
			{
				item3.TakeDamage(10, damage);
			}
			else
			{
				item3.Charred();
			}
		}
		GameObject[] array = plantArray;
		foreach (GameObject gameObject in array)
		{
			if (gameObject != null)
			{
				Plant component2 = gameObject.GetComponent<Plant>();
				if (component2.thePlantRow == row && component2.thePlantType == 1073)
				{
					component2.Recover(1000);
				}
			}
		}
		ApplyGridHeat(row, int.MaxValue);
	}

	public bool YellowFirePea(Bullet bullet, Plant torch, bool fromThreeTorch = false)
	{
		if (bullet.fireLevel < 1)
		{
			GameAPP.PlaySound(61);
			bullet.fireLevel = 1;
			bullet.isHot = true;
			if (fromThreeTorch)
			{
				bullet.theBulletDamage = 30;
				bullet.isFromThreeTorch = true;
			}
			else
			{
				bullet.theBulletDamage = 40;
			}
			bullet.torchWood = torch.gameObject;
			KillSprite(bullet.gameObject);
			if (bullet.fireParticle != null)
			{
				Object.Destroy(bullet.fireParticle);
			}
			bullet.fireParticle = Object.Instantiate(GameAPP.bulletPrefab[25], bullet.transform.position, Quaternion.identity);
			bullet.fireParticle.transform.SetParent(bullet.transform);
			if (fromThreeTorch)
			{
				Vector2 vector = bullet.fireParticle.transform.localScale;
				bullet.fireParticle.transform.localScale = new Vector3(vector.x * 0.75f, vector.y * 0.75f);
			}
			CreateBullet.Instance.SetLayer(bullet.theBulletRow, bullet.fireParticle);
			return true;
		}
		return false;
	}

	public void OrangeFirePea(Bullet bullet, Plant torch)
	{
		if (bullet.fireLevel < 2)
		{
			GameAPP.PlaySound(61);
			bullet.fireLevel = 2;
			bullet.isHot = true;
			if (bullet.isFromThreeTorch)
			{
				bullet.theBulletDamage = 45;
			}
			else
			{
				bullet.theBulletDamage = 60;
			}
			bullet.torchWood = torch.gameObject;
			KillSprite(bullet.gameObject);
			if (bullet.fireParticle != null)
			{
				Object.Destroy(bullet.fireParticle);
			}
			bullet.fireParticle = Object.Instantiate(GameAPP.bulletPrefab[26], bullet.transform.position, Quaternion.identity);
			bullet.fireParticle.transform.SetParent(bullet.transform);
			if (bullet.isFromThreeTorch)
			{
				Vector2 vector = bullet.fireParticle.transform.localScale;
				bullet.fireParticle.transform.localScale = new Vector3(vector.x * 0.75f, vector.y * 0.75f);
			}
			CreateBullet.Instance.SetLayer(bullet.theBulletRow, bullet.fireParticle);
		}
	}

	public bool RedFirePea(Bullet bullet, Plant torch)
	{
		if (bullet.fireLevel < 3)
		{
			GameAPP.PlaySound(61);
			bullet.fireLevel = 3;
			bullet.isHot = true;
			if (bullet.isFromThreeTorch)
			{
				bullet.theBulletDamage = 60;
			}
			else
			{
				bullet.theBulletDamage = 80;
			}
			bullet.torchWood = torch.gameObject;
			KillSprite(bullet.gameObject);
			if (bullet.fireParticle != null)
			{
				Object.Destroy(bullet.fireParticle);
			}
			bullet.fireParticle = Object.Instantiate(GameAPP.bulletPrefab[27], bullet.transform.position, Quaternion.identity);
			bullet.fireParticle.transform.SetParent(bullet.transform);
			if (bullet.isFromThreeTorch)
			{
				Vector2 vector = bullet.fireParticle.transform.localScale;
				bullet.fireParticle.transform.localScale = new Vector3(vector.x * 0.75f, vector.y * 0.75f);
			}
			CreateBullet.Instance.SetLayer(bullet.theBulletRow, bullet.fireParticle);
			return true;
		}
		return false;
	}

	public void FirePuffPea(Bullet bullet, Plant torch)
	{
		if (bullet.fireLevel < 1)
		{
			GameAPP.PlaySound(61);
			bullet.fireLevel = 1;
			bullet.isHot = true;
			bullet.theBulletDamage = 40;
			bullet.torchWood = torch.gameObject;
			KillSprite(bullet.gameObject);
			if (bullet.fireParticle != null)
			{
				Object.Destroy(bullet.fireParticle);
			}
			bullet.fireParticle = Object.Instantiate(GameAPP.bulletPrefab[19], bullet.transform.position, Quaternion.identity);
			bullet.fireParticle.transform.SetParent(bullet.transform);
			CreateBullet.Instance.SetLayer(bullet.theBulletRow, bullet.fireParticle);
		}
	}

	public bool FireCherry(Bullet bullet, Plant torch)
	{
		if (bullet.fireLevel < 1)
		{
			GameAPP.PlaySound(61);
			bullet.fireLevel = 1;
			bullet.isHot = true;
			bullet.theBulletDamage = 120;
			bullet.torchWood = torch.gameObject;
			KillSprite(bullet.gameObject);
			if (bullet.fireParticle != null)
			{
				Object.Destroy(bullet.fireParticle);
			}
			bullet.fireParticle = Object.Instantiate(GameAPP.bulletPrefab[31], bullet.transform.position, Quaternion.identity);
			bullet.fireParticle.transform.SetParent(bullet.transform);
			CreateBullet.Instance.SetLayer(bullet.theBulletRow, bullet.fireParticle);
			return true;
		}
		return false;
	}

	private void KillSprite(GameObject obj)
	{
		if (obj.name == "Shadow")
		{
			return;
		}
		if (obj.TryGetComponent<SpriteRenderer>(out var component))
		{
			component.enabled = false;
		}
		if (obj.transform.childCount <= 0)
		{
			return;
		}
		foreach (Transform item in obj.transform)
		{
			KillSprite(item.gameObject);
		}
	}

	public void EnterNextRound()
	{
		if (TravelRogueManager.IsLevel && TravelRogueManager.Instance != null)
		{
			TravelRogueManager.Instance.CompleteRound();
			return;
		}
		GameAPP.PlaySound(32);
		GameAPP.music.Stop();
		GameAPP.musicDrum.Stop();
		InGameText.Instance.EnableText("更多的僵尸要来了！", 3f);
		foreach (GameObject item in zombieArray)
		{
			if (item != null)
			{
				item.GetComponent<Zombie>().Die(2);
			}
		}
		if ((isTravel || boardTag.isTravel) && TravelMgr.Instance?.data != null)
		{
			float roundPts = 1000f;
			if (TravelMgr.Instance.data.Invest)
			{
				int r = Mathf.Max(1, theCurrentSurvivalRound);
				roundPts += (r + 19) * 100f;
			}
			if (TravelMgr.Instance.data.curseMode || TravelMgr.Instance.data.travelDifficulty == TravelDifficulty.Curse)
			{
				roundPts *= 1.5f;
			}
			GetPoint(roundPts, false, false, null, true);
		}
		if ((isTravel || boardTag.isTravel) && TravelBuffMenu.ShowRoundRewards(this)) return;
		if (!isTravel)
		{
			Invoke("StartNextRound", 3f);
		}
		else
		{
			Invoke("Travel", 3f);
		}
	}

	private void Travel()
	{
		if (this != Instance || !isActiveAndEnabled) return;
		if (TravelLevelData.IsActive)
		{
			AdvanceCustomTravelRound();
			return;
		}
		if (theCurrentSurvivalRound == 3 || theCurrentSurvivalRound == 6)
		{
			theCurrentSurvivalRound++;
			ShowChoice(theCurrentSurvivalRound);
		}
		else
		{
			StartNextRound();
		}
	}

	private void ShowChoice(int round)
	{
		Object.Instantiate(Resources.Load<GameObject>("UI/InGameMenu/Travel/TravelMenu"), GameAPP.canvasUp.transform);
		if (round == 7)
		{
			TravelMenuMgr.Instance.ChangeText(1);
		}
		Time.timeScale = 0f;
		GameAPP.theGameStatus = 2;
	}

	public void ChoiceOver()
	{
		Invoke("DarkQuit", 4f);
	}

	public void DarkQuit()
	{
		if (this != Instance || !isActiveAndEnabled) return;
		Object.Instantiate(Resources.Load<GameObject>("UI/DarkQuit"));
		Invoke("DelayNextRound", 1f);
		SaveMgr.SaveBoard(GameAPP.theBoardLevel);
	}

	public void DelayNextRound()
	{
		if (this != Instance || !isActiveAndEnabled) return;
		Object.Instantiate(Resources.Load<GameObject>("UI/DarkEnter"));
		GameAPP.ClearItemInCanvas();
		UIMgr.EnterTravelGame(GameAPP.theBoardType, GameAPP.theBoardLevel, theCurrentSurvivalRound);
		Object.Destroy(base.gameObject);
	}

	private void StartNextRound()
	{
		if (this != Instance || !isActiveAndEnabled) return;
		droppedAwardOrOver = false;
		GameAPP.theGameStatus = 2;
		theWave = 0;
		newZombieWaveCountDown = 6f;
		theCurrentSurvivalRound++;
		TryGetComponent<EndlessShooting>(out var endlessShooting);
		if (endlessShooting == null && ((GameAPP.theBoardType == 3 && GameAPP.theBoardLevel == 22) || (GameAPP.theBoardType == 1 && GameAPP.theBoardLevel == 149)))
			endlessShooting = gameObject.AddComponent<EndlessShooting>();
		if (endlessShooting != null) endlessShooting.GetCards();
		if (PoolEndlessStrategy.IsActive) PoolEndlessStrategy.PrepareNextRound(this);
		GameAPP.ChangeMusic(1);
		InitZombieList.InitZombie(GameAPP.theBoardType, GameAPP.theBoardLevel, theCurrentSurvivalRound);
		foreach (Transform item in GameAPP.canvasUp.transform)
		{
			if (item.name != "Tutor")
			{
				Object.Destroy(item.gameObject);
			}
		}
		foreach (Transform item2 in GameAPP.canvas.transform)
		{
			Object.Destroy(item2.gameObject);
		}
		foreach (GameObject item3 in zombieArray)
		{
			if (item3 != null)
			{
				Zombie component = item3.GetComponent<Zombie>();
				if (component.isMindControlled)
				{
					component.Die(2);
				}
			}
		}
		Time.timeScale = GameAPP.gameSpeed;
		Mouse.Instance.ClearItemOnMouse(clearItem: true);
		Object.Destroy(Mouse.Instance.plantShadow);
		InitBoard.Instance.InitSelectUI();
		theMaxWave = InitZombieList.theMaxWave;
		InitBoard.Instance.StartInit();
		InGameUIMgr.Instance.SetIntroLevelName($"第{theCurrentSurvivalRound - 1}已完成");
		if (endlessShooting != null && SaveInfo.Instance != null)
		{
			var esData = new SurvivalData
			{
				cardOnBank = new List<MixData.PlantType>(endlessShooting.cardOnBank),
				boardData = new SaveBoardData
				{
					theCurrentSurvivalRound = theCurrentSurvivalRound,
					theBoardSun = theSun,
					theWave = theWave,
					theBoardMoney = theMoney,
					theBoardPoints = thePoints
				}
			};
			SaveInfo.Instance.SaveSurvivalData(esData, GameAPP.theBoardLevel);
		}
		if (PoolEndlessStrategy.IsActive)
		{
			PoolEndlessStrategy.SaveCheckpoint(this);
		}
		else if (UsesLegacyPoolEndlessCheckpoint)
		{
			SaveTheEndless();
		}
		else
		{
			SaveMgr.SaveBoard(GameAPP.theBoardLevel);
		}
	}

	private bool customTravelTransitionInProgress;

	internal bool SaveCustomTravelCheckpoint(bool preservePrevious = true)
	{
		var saves = SaveInfo.Instance;
		if (saves == null || !TravelLevelData.IsActive || this != Instance) return false;
		var checkpoint = CaptureCustomTravelCheckpoint(theCurrentSurvivalRound);
		return saves.TrySaveCustomTravelCheckpoint(checkpoint, preservePrevious);
	}

	private SurvivalData CaptureCustomTravelCheckpoint(int round)
	{
		var travel = TravelMgr.Instance;
		var field = SaveBoardData.Capture(this);
		field.theCurrentSurvivalRound = Mathf.Max(1, round);
		field.theWave = 0;
		return new SurvivalData
		{
			boardData = field,
			travelData = travel?.data,
			savedTime = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds()
		};
	}

	private void AdvanceCustomTravelRound()
	{
		if (this != Instance || !isActiveAndEnabled || customTravelTransitionInProgress) return;
		customTravelTransitionInProgress = true;
		int round = theCurrentSurvivalRound + 1;
		if (round > 21 && TravelMgr.Instance?.data?.travelProcess == TravelProcess.Round)
		{
			round = 2;
			theSun = 5000;
		}
		ModeLifecycle.Exit();
		var checkpoint = CaptureCustomTravelCheckpoint(round);
		var saves = SaveInfo.Instance;
		if (saves != null) saves.TrySaveCustomTravelCheckpoint(checkpoint);
		UIResourcesLoader.PopAll();
		UIMgr.EnterCustomTravelRound(checkpoint);
	}

	private static bool UsesLegacyPoolEndlessCheckpoint =>
		GameAPP.theBoardType == (int)LevelType.Survival
		&& GameAPP.theBoardLevel == (int)SurvivalLevel.PoolEndless;

	public void SaveTheEndless()
	{
		var saves = SaveInfo.Instance;
		if (!UsesLegacyPoolEndlessCheckpoint || this != Instance || saves == null) return;
		PlantsInLevel.SaveBoard();
		saves.SaveEndlessData();
	}

	public void ClearTheBoard()
	{
		if (this != Instance) return;
		var saves = SaveInfo.Instance;
		if (TravelLevelData.IsActive)
		{
			if (saves != null) saves.ClearCustomTravelCheckpoint();
			return;
		}
		if (PoolEndlessStrategy.IsActive)
		{
			if (saves != null) saves.ClearTypedSurvivalCheckpoint(GameAPP.theBoardLevel);
			return;
		}
		if (GameAPP.theBoardType != (int)LevelType.Survival) return;
		if (UsesLegacyPoolEndlessCheckpoint)
		{
			PlantsInLevel.ClearBoard();
			if (saves != null) saves.ClearEndlessCheckpoint();
			return;
		}
		SaveMgr.ClearBoard(GameAPP.theBoardLevel);
		if (GameAPP.theBoardLevel == (int)SurvivalLevel.UltimateEndless && saves != null)
			saves.ClearTypedSurvivalCheckpoint(GameAPP.theBoardLevel);
	}

	public void EnterEndlessGame()
	{
		isEndless = true;
		SaveInfo.Instance?.LoadEndLessData();
		if (PlantsInLevel.LoadBoard())
		{
			InitZombieList.InitZombie(GameAPP.theBoardType, GameAPP.theBoardLevel, theCurrentSurvivalRound);
			return;
		}
		Instance.theCurrentSurvivalRound = 1;
		InitZombieList.InitZombie(GameAPP.theBoardType, GameAPP.theBoardLevel, 1);
	}

	private GameObject TrySetPrePlant(int col, int row, int plantId)
	{
		var creator = createPlant != null ? createPlant : CreatePlant.Instance;
		if (creator == null) return null;
		EnsureGridSystem();
		int maxCols = boxType != null ? boxType.GetLength(0) : 10;
		int maxRows = boxType != null ? Mathf.Min(Mathf.Max(1, roadNum), boxType.GetLength(1)) : Mathf.Max(1, roadNum);
		if (col < 0 || col >= maxCols || row < 0 || row >= maxRows) return null;
		if (GameAPP.plantPrefab[plantId] == null) return null;
		if (plantId == 27 || plantId == 12)
		{
			var existing = Lawnf.Get1x1Plants(col, row);
			if (existing != null)
			{
				for (int i = 0; i < existing.Count; i++)
				{
					if (existing[i] != null && existing[i].thePlantType == plantId)
						return existing[i].gameObject;
				}
			}
		}
		return creator.SetPlant(col, row, plantId);
	}

	private void SetPrePlants()
	{
		if (boardTag.isLookStar && !isScaredyDream)
		{
			TrySetPrePlant(0, 3, 9);
		}
		if (boardTag.isRoof && !isIZ)
		{
			for (int c = 0; c < 3; c++)
			{
				for (int r = 0; r < roadNum; r++)
				{
					TrySetPrePlant(c, r, 27);
				}
			}
		}

		if (GameAPP.theBoardType == 0)
		{
			if (GameAPP.theBoardLevel == 37)
			{
				for (int c = 3; c < 5; c++)
				{
					for (int r = 0; r < Mathf.Min(5, roadNum); r++)
					{
						TrySetPrePlant(c, r, 27);
					}
				}
			}
			return;
		}

		if (GameAPP.theBoardType == 3)
		{
			if (GameAPP.theBoardLevel == 11)
			{
				TrySetPrePlant(0, 0, 1109);
			}
			return;
		}

		if (GameAPP.theBoardType == 1)
		{
			switch (GameAPP.theBoardLevel)
			{
			case 1:
				TrySetPrePlant(0, 1, 901);
				TrySetPrePlant(0, 3, 901);
				break;
			case 2:
				TrySetPrePlant(0, 1, 901);
				TrySetPrePlant(0, 3, 901);
				TrySetPrePlant(1, 1, 902);
				TrySetPrePlant(1, 3, 902);
				break;
			case 3:
				TrySetPrePlant(0, 1, 900);
				TrySetPrePlant(0, 3, 900);
				break;
			case 4:
				TrySetPrePlant(0, 1, 904);
				TrySetPrePlant(0, 3, 904);
				break;
			case 5:
				TrySetPrePlant(3, 1, 903);
				TrySetPrePlant(3, 4, 903);
				break;
			case 6:
				TrySetPrePlant(3, 2, 12);
				TrySetPrePlant(3, 3, 12);
				TrySetPrePlant(3, 2, 903);
				TrySetPrePlant(3, 3, 903);
				TrySetPrePlant(0, 1, 904);
				TrySetPrePlant(0, 4, 904);
				TrySetPrePlant(1, 1, 900);
				TrySetPrePlant(1, 4, 900);
				TrySetPrePlant(0, 0, 901);
				TrySetPrePlant(0, 5, 901);
				TrySetPrePlant(1, 0, 902);
				TrySetPrePlant(1, 5, 902);
				break;
			case 31:
				SetSuperTorch();
				break;
			case 32:
				SetSuperKelp();
				break;
			case 40:
			case 41:
				TrySetPrePlant(0, 1, 0);
				TrySetPrePlant(1, 1, 18);
				TrySetPrePlant(0, 3, 9);
				TrySetPrePlant(1, 3, 5);
				TrySetPrePlant(0, 2, 23);
				break;
			case 45:
				TrySetPrePlant(1, 1, 909);
				TrySetPrePlant(1, 4, 909);
				TrySetPrePlant(7, 1, 20);
				TrySetPrePlant(7, 4, 20);
				break;
			case 46:
				TrySetPrePlant(6, 1, 910);
				TrySetPrePlant(6, 4, 910);
				break;
			case 50:
				TrySetPrePlant(0, 0, 1109);
				break;
			case 51:
				TrySetPrePlant(7, 1, 911);
				TrySetPrePlant(7, 4, 911);
				break;
			case 54:
				TrySetPrePlant(1, 1, 1104);
				TrySetPrePlant(1, 1, 1087);
				TrySetPrePlant(1, 4, 1104);
				TrySetPrePlant(1, 4, 1087);
				TrySetPrePlant(2, 0, 20);
				TrySetPrePlant(2, 1, 20);
				TrySetPrePlant(2, 2, 12);
				TrySetPrePlant(2, 2, 20);
				TrySetPrePlant(2, 3, 12);
				TrySetPrePlant(2, 3, 20);
				TrySetPrePlant(2, 4, 20);
				TrySetPrePlant(2, 5, 20);
				break;
			case 55:
				TrySetPrePlant(5, 1, 21);
				TrySetPrePlant(5, 1, 1110);
				TrySetPrePlant(5, 4, 21);
				TrySetPrePlant(5, 4, 1110);
				break;
			case 56:
				TrySetPrePlant(0, 0, 1109);
				TrySetPrePlant(0, 11, 1109);
				break;
			case 60:
				TrySetPrePlant(0, 1, 914);
				TrySetPrePlant(0, 3, 914);
				TrySetPrePlant(0, 1, 26);
				TrySetPrePlant(0, 3, 26);
				break;
			case 64:
				for (int r = 0; r <= 4; r++)
					TrySetPrePlant(0, r, 253);
				break;
			case 68:
			case 69:
				TrySetPrePlant(1, 2, 1013);
				TrySetPrePlant(2, 2, 1012);
				TrySetPrePlant(0, 2, 1028);
				break;
			case 70:
				TrySetPrePlant(0, 1, 915);
				TrySetPrePlant(0, 3, 915);
				break;
			case 71:
				for (int r = 0; r < roadNum; r++)
				{
					TrySetPrePlant(0, r, 27);
					TrySetPrePlant(1, r, 27);
					TrySetPrePlant(2, r, 27);
					TrySetPrePlant(1, r, 916);
					TrySetPrePlant(2, r, 916);
				}
				TrySetPrePlant(0, 1, 914);
				TrySetPrePlant(0, 4, 914);
				break;
			case 72:
			case 73:
				TrySetPrePlant(0, 1, 28);
				TrySetPrePlant(0, 3, 26);
				TrySetPrePlant(1, 1, 3);
				TrySetPrePlant(1, 3, 30);
				TrySetPrePlant(0, 2, 6);
				break;
			case 74:
				TrySetPrePlant(1, 1, 1126);
				TrySetPrePlant(1, 3, 1126);
				break;
			case 75:
				TrySetPrePlant(1, 1, 1148);
				TrySetPrePlant(1, 3, 1148);
				break;
			case 76:
				TrySetPrePlant(0, 1, 905);
				TrySetPrePlant(0, 3, 905);
				break;
			case 78:
				TrySetPrePlant(4, 1, 1150);
				TrySetPrePlant(4, 3, 1150);
				break;
			case 79:
				TrySetPrePlant(1, 1, 919);
				TrySetPrePlant(1, 4, 919);
				break;
			case 81:
				TrySetPrePlant(0, 0, 1109);
				TrySetPrePlant(2, 2, 1038);
				break;
			case 83:
				TrySetPrePlant(0, 0, 1109);
				TrySetPrePlant(11, 5, 1151);
				TrySetPrePlant(11, 6, 1151);
				break;
			case 84:
			case 85:
				TrySetPrePlant(0, 1, 1);
				TrySetPrePlant(0, 3, 8);
				TrySetPrePlant(1, 1, 24);
				TrySetPrePlant(1, 3, 14);
				TrySetPrePlant(0, 2, 17);
				break;
			case 86:
				for (int r = 0; r < roadNum; r++)
					TrySetPrePlant(8, r, 906);
				break;
			case 94:
				TrySetPrePlant(1, 1, 924);
				TrySetPrePlant(1, 3, 924);
				break;
			case 96:
				for (int r = 1; r <= 4; r++)
					TrySetPrePlant(0, r, 253);
				break;
			case 97:
				TrySetPrePlant(0, 0, 1109);
				TrySetPrePlant(3, 5, 1151);
				TrySetPrePlant(3, 6, 1151);
				break;
			case 98:
			{
				GameObject singleGo = TrySetPrePlant(0, 2, 0);
				theSun = 0;
				boardTag.isSingle = true;
				if (singleGo != null && singleGo.TryGetComponent<Plant>(out var singlePlant))
				{
					singlePlant.thePlantAttackInterval = 0.3f;
					controlPlants.Add(singlePlant);
				}
				break;
			}
			case 101:
				TrySetPrePlant(0, 1, 926);
				TrySetPrePlant(0, 3, 926);
				break;
			case 108:
				TrySetPrePlant(0, 2, 927);
				break;
			case 113:
				TrySetPrePlant(0, 1, 0);
				TrySetPrePlant(1, 1, 25);
				TrySetPrePlant(0, 3, 9);
				TrySetPrePlant(1, 3, 8);
				TrySetPrePlant(0, 2, 1151);
				break;
			case 121:
				TrySetPrePlant(0, 1, 30);
				TrySetPrePlant(1, 1, 26);
				TrySetPrePlant(0, 4, 7);
				TrySetPrePlant(1, 4, 3);
				TrySetPrePlant(0, 2, 12);
				TrySetPrePlant(0, 2, 34);
				break;
			case 128:
				TrySetPrePlant(1, 1, 1220);
				TrySetPrePlant(1, 3, 1220);
				break;
			case 130:
				TrySetPrePlant(0, 1, 0);
				TrySetPrePlant(1, 1, 3);
				TrySetPrePlant(0, 4, 25);
				TrySetPrePlant(1, 4, 32);
				TrySetPrePlant(0, 3, 12);
				TrySetPrePlant(1, 3, 12);
				TrySetPrePlant(0, 2, 15);
				break;
			case 138:
				TrySetPrePlant(2, 2, 1038);
				break;
			case 159:
				TrySetPrePlant(0, 1, 0);
				TrySetPrePlant(1, 1, 28);
				TrySetPrePlant(0, 4, 5);
				TrySetPrePlant(1, 4, 1);
				TrySetPrePlant(0, 2, 12);
				TrySetPrePlant(0, 3, 12);
				TrySetPrePlant(0, 2, 1279);
				break;
			case 162:
				TrySetPrePlant(0, 0, 1030);
				TrySetPrePlant(1, 0, 14);
				TrySetPrePlant(2, 0, 1030);
				break;
			case 170:
				TrySetPrePlant(0, 0, 26);
				TrySetPrePlant(0, 1, 28);
				TrySetPrePlant(0, 2, 17);
				TrySetPrePlant(0, 3, 3);
				TrySetPrePlant(0, 4, 32);
				break;
			}
		}
	}

	private void SetSuperTorch()
	{
		TrySetPrePlant(4, 0, 0);
		TrySetPrePlant(5, 0, 18);
		TrySetPrePlant(4, 1, 1000);
		TrySetPrePlant(5, 1, 1053);
		TrySetPrePlant(4, 2, 1001);
		TrySetPrePlant(5, 2, 1052);
		TrySetPrePlant(4, 3, 1000);
		TrySetPrePlant(5, 3, 1053);
		TrySetPrePlant(4, 4, 0);
		TrySetPrePlant(5, 4, 18);
	}

	private void SetSuperKelp()
	{
		TrySetPrePlant(0, 2, 1066);
		TrySetPrePlant(0, 3, 1066);
		TrySetPrePlant(1, 2, 1051);
		TrySetPrePlant(1, 3, 1051);
		TrySetPrePlant(2, 2, 1050);
		TrySetPrePlant(2, 3, 1050);
	}
}

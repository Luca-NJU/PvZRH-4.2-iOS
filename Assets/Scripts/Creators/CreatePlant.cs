using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class CreatePlant : MonoBehaviour
{
	private Board board;

	public static CreatePlant Instance;

	public static readonly HashSet<int> ExtraWaterPlantIds = new HashSet<int>();

	private void Awake()
	{
		board = GetComponent<Board>();
		Instance = this;
	}

	public static GameObject SetPlantInAlmamac(Vector3 position, int theSeedType)
	{
		// Evolution previews are display assets and do not run a unit's combat scripts.
		GameObject source = null;
		if (Port41ContentBootstrap.TryGetPlantEntry(theSeedType, out _))
		{
			source = GameAPP.prePlantPrefab[theSeedType];
		}
		if (source == null)
		{
			source = GameAPP.plantPrefab[theSeedType];
			if (source != null && source.GetComponent<Plant>() != null && source.transform.Find("Shadow") == null)
			{
				source = GameAPP.prePlantPrefab[theSeedType];
			}
		}
		if (source == null)
		{
			return null;
		}

		UnitVisualEffectBridge.BindImportedSpineAtlasText(source);
		GameObject view = Object.Instantiate(source, position, Quaternion.identity);
		foreach (Collider2D collider in view.GetComponentsInChildren<Collider2D>(true))
		{
			collider.enabled = false;
		}
		foreach (Collider collider in view.GetComponentsInChildren<Collider>(true))
		{
			collider.enabled = false;
		}
		if (view.TryGetComponent(out Plant plant))
		{
			if (plant.shadow != null)
			{
				view.transform.position += position - plant.shadow.transform.position;
			}
			plant.startPos = view.transform.position;
			plant.enabled = false;
			Object.Destroy(plant);
		}
		return view;
	}

	// Resource prefabs have not run Awake; the manifest also declares any
	// transient layer flags a new instance will receive.
	internal static (bool isPot, bool isLily, bool isPumpkin, bool isFly) GetLayerFlags(int seedType, Plant prefab)
	{
		Port41ContentBootstrap.TryGetPlantEntry(seedType, out var entry);
		return (prefab.isPot || entry?.isPot == true, prefab.isLily,
			prefab.isPumpkin || entry?.isPumpkin == true, prefab.isFly || entry?.isFly == true);
	}

	public GameObject SetPlant(int theColumn, int theRow, int theSeedType, GameObject glovePlant = null, Vector2 puffV = default(Vector2), bool isFreeSet = false, float customX = 0f, bool allowSpecialSeed = false)
	{
		GameObject prefab = GameAPP.plantPrefab[theSeedType];
		if (prefab == null || !prefab.TryGetComponent<Plant>(out var incoming))
		{
			Debug.LogError("不存在该类型的植物");
			if (InGameText.Instance != null)
			{
				InGameText.Instance.EnableText("错误：尝试生成不存在的植物！", 3f);
			}
			return null;
		}
		if (theColumn < 0 || theColumn >= board.boxType.GetLength(0) || theRow < 0 || theRow >= board.roadNum
			|| (!isFreeSet && board.IsPlantingBlocked(theColumn, theRow, theSeedType)))
		{
			return null;
		}
		float x = board.SceneLayout?.WorldX(theColumn) ?? Mouse.Instance.GetBoxXFromColumn(theColumn);
		if (customX != 0f)
		{
			x = customX;
		}
		float num = board.SceneLayout?.HeightAtX(theRow, x) ?? Mouse.Instance.GetBoxYFromRow(theRow);
		var layers = GetLayerFlags(theSeedType, incoming);
		if (!layers.isPot && !layers.isFly && GetPot(theColumn, theRow))
		{
			num += 0.25f;
		}
		Vector2 vector = new Vector2(x, num);
		if (puffV != default(Vector2))
		{
			vector = puffV;
			vector = new Vector2(vector.x, vector.y - 0.3f);
		}
		if (isFreeSet || CheckBox(theColumn, theRow, theSeedType, layers, glovePlant, allowSpecialSeed))
		{
			if (!board.isIZ)
			{
				if (theSeedType == 252)
				{
					GameAPP.PlaySound(Random.Range(81, 83));
				}
				else if (board.boxType[theColumn, theRow] == 1)
				{
					GameAPP.PlaySound(71);
				}
				else
				{
					GameAPP.PlaySound(Random.Range(22, 24));
				}
			}
			GameObject gameObject;
			if (glovePlant == null)
			{
				UnitVisualEffectBridge.BindImportedSpineAtlasText(prefab);
				gameObject = Object.Instantiate(prefab, new Vector3(-10f, 0f, 0f), Quaternion.identity);
				gameObject.name = prefab.name;
				if (gameObject.TryGetComponent<Blover>(out var blover) && blover.GetType() == typeof(Blover))
					gameObject.AddComponent<EvolutionFogBlowRelay>();
			}
			else
			{
				gameObject = glovePlant;
			}
			Plant component = gameObject.GetComponent<Plant>();
			int originalColumn = component.thePlantColumn, originalRow = component.thePlantRow;
			component.isPot |= layers.isPot;
			component.isPumpkin |= layers.isPumpkin;
			component.isFly |= layers.isFly;
			component.thePlantType = theSeedType;
			component.thePlantColumn = theColumn;
			component.thePlantRow = theRow;
			component.board = board;
			component.adjustPosByLily = false;
			vector = new Vector2(vector.x, vector.y + 0.3f);
			if (theSeedType != 12)
			{
				SetLayer(theColumn, theRow, gameObject);
			}
			SetTransform(gameObject, vector);
			SetPlantAttributes(component);
			if (GameLevel.LevelManager.TryGetLevelData(out var ld) && ld != null)
			{
				ld.ReinforcePlant(component);
			}
			if (TravelRogueManager.IsLevel) TravelRogueManager.Instance?.ApplyCardToSpawnedPlant(component);
			if (theSeedType != 255 && theSeedType != 251 && glovePlant == null)
			{
				Board.TrackInstance(ref board.plantArray, gameObject);
				if (board.boardEntity != null && !board.boardEntity.plantHead.Contains(component))
				{
					board.boardEntity.plantHead.Add(component);
				}
			}
			board.EnsureGridSystem();
			if (glovePlant == null)
				component.OnCreate(theColumn, theRow);
			else if (originalColumn != theColumn || originalRow != theRow)
				component.OnMove(originalColumn, originalRow, theColumn, theRow);
			if (glovePlant == null && !board.isIZ)
			{
				UniqueEvent(theSeedType, gameObject, theRow);
			}
			if (!board.isIZ)
			{
				GameObject gameObject2 = ((board.boxType[theColumn, theRow] != 1) ? GameAPP.particlePrefab[1] : GameAPP.particlePrefab[32]);
				if (gameObject2 != null)
				{
					var anchor = gameObject.transform.Find("Shadow");
					var effect = Object.Instantiate(gameObject2, anchor != null ? anchor.position : gameObject.transform.position, Quaternion.identity, transform);
					effect.name = gameObject2.name;
				}
			}
			EventManager.TriggerEvent(GameEvent.OnPlantCreate, component);
			return gameObject;
		}
		GameObject gameObject3 = CheckMix(theColumn, theRow, theSeedType, glovePlant);
		if (gameObject3 != null)
		{
			EventManager.TriggerEvent(GameEvent.PutPlantOnPlant, GetComponent<Mouse>());
			if (glovePlant != null)
			{
				GetComponent<Mouse>().thePlantOnGlove = null;
				glovePlant.GetComponent<Plant>().Die((int)DieReason.ByMix);
			}
			return gameObject3;
		}
		return null;
	}

	public bool CheckBox(int theBoxColumn, int theBoxRow, int theSeedType, bool allowSpecialSeed = false)
	{
		GameObject prefab = GameAPP.plantPrefab[theSeedType];
		return prefab != null && prefab.TryGetComponent<Plant>(out var incoming)
			&& !board.IsPlantingBlocked(theBoxColumn, theBoxRow, theSeedType)
			&& CheckBox(theBoxColumn, theBoxRow, theSeedType, GetLayerFlags(theSeedType, incoming), Mouse.Instance.thePlantOnGlove, allowSpecialSeed);
	}

	private bool CheckBox(int column, int row, int seedType,
		(bool isPot, bool isLily, bool isPumpkin, bool isFly) incoming, GameObject glovePlant, bool allowSpecialSeed)
	{
		if (column < 0 || column >= board.boxType.GetLength(0) || row < 0 || row >= board.roadNum
			|| Mouse.Instance.GetBoxXFromColumn(column) > board.iceRoadX[row])
			return false;

		bool isPuff = IsPuff(seedType);
		if ((GameAPP.theBoardType == 1 && GameAPP.theBoardLevel == 29 && !isPuff)
			|| (SpecialPlant(seedType) && glovePlant == null && !allowSpecialSeed))
			return false;

		bool hasPot = false, hasLily = false, hasPumpkin = false, hasFly = false;
		bool hasOtherMain = false, hasPresent = false, acceptsPresent = false;
		int puffCount = 0;
		foreach (GameObject entry in board.plantArray)
		{
			if (entry == null || !entry.TryGetComponent<Plant>(out var plant)
				|| plant.thePlantColumn != column || plant.thePlantRow != row)
				continue;
			// SetPlant resolves the directed recipe against this occupant before adding a layer.
			if (entry != glovePlant && TryResolveMix(column, row, plant, seedType, out _))
				return false;

			hasPot |= plant.isPot;
			hasLily |= plant.isLily;
			hasPumpkin |= plant.isPumpkin;
			hasFly |= plant.isFly;
			hasPresent |= plant.thePlantType == 256;
			if (!plant.isPot && !plant.isLily && !plant.isPumpkin && !plant.isFly)
			{
				if (IsPuff(plant.thePlantType))
					puffCount++;
				else
					hasOtherMain = true;
				acceptsPresent |= PresentCheck(seedType, plant);
			}
		}

		int terrain = board.boxType[column, row];
		if (seedType == (int)MixData.PlantType.UltimatePresentKelp)
		{
			terrain = (int)board.GetBoxType(column, row);
			if (terrain == (int)BoxType.Dirt) return false;
		}
		if (terrain == (int)BoxType.Stone || terrain == (int)BoxType.Lava)
		{
			if (!incoming.isFly)
				return false;
		}
		if (column > 0 && !incoming.isFly)
		{
			GridSystem gs = board.EnsureGridSystem();
			BoardGrid leftGrid = gs != null ? gs.GetGrid(column - 1, row) : null;
			if (leftGrid != null && PlaceRule.DoubleBoxPlacement.HasPlant(leftGrid))
				return false;
		}
		if (seedType == 1169)
		{
			GridSystem gs = board.EnsureGridSystem();
			BoardGrid curGrid = gs != null ? gs.GetGrid(column, row) : null;
			if (curGrid == null || !new PlaceRule.BigPumpkinRule().Check(board, curGrid, seedType))
				return false;
		}
		if (TypeConfiguration.HasPlantCategory(seedType, PlantCategory.DoubleBoxPlants) && seedType != 1169)
		{
			GridSystem gs = board.EnsureGridSystem();
			BoardGrid curGrid = gs != null ? gs.GetGrid(column, row) : null;
			if (curGrid == null || !new PlaceRule.DoubleBoxRule().Check(board, curGrid, seedType)
				|| board.IsPlantingBlocked(column + 1, row, seedType))
				return false;
		}
		bool hasMain = hasOtherMain || puffCount > 0;
		if ((incoming.isFly && hasFly) || (incoming.isPumpkin && hasPumpkin)
			|| (incoming.isPot && hasPot) || (incoming.isLily && hasLily))
			return false;
		if (incoming.isFly)
			return true;
		if (incoming.isPumpkin)
			return hasMain || hasPot || hasLily;
		if (incoming.isPot)
			return terrain != 1 && !hasLily && !hasMain;
		if (incoming.isLily)
			return terrain == 1 && !hasPot && !hasMain;

		if (isPuff)
			return !hasOtherMain && puffCount < 3 && (terrain != 1 || hasLily)
				&& (terrain != 2 || hasPot) && (terrain != (int)BoxType.Roof || hasPot);

		bool aquatic = IsWaterPlant(seedType);
		if (terrain == 1)
		{
			if (OnHardLand(seedType) || (!aquatic && !hasLily)
				|| (aquatic && hasLily && !ExtraWaterPlantIds.Contains(seedType)))
				return false;
		}
		else if (aquatic)
			return false;

		if (terrain == (int)BoxType.Roof && !hasPot)
			return false;

		if (terrain == 2 && !hasPot && !TypeMgr.IsCaltrop(seedType)
			&& !TypeMgr.IsNut(seedType) && !TypeMgr.IsPotatoMine(seedType))
			return false;
		return !hasMain || (acceptsPresent && !hasPresent);
	}

	public bool IsWaterPlant(int theSeedType)
	{
		switch (theSeedType)
		{
		case 12:
		case 15:
		case 252:
		case 1049:
		case 1050:
		case 1051:
		case 1056:
		case 1066:
		case 1067:
		case 1068:
		case 1069:
			return true;
		default:
			return ExtraWaterPlantIds.Contains(theSeedType);
		}
	}

	public bool OnHardLand(int theSeedType)
	{
		if (TypeMgr.IsCaltrop(theSeedType))
		{
			return true;
		}
		if (TypeMgr.IsPotatoMine(theSeedType))
		{
			return true;
		}
		return false;
	}

	public bool SpecialPlant(int theSeedType)
	{
		switch (theSeedType)
		{
		case 1027:
		case 1060:
		case 1067:
		case 1070:
			return true;
		default:
			return false;
		}
	}

	private bool TryResolveMix(int column, int row, Plant target, int seedType, out int result)
	{
		if (MixData.TryGetMix(target.thePlantType, seedType, out result))
			return true;

		int opposite;
		if (seedType == (int)MixData.PlantType.Swordshroom)
			opposite = (int)MixData.PlantType.Shieldshroom;
		else if (seedType == (int)MixData.PlantType.Shieldshroom)
			opposite = (int)MixData.PlantType.Swordshroom;
		else
			return false;

		if (!Lawnf.GetPlants(MixData.PlantType.SwordShieldshroom, board).Any(plant =>
			Mathf.Abs(plant.thePlantColumn - column) <= 1 && Mathf.Abs(plant.thePlantRow - row) <= 1)
			|| !MixData.TryGetParents(target.thePlantType, out int first, out int second))
			return false;

		if (first == opposite)
			return MixData.TryGetMix(second, seedType, out result);
		return second == opposite && MixData.TryGetMix(first, seedType, out result);
	}

	private bool MixResultIsBlocked(int column, int row, int resultType)
	{
		var prefab = GameAPP.plantPrefab[resultType];
		if (prefab == null || !prefab.TryGetComponent<Plant>(out _))
			return true;
		if (Lim(resultType))
		{
			InGameText.Instance.EnableText("通关挑战模式解锁配方", 7f);
			return true;
		}
		if (LimTravel(resultType))
			return true;
		if (GameAPP.theBoardType == 1 && GameAPP.theBoardLevel == 29 && !IsPuff(resultType))
		{
			InGameText.Instance.EnableText("只能融合小喷菇！", 7f);
			return true;
		}
		if (OnHardLand(resultType) && board.boxType[column, row] == 1)
		{
			InGameText.Instance.EnableText("不能在水上融合！", 7f);
			return true;
		}
		if (IsWaterPlant(resultType) && board.boxType[column, row] != 1)
		{
			InGameText.Instance.EnableText("不能在陆地上融合！", 7f);
			return true;
		}
		return false;
	}

	private GameObject CheckMix(int theBoxColumn, int theBoxRow, int theSeedType, GameObject glovePlant)
	{
		bool randomMix = board.boardTag.isRandomMix2;
		List<Plant> list = new List<Plant>();
		GameObject[] plantArray = board.plantArray;
		foreach (GameObject gameObject in plantArray)
		{
			if (gameObject == null || gameObject == glovePlant || !gameObject.TryGetComponent<Plant>(out var component))
				continue;
			if (component.thePlantColumn == theBoxColumn && component.thePlantRow == theBoxRow)
			{
				list.Add(component);
			}
		}
		foreach (Plant item in list.OrderBy(GetMixLayerPriority))
		{
			int thePlantType = item.thePlantType;
			if (!TryResolveMix(theBoxColumn, theBoxRow, item, theSeedType, out int num))
			{
				continue;
			}
			if (MixResultIsBlocked(theBoxColumn, theBoxRow, num))
			{
				if (randomMix)
					continue;
				return null;
			}
			if (randomMix && MixData.TryGetRandomMix(thePlantType, theSeedType, out int randomResult))
			{
				var randomPrefab = GameAPP.plantPrefab[randomResult];
				if (randomPrefab != null && randomPrefab.TryGetComponent<Plant>(out _))
					num = randomResult;
			}
			Plant[] materials = null;
			if (theSeedType == (int)MixData.PlantType.CobCannon || theSeedType == (int)MixData.PlantType.SpruceBallista)
			{
				materials = PlaceRule.DoubleBoxPlacement.FindMaterials(board, theBoxColumn, theBoxRow, thePlantType, num);
				if (materials == null || materials[0] == null || materials[1] == null
					|| materials[0].gameObject == glovePlant || materials[1].gameObject == glovePlant)
					return null;
			}
			float attributeCountdown = 15f;
			if (item.TryGetComponent<PotatoMine>(out var component2))
			{
				attributeCountdown = component2.gameObject.GetComponent<Plant>().attributeCountdown;
			}
			if (thePlantType == 6 && !randomMix)
			{
				return MixPuffEvent(theBoxColumn, theBoxRow, theSeedType, num, glovePlant);
			}
			Vector3 sourcePosition = randomMix ? item.transform.position : default;
			if (materials == null)
				item.Die((int)DieReason.ByMix);
			else
			{
				foreach (Plant material in materials)
					material.Die((int)DieReason.ByMix);
			}
			GameObject gameObject2 = SetPlant(theBoxColumn, theBoxRow, num, isFreeSet: !randomMix);
			if (gameObject2 != null)
			{
				if (num == 4)
					BombPotato(theBoxColumn, theBoxRow);
				Plant component3 = gameObject2.GetComponent<Plant>();
                if (component3 is ChomperPumpkin digestivePumpkin)
                    digestivePumpkin.supplyTimer = 5f;
				component3.firstFusionParent = thePlantType;
				component3.secondFusionParent = theSeedType;
				if (component3.thePlantType != 1002 && component3.thePlantType != 1040)
				{
					MixEvent(theSeedType, gameObject2, theBoxRow);
				}
				if (TypeMgr.IsPotatoMine(component3.thePlantType) && component3.thePlantType != 1015)
				{
					component3.attributeCountdown = attributeCountdown;
				}
				if (TravelRogueManager.IsLevel) TravelRogueManager.Instance?.OnPlantMixed(component3, item, theSeedType, glovePlant);
				EventManager.TriggerEvent(GameEvent.OnPlantMix, component3);
				return gameObject2;
			}
			if (randomMix)
				Lawnf.SetDroppedCard(sourcePosition, num);
		}
		return null;
	}

	private void BombPotato(int theBoxColumn, int theBoxRow)
	{
		SetPlant(theBoxColumn + 1, theBoxRow - 1, 4);
		SetPlant(theBoxColumn + 1, theBoxRow, 4);
		SetPlant(theBoxColumn + 1, theBoxRow + 1, 4);
		SetPlant(theBoxColumn - 1, theBoxRow - 1, 4);
		SetPlant(theBoxColumn - 1, theBoxRow, 4);
		SetPlant(theBoxColumn - 1, theBoxRow + 1, 4);
		SetPlant(theBoxColumn, theBoxRow + 1, 4);
		SetPlant(theBoxColumn, theBoxRow - 1, 4);
	}

	private GameObject MixPuffEvent(int column, int row, int theSeedType, int resultType, GameObject glovePlant)
	{
		int num = 0;
		List<Plant> list = new List<Plant>();
		GameObject gameObject = null;
		bool flag = false;
		GameObject[] plantArray = board.plantArray;
		foreach (GameObject gameObject2 in plantArray)
		{
			if (gameObject2 == null || gameObject2 == glovePlant)
			{
				continue;
			}
			Plant component = gameObject2.GetComponent<Plant>();
			if (component.thePlantRow != row || component.thePlantColumn != column)
			{
				continue;
			}
			if (component.thePlantType == 6)
			{
				num++;
				list.Add(component);
			}
			else if (!component.isLily && !component.isPot && !component.isPumpkin && !component.isFly)
			{
				flag = true;
				if (theSeedType == 7 || theSeedType == 9)
				{
					return null;
				}
			}
		}
		foreach (Plant item in list)
		{
			if (item != null)
			{
				item.Die((int)DieReason.ByMix);
			}
		}
		if (theSeedType == 7 && !flag)
		{
			return PuffToFume(column, row, num);
		}
		if (theSeedType == 9 && !flag)
		{
			return PuffToScaredy(column, row, num);
		}
		for (int j = 0; j < num; j++)
		{
			GameObject gameObject3 = SetPlant(column, row, resultType);
			if (gameObject3 != null)
			{
				if (gameObject3.TryGetComponent<Plant>(out var result))
				{
					result.firstFusionParent = (int)MixData.PlantType.SmallPuff;
					result.secondFusionParent = theSeedType;
				}
				gameObject = gameObject3;
			}
		}
		if (gameObject != null)
		{
			MixEvent(theSeedType, gameObject, row);
		}
		return gameObject;
	}

	private GameObject PuffToScaredy(int column, int row, int puffNum)
	{
		GameObject result = SetPlant(column, row, 9, null, default(Vector2), isFreeSet: true);
		switch (puffNum)
		{
		case 1:
			SetPlant(column + 1, row, 6);
			break;
		case 2:
			SetPlant(column + 1, row, 6);
			SetPlant(column, row + 1, 6);
			SetPlant(column, row - 1, 6);
			break;
		case 3:
			SetPlant(column + 1, row, 6);
			SetPlant(column + 1, row, 6);
			SetPlant(column, row + 1, 6);
			SetPlant(column, row - 1, 6);
			SetPlant(column, row + 1, 6);
			SetPlant(column, row - 1, 6);
			break;
		}
		return result;
	}

	private GameObject PuffToFume(int column, int row, int puffNum)
	{
		GameObject result = SetPlant(column, row, 7, null, default(Vector2), isFreeSet: true);
		switch (puffNum)
		{
		case 1:
			SetPlant(column + 1, row, 6);
			break;
		case 2:
			SetPlant(column + 1, row, 6);
			SetPlant(column + 1, row, 6);
			SetPlant(column + 2, row, 6);
			break;
		case 3:
			SetPlant(column + 1, row, 6);
			SetPlant(column + 1, row, 6);
			SetPlant(column + 1, row, 6);
			SetPlant(column + 2, row, 6);
			SetPlant(column + 2, row, 6);
			SetPlant(column + 3, row, 6);
			break;
		}
		return result;
	}

	private bool PresentCheck(int theSeedType, Plant p)
	{
		if (board.isIZ)
		{
			return false;
		}
		if (theSeedType == 256 && p.thePlantType == 256)
		{
			return false;
		}
		if (theSeedType == 256)
		{
			if (p.thePlantType >= 100)
			{
				switch (p.thePlantType)
				{
				case 1001:
				case 1004:
				case 1011:
				case 1012:
				case 1023:
				case 1024:
				case 1025:
				case 1030:
				case 1032:
					return true;
				case 1037:
				case 1040:
				case 1043:
					return true;
				case 1027:
					return true;
				case 1053:
					return true;
				case 1050:
				case 1051:
					return true;
				case 1060:
					return true;
				case 1070:
					return true;
				case 1067:
					return true;
				default:
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public bool GetPot(int column, int row)
	{
		foreach (GameObject entry in board.plantArray)
		{
			if (entry != null && entry.TryGetComponent<Plant>(out var plant)
				&& plant.isPot && plant.thePlantColumn == column && plant.thePlantRow == row)
				return true;
		}
		return false;
	}

	// Each column owns 3000 sorting orders. Keep the legacy main-plant baseline and
	// reserve distinct ranges so planting a main unit after a shell or flyer stays behind it.
	private static int LayerOffset(Plant plant)
	{
		if (plant.isFly) return 600;
		if (plant.isPumpkin) return 300;
		if (plant.isPot) return -300;
		return 0;
	}

	private void SetLayer(int column, int row, GameObject instance)
	{
		Plant plant = instance.GetComponent<Plant>();
		int band = LayerOffset(plant);
		int highest = int.MinValue;
		foreach (GameObject entry in board.plantArray)
		{
			if (entry != null && entry != instance && entry.TryGetComponent<Plant>(out var other)
				&& other.thePlantColumn == column && other.thePlantRow == row && LayerOffset(other) == band)
				highest = Mathf.Max(highest, other.baseLayer);
		}
		int lastColumn = board.SceneLayout == null ? 9 : board.SceneLayout.Columns - 1;
		int columnOrder = Mathf.Min(3000, 27000 / Mathf.Max(lastColumn, 1));
		int targetOrder = highest == int.MinValue ? (lastColumn - column) * columnOrder + band : highest + 30;
		int delta = targetOrder - plant.baseLayer;
		plant.baseLayer = targetOrder;
		string layerName = $"plant{board.VisualRow(row)}";
		UnitVisualEffectBridge.GetOrAdd(instance).SetSortingLayerAndOrder(layerName, delta);
		SetParticleLayer(instance.transform, layerName, delta);
	}

	private static void SetParticleLayer(Transform node, string layerName, int orderOffset)
	{
		if (node.name == "Shadow")
		{
			return;
		}
		if (node.TryGetComponent<ParticleSystemRenderer>(out var renderer))
		{
			renderer.sortingOrder += orderOffset;
			renderer.sortingLayerName = layerName;
		}
		for (int i = 0; i < node.childCount; i++)
		{
			SetParticleLayer(node.GetChild(i), layerName, orderOffset);
		}
	}

	private void SetPlantAttributes(Plant plant)
	{
		plant.thePlantSpeed = Random.Range(0.9f, 1.1f);
		if (EvolutionSnowSystem.IsSnowEnvironmentActive)
			plant.SpeedBeforeSnow = plant.thePlantSpeed;
		if (plant.thePlantAttackInterval != 0f)
		{
			plant.thePlantAttackCountDown = Random.Range(0.5f, 1.5f);
		}
		if (plant.thePlantProduceInterval != 0f)
		{
			plant.thePlantProduceCountDown = Random.Range(4f, 7f);
		}
	}

	private void SetTransform(GameObject plant, Vector3 position)
	{
		foreach (Transform item in plant.transform)
		{
			if (item.name == "Shadow")
			{
				Vector3 position2 = item.position;
				Vector3 vector = position - position2;
				plant.transform.position += vector;
				plant.GetComponent<Plant>().startPos = plant.transform.position;
			}
		}
		SetPuffTransform(plant);
		plant.transform.SetParent(board.transform);
	}

	public void SetPuffTransform(GameObject plant)
	{
		Plant component = plant.GetComponent<Plant>();
		if (!IsPuff(component.thePlantType))
		{
			return;
		}
		bool[] array = new bool[3];
		Vector3 position = plant.transform.position;
		GameObject[] plantArray = board.plantArray;
		foreach (GameObject gameObject in plantArray)
		{
			if (gameObject != null)
			{
				Plant component2 = gameObject.GetComponent<Plant>();
				if (IsPuff(component2.thePlantType) && InTheSameBox(component, component2))
				{
					array[component2.place] = true;
				}
			}
		}
		for (int j = 0; j < array.Length; j++)
		{
			if (!array[j])
			{
				component.place = j;
				break;
			}
		}
		switch (component.place)
		{
		case 0:
			component.transform.position = new Vector3(position.x, position.y + 0.4f);
			SetPuffLayer(component.gameObject, isLower: true, component.thePlantRow);
			break;
		case 1:
			component.transform.position = new Vector3(position.x + 0.3f, position.y - 0.1f);
			SetPuffLayer(component.gameObject, isLower: false, component.thePlantRow);
			break;
		case 2:
			component.transform.position = new Vector3(position.x - 0.3f, position.y - 0.1f);
			SetPuffLayer(component.gameObject, isLower: false, component.thePlantRow);
			break;
		}
	}

	public void SetPuffLayer(GameObject plant, bool isLower, int theRow)
	{
		int visualRow = board != null ? board.VisualRow(theRow) : theRow;
		string lowerLayer = $"plantlow{visualRow}";
		UnitVisualEffectBridge.GetOrAdd(plant).SetSortingLayerAndOrder(isLower ? lowerLayer : $"plant{visualRow}", 0);
		SetPuffShadowLayer(plant.transform, lowerLayer);
	}

	private static void SetPuffShadowLayer(Transform node, string layerName)
	{
		if (node.name == "Shadow")
		{
			if (node.TryGetComponent<SpriteRenderer>(out var shadowRenderer))
			{
				shadowRenderer.sortingLayerName = layerName;
			}
			return;
		}
		for (int i = 0; i < node.childCount; i++)
		{
			SetPuffShadowLayer(node.GetChild(i), layerName);
		}
	}

	private bool Lim(int theSeedType)
	{
		switch (theSeedType)
		{
		case 1005:
			if (GameAPP.theBoardType == 1)
			{
				int theBoardLevel = GameAPP.theBoardLevel;
				if ((uint)(theBoardLevel - 7) <= 2u)
				{
					return false;
				}
			}
			if (!GameAPP.clgLevelCompleted[7] || !GameAPP.clgLevelCompleted[8] || !GameAPP.clgLevelCompleted[9])
			{
				return true;
			}
			break;
		case 1013:
			if (GameAPP.theBoardType == 1)
			{
				int theBoardLevel = GameAPP.theBoardLevel;
				if ((uint)(theBoardLevel - 10) <= 2u)
				{
					return false;
				}
			}
			if (!GameAPP.clgLevelCompleted[10] || !GameAPP.clgLevelCompleted[11] || !GameAPP.clgLevelCompleted[12])
			{
				return true;
			}
			break;
		case 1026:
			if (GameAPP.theBoardType == 1)
			{
				int theBoardLevel = GameAPP.theBoardLevel;
				if ((uint)(theBoardLevel - 19) <= 2u)
				{
					return false;
				}
			}
			if (!GameAPP.clgLevelCompleted[19] || !GameAPP.clgLevelCompleted[20] || !GameAPP.clgLevelCompleted[21])
			{
				return true;
			}
			break;
		case 1046:
			if (GameAPP.theBoardType == 1)
			{
				int theBoardLevel = GameAPP.theBoardLevel;
				if ((uint)(theBoardLevel - 22) <= 2u)
				{
					return false;
				}
			}
			if (!GameAPP.clgLevelCompleted[22] || !GameAPP.clgLevelCompleted[23] || !GameAPP.clgLevelCompleted[24])
			{
				return true;
			}
			break;
		case 1052:
			if (GameAPP.theBoardType == 1 && GameAPP.theBoardLevel == 31)
			{
				return false;
			}
			if (!GameAPP.clgLevelCompleted[31])
			{
				return true;
			}
			break;
		case 1066:
			if (GameAPP.theBoardType == 1 && GameAPP.theBoardLevel == 32)
			{
				return false;
			}
			if (!GameAPP.clgLevelCompleted[32])
			{
				return true;
			}
			break;
		}
		return false;
	}

	internal bool LimTravel(int theSeedType)
	{
		if (GameAPP.developerMode || EvolutionModeDirector.GrantsUltimateFusion(theSeedType))
		{
			return false;
		}
		if (GameAPP.theBoardType == 1 && 0 < GameAPP.theBoardLevel && GameAPP.theBoardLevel < 7)
		{
			return false;
		}
		if (board.isTravel)
		{
			switch (theSeedType)
			{
			case 901:
				if (GameAPP.unlocked[1])
				{
					return false;
				}
				InGameText.Instance.EnableText("尚未解锁配方", 7f);
				return true;
			case 902:
				if (GameAPP.unlocked[2])
				{
					return false;
				}
				InGameText.Instance.EnableText("尚未解锁配方", 7f);
				return true;
			case 903:
				if (GameAPP.unlocked[3])
				{
					return false;
				}
				InGameText.Instance.EnableText("尚未解锁配方", 7f);
				return true;
			case 904:
				if (GameAPP.unlocked[4])
				{
					return false;
				}
				InGameText.Instance.EnableText("尚未解锁配方", 7f);
				return true;
			default:
				return false;
			}
		}
		if ((uint)(theSeedType - 900) <= 6u)
		{
			InGameText.Instance.EnableText("该配方仅旅行模式可用", 7f);
			return true;
		}
		return false;
	}

	private void MixEvent(int theSeedType, GameObject plant, int theRow)
	{
		Plant component = plant.GetComponent<Plant>();
		Vector3 position = component.shadow.transform.position;
		position = new Vector3(position.x, position.y + 0.5f);
		switch (theSeedType)
		{
		case 2:
			board.CreateExplode(position, theRow);
			break;
		case 10:
			board.CreateFreeze(position);
			break;
		case 11:
		{
			Vector2 position2 = new Vector2(component.shadow.transform.position.x - 0.3f, component.shadow.transform.position.y + 0.3f);
			board.SetDoom(component.thePlantColumn, component.thePlantRow, setPit: false, position2);
			break;
		}
		case 16:
			board.CreateFireLine(theRow);
			break;
		}
	}

	private void UniqueEvent(int theSeedType, GameObject plant, int theRow)
	{
		Vector3 position = plant.GetComponent<Plant>().shadow.transform.position;
		position = new Vector3(position.x, position.y + 0.5f);
		switch (theSeedType)
		{
		case 1007:
			CreateCoin.Instance.SetCoin(0, 0, 0, 0, position);
			CreateCoin.Instance.SetCoin(0, 0, 0, 0, position);
			break;
		case 1009:
			CreateCoin.Instance.SetCoin(0, 0, 0, 0, position);
			break;
		case 1015:
			CreateCoin.Instance.SetCoin(0, 0, 0, 0, position);
			CreateCoin.Instance.SetCoin(0, 0, 0, 0, position);
			CreateCoin.Instance.SetCoin(0, 0, 0, 0, position);
			break;
		case 1058:
			if (theRow != 0)
			{
				board.CreateFireLine(theRow - 1);
			}
			if (theRow != board.roadNum - 1)
			{
				board.CreateFireLine(theRow + 1);
			}
			board.CreateFireLine(theRow);
			break;
		}
	}

	public bool IsPuff(int theSeedType)
	{
		switch (theSeedType)
		{
		case 6:
		case 1018:
		case 1019:
		case 1021:
		case 1022:
		case 1031:
		case 1035:
		case 1036:
		case 1044:
		case 1065:
			return true;
		default:
			return false;
		}
	}

	public bool InTheSameBox(Plant p1, Plant p2)
	{
		if (p1.thePlantRow == p2.thePlantRow && p1.thePlantColumn == p2.thePlantColumn)
		{
			return true;
		}
		return false;
	}

	public GameObject CreatePlantPreview(MixData.PlantType plantType) => CreatePlantPreview((int)plantType);

	public GameObject CreatePlantPreview(int plantType)
	{
		if (plantType < 0 || GameAPP.plantPrefab == null)
			return null;
		GameObject prefab = GameAPP.plantPrefab[plantType];
		if (prefab == null) return null;
		GameObject go = UnityEngine.Object.Instantiate(prefab);
		foreach (var col in go.GetComponentsInChildren<Collider2D>(true))
			col.enabled = false;
		foreach (var pl in go.GetComponentsInChildren<Plant>(true))
			pl.enabled = false;
		return go;
	}

	public void AdjustLightLevel(int boxX, int boxY, int level, int range = 2)
	{
		Board b = Board.Instance != null ? Board.Instance : GameAPP.board?.GetComponent<Board>();
		if (b == null) return;
		GridSystem gs = b.EnsureGridSystem();
		int maxC = gs != null && gs.ColumnCount > 0 ? gs.ColumnCount : 10;
		int maxR = gs != null && gs.RowCount > 0 ? gs.RowCount : 6;
		for (int c = Mathf.Max(0, boxX - range); c <= Mathf.Min(maxC - 1, boxX + range); c++)
		{
			for (int r = Mathf.Max(0, boxY - range); r <= Mathf.Min(maxR - 1, boxY + range); r++)
			{
				b.AddLightLevel(c, r, level);
			}
		}
	}
}

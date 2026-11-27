using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class SaveMgr : MonoBehaviour
{
	public static int[] plant = new int[1024];

	public static int[] boardData = new int[3];

	public static bool[] travelData = new bool[5];

	public static bool ExistSaves(int level)
	{
		var saves = SaveInfo.Instance;
		if (saves == null) return false;
		saves.LoadSurvivalData(level);
		return boardData[0] == 1;
	}

	public static void ClearBoard(int level)
	{
		boardData = new int[3];
		travelData = new bool[5];
		ClearPlant();
		var saves = SaveInfo.Instance;
		if (saves != null) saves.TrySaveLegacySurvivalData(level, preservePrevious: false);
	}

	public static void SaveBoard(int level)
	{
		var board = Board.Instance;
		var saves = SaveInfo.Instance;
		if (board == null || saves == null) return;
		boardData[0] = 1;
		boardData[1] = board.theSun;
		boardData[2] = Mathf.Max(1, board.theCurrentSurvivalRound);
		travelData = GameAPP.unlocked != null ? (bool[])GameAPP.unlocked.Clone() : new bool[5];
		SavePlants(level);
		if (saves.TrySaveLegacySurvivalData(level, preservePrevious: true))
			Debug.Log("关卡已保存");
	}

	public static SurvivalData loadedSurvivalData;

	public static void LoadBoard(int level)
	{
		var board = Board.Instance;
		if (board == null || !ExistSaves(level)) return;
		LoadPlant(level);
		board.theSun = boardData[1];
		board.theCurrentSurvivalRound = Mathf.Max(1, boardData[2]);
		GameAPP.unlocked = (bool[])travelData.Clone();
	}

	public static void LoadBoard(int level, int id)
	{
		var data = SaveInfo.Instance != null ? SaveInfo.Instance.GetSurvivalData(level, id) : null;
		loadedSurvivalData = data;
		var board = Board.Instance;
		if (data != null && board != null)
		{
			if (data.boardData != null)
			{
				RestoreBoardState(board, data.boardData);
				board.theWave = Mathf.Max(0, data.boardData.theWave);
			}
			var savedPlants = (data.plants != null && data.plants.Count > 0)
				? data.plants
				: data.boardData?.plants;
			if (CreatePlant.Instance != null)
			{
				foreach (var (saved, _) in GetPlantsInRestoreOrder(board, savedPlants))
					saved.SetPlant();
			}
			return;
		}
		if (id < 0)
			LoadBoard(level);
	}

	internal static void RestoreCustomTravelBoard(Board board, SurvivalData checkpoint)
	{
		if (board == null || checkpoint?.boardData == null) return;
		var state = checkpoint.boardData;
		RestoreBoardState(board, state);
		var plants = checkpoint.plants?.Count > 0 ? checkpoint.plants : state.plants;
		var factory = CreatePlant.Instance;
		if (factory == null) return;

		bool sameTerrain = (board.SceneLayout?.Type ?? board.sceneType) == state.sceneType;
		var supports = new HashSet<(int column, int row)>();
		foreach (var (saved, layer) in GetPlantsInRestoreOrder(board, plants))
		{
			if (sameTerrain)
			{
				saved.SetPlant();
				continue;
			}

			int column = saved.thePlantColumn, row = saved.thePlantRow;
			int type = (int)saved.thePlantType;
			var cell = (column, row);
			var terrain = (BoxType)board.boxType[column, row];
			if (layer == 1 && !supports.Contains(cell) && !factory.IsWaterPlant(type))
			{
				int support = terrain == BoxType.Roof ? (int)MixData.PlantType.Pot
					: terrain == BoxType.Water && !factory.OnHardLand(type) ? (int)MixData.PlantType.LilyPad : -1;
				if (support >= 0 && factory.SetPlant(column, row, support) != null) supports.Add(cell);
			}
			var restored = factory.SetPlant(column, row, type, allowSpecialSeed: true);
			if (restored == null || !restored.TryGetComponent<Plant>(out var plant)) continue;
			if (layer == 0) supports.Add(cell);
			saved.LoadData(plant);
		}
	}

	private static void RestoreBoardState(Board board, SaveBoardData state)
	{
		board.theSun = state.theBoardSun;
		board.theMoney = state.theBoardMoney;
		board.thePoints = state.theBoardPoints;
		board.theCurrentSurvivalRound = Mathf.Max(1, state.theCurrentSurvivalRound);
		board.goldFlagSerial = state.goldFlagSerial;
		board.goldLeaderSeenSerial = state.goldLeaderSeenSerial;
		board.goldNormalTarget = state.goldNormalTarget;
		board.goldSpTarget = state.goldSpTarget;
		board.goldNormalConsumedSerial = state.goldNormalConsumedSerial;
		board.goldSpConsumedSerial = state.goldSpConsumedSerial;
		if (state.boardStatistics != null)
		{
			// The checkpoint may still be used by the save menu or a retry.
			var statistics = JsonUtility.FromJson<BoardStatistics>(JsonUtility.ToJson(state.boardStatistics));
			statistics.Repair(board);
			board.boardStatistics = statistics;
		}
	}

	private static IEnumerable<(SavePlantData plant, int layer)> GetPlantsInRestoreOrder(
		Board board, List<SavePlantData> plants)
	{
		if (plants == null || board.boxType == null) return Enumerable.Empty<(SavePlantData, int)>();

		int columns = board.boxType.GetLength(0);
		int rows = Mathf.Min(board.roadNum, board.boxType.GetLength(1));
		var candidates = new List<(SavePlantData plant, int layer)>();
		foreach (var saved in plants)
		{
			if (saved == null || saved.thePlantColumn < 0 || saved.thePlantColumn >= columns
				|| saved.thePlantRow < 0 || saved.thePlantRow >= rows) continue;
			int type = (int)saved.thePlantType;
			var prefab = GameAPP.plantPrefab[type];
			if (prefab == null || !prefab.TryGetComponent<Plant>(out var plant)) continue;
			var flags = CreatePlant.GetLayerFlags(type, plant);
			int layer = flags.isPot || flags.isLily ? 0 : flags.isFly || flags.isPumpkin ? 2 : 1;
			candidates.Add((saved, layer));
		}

		return candidates.OrderBy(candidate => candidate.layer);
	}

	public static void LoadBoard(AdvantureLevel level, int id = -1) => LoadBoard((int)level, id);

	private static void SavePlants(int level)
	{
		ClearPlant();
		GameObject[] plantArray = Board.Instance.plantArray;
		foreach (GameObject gameObject in plantArray)
		{
			if (gameObject != null && gameObject.TryGetComponent<Plant>(out var component))
				PlantsInLevel.AddPlant(ref plant, component.thePlantColumn, component.thePlantRow, component.thePlantType);
		}
	}

	private static void LoadPlant(int level)
	{
		var factory = CreatePlant.Instance;
		var board = Board.Instance;
		if (factory == null || board == null || board.boxType == null) return;
		int rows = Mathf.Min(board.roadNum, board.boxType.GetLength(1));
		var supported = new HashSet<(int, int)>();
		foreach (int slot in PlantsInLevel.GetRestoreOrder(plant))
		{
			int type = plant[slot] - 1;
			int column = plant[slot + 1];
			int row = plant[slot + 2];
			if (column < 0 || column >= board.boxType.GetLength(0) || row < 0 || row >= rows)
				continue;
			var prefab = GameAPP.plantPrefab[type];
			if (prefab == null || !prefab.TryGetComponent<Plant>(out var savedPlant))
				continue;

			var flags = CreatePlant.GetLayerFlags(type, savedPlant);
			if (board.boxType[column, row] == 1)
			{
				if (factory.OnHardLand(type) && !flags.isFly) continue;
				// Survival maps can change between rounds. Give ordinary land plants
				// their legacy lily support, but do not invent one for a floating overlay.
				if (!flags.isPumpkin && !flags.isFly && !flags.isPot && !flags.isLily &&
					!factory.IsWaterPlant(type) && supported.Add((column, row)))
					factory.SetPlant(column, row, 12);
			}
			var restored = factory.SetPlant(column, row, type, isFreeSet: factory.SpecialPlant(type));
			if (restored != null && flags.isLily)
				supported.Add((column, row));
		}
	}

	private static void ClearPlant()
	{
		Array.Clear(plant, 0, plant.Length);
	}
}

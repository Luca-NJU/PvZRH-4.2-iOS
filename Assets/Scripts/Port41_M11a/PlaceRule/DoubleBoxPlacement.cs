using System.Collections.Generic;
using UnityEngine;

namespace PlaceRule
{
    public static class DoubleBoxPlacement
    {
        private static readonly HashSet<int> EmptyMixBombAllowed = new HashSet<int> { 14, 25, 5, 19, 28, 1027, 1070, 26, 990, 17 };

        public static bool HasPlant(BoardGrid grid)
        {
            if (grid == null)
            {
                return false;
            }
            IReadOnlyList<Plant> def = grid.GetPlantsOnLayer(Layer.Default);
            for (int i = 0; i < def.Count; i++)
            {
                if (def[i] != null && TypeConfiguration.HasPlantCategory(def[i].thePlantType, PlantCategory.DoubleBoxPlants)) return true;
            }
            IReadOnlyList<Plant> pump = grid.GetPlantsOnLayer(Layer.Pumpkin);
            for (int i = 0; i < pump.Count; i++)
            {
                if (pump[i] != null && TypeConfiguration.HasPlantCategory(pump[i].thePlantType, PlantCategory.DoubleBoxPlants)) return true;
            }
            return false;
        }

        public static Plant[] FindMaterials(Board board, int column, int row, int neededType, int plantType)
        {
            if (board == null)
            {
                return null;
            }
            GridSystem gs = GridSystem.GetOrCreate(board);
            int maxCol = gs != null && gs.ColumnCount > 0 ? gs.ColumnCount : (board.boxType != null ? board.boxType.GetLength(0) : 10);
            if (column < 0 || column >= maxCol - 1)
            {
                return null;
            }
            BoardGrid left = gs.GetGrid(column, row);
            BoardGrid right = gs.GetGrid(column + 1, row);
            if (left == null || right == null)
            {
                return null;
            }

            int potLeft = CountNonNull(left.GetPlantsOnLayer(Layer.Pot));
            int potRight = CountNonNull(right.GetPlantsOnLayer(Layer.Pot));
            if (potLeft != potRight)
            {
                return null;
            }

            bool waterPlant = PlaceManager.IsWaterPlantCompat(plantType);
            Plant[] result = new Plant[2];
            if (!CheckGrid(left, neededType, waterPlant, out result[0]))
            {
                return null;
            }
            if (!CheckGrid(right, neededType, waterPlant, out result[1]))
            {
                return null;
            }
            return result;
        }

        private static int CountNonNull(IReadOnlyList<Plant> list)
        {
            int n = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null) n++;
            }
            return n;
        }

        private static bool CheckGrid(BoardGrid grid, int neededType, bool waterPlant, out Plant material)
        {
            material = null;
            if (grid == null)
            {
                return false;
            }
            switch (grid.boxType)
            {
                case BoxType.Water:
                    if (grid.HasPlantOnLayer(Layer.Lily) != waterPlant)
                        return false;
                    break;
                case BoxType.Grass:
                case BoxType.Roof:
                    if (waterPlant) return false;
                    if (grid.boxType == BoxType.Roof && !grid.HasPlantOnLayer(Layer.Pot))
                        return false;
                    break;
                case BoxType.Dirt:
                case BoxType.Stone:
                    return false;
            }

            foreach (var kv in grid.PlantsByLayer)
            {
                Layer layer = kv.Key;
                IReadOnlyList<Plant> list = kv.Value;
                for (int i = 0; i < list.Count; i++)
                {
                    Plant p = list[i];
                    if (p == null) continue;
                    if (neededType >= 0 && p.thePlantType == neededType)
                    {
                        material = p;
                        continue;
                    }
                    if (layer == Layer.Fly || layer == Layer.Pot || (waterPlant && layer == Layer.Lily))
                    {
                        continue;
                    }
                    return false;
                }
            }
            return true;
        }
    }
}

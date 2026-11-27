using System.Collections.Generic;
using UnityEngine;

namespace PlaceRule
{
    public static class PlaceManager
    {
        private static readonly IPlantPlaceRule iceRoadRule = new IceRoadRule();
        private static readonly IPlantPlaceRule puffLevelRule = new PuffLevelRule();
        private static readonly IPlantPlaceRule stoneRule = new StoneRule();
        private static readonly IPlantPlaceRule gridItemRule = new GridItemRule();
        private static readonly IPlantPlaceRule doubleBoxOverlapRule = new DoubleBoxOverlapRule();
        private static readonly IPlantPlaceRule bigPumpkinRule = new BigPumpkinRule();
        private static readonly IPlantPlaceRule potTerrainRule = new PotTerrainRule();
        private static readonly IPlantPlaceRule roofRule = new RoofRule();
        private static readonly IPlantPlaceRule presentRule = new PresentRule();
        private static readonly IPlantPlaceRule mixBombRule = new MixBombRule();
        private static readonly IPlantPlaceRule purplePlantRule = new PurplePlantRule();
        private static readonly IPlantPlaceRule doubleBoxRule = new DoubleBoxRule();
        private static readonly IPlantPlaceRule pumpkinSpaceRule = new PumpkinSpaceRule();
        private static readonly IPlantPlaceRule waterPumpkinSupportRule = new WaterPumpkinSupportRule();
        private static readonly IPlantPlaceRule puffTerrainRule = new PuffTerrainRule();
        private static readonly IPlantPlaceRule puffCountRule = new PuffCountRule();
        private static readonly IPlantPlaceRule ordinaryTerrainRule = new OrdinaryTerrainRule();
        private static readonly IPlantPlaceRule waterPlantSpaceRule = new WaterPlantSpaceRule();
        private static readonly IPlantPlaceRule lilySupportRule = new LilySupportRule();
        private static readonly IPlantPlaceRule emptyDefaultRule = new EmptyLayerRule(Layer.Default);
        private static readonly IPlantPlaceRule emptyPotRule = new EmptyLayerRule(Layer.Pot);
        private static readonly IPlantPlaceRule emptyPumpkinRule = new EmptyLayerRule(Layer.Pumpkin);
        private static readonly IPlantPlaceRule emptyFlyRule = new EmptyLayerRule(Layer.Fly);

        private static readonly Dictionary<int, IReadOnlyList<IPlantPlaceRule>> rulesByPlant =
            new Dictionary<int, IReadOnlyList<IPlantPlaceRule>>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset()
        {
            rulesByPlant.Clear();
        }

        public static Layer GetLayer(int thePlantType)
        {
            return TypeConfiguration.GetLayer(thePlantType);
        }

        public static bool CanPlace(int theColumn, int theRow, int thePlantType)
        {
            Board board = Board.Instance;
            if (board == null)
            {
                return false;
            }
            GridSystem gs = GridSystem.GetOrCreate(board);
            BoardGrid grid = gs != null ? gs.GetGrid(theColumn, theRow) : null;
            if (grid == null)
            {
                return false;
            }
            IReadOnlyList<IPlantPlaceRule> rules = GetRules(thePlantType);
            for (int i = 0; i < rules.Count; i++)
            {
                if (!rules[i].Check(board, grid, thePlantType))
                {
                    return false;
                }
            }
            return true;
        }

        public static IReadOnlyList<IPlantPlaceRule> GetRules(int plantType)
        {
            if (rulesByPlant.TryGetValue(plantType, out IReadOnlyList<IPlantPlaceRule> cached))
            {
                return cached;
            }
            IReadOnlyList<IPlantPlaceRule> created = CreateRules(plantType).AsReadOnly();
            rulesByPlant[plantType] = created;
            return created;
        }

        private static List<IPlantPlaceRule> CreateRules(int plantType)
        {
            var list = new List<IPlantPlaceRule>
            {
                iceRoadRule,
                puffLevelRule,
            };

            Layer layer = GetLayer(plantType);
            if (layer == Layer.Fly)
            {
                list.Add(emptyFlyRule);
                return list;
            }

            list.Add(stoneRule);
            list.Add(gridItemRule);
            list.Add(doubleBoxOverlapRule);

            if (plantType == 1169) // BigPumpkin
            {
                list.Add(bigPumpkinRule);
                return list;
            }
            if (plantType == 221) // MixAnim
            {
                return list;
            }
            if (layer == Layer.Pot)
            {
                list.Add(potTerrainRule);
                list.Add(emptyPotRule);
                return list;
            }

            list.Add(roofRule);

            if (plantType == 244) // MixBomb
            {
                list.Add(mixBombRule);
                return list;
            }
            if (plantType == 245) // Imitater
            {
                return list;
            }
            if (plantType == 256) // Present
            {
                list.Add(presentRule);
                return list;
            }

            if (TypeConfiguration.GetPlants(PlantCategory.PurplePlants).Contains(plantType))
            {
                list.Add(purplePlantRule);
            }

            if (TypeConfiguration.GetPlants(PlantCategory.DoubleBoxPlants).Contains(plantType))
            {
                list.Add(doubleBoxRule);
                return list;
            }

            if (layer == Layer.Pumpkin)
            {
                list.Add(emptyPumpkinRule);
                list.Add(pumpkinSpaceRule);
                list.Add(waterPumpkinSupportRule);
                return list;
            }

            if (IsPuffCompat(plantType))
            {
                list.Add(puffTerrainRule);
                list.Add(puffCountRule);
                return list;
            }

            list.Add(ordinaryTerrainRule);
            if (IsWaterPlantCompat(plantType))
            {
                list.Add(waterPlantSpaceRule);
            }
            else
            {
                list.Add(lilySupportRule);
            }
            list.Add(emptyDefaultRule);
            return list;
        }

        internal static bool IsWaterPlantCompat(int plantType)
        {
            if (TypeConfiguration.GetPlants(PlantCategory.WaterPlants).Contains(plantType))
            {
                return true;
            }
            if (CreatePlant.Instance != null && CreatePlant.Instance.IsWaterPlant(plantType))
            {
                return true;
            }
            return plantType == 12 || plantType == 15 || plantType == 252
                || plantType == 1049 || plantType == 1050 || plantType == 1051
                || plantType == 1056 || plantType == 1066 || plantType == 1067
                || plantType == 1068 || plantType == 1069;
        }

        internal static bool IsPuffCompat(int plantType)
        {
            if (TypeConfiguration.GetPlants(PlantCategory.PuffPlants).Contains(plantType))
            {
                return true;
            }
            if (CreatePlant.Instance != null && CreatePlant.Instance.IsPuff(plantType))
            {
                return true;
            }
            return plantType == 6 || plantType == 1018 || plantType == 1019
                || plantType == 1021 || plantType == 1022 || plantType == 1031
                || plantType == 1035 || plantType == 1036 || plantType == 1044
                || plantType == 1065;
        }

        internal static bool TryGetMix(int left, int right, out int result, bool ordered)
        {
            result = 0;
            if (MixData.data == null || left < 0 || right < 0)
            {
                return false;
            }
            int direct = MixData.data[left, right];
            if (direct != 0)
            {
                result = direct;
                return true;
            }
            if (!ordered)
            {
                int reverse = MixData.data[right, left];
                if (reverse != 0)
                {
                    result = reverse;
                    return true;
                }
            }
            return false;
        }
    }
}

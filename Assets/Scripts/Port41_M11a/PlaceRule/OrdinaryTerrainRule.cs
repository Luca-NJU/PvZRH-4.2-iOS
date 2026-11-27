namespace PlaceRule
{
    public class OrdinaryTerrainRule : IPlantPlaceRule
    {
        public bool Check(Board board, BoardGrid grid, int plantType)
        {
            if (grid == null) return false;
            switch (grid.boxType)
            {
                case BoxType.Grass:
                    return !PlaceManager.IsWaterPlantCompat(plantType);
                case BoxType.Water:
                    return !IsHardLand(plantType);
                case BoxType.Dirt:
                    return TypeMgr.IsCaltrop(plantType) || TypeMgr.IsNut(plantType) || TypeMgr.IsPotatoMine(plantType);
                default:
                    return true;
            }
        }

        public static bool IsHardLand(int plantType)
        {
            if (plantType == 1190 || TypeMgr.IsCaltrop(plantType))
            {
                return true;
            }
            return TypeConfiguration.GetPlants(PlantCategory.PotatoPlants).Contains(plantType) || TypeMgr.IsPotatoMine(plantType);
        }
    }
}

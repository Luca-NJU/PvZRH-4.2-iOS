using System.Collections.Generic;

namespace PlaceRule
{
    public class PresentRule : IPlantPlaceRule
    {
        public bool Check(Board board, BoardGrid grid, int plantType)
        {
            if (grid == null) return false;
            IReadOnlyList<Plant> plants = grid.GetPlantsOnLayer(Layer.Default);
            for (int i = 0; i < plants.Count; i++)
            {
                Plant p = plants[i];
                if (p == null) continue;
                if (CoreEnums.baiscPlants.Contains(p.thePlantType) && PlaceManager.TryGetMix(p.thePlantType, plantType, out _, true))
                {
                    return true;
                }
            }
            return false;
        }
    }
}

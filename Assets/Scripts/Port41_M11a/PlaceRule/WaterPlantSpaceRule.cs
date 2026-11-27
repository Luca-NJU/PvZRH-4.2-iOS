namespace PlaceRule
{
    public class WaterPlantSpaceRule : IPlantPlaceRule
    {
        public bool Check(Board board, BoardGrid grid, int plantType)
        {
            if (grid == null) return false;
            if (grid.boxType != BoxType.Water) return true;
            return !grid.HasPlantOnLayer(Layer.Lily)
                && !grid.HasPlantOnLayer(Layer.Pumpkin)
                && !grid.HasPlantOnLayer(Layer.Pot);
        }
    }
}

namespace PlaceRule
{
    public class EmptyLayerRule : IPlantPlaceRule
    {
        private readonly Layer layer;

        public EmptyLayerRule(Layer layer)
        {
            this.layer = layer;
        }

        public bool Check(Board board, BoardGrid grid, int plantType)
        {
            return grid != null && !grid.HasPlantOnLayer(layer);
        }
    }
}

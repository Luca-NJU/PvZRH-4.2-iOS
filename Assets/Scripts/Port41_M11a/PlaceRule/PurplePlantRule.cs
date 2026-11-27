namespace PlaceRule
{
    public class PurplePlantRule : IPlantPlaceRule
    {
        public bool Check(Board board, BoardGrid grid, int plantType)
        {
            return Mouse.Instance != null && Mouse.Instance.thePlantOnGlove != null;
        }
    }
}

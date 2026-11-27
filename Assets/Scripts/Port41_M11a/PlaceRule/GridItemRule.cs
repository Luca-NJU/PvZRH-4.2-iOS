using UnityEngine;

namespace PlaceRule
{
    public class GridItemRule : IPlantPlaceRule
    {
        public bool Check(Board board, BoardGrid grid, int plantType)
        {
            if (board == null || grid == null || board.griditemArray == null)
            {
                return true;
            }
            for (int i = 0; i < board.griditemArray.Length; i++)
            {
                GameObject go = board.griditemArray[i];
                if (go == null) continue;
                GridItem item = go.GetComponent<GridItem>();
                if (item == null) continue;
                if (item.theItemColumn != grid.theColumn || item.theItemRow != grid.theRow) continue;

                if (!item.BlocksPlanting) continue;
                int t = item.itemType != 0 ? item.itemType : (int)item.theItemType;
                if (t < 0 || t > 12) continue;
                if (t == 2 || t == 3) continue; // Ladder (3) and unused slot 2 do not block
                if (t == 7) // Grave: only Gravebuster(239) or Tower_gravebuster(361)
                {
                    if (plantType == 239 || plantType == 361) continue;
                    return false;
                }
                return false;
            }
            return true;
        }
    }
}

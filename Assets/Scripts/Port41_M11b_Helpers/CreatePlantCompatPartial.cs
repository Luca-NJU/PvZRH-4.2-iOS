using UnityEngine;
using ZenGarden;
using PlantType = MixData.PlantType;

public partial class CreatePlant : MonoBehaviour
{
    private void AddToList(Plant plant)
    {
        if (plant == null || board?.plantArray == null) return;
        Board.TrackInstance(ref board.plantArray, plant.gameObject);
    }

    private void CreatePlantParticle(int column, int row, Vector3 position)
    {
        if (GameAPP.particlePrefab[11] != null && board != null)
            Object.Instantiate(GameAPP.particlePrefab[11], position, Quaternion.identity, board.transform);
    }

    private static void DestoryParticle(GameObject obj) { if (obj != null) Object.Destroy(obj); }

    private static int GetMixLayerPriority(Plant plant)
    {
        if (plant == null) return 0;
        if (TypeMgr.IsPot(plant.thePlantType)) return 2;
        return TypeMgr.IsPumpkin(plant.thePlantType) ? 1 : 0;
    }

    private bool MixFail(int theBoxColumn, int theBoxRow, PlantType newPlantType)
        => !CheckBox(theBoxColumn, theBoxRow, (int)newPlantType);

    public static GardenPlant SetPlantInGarden(int column, int row, PlantType theSeedType, Transform parent, bool preview = false, bool inGarden = true, bool inWorld = false)
    {
        GameObject prefab = GameAPP.plantPrefab[(int)theSeedType] ?? GameAPP.prePlantPrefab[(int)theSeedType];
        GameObject go = prefab != null ? Object.Instantiate(prefab, parent) : new GameObject($"GardenPlant_{theSeedType}");
        if (prefab == null && parent != null) go.transform.SetParent(parent, false);
        if (!go.TryGetComponent<GardenPlant>(out var gp))
            gp = go.AddComponent<GardenPlant>();
        gp.data = new GardenPlantData(column, row, theSeedType, 0);
        gp.preview = preview;
        return gp;
    }
}

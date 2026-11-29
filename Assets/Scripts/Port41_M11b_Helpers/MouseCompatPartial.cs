using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using PlantType = MixData.PlantType;

public partial class Mouse : MonoBehaviour
{
    private void Start()
    {
        if (Instance == null) Instance = this;
        CursorChange.SetDefaultCursor();
    }

    private void FixedUpdate()
    {
        if (GameAPP.theGameStatus != 0) return;
        LightUpPlantUnderMouse();
    }

    private void LightUpPlantUnderMouse()
    {
        if (theItemOnMouse == null) return;
        var hits = Physics2D.RaycastAll(WorldPointerPosition, Vector2.zero);
        foreach (var h in hits)
        {
            if (h.collider != null && h.collider.CompareTag("Plant") && h.collider.TryGetComponent<Plant>(out var p))
                p.FlashOnce();
        }
        foreach (var p in GetPlantsOnMouse()) if (p != null) p.FlashOnce();
    }

    private void AddNewCard(PlantType theSeedType)
    {
        if (InitBoard.Instance != null) InitBoard.Instance.CreateCard(theSeedType, true, true);
    }

    private void ChangeCardSprite(PlantType theSeedType, CardUI card)
    {
        if (card == null) return;
        card.theSeedType = (int)theSeedType;
        if (card.transform.childCount > 0)
        {
            var img = card.transform.GetChild(0).GetComponent<Image>();
            var sprite = GameAPP.spritePrefab[(int)theSeedType];
            if (img != null && sprite != null) img.sprite = sprite;
        }
    }

    public void ClickZombieCard(IZECard card) => ClickOnIZECard(card);

    public bool DisassemblePlant(Plant plant, bool force = false)
    {
        if (plant == null || plant.board == null) return false;
        Board activeBoard = plant.board;
        bool free = force || GameAPP.developerMode || activeBoard.boardTag.isDixMix;
        if (!free && !Lawnf.TravelAdvanced(AdvBuff.拆分)) return false;

        int first = plant.firstFusionParent;
        int second = plant.secondFusionParent;
        if ((first < 0 || second < 0) && !MixData.TryGetParents(plant.thePlantType, out first, out second))
            return false;

        const int sunCost = 500;
        if (!free && activeBoard.theSun < sunCost)
        {
            InGameText.Instance?.EnableText("拆解需要500阳光", 5f);
            return false;
        }

        Vector2 position = (plant.shadow != null ? plant.shadow.transform.position : plant.transform.position)
            + Vector3.up * 0.5f;
        var cardTypes = new List<int> { first, second };
        if (plant.thePlantType == (int)PlantType.CobCannon && cardTypes.Contains((int)PlantType.Cornpult))
            cardTypes.Add((int)PlantType.Cornpult);
        if (plant.thePlantType == (int)PlantType.SpruceBallista && cardTypes.Contains((int)PlantType.SpruceShooter))
            cardTypes.Add((int)PlantType.SpruceShooter);

        var cards = new List<DroppedCard>();
        foreach (int cardType in cardTypes)
        {
            var card = Lawnf.SetDroppedCard(position, (PlantType)cardType);
            if (card == null)
            {
                foreach (var spawned in cards)
                    Destroy(spawned.gameObject);
                return false;
            }
            cards.Add(card);
        }

        plant.Die((int)DieReason.ByDisMix);
        if (!free) activeBoard.UseSun(sunCost);
        var glove = GameObject.Find("Glove");
        if (glove != null && glove.TryGetComponent<GloveMgr>(out var manager))
            manager.StartCooldown(free ? 10f : 20f);
        GameAPP.PlaySound(23);
        return true;
    }

    private List<Zombie> GetZombiesOnMouse()
    {
        var list = new List<Zombie>();
        foreach (var h in Physics2D.RaycastAll(WorldPointerPosition, Vector2.zero))
            if (h.collider != null && h.collider.TryGetComponent<Zombie>(out var z) && z.theStatus != 1 && !list.Contains(z))
                list.Add(z);
        return list;
    }

    private void Bejeweled1(CardUI card)
    {
        if (card == null || Board.Instance == null) return;
        if (BejeweledManager.Instance != null && Board.Instance.theSun >= card.theSeedCost)
        {
            Board.Instance.UseSun(card.theSeedCost);
            BejeweledManager.Instance.RefrashBejeweldPlant();
            ClearItemOnMouse();
            GameAPP.PlaySound((int)SoundType.PlantGrow, 0.5f, 1.0f);
        }
        else Single(card);
    }

    private bool BilliardBall2(CardUI card)
    {
        var lawn = Board.Instance;
        var type = (PlantType)card.theSeedType;
        if (type == PlantType.ObsidianWallNut)
        {
            if (card.isAvailable && !card.disabled && BilliardManager.Instance != null &&
                BilliardManager.Instance.billiardRod != null && BilliardManager.Instance.billiardRod.Upgrade())
            {
                lawn.UseSun(card.theSeedCost);
                card.disabled = true;
            }
            return true;
        }

        string path;
        switch (type)
        {
            case PlantType.StarFruit: path = "Items/BigStar"; break;
            case PlantType.SuperStar: path = "Items/BigSuperStar"; break;
            case PlantType.UltimateStar: path = "Items/BigUltimateStar"; break;
            default: return false;
        }
        if (!card.isAvailable || card.disabled || !M16WorldPointer.CanPlay) return true;

        var prefab = Resources.Load<GameObject>(path);
        if (prefab == null || !prefab.TryGetComponent<BigStar>(out _)) return true;
        var meteor = Object.Instantiate(prefab, lawn.transform, false).GetComponent<BigStar>();
        meteor.BeginBilliardPurchase(lawn);
        lawn.UseSun(card.theSeedCost);
        card.CD = 0f;
        card.isAvailable = false;
        return true;
    }

    private bool HammerClick(CardUI card)
    {
        if (card == null || Hammer.Instance == null || Board.Instance == null) return false;
        PlantType type = (PlantType)card.theSeedType;
        if (type != PlantType.CherryBomb && type != PlantType.IceShroom && type != PlantType.Jalapeno)
            return false;
        if (card.disabled || !card.isAvailable)
        {
            GameAPP.PlaySound(26);
            return true;
        }
        if (Hammer.Instance.SwitchType(card.theSeedType)) Board.Instance.UseSun(card.theSeedCost);
        return true;
    }

    private void ReinforcePlant()
    {
        var plants = GetPlantsOnMouse();
        ClearItemOnMouse();
        foreach (var p in plants)
            if (p != null && p.thePlantHealth > 0) { p.Upgrade(p.GetLevel() + 1, false, false); break; }
    }

    private Plant SetPlantFromCard(int column, int row, PlantType type)
    {
        if (CreatePlant.Instance == null) return null;
        var go = CreatePlant.Instance.SetPlant(column, row, (int)type);
        return go != null ? go.GetComponent<Plant>() : null;
    }

    private void SetPlantLevel(Plant plant)
    {
        if (plant == null) return;
        plant.Upgrade(1, true, false);
        plant.ModifyDamage(PlantDamageAdder.Level, 0.25f, true);
        if (ParticleManager.Instance != null)
            ParticleManager.Instance.SetParticle(ParticleType.RandomCloud, plant.transform.position, plant.thePlantRow);
    }

    private void Shooting1(CardUI card)
    {
        if (card == null) return;
        var converted = TurnPlantsToNewPlants(card, (PlantType)card.theSeedType, PlantType.Peashooter);
        if (converted.Length == 0) Single(card);
    }

    private void Shooting4(CardUI card)
    {
        if (card == null) return;
        var converted = TurnPlantsToNewPlants(card, (PlantType)card.theSeedType, PlantType.SunFlower);
        if (converted.Length == 0) Single(card);
    }

    private bool Shooting5(CardUI card)
    {
        if (card == null) return false;
        var converted = TurnPlantsToNewPlants(card, (PlantType)card.theSeedType, PlantType.WallNut);
        return converted.Length > 0 || card != null;
    }

    private void Single(CardUI card)
    {
        if (card == null) return;
        var converted = TurnPlantsToNewPlants(card, (PlantType)card.theSeedType, (PlantType)thePlantTypeOnMouse);
        if (converted.Length == 0)
        {
            if (thePlantTypeOnMouse >= 0) AddNewCard((PlantType)thePlantTypeOnMouse);
            ClickOnCard(card);
        }
    }

    private Plant TryChomperPlant()
    {
        if (Board.Instance?.gridSystem != null)
        {
            var grid = Board.Instance.gridSystem.GetGrid(theMouseColumn, theMouseRow);
            if (grid != null)
            {
                foreach (var p in grid.plants)
                {
                    if (p != null && p.thePlantType == 5) { p.SetAttributeCountdown(0f); return p; }
                }
            }
        }
        return SetPlantFromCard(theMouseColumn, theMouseRow, (PlantType)thePlantTypeOnMouse);
    }

    private static UltimateSeaShroom FindUltimateSeaCardTarget(int column, int row, int seed)
    {
        if (seed is not (8 or 10 or 11)) return null;
        foreach (var occupant in Lawnf.Get1x1Plants(column, row))
            if (occupant is UltimateSeaShroom sea && sea.thePlantHealth > 0) return sea;
        return null;
    }

    private static Plant FindFedSeaShroom(int column, int row)
    {
        foreach (Plant plant in Lawnf.Get1x1Plants(column, row))
            if (plant != null && plant.thePlantHealth > 0 && plant is SeaFume or SeaScaedyshroom or IceSeaShroom or DoomSeaShroom or SeaHypno)
                return plant;
        return null;
    }

    public Plant TryEatSeashroom(int column, int row)
    {
        Plant plant = FindFedSeaShroom(column, row);
        switch (plant)
        {
            case SeaFume fume: fume.Eat(); break;
            case SeaScaedyshroom scaredy: scaredy.EatSeashroom(); break;
            case IceSeaShroom ice: ice.Eat(); break;
            case DoomSeaShroom doom: doom.Eat(); break;
            case SeaHypno hypno: hypno.Eat(); break;
        }
        return plant;
    }

    private Plant TryHamburgerPlant(PlantType thePlantType)
    {
        if (Board.Instance?.gridSystem != null)
        {
            var grid = Board.Instance.gridSystem.GetGrid(theMouseColumn, theMouseRow);
            if (grid != null && grid.plants.Count > 0)
            {
                var host = grid.plants[0];
                if (host != null) { host.Recover(500); return host; }
            }
        }
        return SetPlantFromCard(theMouseColumn, theMouseRow, thePlantType);
    }

    private Plant TryRepairPlant()
    {
        foreach (var p in GetPlantsOnMouse())
            if (p != null && p.thePlantHealth < p.thePlantMaxHealth) { p.Recover(p.thePlantMaxHealth); return p; }
        return null;
    }

    private Plant TrySubmarinePlant()
    {
        if (Board.Instance?.gridSystem != null)
        {
            var grid = Board.Instance.gridSystem.GetGrid(theMouseColumn, theMouseRow);
            if (grid != null && grid.plants.Count > 0) return grid.plants[0];
        }
        return SetPlantFromCard(theMouseColumn, theMouseRow, (PlantType)thePlantTypeOnMouse);
    }

    private bool TrySynchronizeHeldPlant()
    {
        if (!TravelRogueManager.IsLevel || theItemOnMouse == null) return false;
        var card = theItemOnMouse.GetComponent<CardUI>();
        var screenPos = Camera.main != null ? (Vector2)Camera.main.WorldToScreenPoint(WorldPointerPosition) : (Vector2)Input.mousePosition;
        return (card != null && TravelRogueManager.Instance != null && TravelRogueManager.Instance.PlantSyncTargetAt(card, screenPos) != null)
            || thePlantTypeOnMouse >= 0;
    }

    private Plant[] TurnPlantsToNewPlants(CardUI card, PlantType newType, PlantType nextType)
    {
        var list = new List<Plant>();
        if (CreatePlant.Instance == null || Board.Instance == null) return list.ToArray();
        var go = CreatePlant.Instance.SetPlant(theMouseColumn, theMouseRow, (int)newType);
        if (go != null && go.TryGetComponent<Plant>(out var placed)) list.Add(placed);
        if (list.Count == 0 && (int)nextType >= 0)
        {
            var nextGo = CreatePlant.Instance.SetPlant(theMouseColumn, theMouseRow, (int)nextType, isFreeSet: true);
            if (nextGo != null && nextGo.TryGetComponent<Plant>(out var resurrected)) list.Add(resurrected);
        }
        return list.ToArray();
    }
}

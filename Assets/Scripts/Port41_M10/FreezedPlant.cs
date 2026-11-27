using PlantType = MixData.PlantType;
using UnityEngine;

public class FreezedPlant : GridItem, IDamageable
{
    public Team Team { get; set; } = Team.Player;
    public int Row => theItemRow;
    public float health = 2000f;
    public float maxHealth = 2000f;
    public bool fired;
    public int fireCount;
    public int thePlantType;
    public GameObject g;
    public GameObject iceTrap;
    public GameObject iceTrap2;
    public SavePlantData savedData;
    public bool saved;

    private Plant capturedPlant;
    private bool wasEnabled;
    private float originalPlaybackSpeed;
    private Animator capturedAnimator;

    protected override void Start()
    {
        base.Start();
        if (itemType == 0)
        {
            theItemType = GridItemType.IceBlock;
            itemType = (int)GridItemType.IceBlock;
        }
    }

    public bool Wrap(Plant plant)
    {
        if (plant == null || IsRetiring || capturedPlant != null || plant.board != board
            || plant.thePlantRow != theItemRow || plant.thePlantColumn != theItemColumn)
            return false;
        capturedPlant = plant;
        wasEnabled = plant.enabled;
        plant.enabled = false;
        capturedAnimator = plant.GetComponent<Animator>();
        if (capturedAnimator != null)
        {
            originalPlaybackSpeed = capturedAnimator.speed;
            capturedAnimator.speed = 0f;
        }
        thePlantType = plant.thePlantType;
        return true;
    }

    public void ApplyHeat(int amount)
    {
        if (amount <= 0 || IsRetiring)
            return;
        fired = true;
        fireCount++;
        TakeDamage(amount, null);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (IsRetiring || collision == null || !collision.TryGetComponent<Bullet>(out var bullet)
            || bullet.isZombieBullet || bullet.hasHitTarget || bullet.theBulletRow != Row || bullet.Damage <= 0)
            return;

        if (bullet.isHot)
        {
            bullet.hitTimes++;
            ApplyHeat(bullet.Damage);
            bullet.hasHitTarget = true;
            bullet.Die();
            return;
        }

        if (!fired && (bullet.theMovingWay == 0 || bullet.theMovingWay == 2))
            HitBullet(bullet);
    }

    public void TakeDamage(int value, IDamageMaker damageFrom, DamageType damageType = DamageType.Normal,
        int reportType = -1, bool fix = false)
    {
        if (value <= 0 || IsRetiring)
            return;
        health = Mathf.Max(0f, health - value);
        if (health <= 0f)
            Die();
    }

    protected override void DieEvent()
    {
        if (capturedPlant != null)
        {
            if (capturedAnimator != null)
                capturedAnimator.speed = originalPlaybackSpeed;
            capturedPlant.enabled = wasEnabled;
            return;
        }

        if (!saved || savedData == null || board == null || board.createPlant == null)
            return;
        var payload = board.createPlant.SetPlant(theItemColumn, theItemRow, (int)savedData.thePlantType, isFreeSet: true);
        if (payload != null && payload.TryGetComponent<Plant>(out var plant) && savedData.thePlantHealth > 0)
            plant.thePlantHealth = Mathf.Min(savedData.thePlantHealth, plant.thePlantMaxHealth);
    }

    public void InitFreezedPlant(MixData.PlantType plantType)
    {
        thePlantType = (int)plantType;
        itemType = (int)GridItemType.IceBlock;
        theItemType = GridItemType.IceBlock;
    }

    public static FreezedPlant InitFreezedPlant(int column, int row, int plantType = -1)
    {
        var item = GridItem.Spawn(column, row, (int)GridItemType.IceBlock);
        if (item == null) return null;
        if (item is FreezedPlant fp)
        {
            if (plantType >= 0) fp.thePlantType = plantType;
            return fp;
        }
        if (!item.TryGetComponent<FreezedPlant>(out var comp))
            comp = item.gameObject.AddComponent<FreezedPlant>();
        comp.board = item.board;
        comp.theItemColumn = column;
        comp.theItemRow = row;
        comp.itemType = (int)GridItemType.IceBlock;
        comp.theItemType = GridItemType.IceBlock;
        if (plantType >= 0) comp.thePlantType = plantType;
        return comp;
    }

    public static FreezedPlant FreezePlant(Plant plant, bool fire = false)
    {
        if (plant == null) return null;
        var item = GridItem.SetGridItem(plant.thePlantColumn, plant.thePlantRow, GridItemType.IceBlock);
        if (item == null) return null;
        var fp = item as FreezedPlant;
        if (fp == null && !item.TryGetComponent<FreezedPlant>(out fp))
            fp = item.gameObject.AddComponent<FreezedPlant>();
        fp.board = plant.board != null ? plant.board : Board.Instance;
        fp.theItemColumn = plant.thePlantColumn;
        fp.theItemRow = plant.thePlantRow;
        fp.fired = fire;
        fp.saved = true;
        fp.savedData = new SavePlantData(plant);
        fp.Wrap(plant);
        CreateParticle.SetParticle((int)ParticleType.IceImpact, plant.transform.position, plant.thePlantRow);
        return fp;
    }

    public PlantType GetPlantType(int index)
    {
        switch (index)
        {
            case 1: return PlantType.Peashooter;
            case 2: return PlantType.SnowPeaShooter;
            case 3: return PlantType.IceShroom;
            case 4: return PlantType.FumeShroom;
            case 5: return PlantType.Squash;
            case 6: return PlantType.WallNut;
            case 7: return PlantType.DoomShroom;
            case 8: return PlantType.CattailPlant;
            default:
                int fallback = thePlantType > 0 ? thePlantType : 0;
                return (PlantType)fallback;
        }
    }

    private void HitBullet(Bullet bullet)
    {
        if (bullet == null || IsRetiring) return;
        bullet.hitTimes++;
        bullet.hasHitTarget = true;
        TakeDamage(bullet.Damage, null);
        bullet.Die();
    }

    public void SetEntity(Team team)
    {
        if (IsRetiring) return;
        if (team == Team.AI && CreateZombie.Instance != null)
        {
            CreateZombie.Instance.SetZombie(theItemColumn, theItemRow, 0, transform.position.x, false);
            CreateParticle.SetParticle((int)ParticleType.SnowPeaSplat, transform.position, theItemRow);
            Die();
            return;
        }
        if (team == Team.Player && CreatePlant.Instance != null)
        {
            int pt = thePlantType > 0 ? thePlantType : (int)GetPlantType(UnityEngine.Random.Range(1, 9));
            var go = CreatePlant.Instance.SetPlant(theItemColumn, theItemRow, pt, isFreeSet: true);
            if (go != null && savedData != null && go.TryGetComponent<Plant>(out var pl))
                savedData.LoadData(pl);
            CreateParticle.SetParticle((int)ParticleType.IceImpact, transform.position, theItemRow);
        }
        Die();
    }
}

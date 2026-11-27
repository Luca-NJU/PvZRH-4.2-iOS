using UnityEngine;

public class UltimateCactus : Cactus
{
    private Transform skillMuzzle;
    private float shootingTimeLeft;

    protected override void Awake()
    {
        base.Awake();
        skillMuzzle = transform.Find("Shoot");
    }

    protected override int GetBulletType()
    {
        return 100;
    }

    protected override void Start()
    {
        base.Start();
        if (thePlantType == (int)MixData.PlantType.UltimateCactus && anim != null)
            anim.SetTrigger("super");
    }

    public override GameObject Shoot1()
    {
        GameObject shot = base.Shoot1();
        if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
            bullet.parentPlant = gameObject;
        return shot;
    }

    public void StartShooting()
    {
        this.SetPlantStatus(PlantStatus.UltimateCactus_superskill);
        shootingTimeLeft = 10f;
    }

    public virtual void StopShooting()
    {
        this.SetPlantStatus(PlantStatus.Default);
        shootingTimeLeft = 0f;
    }

    public override void Crashed()
    {
        if (TravelRoguePlant.HasCrushProtection(this)) return;
        FlashOnce();
        Die();
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        OnFixedUpdate();
    }

    protected virtual void OnFixedUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0 || thePlantHealth <= 0 ||
            this.GetPlantStatus() != PlantStatus.UltimateCactus_superskill)
            return;

        shootingTimeLeft -= Time.fixedDeltaTime;
        if (shootingTimeLeft <= 0f)
        {
            StopShooting();
            return;
        }

        if (skillMuzzle == null || (anim != null && anim.speed == 0f))
            return;

        Vector3 origin = skillMuzzle.position;
        int shotCount = Mathf.Max(1, (int)thePlantSpeed);
        GameAPP.PlaySound(Random.Range(3, 5));
        for (int i = 0; i < shotCount; i++)
        {
            float shotTime = Time.time + Time.fixedDeltaTime * i / shotCount;
            float angle = Mathf.Sin(shotTime * (2f * Mathf.PI)) * (45f * Mathf.Deg2Rad);
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            GameObject shot = Port41BulletHelper.SpawnDirectionalBullet(
                origin.x, origin.y, thePlantRow, direction, GetBulletType(), attackDamage, rotateRoot: true);
            if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
            {
                bullet.parentPlant = gameObject;
                bullet.fromType = (MixData.PlantType)thePlantType;
            }
        }
    }
}

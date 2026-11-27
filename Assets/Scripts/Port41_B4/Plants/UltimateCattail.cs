using UnityEngine;

public class UltimateCattail : CattailPlant, IChargeByFire
{
    public Transform laserFrom;
    private const int UltimateCattailSpike = 180;
    private float _laserTimer = 6f;

    protected override void Awake()
    {
        base.Awake();
        if (laserFrom == null)
            laserFrom = Port41BulletHelper.FindChildRecursive(transform, "ShootFire");
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0) return;
        _laserTimer -= Time.deltaTime;
        if (_laserTimer <= 0f)
        {
            _laserTimer = 8f;
            ChargeByFire();
        }
    }

    public void ChargeByFire()
    {
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, laserFrom, new Vector3(0.5f, 0.7f, 0f));
        Port41BulletHelper.SpawnBullet(origin.x, origin.y, thePlantRow, 107, 6, 300);
    }

    public void AnimLaserUp()
    {
        ChargeByFire();
    }

    public virtual void AnimLaserOver()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }

    public virtual void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        attributeCountdown = 8f;
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        foreach (var p in Lawnf.Get3x3Plants(thePlantColumn, thePlantRow))
        {
            if (p != null && p.thePlantHealth < p.thePlantMaxHealth) p.Recover(40);
        }
    }

    public void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }

    public void ChargeByFire(int value = 1)
    {
        Recover(50 * Mathf.Max(1, value));
    }

    protected override Bullet Shoot1()
    {
        if (board == null || GameAPP.theGameStatus != 0 || GameAPP.bulletPrefab[UltimateCattailSpike] == null)
            return null;

        Transform leftMuzzle = Port41BulletHelper.FindChildRecursive(transform, "z_2");
        Transform rightMuzzle = Port41BulletHelper.FindChildRecursive(transform, "z _2");
        int damage = Lawnf.TravelUltimate(43) ? attackDamage * 3 : attackDamage;
        Bullet left = FireSpike(leftMuzzle, damage);
        Bullet right = rightMuzzle != null ? FireSpike(rightMuzzle, damage) : null;
        if (left != null || right != null)
            GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return right != null ? right : left;
    }

    private Bullet FireSpike(Transform muzzle, int damage)
    {
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, muzzle, new Vector3(0.45f, 0.35f, 0f));
        if (muzzle != null) origin.y += 0.1f;
        // The managed bullet controller uses movement 6 for homing.
        GameObject shot = Port41BulletHelper.SpawnBullet(origin.x, origin.y, thePlantRow, UltimateCattailSpike, 6, damage);
        if (shot == null || !shot.TryGetComponent<Bullet>(out var bullet)) return null;
        bullet.fromType = (MixData.PlantType)thePlantType;
        return bullet;
    }
}

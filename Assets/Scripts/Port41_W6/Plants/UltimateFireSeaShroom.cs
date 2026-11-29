using System.Collections.Generic;
using UnityEngine;

public class UltimateFireSeaShroom : Shooter, IChargeByFire
{
    private int thisCount;
    private int current;
    private int rest = 10;

    protected override void Awake()
    {
        base.Awake();
        Transform sh = transform.Find("Shoot");
        if (sh == null) sh = transform.Find("shoot");
        if (sh == null && transform.Find("Shadow") == null)
        {
            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
        }
    }

    protected override void Start()
    {
        base.Start();
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected override GameObject FireShot() => FireCattailShot();

    protected override void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }
    public new virtual void Shoot1() => FireCattailShot();

    private GameObject FireCattailShot()
    {
        if (board == null || board != Board.Instance || GameAPP.theGameStatus != 0
            || GameAPP.bulletPrefab[180] == null) return null;

        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, null, new Vector3(0.45f, 0.35f, 0f));
        int damage = Lawnf.TravelUltimate(43) ? attackDamage * 3 : attackDamage;
        var shot = Port41BulletHelper.SpawnBullet(origin.x, origin.y, thePlantRow, 180,
            (int)BulletMoveWay.MoveRight, damage);
        if (shot == null || !shot.TryGetComponent<Bullet>(out var bullet)) return null;

        bullet.fromType = (MixData.PlantType)thePlantType;
        bullet.parentPlant = gameObject;
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return shot;
    }

    public void ChargeByFire(int count = 1)
    {
        if (GameAPP.theGameStatus != 0) return;
        current += count;
        if (rest > 0 && current >= 5)
        {
            current = 0;
            thisCount++;
            this.AddAttributeCount(1);
            rest--;
            transform.localScale += new Vector3(0.002f, 0.002f, 0f);
        }
    }
}


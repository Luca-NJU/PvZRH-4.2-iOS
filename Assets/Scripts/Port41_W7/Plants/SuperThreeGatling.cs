using System.Collections.Generic;
using UnityEngine;

public class SuperThreeGatling : ThreePeater
{
    private const float BurstDuration = 5f;
    private const float BurstInterval = 0.02f;
    private static readonly int Shooting = Animator.StringToHash("shooting");

    private float timer;
    private float nextBurstShot;
    public int _p;

    private bool CanFire => board != null && GameAPP.theGameStatus == 0 && this.IsPlantActive();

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

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (!CanFire || timer <= 0f) return;

        nextBurstShot -= Mathf.Min(Time.deltaTime, timer);
        timer = Mathf.Max(0f, timer - Time.deltaTime);
        while (nextBurstShot <= 0f && timer > 0f)
        {
            AttributeEvent();
            nextBurstShot += BurstInterval;
        }

        if (timer == 0f) anim?.SetBool(Shooting, false);
    }

    protected override void PlantShootUpdate()
    {
        if (timer <= 0f) base.PlantShootUpdate();
    }

    protected void ProducePortResource()
    {
        if (CreateCoin.Instance != null)
        {
            CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position);
        }
    }

    protected GameObject FirePortBullet(int altOffsetY = 0)
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot()
    {
        if (!CanFire || timer > 0f) return null;
        if (Random.Range(0, 100) >= _p) return base.AnimShoot();

        SuperShoot();
        return null;
    }

    public virtual void AttributeEvent()
    {
        if (!CanFire) return;

        Transform muzzle = transform.Find("headPos2/Shoot");
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, muzzle, new Vector3(0.45f, 0.35f, 0f));
        FireBurstPea(origin, Mathf.Max(0, thePlantRow - 1));
        FireBurstPea(origin, thePlantRow);
        FireBurstPea(origin, Mathf.Min(board.roadNum - 1, thePlantRow + 1));
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
    }

    public virtual void Shoot1() => AnimShoot();

    public virtual void SuperShoot()
    {
        if (!CanFire || timer > 0f) return;

        timer = BurstDuration;
        nextBurstShot = BurstInterval;
        thePlantAttackCountDown = BurstDuration;
        Recover(thePlantMaxHealth);
        anim?.SetBool(Shooting, true);
        AttributeEvent();
    }

    public override void TakeDamage(int damage)
    {
        if (timer <= 0f) base.TakeDamage(damage);
    }

    private void FireBurstPea(Vector3 origin, int row)
    {
        if (CreateBullet.Instance == null || row < 0 || row >= board.roadNum) return;

        bool adjacent = row != thePlantRow;
        float x = origin.x + Random.Range(-0.1f, 0.1f);
        float y = origin.y + Random.Range(-0.1f, 0.1f);
        int movement = adjacent ? (int)BulletMoveWay.MoveRight_threePeater : (int)BulletMoveWay.MoveRight;
        GameObject shot = CreateBullet.Instance.SetBullet(x, y, row, (int)CreateBullet.BulletType.Pea, movement);
        if (shot == null || !shot.TryGetComponent<Bullet>(out var bullet)) return;

        shot.transform.Rotate(0f, 0f, Random.Range(-15f, 15f));
        bullet.StraightSpeed = Random.Range(12f, 14f);
        bullet.Damage = 3 * attackDamage;
        bullet.fromType = (MixData.PlantType)thePlantType;
    }

    protected void DoPortExplosion(float radius = 2.5f)
    {
        if (board == null) return;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && z.theStatus != 1 && Vector2.Distance(z.transform.position, transform.position) <= radius)
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
        }
    }

    public override void Crashed()
    {
        if (timer > 0f || TravelRoguePlant.HasCrushProtection(this)) return;
        FlashOnce();
        Die();
    }
}

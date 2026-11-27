using System.Collections.Generic;
using UnityEngine;

public class MachineNut : WallNut
{
    private bool _defenseStatus;
    private float _modeTimer;

    protected override void Awake()
    {
        base.Awake();
        isNut = true;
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
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        LimHealth();
        _modeTimer += Time.deltaTime;
        if (_modeTimer >= 4f)
        {
            _modeTimer = 0f;
            TurnStatus();
        }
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
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void DieEvent()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        if (board != null) new BoardAction(board).CreateFireLine(thePlantRow, 1800);
        GameAPP.PlaySound(57, 0.5f, 1f);
    }

    public virtual void InfluenceByIceShroom()
    {
        Recover(100);
        theFreezeCountDown = 0f;
    }

    public virtual void Instead()
    {
        if (thePlantHealth > 0) Recover(Mathf.Max(50, thePlantMaxHealth / 4));
    }

    public virtual void LimHealth()
    {
        if (thePlantMaxHealth > 0 && thePlantHealth > thePlantMaxHealth)
            thePlantHealth = thePlantMaxHealth;
        if (_defenseStatus && thePlantHealth < Mathf.Max(1, thePlantMaxHealth / 6) && board != null)
            Recover(Mathf.Max(10, thePlantMaxHealth / 20));
    }

    public virtual void TurnStatus()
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

    protected void DoPortExplosion(float radius = 2.5f)
    {
        if (board == null) return;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && z.theStatus != 1 && Vector2.Distance(z.transform.position, transform.position) <= radius)
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
        }
    }
}

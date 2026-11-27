using System.Collections.Generic;
using UnityEngine;

public class CursePumpkin : Pumpkin
{
    private const float CurseInterval = 7.5f;
    private const float TotalCurse = 1000f;
    private float curseCountdown;

    protected override void Awake()
    {
        base.Awake();
        isPumpkin = true;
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
        curseCountdown = CurseInterval;
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (!this.IsPlantActive() || !isActiveAndEnabled || thePlantHealth <= 0 || board == null || GameAPP.theGameStatus != 0) return;
        curseCountdown -= Time.deltaTime;
        if (curseCountdown <= 0f)
        {
            curseCountdown += CurseInterval;
            ApplyCurse();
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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 34, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void ApplyCurse()
    {
        if (board == null || GameAPP.theGameStatus != 0 || !isActiveAndEnabled || !this.IsPlantActive()) return;
        foreach (var zombie in Lawnf.GetAllZombies(board))
        {
            if (!Lawnf.InLandStatus(zombie) || zombie.theZombieRow != thePlantRow || zombie.theHealth <= 0
                || Mathf.Abs(zombie.transform.position.x - transform.position.x) > 4f)
                continue;
            zombie.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
            break;
        }
    }
    public virtual void DieEvent()
    {
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        GameAPP.PlaySound(57, 0.5f, 1f);
        if (board != null) new BoardAction(board).CreateCherryExplode(transform.position, thePlantRow, damage: 900);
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

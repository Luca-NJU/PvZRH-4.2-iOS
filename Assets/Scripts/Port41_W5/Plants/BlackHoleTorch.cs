using System.Collections.Generic;
using UnityEngine;

public class BlackHoleTorch : TorchWood
{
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
        EvolutionSnowSystem.RegisterWarmthPlant(this, 1);
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 2, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AnimDesotry()
    {
        if (GameAPP.theGameStatus != 0) return;
        CreateParticle.SetParticle(31, transform.position, Mathf.Clamp(thePlantRow, 0, 5));
        GameAPP.PlaySound(31);
    }
    public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
    {
        if (board != null)
        {
            PotEffects.CabbagePotEffect(this);
            PotEffects.MelonPotEffect(this);
        }
        Recover(20);
    }
    public virtual void RowLimit()
    {
        if (GameAPP.theGameStatus != 0 || board == null) return;
        int rowMatches = 0;
        foreach (var pl in Lawnf.GetPlants(thePlantType, board))
        {
            if (pl != null && pl != this && pl.thePlantRow == thePlantRow) rowMatches++;
        }
        if (rowMatches > 0)
        {
            Lawnf.SetDroppedCard(transform.position, (MixData.PlantType)thePlantType);
            InGameText.Instance?.ShowText($"同一行只能放置一个{Lawnf.GetName(thePlantType)}", 3f, -400f);
            Die();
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

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (board == null || GameAPP.theGameStatus != 0 || !isActiveAndEnabled || !this.IsPlantActive()
            || collision == null || !collision.TryGetComponent<Bullet>(out var bullet)
            || bullet.isZombieBullet || bullet.torchWood == gameObject)
            return;

        var projectileBoard = bullet.GetComponentInParent<Board>();
        if (projectileBoard != null && projectileBoard != board) return;

        bullet.torchWood = gameObject;
        int damage = Mathf.RoundToInt(bullet.theBulletDamage * 1.5f);
        board.boardAction.FirePeas(bullet, this, damage, (int)CreateBullet.BulletType.FirePea_red);
    }
}

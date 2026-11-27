using System.Collections.Generic;
using UnityEngine;

public class SeaNut : WallNut
{
    private Vector2 originalScale = Vector2.one;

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
        originalScale = transform != null ? (Vector2)transform.localScale : Vector2.one;
    }

    protected override void ReplaceSprite()
    {
        Transform body = transform.Find("Wallnut_body");
        Transform damagedBody = transform.Find("SeaNut");
        if (body == null || damagedBody == null) return;

        bool damaged = thePlantHealth < thePlantMaxHealth / 3;
        body.gameObject.SetActive(!damaged);
        damagedBody.gameObject.SetActive(damaged);
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        UpdateAttackCountDown();
        float bonus = 1.0f + Mathf.Clamp01(thePlantHealth / 2000.0f) * 0.3f;
        Vector3 desired = new Vector3(originalScale.x * bonus, originalScale.y * bonus, 1f);
        transform.localScale = Vector3.MoveTowards(transform.localScale, desired, Time.deltaTime);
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 600);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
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
        if (TravelRoguePlant.HasCrushProtection(this)) return;
        FlashOnce();
        Die();
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.TryGetComponent<Bullet>(out var b) && !b.isZombieBullet && b.torchWood != gameObject)
        {
            b.torchWood = gameObject;
            b.theBulletDamage = Mathf.RoundToInt(b.theBulletDamage * 1.5f);
            if (board != null) board.boardAction.FirePeas(b, this, b.theBulletDamage, 27);
        }
    }

    protected override void OnTriggerStay2D(Collider2D collision)
    {
        if (collision != null && collision.TryGetComponent<Zombie>(out var z) && z.theZombieRow == thePlantRow && Lawnf.InLandStatus(z))
        {
            if (thePlantAttackCountDown <= 0f)
            {
                thePlantAttackCountDown = 0.5f;
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40));
            }
        }
    }
}

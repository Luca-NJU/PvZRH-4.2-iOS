using System.Collections.Generic;
using UnityEngine;

public class DoomSeed : Plant
{
    private Vector3 plantedScale;
    private bool armed;
    private bool exploded;

    protected override void Awake()
    {
        base.Awake();
        this.SetAttributeCountdown(30f);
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
        plantedScale = transform.localScale;
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (!this.IsPlantActive() || board == null || GameAPP.theGameStatus != 0) return;
        if (armed) return;
        if (attributeCountdown <= 0f)
        {
            AttributeEvent();
            return;
        }
        float progress = 1f - Mathf.Clamp01(attributeCountdown / 30f);
        var targetScale = Vector3.Scale(plantedScale, new Vector3(1f + progress * 0.25f, 1f + progress * 0.25f, 1f));
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime);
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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 24, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0 || armed) return;
        armed = true;
        transform.localScale = Vector3.Scale(plantedScale, new Vector3(1.25f, 1.25f, 1f));
        Transform matureSprite = transform.Find("Sprite/Sprite_1");
        if (matureSprite != null) matureSprite.gameObject.SetActive(true);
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

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (!armed || exploded || board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive()) return;

        Vector2 center = (Vector2)(shadow != null ? shadow.transform.position : transform.position) + Vector2.up;
        foreach (var contact in Physics2D.OverlapCircleAll(center, 5f, zombieLayer))
        {
            if (!BulletHitFilter.TryResolveZombie(contact, out var target) || target.board != board
                || target.theHealth <= 0f || !Lawnf.InLandStatus(target)) continue;

            exploded = true;
            Board owner = board;
            int column = thePlantColumn;
            int row = thePlantRow;
            int source = thePlantType;
            Die();
            owner.boardAction.SetDoom(column, row, true, damage: 1800, fromType: source);
            break;
        }
    }

}

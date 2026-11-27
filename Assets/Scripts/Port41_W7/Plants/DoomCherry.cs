using System.Collections.Generic;
using UnityEngine;

public class DoomCherry : Plant
{
    private bool cherryExploded;
    private bool doomExploded;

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
        this.SetAttributeCountdown(1.5f);
        AnimExplode();
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive()) return;
        if (attributeCountdown <= 0f) AttributeEvent();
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 3, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AnimExplode()
    {
        if (cherryExploded || board == null) return;
        cherryExploded = true;
        Vector2 origin = shadow != null ? shadow.transform.position : transform.position;
        board.boardAction.CreateCherryExplode(origin, thePlantRow, damage: 1800, fromType: thePlantType,
            action: _ => this.AddAttributeCount(1));
    }

    public virtual void AttributeEvent()
    {
        if (doomExploded || board == null) return;
        doomExploded = true;
        Board owner = board;
        int column = thePlantColumn;
        int row = thePlantRow;
        int source = thePlantType;
        int damage = attackDamage > 0 ? attackDamage : 1800;
        int doomDamage = damage + damage * this.GetAttributeCount() / 6;
        Die();
        owner.boardAction.SetDoom(column, row, true, damage: doomDamage, fromType: source);
    }

    public override void Crashed()
    {
        if (isCrashed || TravelRoguePlant.HasCrushProtection(this)
            || this.TryProtectByCaltropPumpkin(currentCrashAttacker)) return;
        isCrashed = true;
        AttributeEvent();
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

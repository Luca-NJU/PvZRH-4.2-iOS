using System.Collections.Generic;
using UnityEngine;

public class DiamondPotatoNut : WallNut
{
    protected float _portProduceTimer;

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
        if (thePlantProduceInterval <= 0f) thePlantProduceInterval = 18f;
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        _portProduceTimer += Time.deltaTime;
        float pInterval = thePlantProduceInterval > 0f ? thePlantProduceInterval : 18f;
        if (_portProduceTimer >= pInterval)
        {
            _portProduceTimer = 0f;
            { if (board != null && CreateCoin.Instance != null) { CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position); GameAPP.PlaySound(57, 0.4f, 1f); } }
        }
    }

    protected void ProducePortResource()
    {
        Port41ContentBootstrap.AddMoneySafe(25);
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
        if (shadow != null) EmitNutDust();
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

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(Mathf.Min(damage, 200));
    }

    public override void Die(int reason = 0)
    {
        if (deathHandled) return;
        deathHandled = true;
        DieEvent();
        base.Die(reason);
    }

    private bool deathHandled;

    protected override void ReplaceSprite()
    {
        if (transform.childCount < 3) return;

        int stage = thePlantHealth >= thePlantMaxHealth * 2 / 3 ? 0 :
            thePlantHealth > thePlantMaxHealth / 3 ? 1 : 2;
        bool newCrack = stage == 1 && !transform.GetChild(1).gameObject.activeSelf;
        for (int i = 0; i < 3; i++)
            transform.GetChild(i).gameObject.SetActive(i == stage);

        if (newCrack && shadow != null) EmitNutDust();
    }

    private void EmitNutDust()
    {
        if (board == null) return;
        ParticleManager.Instance?.SetParticle(106, shadow.transform.position, board.VisualRow(thePlantRow));
        GameAPP.PlaySound(125, 0.5f, 1f);
    }
}

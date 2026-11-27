using System.Collections.Generic;
using UnityEngine;

public class AncientSunNut : WallNut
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
        if (anim != null) anim.Play("idle", 0, 0f);
        thePlantProduceInterval = thePlantProduceInterval > 0f ? thePlantProduceInterval : 18f;
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || board != Board.Instance || GameAPP.theGameStatus != 0 || !this.IsPlantActive())
            return;
        _portProduceTimer += Time.deltaTime;
        float pInterval = thePlantProduceInterval > 0f ? thePlantProduceInterval : 18f;
        if (_portProduceTimer < pInterval) return;

        _portProduceTimer = 0f;
        if (TryProducePortResource()) GameAPP.PlaySound(57, 0.4f, 1f);
    }

    protected void ProducePortResource()
    {
        TryProducePortResource();
    }

    private bool TryProducePortResource()
    {
        return board != null && board == Board.Instance && GameAPP.board == board.gameObject && Mouse.Instance != null
            && CreateCoin.Instance != null
            && CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position) != null;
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

    public virtual void OnClicked() => DamageNearbyZombie();

    public virtual void SummonAndRecover() => DamageNearbyZombie();

    private void DamageNearbyZombie()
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

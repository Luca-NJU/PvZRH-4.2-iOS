using System.Collections.Generic;
using UnityEngine;

public class DoomBlover : Blover
{
    private float timer;
    private int attackCount;
    private bool blowing;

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
        if (this is IceBlover) EvolutionFogSystem.ClearFogTemporarily(30f);
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (!this.IsPlantActive() || board == null || GameAPP.theGameStatus != 0) return;
        if (this is IceBlover)
        {
            timer += Time.deltaTime;
            if (timer >= 0.5f)
            {
                timer = 0f;
                KeepEffect();
            }
            return;
        }
        if (blowing) KeepEffect();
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 180);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 24, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override void AnimBlow()
    {
        if (blowing || board == null || board != Board.Instance || thePlantHealth <= 0) return;
        base.AnimBlow();
        CancelInvoke(nameof(DelayDie));
        EvolutionFogSystem.ClearFogTemporarily(30f);
        blowing = true;
    }

    public virtual void BlowEffect()
    {
        if (board == null || board != Board.Instance || GameAPP.theGameStatus != 0) return;
        bool hit = false;
        foreach (var target in Lawnf.GetAllZombies(board))
        {
            if (target == null || target.isMindControlled || target.theHealth <= 0f || target.IsAwaitingVisibleEntrance)
                continue;

            int status = target.theStatus;
            if (status == 1 || status == 12 || status == 21 || status == 23 || status == 24 || status == 44)
                continue;

            Vector3 position = target.transform.position + Vector3.up * 0.5f;
            target.TakeSourcedDamage(DamageType.Carred, attackDamage, (MixData.PlantType)thePlantType);
            ParticleManager.Instance?.SetParticle(27, position, target.theZombieRow);
            hit = true;
        }
        if (hit) GameAPP.PlaySound(70, 0.5f, 1f);
    }

    public virtual void KeepEffect()
    {
        if (!blowing || board == null || board != Board.Instance || GameAPP.theGameStatus != 0) return;
        timer -= Time.deltaTime;
        if (timer >= 0f) return;

        BlowEffect();
        timer += 1f;
        if (++attackCount < 10) return;
        blowing = false;
        Die();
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

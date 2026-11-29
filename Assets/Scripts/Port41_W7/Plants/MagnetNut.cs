using System.Collections.Generic;
using UnityEngine;

public class MagnetNut : WallNut
{
    private readonly List<Bullet> bullets = new List<Bullet>();
    private float R = 1.2f;
    private float V = 5.0f;

    public int maxBulletCount;
    public int currentBulletCount;
    public bool Full => maxBulletCount > 0 && currentBulletCount >= maxBulletCount;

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

    protected override void Update()
    {
        base.Update();
        if (!this.IsPlantActive() || board == null || GameAPP.theGameStatus != 0) return;
        for (int i = bullets.Count - 1; i >= 0; i--)
        {
            Bullet b = bullets[i];
            if (b == null)
            {
                bullets.RemoveAt(i);
                continue;
            }
            float angle = Time.time * V + i * 0.8f;
            Vector3 targetPos = transform.position + new Vector3(Mathf.Cos(angle) * R, Mathf.Sin(angle) * 0.5f + 0.12f, 0f);
            b.transform.position = Vector3.MoveTowards(b.transform.position, targetPos, Time.deltaTime * 5.0f);
        }
        currentBulletCount = bullets.Count;
    }

    public override void DieEventMustExecute(DieReason reason = DieReason.Default)
    {
        EventManager.RemoveOwner(this);
        EvolutionFogSystem.UnregisterLightPlant(this);
        if (board != null)
            AoeDamage.SmallBomb(transform.position, 2.0f, LayerMask.GetMask("Zombie"), thePlantRow, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300), thePlantType);
    }
    public virtual void SearchBullet()
    {
        if (board != null && GameAPP.theGameStatus == 0)
        {
            var target = Lawnf.GetNearestZombie(transform.position, -1, 2.2f);
            if (target != null) target.TakeDamage(0, 235);
        }
        GameAPP.PlaySound(2);
    }
}

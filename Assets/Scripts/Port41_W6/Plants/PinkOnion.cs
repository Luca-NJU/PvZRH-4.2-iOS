using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class PinkOnion : Prismflower
{
    private bool main;

    public GameObject electric;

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
        SetMain();
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
    }

    public virtual void AttackOtherZombie()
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

    public override void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        attributeCountdown = 8f;
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        foreach (var p in Lawnf.Get3x3Plants(thePlantColumn, thePlantRow))
        {
            if (p != null && p.thePlantHealth < p.thePlantMaxHealth) p.Recover(40);
        }
    }
    public override void SearchZombieUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        var hitZ = Lawnf.GetNearestZombie(transform.position, -1, 4.0f);
        if (hitZ != null) hitZ.TakeDamage(0, Mathf.Max(10, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40) / 10));
    }
    public virtual void SetMain()
    {
        var peers = Lawnf.GetPlants(thePlantType, board);
        PinkOnion best = this;
        foreach (var p in peers)
        {
            if (p is PinkOnion po && po != null)
            {
                po.main = false;
                if (po.electric != null) po.electric.SetActive(false);
                best = po;
            }
        }
        if (best != null)
        {
            best.main = true;
            if (best.electric != null) best.electric.SetActive(true);
        }
    }

    private void ApplyDamage(Zombie zombie, int damage)
    {
        if (zombie == null || zombie.theStatus == 1 || zombie.isMindControlled) return;
        int dmg = Mathf.Max(20, damage);
        if (Lawnf.TravelAdvanced(21) && !TypeMgr.IsLeaderZombie((ZombieType)zombie.theZombieType))
        {
            dmg = Mathf.RoundToInt(dmg * 1.5f);
        }
        zombie.TakeDamage(0, dmg);
        var lours = Lawnf.GetPlants(MixData.PlantType.CattailLour, board);
        if (lours != null && lours.Count > 0 && lours[Random.Range(0, lours.Count)] is CattailLour lour)
        {
            lour.Supply(true);
        }
    }

    private IEnumerator Attacking(Zombie targetZombie, Vector2 center, int damage)
    {
        float hold = 0.6f;
        while (hold > 0f && targetZombie != null && targetZombie.theStatus != 1)
        {
            ApplyDamage(targetZombie, Mathf.Max(20, damage / 3));
            hold -= 0.2f;
            yield return new WaitForSeconds(0.2f);
        }
    }
}


using System.Collections.Generic;
using UnityEngine;

public class UltimateJalapeno : Plant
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
        Invoke(nameof(AnimExplode), 0.75f);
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 3600);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 2, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 2, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AnimExplode()
    {
        if (board != null) new BoardAction(board).CreateFireLine(thePlantRow, 1800);
        RecoverAll();
    }
    public virtual void DieEvent()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800); AoeDamage.MidBomb(transform.position, 2.5f, zombieLayer, thePlantRow, _portDmg, thePlantType); ParticleManager.Instance?.SetParticle(11, transform.position, Mathf.Clamp(thePlantRow, 0, 11)); GameAPP.PlaySound(40, 0.5f, 1f); } }
    }
    public virtual void DieEventMustExecute()
    {
        EventManager.RemoveOwner(this);
        if (board != null) new BoardAction(board).CreateFireLine(thePlantRow, 1800);
    }
    protected void GetEnergy(int max = 100)
    {
        attributeCountdown = Mathf.Min(max, attributeCountdown + 10f);
    }
    protected virtual void LimCount()
    {
        if (GameAPP.theGameStatus != 0) return;
        if (Lawnf.GetPlantCount(thePlantType, board) > 10)
        {
            Lawnf.SetDroppedCard(transform.position + new Vector3(0f, 0.5f, 0f), thePlantType);
            if (InGameText.Instance != null)
                InGameText.Instance.ShowText("已达场上数量上限", 3.0f, -400f);
            Die(0);
        }
    }
    public virtual void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }
    public virtual void OnDeath()
    {
        if (board != null) new BoardAction(board).CreateFireLine(thePlantRow, 1800);
    }

    public virtual void RecoverAll()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        RecoverAllTarget(null);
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

    protected void OnZombieDeath(object value)
    {
        if (GameAPP.theGameStatus != 0) return;
        if (value is Zombie z && TypeMgr.IsLeaderZombie((ZombieType)z.theZombieType) && Lawnf.TravelUltimate(11))
        {
            this.AddAttributeCount(1);
            Recover(Mathf.Max(50, thePlantMaxHealth / 10));
        }
    }

    public void RecoverAllTarget(Plant _plant)
    {
        int heal = Lawnf.TravelUltimate(0) ? 1500 : 800;
        foreach (var p in Lawnf.GetAllPlants(board))
        {
            if (p != null && (_plant == null || p == _plant)) p.Recover(heal);
        }
    }
}

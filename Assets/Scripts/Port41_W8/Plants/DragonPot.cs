using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class DragonPot : CherryPot
{
    private const float nomalAdd = 0.3f;
    private const float cherrySpeedBonus = 0.1f;
    public SortingGroup head;
    public float damageUpdater;
    public float jalaCD;
    public float cherryCD;

    protected override void Awake()
    {
        base.Awake();
        isPot = true;
        isShort = true;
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
        if (Lawnf.TravelAdvanced(20)) thePlantSpeed = Mathf.Min(4f, thePlantSpeed + 0.5f);
        if (head != null) head.enabled = true;
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        cherryCD = Mathf.Max(0f, cherryCD - Time.deltaTime);
    }

    private async void AddSpeed(Plant plant, float value, int during)
    {
        if (plant == null) return;
        var token = plant.GetCancellationTokenOnDestroy();
        int seconds = Lawnf.TravelAdvanced(36) ? during * 2 : during;
        float previousSpeed = plant.thePlantSpeed;
        plant.AddSpeed(value);
        float delta = plant.thePlantSpeed - previousSpeed;
        if (await UniTask.Delay(System.TimeSpan.FromSeconds(seconds), cancellationToken: token)
            .SuppressCancellationThrow()) return;
        if (plant != null && plant.thePlantHealth > 0) plant.AddSpeed(-delta);
    }
    public virtual void DieEventMustExecute()
    {
        Lawnf.SetDroppedCard(transform.position, 0);
    }
    public virtual void InfluenceByJalapeno()
    {
        if (board == null) return;
        foreach (var p in Lawnf.Get1x1Plants(thePlantColumn, thePlantRow))
        {
            if (p != null && p != this) AddSpeed(p, nomalAdd, 10);
        }
        new BoardAction(board).CreateFireLine(thePlantRow, 1800);
    }
    public virtual void OnCreate()
    {
        if (board != null) board.EnsureGridSystem();
    }
    public virtual void OnMove()
    {
        if (board != null) board.EnsureGridSystem();
    }
    public virtual void OnUpdate()
    {
        UpdateDamage();
    }
    public virtual async void PierdUpdate()
    {
        var token = this.GetCancellationTokenOnDestroy();
        while (!token.IsCancellationRequested && this != null)
        {
            if (await UniTask.Delay(6000, cancellationToken: token).SuppressCancellationThrow()) return;
            if (board == null || GameAPP.theGameStatus != 0) continue;
            int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 900);
            new BoardAction(board).CreateCherryExplode(transform.position, thePlantRow, damage: dmg);
            new BoardAction(board).CreateFireLine(thePlantRow, dmg);
        }
    }
    public override void RecoverAll()
    {
        RecoverAll(true);
    }

    public virtual void UpdateDamage()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        var hitZ = Lawnf.GetNearestZombie(transform.position, -1, 0.6f);
        if (hitZ != null) hitZ.TakeDamage(0, Mathf.Max(10, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40) / 10));
    }

    public override void RecoverAll(bool real)
    {
        if (board == null || GameAPP.theGameStatus != 0 || cherryCD > 0f) return;
        cherryCD = 0.2f;
        foreach (var plant in Lawnf.Get1x1Plants(thePlantColumn, thePlantRow))
        {
            if (!CanReceiveRecovery(plant) || plant.thePlantType == (int)MixData.PlantType.UltimateChomper ||
                !CanMixFrom(MixData.PlantType.CherryBomb, plant)) continue;

            if (CanMixFrom(MixData.PlantType.Peashooter, plant) || CanMixFrom(MixData.PlantType.ThreePeater, plant))
                AddSpeed(plant, cherrySpeedBonus, 5);
            plant.Recover(thePlantMaxHealth / 3);
        }
    }
}

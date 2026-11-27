using Cysharp.Threading.Tasks;
using UnityEngine;

public class BloverPot : Pot
{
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

    protected override async void Start()
    {
        base.Start();
        var token = this.GetCancellationTokenOnDestroy();
        do
        {
            if (this == null || thePlantHealth <= 0) return;
            if (board != null && board == Board.Instance && GameAPP.theGameStatus == 0)
                FeedCell();
        }
        while (!await UniTask.Delay(1000, cancellationToken: token).SuppressCancellationThrow());
    }

    private void FeedCell()
    {
        int column = thePlantColumn;
        int row = thePlantRow;
        bool consumedPlant = false;
        foreach (var plant in Lawnf.Get1x1Plants(column, row))
        {
            if (plant != null && plant != this && plant.thePlantHealth > 0 && plant.isFly)
            {
                plant.Die((int)DieReason.ByShovel);
                consumedPlant = true;
            }
        }

        if (!consumedPlant || this == null || board != Board.Instance) return;

        foreach (var plant in Lawnf.Get1x1Plants(column, row))
        {
            if (plant == null || plant.thePlantHealth <= 0 || plant.isFly) continue;

            plant.ModifyTempDamage(PlantDamageAdder.BloverPot, 0.2f, 30f, stack: false);
            plant.Recover(300);
        }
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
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

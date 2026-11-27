using UnityEngine;

public class Marigold : Plant
{
    protected override void Start()
    {
        base.Start();
        if (thePlantProduceInterval <= 0f)
        {
            thePlantProduceInterval = thePlantType == 1140 ? 20f : 25f;
        }
        thePlantProduceCountDown = Random.Range(4f, 8f);
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || (board != null && board.isIZ))
        {
            return;
        }
        thePlantProduceCountDown -= Time.deltaTime;
        if (thePlantProduceCountDown <= 0f)
        {
            thePlantProduceCountDown = thePlantProduceInterval;
            Produce();
        }
    }

    public void Produce()
    {
        int drops = thePlantType == 1140 ? 2 : 1;
        GameAPP.PlaySound(Random.Range(3, 5), 0.3f);
        for (int i = 0; i < drops; i++)
        {
            float roll = Random.value;
            int moneyGain = roll < 0.05f ? 1000 : (roll < 0.25f ? 300 : 100);
            Port41ContentBootstrap.AddMoneySafe(moneyGain);
            if (CreateCoin.Instance != null)
            {
                int coinType = roll < 0.25f ? 0 : 2;
                if (GameAPP.coinPrefab[coinType] == null)
                {
                    coinType = GameAPP.coinPrefab[2] != null ? 2 : 0;
                }
                if (GameAPP.coinPrefab[coinType] != null)
                {
                    CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, coinType, 0);
                }
            }
        }
    }

    protected virtual void MarigoldUpdate()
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

    protected virtual void OnCreate(int theColumn, int theRow)
    {
        PotEffects.CabbagePotEffect(this);
        PotEffects.CornPotEffect(this);
    }
}

using UnityEngine;

public class SunPot : Pot
{
    protected override void Start()
    {
        base.Start();
        if (thePlantProduceInterval <= 0f)
        {
            thePlantProduceInterval = 25f;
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
        if (CreateCoin.Instance != null)
        {
            GameAPP.PlaySound(Random.Range(3, 5), 0.3f);
            int coinType = GameAPP.coinPrefab[2] != null ? 2 : 0;
            CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, coinType, 0);
        }
    }
}

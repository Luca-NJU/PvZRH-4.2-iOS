using UnityEngine;

public class BigSunShroom : Producer
{
    public Transform shoot;
    public Transform shoot2;
    private int _bankedSun;
    private float _absorbTimer;

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || board == null) return;
        _absorbTimer -= Time.deltaTime;
        if (_absorbTimer <= 0f)
        {
            _absorbTimer = 0.4f;
            AbsorbNearbySun();
        }
    }

    private void AbsorbNearbySun()
    {
        if (board.coinArray == null) return;
        for (int i = 0; i < board.coinArray.Length; i++)
        {
            GameObject coinGo = board.coinArray[i];
            if (coinGo == null) continue;
            if (!coinGo.TryGetComponent<Coin>(out var coin) || (coin.theCoinType != 0 && coin.theCoinType != 2)) continue;
            if (Vector2.Distance(coinGo.transform.position, transform.position) <= 3.5f)
            {
                _bankedSun += Mathf.RoundToInt(coin.sunPrice * 1.3f);
                board.coinArray[i] = null;
                Destroy(coinGo);
                FlashOnce();
            }
        }
    }

    protected override void ProduceSun()
    {
        GameAPP.PlaySound(Random.Range(3, 5), 0.3f);
        CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0);
        int safety = 8;
        while (_bankedSun >= 25 && safety-- > 0)
        {
            _bankedSun -= 25;
            CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0);
        }
    }

    private void SunAction(int value)
    {
        if (board == null || value <= 0) return;
        board.theSun += value;
        thePlantHealth = Mathf.Min(thePlantMaxHealth, thePlantHealth + value * 2);
        UpdateText();
    }
}

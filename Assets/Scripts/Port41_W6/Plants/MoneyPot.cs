using System.Collections;
using UnityEngine;

public class MoneyPot : Pot
{
    protected override void Update()
    {
        base.Update();
        if (board != null && GameAPP.theGameStatus == 0) MarigoldUpdate();
    }

    public virtual void MarigoldUpdate()
    {
        thePlantProduceCountDown -= Time.deltaTime;
        if (thePlantProduceCountDown > 0f) return;
        thePlantProduceCountDown = ProductionInterval();
        StartCoroutine(Bright());
        Invoke(nameof(Produce), 0.5f);
    }

    protected virtual float ProductionInterval() => thePlantProduceInterval * Random.Range(0.9f, 1.1f);

    protected IEnumerator Bright()
    {
        for (float value = 1f; value < 4f; value += 0.1f)
        {
            SetBrightness(gameObject, value);
            yield return new WaitForFixedUpdate();
        }
        for (float value = 4f; value > 1f; value -= 0.1f)
        {
            SetBrightness(gameObject, value);
            yield return new WaitForFixedUpdate();
        }
        SetBrightness(gameObject, 1f);
    }

    public virtual void Produce() => Drop((int)ItemType.SmallSilverCoin);

    protected void Drop(int itemType)
    {
        GameAPP.PlaySound(Random.Range(3, 5));
        CreateItem.Instance?.SetCoin(thePlantColumn, thePlantRow, itemType, 0);
    }
}

using System.Collections.Generic;
using UnityEngine;

public class GoldHypnoDoom_sp : GoldHypnoDoom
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
        if (thePlantProduceInterval <= 0f) thePlantProduceInterval = 18f;
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        _portProduceTimer += Time.deltaTime;
        float pInterval = thePlantProduceInterval > 0f ? thePlantProduceInterval : 18f;
        if (_portProduceTimer >= pInterval)
        {
            _portProduceTimer = 0f;
            ProducePortResource();
        }
    }

    public override void Effect()
    {
        var tz = Lawnf.GetNearestZombie(transform.position, thePlantRow, 6f);
        if (tz != null && tz.theStatus != 1) tz.SetMindControl(true);
    }
}

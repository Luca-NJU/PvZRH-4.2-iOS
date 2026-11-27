using System.Collections.Generic;
using UnityEngine;

public class SolarPot : MoneyPot
{
    private float _marigoldTimer = 3f;

    protected float _portAuraTimer;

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
        EvolutionFogSystem.RegisterLightPlant(this, 1);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        if (_portAuraTimer > 0f) _portAuraTimer -= Time.deltaTime;
        if (_portAuraTimer <= 0f)
        {
            _portAuraTimer = 0.5f;
            EvolutionFogSystem.RegisterLightPlant(this, 1);
        }
        _portProduceTimer += Time.deltaTime;
        float pInterval = thePlantProduceInterval > 0f ? thePlantProduceInterval : 18f;
        if (_portProduceTimer >= pInterval)
        {
            _portProduceTimer = 0f;
            ProducePortResource();
        }
    }

    public override void MarigoldUpdate()
    {
        _marigoldTimer -= Time.deltaTime * Random.Range(0.9f, 1.1f);
        if (_marigoldTimer <= 0f)
        {
            _marigoldTimer = 3.0f;
            if (gameObject.activeInHierarchy) StartCoroutine(Bright());
            Invoke(nameof(Produce), 0.5f);
        }
    }
    public override void Produce()
    {
        ProducePortResource();
    }

    public virtual void DieEventMustExecute(DieReason reason = 0)
    {
        if (reason == DieReason.ByShovel)
        {
            Lawnf.SetDroppedCard(transform.position, thePlantType);
        }
    }
}


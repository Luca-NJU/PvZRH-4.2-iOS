using System.Collections.Generic;
using UnityEngine;

public class UltimatePumpkin : SuperPumpkin
{
    protected LittleFly littleFly2;
    protected LittleFly littleFly3;

    public GameObject fly;

    protected override void Awake()
    {
        base.Awake();
        isPumpkin = true;
        isNut = true;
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
    }

    public override void CreateFly()
    {
        if (GameAPP.theGameStatus != 0 || board == null) return;
        GameObject prefab = GetFly();
        if (prefab == null) return;
        if (littleFly == null)
        {
            Vector3 p = transform.position + new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(1.3f, 1.5f), 0f);
            var go = Instantiate(prefab, p, Quaternion.identity, board.transform);
            if (!go.TryGetComponent<LittleFly>(out littleFly))
                littleFly = go.AddComponent<LittleFly>();
            littleFly.parentPlant = this;
        }
        if (Lawnf.TravelUltimate(18) && littleFly2 == null)
        {
            Vector3 p = transform.position + new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(1.3f, 1.5f), 0f);
            var go = Instantiate(prefab, p, Quaternion.identity, board.transform);
            if (!go.TryGetComponent<LittleFly>(out littleFly2))
                littleFly2 = go.AddComponent<LittleFly>();
            littleFly2.parentPlant = this;
        }
    }
    public override void DieEventMustExecute(DieReason reason = DieReason.Default)
    {
        if (littleFly2 != null) littleFly2.Die();
        if (littleFly3 != null) littleFly3.Die();
        base.DieEventMustExecute(reason);
    }
    public override GameObject GetFly()
    {
        if (fly != null) return fly;
        return Resources.Load<GameObject>("plants/pumpkin/superpumpkin/LittleFly");
    }
    public virtual void Samer()
    {
        if (board == null || CreatePlant.Instance == null) return;
        var mag = MagnetSystem.GetPlants(this);
        foreach (var mp in mag)
        {
            if (mp != null && mp != this && mp.thePlantHealth < mp.thePlantMaxHealth)
                mp.Recover(30);
        }
        CreateParticle.SetParticle(11, transform.position, thePlantRow);
    }
    public void Supplement()
    {
        CreateFly();
        if (board != null && GetFly() != null && littleFly3 == null)
        {
            Vector3 p = transform.position + new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(1.3f, 1.5f), 0f);
            var go = Instantiate(GetFly(), p, Quaternion.identity, board.transform);
            if (!go.TryGetComponent<LittleFly>(out littleFly3))
                littleFly3 = go.AddComponent<LittleFly>();
            littleFly3.parentPlant = this;
        }
    }

    public override void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        Samer();
        var near = Lawnf.Get3x3Plants(thePlantColumn, thePlantRow);
        if (near.Count > 0 && CreatePlant.Instance != null)
        {
            foreach (var p in near)
            {
                if (p != null && p.thePlantHealth < p.thePlantMaxHealth) p.Recover(50);
            }
            CreateParticle.SetParticle(11, transform.position, thePlantRow);
        }
        attributeCountdown = 30f;
    }
}

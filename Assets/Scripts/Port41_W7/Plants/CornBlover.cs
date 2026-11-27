using System.Collections.Generic;
using UnityEngine;

public class CornBlover : CabbageBlover
{
    protected override void Awake()
    {
        base.Awake();
        isFly = true;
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
        EvolutionFogSystem.ClearFogTemporarily(30f);
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
    }

    protected override int GetBulletType() => Random.Range(0, 4) == 0 ? 55 : 54;

    public override GameObject AnimShoot() => base.AnimShoot();

    public override void Shoot1() => base.Shoot1();

}

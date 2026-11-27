using System.Collections.Generic;
using UnityEngine;

public class FireCannon : CobCannon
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
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
    }

    public override void Shoop()
    {
        if (GameAPP.theGameStatus != 0) return;
    }
    public override void ShootSound() => base.ShootSound();

    protected override void AnimShoot()
    {
        LaunchVariantShot(68);
    }
}

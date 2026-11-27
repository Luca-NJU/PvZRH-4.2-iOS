using System.Collections.Generic;
using UnityEngine;

public class Driver_c : Driver_b
{
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    protected override ZombieType DismountedZombieType => ZombieType.Driver_b;
}

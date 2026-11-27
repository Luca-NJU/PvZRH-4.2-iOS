using UnityEngine;

public class SuperHypnoGatling : SuperSnowGatling
{
    protected override bool UsesNativeGatlingSequence => true;

    protected override int GetBulletType() => 153;

    public override GameObject AnimShoot() => FireGatlingNormalShot();
}

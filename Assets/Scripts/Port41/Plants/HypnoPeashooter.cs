using UnityEngine;

public class HypnoPeashooter : Shooter
{
    public Transform shoot;
    public Transform shoot2;

    protected override void Awake()
    {
        base.Awake();
        if (shoot == null) shoot = Port41BulletHelper.FindChildRecursive(transform, "Shoot");
    }

    public override GameObject AnimShoot()
    {
        Vector3 pos = Port41BulletHelper.GetShootOrigin(transform, shoot, new Vector3(0.4f, 0.4f, 0f));
        GameObject obj = Port41BulletHelper.SpawnBullet(pos.x + 0.1f, pos.y, thePlantRow, 153, 0, 30);
        GameAPP.PlaySound(Random.Range(3, 5));
        return obj;
    }
}

using System.Collections;
using UnityEngine;

public class UltimateGatling : SuperCherryShooter
{
    protected virtual bool OnStarUp() => true;

    protected override void Start()
    {
        base.Start();
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected virtual Bullet Shoot1()
    {
        var go = AnimShoot();
        if (go == null) return null;
        var b = go.GetComponent<Bullet>();
        if (b != null) b.InitData();
        return b;
    }

    private void CurseShoot()
    {
        if (board == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 180);
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, null, new Vector3(0.45f, 0.3f, 0f));
        var go = Port41BulletHelper.SpawnBullet(origin.x, origin.y, thePlantRow, 3, 0, dmg * 2);
        if (go != null && go.TryGetComponent<Bullet>(out var b))
            b.theBulletDamage = Mathf.Max(b.theBulletDamage, dmg * 2);
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1.0f);
    }

    public override GameObject AnimShoot()
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 120);
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, null, new Vector3(0.45f, 0.3f, 0f));
        var go = Port41BulletHelper.SpawnBullet(origin.x, origin.y, thePlantRow, 3, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    private IEnumerator Shooting()
    {
        for (int i = 0; i < 4; i++)
        {
            AnimShoot();
            yield return new WaitForSeconds(0.08f);
        }
    }
}

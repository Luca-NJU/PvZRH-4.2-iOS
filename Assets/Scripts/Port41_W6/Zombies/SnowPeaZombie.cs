using System.Collections.Generic;
using UnityEngine;

public class SnowPeaZombie : PeaShooterZ
{
    public override GameObject AnimShoot()
    {
        if (theStatus == (int)ZombieStatus.Dying || beforeDying || isChangingRow || CreateBullet.Instance == null)
            return null;

        Transform muzzle = shoot != null ? shoot : transform.Find("Zombie_head/Shoot");
        if (muzzle == null)
        {
            Transform head = transform.Find("Zombie_head");
            if (head != null && head.childCount > 0) muzzle = head.GetChild(0);
        }
        if (muzzle == null) return null;

        Vector3 origin = muzzle.position;
        if (isMindControlled) origin.x += 0.4f;
        int movement = (int)(isMindControlled ? BulletMoveWay.MoveRight : BulletMoveWay.Left);
        GameObject projectile = CreateBullet.Instance.SetBullet(
            origin.x, origin.y, theZombieRow, (int)CreateBullet.BulletType.SnowPea, movement);
        if (projectile == null || !projectile.TryGetComponent<Bullet>(out var bullet))
            return null;

        bullet.isZombieBullet = !isMindControlled;
        bullet.theBulletDamage = (int)(theAttackDamage * 0.4f);
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return projectile;
    }

    // These duration-only entry points represent the default status level.
    public override void SetCold(float time) { }
    public override void SetFreeze(float time) { }


    public virtual void ChangeArmSpirte()
    {
        Lawnf.ChangeSprite(theHealth, Mathf.Max(1f, theMaxHealth), gameObject);
    }
    public virtual void GetBulletType() { AnimShoot(); }

    protected void SpawnBossReinforcement()
    {
        if (CreateZombie.Instance != null && Board.Instance != null)
        {
            int row = Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            int[] pool = new int[] { 0, 2, 4, 24, 35 };
            int zid = pool[Random.Range(0, pool.Length)];
            if (GameAPP.zombiePrefab[zid] != null) CreateZombie.Instance.SetZombie(9, row, zid, 7.5f, false);
        }
    }

    protected void TriggerBossCrush()
    {
        if (Board.Instance != null && Board.Instance.plantArray != null)
        {
            int row = Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            var plist = new List<GameObject>(Board.Instance.plantArray);
            foreach (var pGo in plist)
            {
                if (pGo != null && pGo.TryGetComponent<Plant>(out var p) && p.thePlantRow == row && p.thePlantColumn >= 6)
                    p.TakeDamage(500);
            }
        }
        GameAPP.PlaySound(74);
    }
}

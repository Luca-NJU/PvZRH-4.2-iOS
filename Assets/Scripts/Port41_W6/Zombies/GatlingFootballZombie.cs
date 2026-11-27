using System.Collections.Generic;
using UnityEngine;

public class GatlingFootballZombie : Zombie
{
    protected override void Awake()
    {
        base.Awake();
        attributeCountDown = 0.1f;
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == (int)ZombieStatus.Dying || beforeDying) return;
        attributeCountDown -= Time.deltaTime;
        if (attributeCountDown <= 0f) AttributeEvent();
    }

    public virtual void AnimShoot()
    {
        FireShot((int)CreateBullet.BulletType.Pea, (int)(theAttackDamage * 0.4f));
    }

    protected Bullet FireShot(int bulletType, int damage)
    {
        if (shoot == null || CreateBullet.Instance == null) return null;
        Vector3 origin = shoot.position;
        origin.x += isMindControlled ? 0.4f : -0.4f;
        int movement = (int)(isMindControlled ? BulletMoveWay.MoveRight : BulletMoveWay.Left);
        GameObject projectile = bulletType == 229
            ? Port41BulletHelper.SpawnBullet(origin.x, origin.y, theZombieRow, bulletType, movement)
            : CreateBullet.Instance.SetBullet(origin.x, origin.y, theZombieRow, bulletType, movement);
        if (projectile == null || !projectile.TryGetComponent<Bullet>(out var bullet)) return null;

        bullet.theBulletDamage = damage;
        bullet.isZombieBullet = !isMindControlled;
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return bullet;
    }

    public virtual void AttributeEvent()
    {
        if (beforeDying) return;
        attributeCountDown = 0.1f / (Mathf.Clamp01(theSpeed) * 0.8f + 0.2f);
        anim?.SetTrigger("shoot");
    }

    protected virtual void FirstArmorBroken()
    {
        if (theFirstArmor == null || theFirstArmor.transform.childCount < 2) return;
        int oneThird = theFirstArmorMaxHealth / 3;
        int twoThirds = theFirstArmorMaxHealth * 2 / 3;
        if (theFirstArmorHealth > twoThirds) return;

        if (theFirstArmor.TryGetComponent<SpriteRenderer>(out var renderer)) renderer.enabled = false;
        theFirstArmor.transform.GetChild(0).gameObject.SetActive(theFirstArmorHealth >= oneThird);
        theFirstArmor.transform.GetChild(1).gameObject.SetActive(theFirstArmorHealth < oneThird);
    }

    protected override int FirstArmorTakeDamage(int damage)
    {
        if (damage < theFirstArmorHealth)
        {
            theFirstArmorHealth -= damage;
            FirstArmorBroken();
            return 0;
        }

        int overflow = damage - theFirstArmorHealth;
        theFirstArmorHealth = 0;
        theFirstArmorType = 0;
        theFirstArmor = null;
        return overflow;
    }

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

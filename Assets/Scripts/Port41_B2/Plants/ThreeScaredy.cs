using System.Collections.Generic;
using UnityEngine;

public class ThreeScaredy : Shooter
{
    public Transform shoot;
    public Transform shoot2;
    public float SpeedPerShot = 0.05f;
    public float MaxSpeedBonus = 1.5f;
    public int BurstVolleyCount = 20;
    public float BurstInterval = 0.05f;

    private float _speedBonus;
    private int _burstRemaining;
    private float _burstTimer;
    private int _previousNearCount;

    protected override void Awake()
    {
        base.Awake();
        if (shoot == null) shoot = Port41BulletHelper.FindChildRecursive(transform, "Shoot");
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (GameAPP.theGameStatus != 0 || board == null || !this.IsPlantActive()) return;
        int near = CountNearZombies();
        if (anim != null)
        {
            anim.SetBool("NearZombie", near >= 3);
            anim.SetBool("LowerScared", near >= 1);
            anim.SetBool("UpperScared", near >= 2);
        }
        if (near >= 3 && _previousNearCount < 3 && _burstRemaining <= 0)
        {
            _burstRemaining = BurstVolleyCount > 0 ? BurstVolleyCount : 20;
            _burstTimer = 0f;
            _speedBonus = 0f;
            if (anim != null) anim.SetFloat("ShootSpeed", 1f);
        }
        _previousNearCount = near;
        if (_burstRemaining > 0)
        {
            _burstTimer -= Time.fixedDeltaTime;
            if (_burstTimer <= 0f)
            {
                _burstTimer = BurstInterval > 0f ? BurstInterval : 0.05f;
                _burstRemaining--;
                FireThreeRows(20);
            }
        }
    }

    private int CountNearZombies()
    {
        Vector2 center = shadow != null ? (Vector2)shadow.transform.position : (Vector2)transform.position;
        var seen = new HashSet<Zombie>();
        foreach (var contact in Physics2D.OverlapBoxAll(center, new Vector2(3.5f, 3.5f), 0f, zombieLayer))
        {
            if (BulletHitFilter.TryResolveZombie(contact, out var zombie) && zombie.board == board
                && BulletHitFilter.CanHitGroundZombie(zombie))
                seen.Add(zombie);
        }
        return seen.Count;
    }

    protected override GameObject SearchZombie()
    {
        if (board == null || board.zombieArray == null) return null;
        float origin = shadow != null ? shadow.transform.position.x : transform.position.x;
        foreach (GameObject item in board.zombieArray)
        {
            if (item == null) continue;
            if (!item.TryGetComponent<Zombie>(out var zombie) || zombie.board != board
                || Mathf.Abs(zombie.theZombieRow - thePlantRow) > 1 || !SearchUniqueZombie(zombie))
                continue;

            float x = zombie.shadow != null ? zombie.shadow.transform.position.x : zombie.transform.position.x;
            if (x > origin && x < 9.2f)
                return item;
        }
        return null;
    }

    public override GameObject AnimShoot()
    {
        if (board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive()
            || _previousNearCount >= 3 || _burstRemaining > 0)
            return null;

        _speedBonus = Mathf.Min(MaxSpeedBonus > 0f ? MaxSpeedBonus : 1.5f, _speedBonus + (SpeedPerShot > 0f ? SpeedPerShot : 0.05f));
        if (anim != null) anim.SetFloat("ShootSpeed", 1f + _speedBonus);
        return FireThreeRows(20);
    }

    private GameObject FireThreeRows(int dmg)
    {
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, shoot, new Vector3(0.4f, 0.4f, 0f));
        float x = origin.x + 0.1f;
        float y = origin.y;
        GameAPP.PlaySound(57);
        GameObject mainObj = Port41BulletHelper.SpawnBullet(x, y, thePlantRow, 0, 0, dmg);
        if (thePlantRow > 0) Port41BulletHelper.SpawnBullet(x, y, thePlantRow - 1, 0, 4, dmg);
        if (board != null && thePlantRow < board.roadNum - 1) Port41BulletHelper.SpawnBullet(x, y, thePlantRow + 1, 0, 5, dmg);
        return mainObj;
    }

    protected virtual void CreatePea()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }

    protected virtual void OnFixedUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }

    protected override void PlantShootUpdate()
    {
        if (!this.IsPlantActive() || board == null || GameAPP.theGameStatus != 0) return;
        thePlantAttackCountDown -= Time.deltaTime;
        if (_previousNearCount < 3 && _burstRemaining <= 0 && thePlantAttackCountDown <= 0f
            && SearchZombie() != null)
        {
            thePlantAttackCountDown = thePlantAttackInterval > 0f ? thePlantAttackInterval : 1.4f;
            if (anim != null) anim.SetTrigger("shoot");
            else AnimShoot();
        }
    }

    protected virtual Bullet Shoot1()
    {
        if (board == null || GameAPP.theGameStatus != 0) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform sTr = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 pos = sTr != null ? sTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        if (go != null && go.TryGetComponent<Bullet>(out var b)) b.theMovingWay = 0;
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return go != null ? go.GetComponent<Bullet>() : null;
    }
}

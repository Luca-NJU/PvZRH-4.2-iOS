using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Bullet_ultimateStar_lunar : Bullet_ultimateStar
{
    private float damageTimer;
    private bool _orbiting;

    protected override void Start()
    {
        base.Start();
        BulletUpdate(this);
    }

    public override void UpdateMoveWay()
    {
        if (this == null) return;
        if (theBulletDamage < 0) theBulletDamage = 20;
        if (theBulletRow < 0) theBulletRow = 0;
        theExistTime = Mathf.Max(theExistTime, 0f);
        theMovingWay = 6;
    }

    public async void BulletUpdate(Bullet bullet)
    {
        if (_orbiting || bullet == null) return;
        _orbiting = true;
        Vector3 startPosition = transform.position;
        float angle = 0f;
        float radius = 0.2f;
        float radiusSpeed = 1.6f;
        float rotateSpeed = 360f;
        float elapsed = 0f;
        var token = this.GetCancellationTokenOnDestroy();
        while (!token.IsCancellationRequested && elapsed < 3.5f && GameAPP.theGameStatus == 0)
        {
            float dt = Time.deltaTime;
            elapsed += dt;
            angle += rotateSpeed * dt;
            radius += radiusSpeed * dt;
            float rad = angle * Mathf.Deg2Rad;
            transform.position = startPosition + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * radius;
            damageTimer += dt;
            if (damageTimer >= 0.25f)
            {
                damageTimer = 0f;
                DamageZombie();
            }
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }
    }

    protected override GameObject GetNearestZombie()
    {
        if (Board.Instance == null || Board.Instance.zombieArray == null) return null;
        GameObject best = null;
        long bestHp = -1;
        foreach (GameObject zGo in Board.Instance.zombieArray)
        {
            if (zGo == null || !zGo.TryGetComponent<Zombie>(out var z)) continue;
            if (z.theStatus == 1 || z.isMindControlled) continue;
            if (z.TotalAllHealth > bestHp)
            {
                bestHp = z.TotalAllHealth;
                best = zGo;
            }
        }
        return best;
    }

    public void DamageZombie()
    {
        int row = Mathf.Clamp(theBulletRow, 0, 11);
        ParticleManager.Instance?.SetParticle(24, transform.position, row);
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        if (Board.Instance == null || Board.Instance.zombieArray == null) return;
        var list = new List<GameObject>(Board.Instance.zombieArray);
        foreach (GameObject otherGo in list)
        {
            if (otherGo == null || !otherGo.TryGetComponent<Zombie>(out var oz)) continue;
            if (oz.theStatus == 1 || oz.isMindControlled) continue;
            if (Vector2.Distance(oz.transform.position, transform.position) <= 1.8f)
            {
                oz.TakeDamage(0, Mathf.Max(20, theBulletDamage / 2));
                oz.SetCold(4f);
            }
        }
    }

    public override void HitLand()
    {
        if (IsDestructionRequested) return;

        ParticleManager.Instance?.SetParticle(ParticleType.SnowPeaSplat, transform.position,
            Mathf.Clamp(theBulletRow, 0, 11));
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        Die();
    }

    protected override void HitZombie(GameObject zombie)
    {
        if (zombie == null || !zombie.TryGetComponent<Zombie>(out var target))
        {
            HitLand();
            return;
        }

        if (target is IAirCrashable crashable)
            crashable.OnAirCrash();

        target.TakeSourcedDamage(DamageType.Normal, theBulletDamage, fromType);
        int row = target.board != null ? target.board.VisualRow(target.theZombieRow) : target.theZombieRow;
        ParticleManager.Instance?.SetParticle(ParticleType.SnowPeaSplat, transform.position, row);
        PlaySound(target);
        Die();
    }
}

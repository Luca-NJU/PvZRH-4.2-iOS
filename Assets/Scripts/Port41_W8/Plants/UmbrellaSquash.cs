using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

public class UmbrellaSquash : Umbrellaleaf
{
    private readonly Dictionary<Zombie, int> _assignedTargets = new Dictionary<Zombie, int>();
    public float projectileHeight;
    public float projectileMoveTime;
    public float fallTime;
    public float horizontalSpeed;
    public float projectileMoveSpeed;
    public float stretchAmount;
    public float impactTime;
    public float hoverTime;
    public Sprite[] lightGreenLeaves;
    public Sprite[] yellowLeaves;
    public Sprite lightGreenStem;
    public Sprite yellowStem;

    protected float _portAuraTimer;
    private Zombie _lockedTarget;

    protected override void Awake()
    {
        base.Awake();
        if (projectileHeight <= 0f) projectileHeight = 1.8f;
        if (horizontalSpeed <= 0f) horizontalSpeed = 6f;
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

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        if (_portAuraTimer > 0f) _portAuraTimer -= Time.deltaTime;
        if (_portAuraTimer <= 0f)
        {
            _portAuraTimer = 0.5f;
            GetSquashTarget();
        }
    }

    protected void ProducePortResource()
    {
        if (CreateCoin.Instance != null)
        {
            CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position);
        }
    }

    protected GameObject FirePortBullet(int altOffsetY = 0)
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 34, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void AnimMove()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        RemoveFromList();
        UnitVisualEffectBridge.GetOrAdd(gameObject).SetSortingLayerAndOrder($"plant{Mathf.Clamp(thePlantRow, 0, 5)}", 15);
    }

    public virtual void ApplyLeafTint()
    {
        Color tint = thePlantHealth < thePlantMaxHealth / 2
            ? new Color(1f, 0.92f, 0.55f, 1f)
            : Color.white;
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null && sr.gameObject != shadow) sr.color = tint;
        }
    }

    public virtual void AttackZombie()
    {
        var tz = IsProjectileTarget(_lockedTarget) ? _lockedTarget : FindNearestZombieInRange(4f, false);
        if (IsProjectileTarget(tz))
            tz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 180));
    }

    public virtual void BlockImpact()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        CanKnockBack();
        GameAPP.PlaySound(106, 0.5f, 1f);
        FlashOnce();
    }

    public virtual void CanKnockBack()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && z.theStatus != 1 && !z.isMindControlled && Vector2.Distance(z.transform.position, transform.position) <= 2.8f)
            {
                var p = z.transform.position;
                p.x += 0.9f;
                z.transform.position = p;
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
            }
        }
    }

    public virtual void CreateProjectile()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        var tz = IsProjectileTarget(_lockedTarget) ? _lockedTarget : FindNearestZombieInRange(8f, true);
        if (IsProjectileTarget(tz))
        {
            var go = Port41BulletHelper.SpawnLobbedBullet(transform.position.x, transform.position.y + 0.5f, thePlantRow, tz.gameObject, 2, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 160), 1.8f, 0.6f);
            SetProjectileLayer(go, thePlantRow);
        }
    }

    public virtual void FinishBlock()
    {
        ApplyLeafTint();
        if (anim != null) anim.SetBool("blocking", false);
    }

    public virtual void GetProjectileTarget()
    {
        var tz = Lawnf.GetNearestZombie(transform.position, thePlantRow, 8f);
        if (tz != null && tz.theStatus != 1)
        {
            _lockedTarget = tz;
            tz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 50));
        }
    }

    public virtual void GetSquashTarget()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        _lockedTarget = Lawnf.GetNearestZombie(transform.position, thePlantRow, 3.2f);
    }

    public virtual void MoveToZombie()
    {
        var target = _lockedTarget;
        if (!IsProjectileTarget(target)) return;
        Vector3 position = target.transform.position;
        target.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 180));
        CreateParticle.SetParticle((int)ParticleType.Pow, position, Mathf.Clamp(thePlantRow, 0, 5));
    }

    public virtual void OnFixedUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        if (board.bulletArray != null)
        {
            for (int i = 0; i < board.bulletArray.Count; i++)
            {
                var bGo = board.bulletArray[i];
                if (bGo == null || !bGo.TryGetComponent<Bullet>(out var b) || !b.isZombieBullet) continue;
                if (Vector2.Distance(b.transform.position, transform.position) <= 2.2f)
                {
                    b.isZombieBullet = false;
                    b.Vx = Mathf.Abs(b.Vx > 0f ? b.Vx : 6f);
                    TryUseBlock();
                }
            }
        }
    }

    public virtual void ReleaseTarget()
    {
        _lockedTarget = null;
    }

    public virtual void StrikeProjectile()
    {
        var tz = IsProjectileTarget(_lockedTarget) ? _lockedTarget : Lawnf.GetNearestZombie(transform.position, thePlantRow, 8f);
        if (IsProjectileTarget(tz)) tz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 50));
    }

    public virtual void TryUseBlock()
    {
        var a = anim; if (a != null) a.SetTrigger("block");
    }

    public virtual void UpdateLeaves()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        ApplyLeafTint();
    }

    protected void DoPortExplosion(float radius = 2.5f)
    {
        if (board == null) return;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && z.theStatus != 1 && Vector2.Distance(z.transform.position, transform.position) <= radius)
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
        }
    }

    public virtual void ReleaseTarget(Zombie target)
    {
        if (target == null)
        {
            _lockedTarget = null;
            return;
        }
        if (_assignedTargets.TryGetValue(target, out int count))
        {
            if (count > 1) _assignedTargets[target] = count - 1;
            else _assignedTargets.Remove(target);
        }
        if (_lockedTarget == target) _lockedTarget = null;
    }

    public override void Crashed()
    {
        if (TravelRoguePlant.HasCrushProtection(this)) return;
        base.Crashed();
    }

    public void SetColor(Color color)
    {
        base.SetColor(gameObject, color);
        ApplyLeafTint();
    }

    public virtual bool IsProjectileTarget(Zombie zombie) => zombie != null && zombie.theStatus != 1 && !zombie.isMindControlled && Lawnf.ThrowLandStatus(zombie.theStatus);

    public virtual void SetProjectileLayer(GameObject projectile, int row)
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        if (projectile == null) return;
        UnitVisualEffectBridge.GetOrAdd(projectile).SetSortingLayerAndOrder($"plant{Mathf.Clamp(row, 0, 5)}", 10);
    }

    public virtual void DeformProjectile(Transform visual, Vector3 scale, Quaternion rotation, Vector3 velocity, float amount, float delta)
    {
        if (visual == null) return;
        float s = 1f + Mathf.Clamp(amount, 0f, 0.5f) * stretchAmount;
        visual.localScale = Vector3.Lerp(visual.localScale, new Vector3(scale.x * s, scale.y / s, scale.z), Mathf.Clamp01(delta * 12f));
        visual.localRotation = Quaternion.Slerp(visual.localRotation, rotation, Mathf.Clamp01(delta * 12f));
    }

    public virtual async Cysharp.Threading.Tasks.UniTask ProjectileImpact(GameObject projectile, Board flightBoard, Vector3 scale, Quaternion rotation, float duration, System.Threading.CancellationToken token)
    {
        float t = 0f;
        float dur = Mathf.Max(0.08f, duration);
        while (t < dur && !token.IsCancellationRequested && projectile != null)
        {
            t += Time.deltaTime;
            DeformProjectile(projectile.transform, scale, rotation, Vector3.down, 1f - t / dur, Time.deltaTime);
            await Cysharp.Threading.Tasks.UniTask.Yield(Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
        }
    }

    public override void Block(Bullet b)
    {
        if (b == null) return;
        TryUseBlock();
        CreateProjectile();
        AdvantureMission.TryAddCount((AdvantureLevel)thePlantType, 1);
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        b.Die();
        FlashOnce();
    }

    protected virtual void OnTriggerStay2D(Collider2D collision)
    {
        if (!this.IsPlantActive() || collision == null) return;
        if (collision.TryGetComponent<Bullet>(out var b) && b.isZombieBullet)
        {
            Block(b);
            this.SetAttributeCountdown(1f);
        }
    }

    public virtual void SquashUpdate()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        GetSquashTarget();
        if (_lockedTarget != null && this.IsPlantActive())
        {
        GameAPP.PlaySound(Random.Range(72, 74), 0.5f, 1f);
        MoveToZombie();
        }
    }
}

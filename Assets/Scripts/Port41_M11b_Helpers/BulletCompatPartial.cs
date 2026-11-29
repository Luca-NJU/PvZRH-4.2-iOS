using UnityEngine;

public partial class Bullet : MonoBehaviour
{
    public Vector2 targetPosition;
    public bool UmbrellaRedirected { get; set; }
    protected float flightTimer = 1f;
    protected float flightDuration = 1f;
    protected Vector2 startThrowPos;
    protected bool throwing;
    protected Zombie throwTargetZombie;
    protected Plant throwTargetPlant;

    public virtual void InitData()
    {
        if (theBulletDamage <= 0) theBulletDamage = 20;
        if (TryGetComponent<Rigidbody2D>(out var rb)) rb.velocity = Vector2.zero;
        gameObject.layer = LayerMask.NameToLayer("Default");
        hasHitTarget = false;
        isLand = false;
    }

    public virtual void HitLand() => Die();
    public virtual void JumpLand() => HitLand();

    protected virtual bool Blocked(Plant plant)
    {
        if (plant == null) return false;
        foreach (var p in Lawnf.Get3x3Plants(plant.thePlantColumn, plant.thePlantRow))
        {
            if (p != null && TypeMgr.UmbrellaPlants((MixData.PlantType)p.thePlantType))
            {
                if (p.TryGetComponent<Animator>(out var a) && a.speed > 0f) return true;
            }
        }
        return false;
    }

    protected virtual void MoveDieUpdate(Vector2 currentPosition)
    {
        if (theExistTime > 12f || currentPosition.x > 13f || currentPosition.x < -13f || currentPosition.y > 9f || currentPosition.y < -9f)
            Die();
    }

    protected virtual void OnDeath() { }

    public virtual void OnFire(Plant torch)
    {
        if (torch != null && fireLevel <= 0) { fireLevel = 1; theBulletDamage = Mathf.RoundToInt(theBulletDamage * 1.5f); }
    }

    public void BeginEventLifetime() { theExistTime = 0f; hasHitTarget = false; }

    public void CannonBulletUpdate()
    {
        if (!throwing)
        {
            if (Mouse.Instance != null)
            {
                int col = Mouse.Instance.GetColumnFromX(transform.position.x);
                if (col < 0 || col > 11) { Die(); return; }
            }
            transform.Translate(Vector3.right * (Time.fixedDeltaTime * 7.5f));
            return;
        }
        JumpUpdate();
    }

    private void DelayDie() => Invoke(nameof(Die), 0.1f);

    private void FireOtherZombie(Zombie targetZombie, bool warm)
    {
        if (targetZombie == null || targetZombie.theStatus == 1) return;
        targetZombie.TakeDamage(1, Mathf.Max(20, theBulletDamage / 2));
        if (warm) targetZombie.Warm();
    }

    public void FreeUpdate()
    {
        transform.position += (Vector3)(currentDireciton.normalized * (6f * Time.fixedDeltaTime));
        MoveDieUpdate(transform.position);
    }

    private void HitLandUpdate()
    {
        if (TryGetComponent<Rigidbody2D>(out var rb) && rb.velocity.y < 0f && transform.position.y <= startPosition.y - 0.55f)
        {
            isLand = true;
            HitLand();
        }
        else if (transform.position.y <= startPosition.y - 0.55f)
        {
            isLand = true;
            HitLand();
        }
    }

    public void JumpUpdate()
    {
        if (!throwing) return;
        flightTimer += Time.fixedDeltaTime;
        float t = flightDuration > 0.01f ? Mathf.Clamp01(flightTimer / flightDuration) : 1f;
        Vector2 linear = Vector2.Lerp(startThrowPos, targetPosition, t);
        transform.position = new Vector3(linear.x, linear.y + Mathf.Sin(t * Mathf.PI) * 2.2f, transform.position.z);
        if (shadow != null) shadow.transform.position = new Vector3(linear.x, linear.y, shadow.transform.position.z);
        if (t >= 1f) { throwing = false; OnThrowHit(); }
    }

    public void OnMoveWayChanged(BulletMoveWay moveWay)
    {
        theMovingWay = (int)moveWay;
        if (moveWay == BulletMoveWay.Free || moveWay == BulletMoveWay.Track)
            FreeAim = true;
        else
            FreeAim = false;
    }

    private void OnThrowHit()
    {
        ResolveLobbedImpact(throwTargetZombie, throwTargetPlant);
    }

    internal void ResolveLobbedImpact(Zombie target, Plant plant = null)
    {
        if (destructionRequested || hasHitTarget) return;

        hasHitTarget = true;
        if (BulletHitFilter.CanHitZombie(this, target, sameLane: false, allowAirborne: true))
            HitZombie(target.gameObject);
        else if (plant != null && plant.thePlantHealth > 0)
            HitPlant(plant.gameObject);
        else
            HitLand();
    }

    private void Rebound(Plant plant)
    {
        if (Blocked(plant)) return;
        isZombieBullet = !isZombieBullet;
        currentDireciton = -currentDireciton;
        transform.Rotate(0f, 0f, 180f);
    }

    private void Rebound2(Plant plant)
    {
        if (plant != null) plant.FlashOnce();
        isZombieBullet = !isZombieBullet;
        theBulletDamage = Mathf.Max(20, theBulletDamage * 2);
        OnMoveWayChanged(BulletMoveWay.Free);
        gameObject.layer = LayerMask.NameToLayer("Default");
        currentDireciton = -currentDireciton;
        transform.Rotate(0f, 0f, 180f);
    }

    public void RightFreeUpdate()
    {
        transform.Translate(6f * Time.fixedDeltaTime * Vector3.right);
        MoveDieUpdate(transform.position);
    }

    public void SetEventScale(float multiplier) => transform.localScale = Vector3.one * Mathf.Clamp(multiplier, 0.1f, 5f);

    public void SmoothTrackUpdate()
    {
        if (zombie == null || !zombie.TryGetComponent<Zombie>(out var target) || !CanTrackZombie(target))
            zombie = GetNearestZombie();
        if (zombie != null)
        {
            Vector2 delta = (Vector2)zombie.transform.position - (Vector2)transform.position;
            float targetAngle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            float smoothAngle = Mathf.LerpAngle(transform.eulerAngles.z, targetAngle, Time.fixedDeltaTime * 8f);
            if (TryGetComponent<Rigidbody2D>(out var rb)) rb.rotation = smoothAngle;
            transform.rotation = Quaternion.Euler(0f, 0f, smoothAngle);
        }
        TrackUpdate();
    }

    public void ThrowTo(Vector2 targetPos, Vector2? pos = null, float? duration = null)
    {
        startThrowPos = pos ?? (Vector2)transform.position;
        targetPosition = targetPos;
        flightDuration = Mathf.Max(0.25f, duration ?? 1.1f);
        flightTimer = 0f;
        throwing = true;
        theMovingWay = (int)BulletMoveWay.Throw;
    }

    public void ThrowTo(Plant plant, Vector2? pos = null, float? duration = null)
    {
        throwTargetPlant = plant;
        throwTargetZombie = null;
        ThrowTo(plant != null ? (Vector2)plant.transform.position : (Vector2)transform.position + Vector2.left * 3f, pos, duration);
    }

    public void ThrowTo(Zombie target, Vector2? pos = null, float? duration = null)
    {
        throwTargetZombie = target;
        throwTargetPlant = null;
        ThrowTo(target != null ? (Vector2)target.transform.position : (Vector2)transform.position + Vector2.right * 4f, pos, duration);
    }

    public void ThrowToNull(Vector2? pos = null, float? duration = null)
    {
        throwTargetZombie = null;
        throwTargetPlant = null;
        Vector2 origin = pos ?? (Vector2)transform.position;
        ThrowTo(origin + new Vector2(4.5f, 0f), origin, duration);
    }
}

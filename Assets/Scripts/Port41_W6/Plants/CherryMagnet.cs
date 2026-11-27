using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class CherryMagnet : Magnetshroom
{
    public Transform attrackCenter;
    public float gravitationalForce;

    protected float _portAuraTimer;

    protected override void Awake()
    {
        base.Awake();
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 3, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    protected virtual void AttackUpdate()
    {
        attributeCountdown -= Time.deltaTime;
        if (attributeCountdown <= 0f) TargetItemUpdate();
    }
    public virtual void AttrackItem()
    {
        SetBucketColor(transform);
    }
    public virtual void ChangeLayer()
    {
        var a = anim; if (a != null) a.SetTrigger("bullet11");
    }
    public virtual void DieEventMustExecute()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800); AoeDamage.MidBomb(transform.position, 2.5f, zombieLayer, thePlantRow, _portDmg, thePlantType); ParticleManager.Instance?.SetParticle(11, transform.position, Mathf.Clamp(thePlantRow, 0, 11)); GameAPP.PlaySound(40, 0.5f, 1f); } }
    }

    public virtual void SetItemUseable()
    {
        SetAndGetRigidbody2D(gameObject);
        SetBucketColor(transform);
    }
    public virtual void TargetItemUpdate()
    {
        if (board == null) return;
        new BoardAction(board).CreateCherryExplode(transform.position, thePlantRow, damage: 1800);
        GameAPP.PlaySound(40, 0.4f, 1f);
        this.SetAttributeCountdown(5f);
    }
    public virtual bool UseItem(int type, Bucket bucket)
    {
        this.SetAttributeCountdown(5f);
        GameAPP.PlaySound(83, 0.5f, 1f);
        if (bucket != null) Object.Destroy(bucket.gameObject);
        TargetItemUpdate();
        return true;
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

    private Rigidbody2D SetAndGetRigidbody2D(GameObject obj)
    {
        if (obj == null) return null;
        Rigidbody2D rb = obj.TryGetComponent<Rigidbody2D>(out var existing) ? existing : obj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        Vector2 origin = attrackCenter != null ? (Vector2)attrackCenter.position : (Vector2)transform.position;
        Vector2 dir = ((Vector2)obj.transform.position - origin).normalized;
        rb.velocity = GetCounterClockwiseVector(dir * Mathf.Max(2f, gravitationalForce), 15f);
        return rb;
    }

    private void SetBucketColor(Transform tr)
    {
        if (tr == null) return;
        if (tr.TryGetComponent<SpriteRenderer>(out var sr))
        {
            sr.color = new Color(1f, 0.4f, 0.4f, 1f);
        }
        for (int i = 0; i < tr.childCount; i++)
        {
            SetBucketColor(tr.GetChild(i));
        }
    }

    private Vector2 GetCounterClockwiseVector(Vector2 originalVector, float angleDegrees)
    {
        float rad = angleDegrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        return new Vector2(originalVector.x * cos - originalVector.y * sin, originalVector.x * sin + originalVector.y * cos);
    }

    protected virtual IEnumerator MoveObject(GameObject obj, Vector2 targetPosition, float duration)
    {
        if (obj == null) yield break;
        Vector2 start = obj.transform.position;
        float elapsed = 0f;
        float d = Mathf.Max(0.05f, duration);
        while (elapsed < d && obj != null)
        {
            elapsed += Time.deltaTime;
            obj.transform.position = Vector2.Lerp(start, targetPosition, Mathf.Clamp01(elapsed / d));
            yield return null;
        }
    }

    protected override GameObject SearchZombie()
    {
        if (this == null) return default;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        var z = Lawnf.GetNearestZombie(transform.position, -1, 8f);
        return z != null ? z.gameObject : null;
    }
}

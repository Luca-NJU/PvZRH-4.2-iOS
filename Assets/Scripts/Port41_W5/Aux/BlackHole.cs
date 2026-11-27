using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class BlackHole : MonoBehaviour
{
    public int shootLevel;
    public int theDamage;
    public bool main;
    public bool gold;
    public bool nut;
    public SortingGroup g;
    public float timer;
    public int Row;

    private const float Lifetime = 4f;
    private const float CollapseCleanupDelay = 1f;
    private float _attackTickTimer;
    private bool _collapseStarted;
    private bool _collapseFinished;
    private readonly List<Zombie> _pulledZombies = new List<Zombie>();

    protected virtual void Start()
    {
        if (g == null) g = GetComponent<UnityEngine.Rendering.SortingGroup>();
        if (Lawnf.TravelUltimate(30) || Lawnf.TravelUltimate(31))
            theDamage = Mathf.Max(200, theDamage * 2);
        ParticleManager.Instance?.SetParticle(112, transform.position, 11);
        if (GetType() == typeof(BlackHole))
            Invoke(nameof(Die), Lifetime);
        else if (transform.parent == null)
            Destroy(gameObject, Lifetime);
    }

    protected virtual void FixedUpdate()
    {
        if (_collapseStarted || GameAPP.theGameStatus != 0) return;
        AttrackUpdate();
        AttackUpdate();
    }

    public virtual void AnimDesotry()
    {
        if (_collapseFinished) return;
        _collapseStarted = true;
        _collapseFinished = true;
        CancelInvoke(nameof(Die));
        int mult = Lawnf.TravelUltimate(31) ? 2 : 1;
        CreateParticle.SetParticle(112, transform.position, Mathf.Clamp(Row, 0, 5));
        ParticleManager.Instance?.SetParticle(88, transform.position, 11);
        GameAPP.PlaySound(40, 0.3f, 1f);
        CreateParticle.SetParticle(114, transform.position, Mathf.Clamp(Row, 0, 5));
        GameAPP.PlaySound(41, 0.6f, 1f);
        ScreenShake.TriggerShake();
        var damaged = new HashSet<Zombie>();
        Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, 3.5f, LayerMask.GetMask("Zombie"));
        foreach (var col in cols)
        {
            if (BulletHitFilter.TryResolveZombie(col, out var z) && z.theStatus != 1 && !z.isMindControlled && damaged.Add(z))
                z.TakeDamage(0, Mathf.Max(300, theDamage) * mult);
        }
        AttrackUpdate();
        Destroy(gameObject);
    }

    public virtual void AttackUpdate()
    {
        if (Board.Instance == null || GameAPP.theGameStatus != 0) return;
        _attackTickTimer += Time.fixedDeltaTime;
        float radius = nut ? 3.8f : (gold ? 3.5f : 3.0f);
        float pullSpeed = main ? 2.6f : 1.8f;
        _pulledZombies.Clear();
        foreach (var z in Lawnf.GetAllZombies(Board.Instance))
        {
            if (z == null || z.theStatus == 1 || z.isMindControlled) continue;
            float dist = Vector2.Distance(z.transform.position, transform.position);
            if (dist <= radius)
            {
                _pulledZombies.Add(z);
                Vector3 dir = (transform.position - z.transform.position);
                dir.z = 0f;
                if (dir.sqrMagnitude > 0.01f)
                    z.transform.position += dir.normalized * (pullSpeed * Time.fixedDeltaTime);
            }
        }
        if (_attackTickTimer >= 0.25f)
        {
            _attackTickTimer = 0f;
            int dmg = Mathf.Max(20, theDamage > 0 ? theDamage : 120);
            foreach (var z in _pulledZombies)
                if (z != null && z.theStatus != 1) z.TakeDamage(0, dmg);
            if (_pulledZombies.Count > 0)
                CreateParticle.SetParticle((int)ParticleType.RandomCloud, transform.position, 2);
        }
    }

    public virtual void AttrackUpdate()
    {
        if (Board.Instance != null && GameAPP.theGameStatus == 0)
        {
            var target = Lawnf.GetNearestZombie(transform.position, -1, 3.0f);
            if (target != null) target.TakeDamage(0, Mathf.Max(15, theDamage > 0 ? theDamage / 4 : 60));
        }
    }

    public virtual void Die()
    {
        if (_collapseStarted) return;
        _collapseStarted = true;
        CancelInvoke(nameof(Die));
        _pulledZombies.Clear();
        CreateParticle.SetParticle(11, transform.position, 0);
        if (GetType() != typeof(BlackHole)) return;

        if (TryGetComponent<Animator>(out var animator) && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null)
        {
            foreach (var parameter in animator.parameters)
            {
                if (parameter.name != "die" || parameter.type != AnimatorControllerParameterType.Trigger) continue;
                animator.SetTrigger(parameter.nameHash);
                Destroy(gameObject, CollapseCleanupDelay);
                return;
            }
        }
        Destroy(gameObject);
    }

    public virtual void OnTriggerExit2D()
    {
        for (int i = _pulledZombies.Count - 1; i >= 0; i--)
        {
            var z = _pulledZombies[i];
            if (z == null || Vector2.Distance(z.transform.position, transform.position) > 4.2f)
                _pulledZombies.RemoveAt(i);
        }
    }

    protected virtual void Awake()
    {
        if (this == null) return;
        if (Time.timeScale < -1f) return;
        if (Time.deltaTime < -1f) return;
        if (gameObject == null && Board.Instance == null) return;
        GameAPP.PlaySound(95, 0.5f, 1f);
        if (g == null) g = GetComponent<UnityEngine.Rendering.SortingGroup>();
        if (Lawnf.TravelAdvanced(3004)) timer += 2f;
    }

    protected virtual void OnTriggerStay2D(Collider2D collision)
    {
        if (_collapseStarted || GameAPP.theGameStatus != 0 || collision == null) return;
        if (collision.TryGetComponent<Zombie>(out var z) && z.theStatus != 1 && !z.isMindControlled)
        {
            Vector3 dir = transform.position - z.transform.position;
            dir.z = 0f;
            if (dir.sqrMagnitude > 0.01f)
                z.transform.position += dir.normalized * (2f * Time.fixedDeltaTime);
        }
    }
}

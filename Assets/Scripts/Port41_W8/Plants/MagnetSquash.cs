using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

public class MagnetSquash : Squash
{
    public float attrackRange;
    public int rangeRow;
    public float ironHeight;
    public float riseTime;
    public float moveIronTime;
    public float fallTime;
    public float horizontalSpeed;
    public float ironMoveSpeed;
    public float stretchAmount;
    public float impactTime;
    public float hoverTime;

    private readonly List<Bucket> _heldIrons = new List<Bucket>();
    private float _jumpProgress;
    private bool _jumping;
    private Vector3 _jumpOrigin;

    protected override void Awake()
    {
        base.Awake();
        if (attrackRange <= 0f) attrackRange = 4.5f;
        if (ironHeight <= 0f) ironHeight = 2.0f;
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
        if (_jumping)
        {
            _jumpProgress += Time.deltaTime * 2.5f;
            if (_jumpProgress < 0.5f) JumpPeak();
            else if (_jumpProgress < 1.0f) JumpFall();
            else
            {
                _jumping = false;
                _jumpProgress = 0f;
                StrikeIron();
            }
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

    public virtual void AddIron()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        float rad = attrackRange > 0f ? attrackRange : 4.5f;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z == null || z.theStatus == 1 || z.isMindControlled) continue;
            if (Vector2.Distance(z.transform.position, transform.position) > rad) continue;
            if (z.theFirstArmor != null && z.theFirstArmorHealth > 0)
            {
                z.theFirstArmorHealth = 0;
                z.theFirstArmor.SetActive(false);
                var bGo = new GameObject("MagnetIron");
                bGo.transform.SetParent(transform, false);
                bGo.transform.localPosition = new Vector3(0f, 0.8f + _heldIrons.Count * 0.15f, 0f);
                var bkt = bGo.AddComponent<Bucket>();
                _heldIrons.Add(bkt);
                GameAPP.PlaySound((int)SoundType.MagnetShroom);
                break;
            }
        }
    }

    public virtual void AnimCrash()
    {
        StrikeIron();
        GameAPP.PlaySound(8);
    }

    protected override void AttackZombie()
    {
        CollectIron();
        GameAPP.PlaySound(83, 0.5f, 1f);
        StrikeIron();
        base.AttackZombie();
    }

    public virtual void CollectIron()
    {
        AddIron();
        var a = anim; if (a != null) a.SetTrigger("Zombie");
    }

    public virtual void CollectZombieIron()
    {
        AddIron();
        var a = anim; if (a != null) a.SetTrigger("loseDoor");
    }

    public virtual void JumpFall()
    {
        if (GameAPP.theGameStatus != 0) return;
        float h = Mathf.Max(0f, (1f - _jumpProgress) * (ironHeight > 0f ? ironHeight : 2f));
        transform.position = new Vector3(_jumpOrigin.x, _jumpOrigin.y + h, _jumpOrigin.z);
    }

    public virtual void JumpPeak()
    {
        if (GameAPP.theGameStatus != 0) return;
        float h = Mathf.Max(0f, _jumpProgress * 2f * (ironHeight > 0f ? ironHeight : 2f));
        transform.position = new Vector3(_jumpOrigin.x, _jumpOrigin.y + h, _jumpOrigin.z);
    }

    public virtual void StartJump()
    {
        if (GameAPP.theGameStatus != 0) return;
        _jumpOrigin = transform.position;
        _jumpProgress = 0f;
        _jumping = true;
        GameAPP.PlaySound((int)SoundType.SquashHmm);
    }

    public virtual void StrikeIron()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800) + _heldIrons.Count * 300;
        var tz = FindNearestZombieInRange(12f, true);
        if (tz != null && tz.theStatus != 1)
        {
            tz.TakeDamage(0, dmg);
            CreateParticle.SetParticle((int)ParticleType.MachineExplode, tz.transform.position, Mathf.Clamp(tz.theZombieRow, 0, 5));
        }
        for (int i = _heldIrons.Count - 1; i >= 0; i--)
            if (_heldIrons[i] != null) Destroy(_heldIrons[i].gameObject);
        _heldIrons.Clear();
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

    public virtual bool IsIronTarget(Zombie zombie) => zombie != null && zombie.theStatus != 1 && !zombie.isMindControlled && Lawnf.ThrowLandStatus(zombie.theStatus);

    public virtual Zombie GetIronTarget(Board flightBoard, System.Collections.Generic.HashSet<Zombie> assigned)
    {
        var allZ = Lawnf.GetAllZombies(flightBoard != null ? flightBoard : board);
        var cand = new System.Collections.Generic.List<Zombie>();
        foreach (var z in allZ)
        {
            if (IsIronTarget(z) && (assigned == null || !assigned.Contains(z))) cand.Add(z);
        }
        return cand.Count > 0 ? cand[Random.Range(0, cand.Count)] : null;
    }

    public virtual void SetIronLayer(Bucket iron, int row)
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        if (iron == null) return;
        UnitVisualEffectBridge.GetOrAdd(iron.gameObject).SetSortingLayerAndOrder($"plant{Mathf.Clamp(row, 0, 5)}", 10);
    }

    public virtual void DeformIron(Transform visual, Vector3 scale, Quaternion rotation, Vector3 velocity, float amount, float delta)
    {
        if (visual == null) return;
        float s = 1f + Mathf.Clamp(amount, 0f, 0.5f) * stretchAmount;
        visual.localScale = Vector3.Lerp(visual.localScale, new Vector3(scale.x * s, scale.y / s, scale.z), Mathf.Clamp01(delta * 12f));
        visual.localRotation = Quaternion.Slerp(visual.localRotation, rotation, Mathf.Clamp01(delta * 12f));
    }

    public virtual async Cysharp.Threading.Tasks.UniTask IronImpact(Bucket iron, Board flightBoard, Vector3 scale, Quaternion rotation, float duration, System.Threading.CancellationToken token)
    {
        float t = 0f;
        float dur = Mathf.Max(0.08f, duration);
        while (t < dur && !token.IsCancellationRequested && iron != null)
        {
            t += Time.deltaTime;
            DeformIron(iron.transform, scale, rotation, Vector3.down, 1f - t / dur, Time.deltaTime);
            await Cysharp.Threading.Tasks.UniTask.Yield(Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
        }
    }
}

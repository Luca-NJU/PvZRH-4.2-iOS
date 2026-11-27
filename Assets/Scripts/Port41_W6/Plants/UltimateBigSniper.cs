using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;

public class UltimateBigSniper : Shooter
{
    public Transform headPos;
    public GameObject laserPrefab;
    public Transform laserStart;
    public SortingGroup lasershoot2;
    public GameObject laser2;
    public List<LineRenderer> allLasers;
    public float angle;
    public float maxAngle;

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
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 107, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 107, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot() { if (board == null) return null; int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); var _portGo = Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 107, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); return _portGo; }

    public virtual void AnimShoot2Start()
    {
        GameAPP.PlaySound(95);
    }
    public virtual void AnimShoot2ing()
    {
        if (laser2 != null) laser2.SetActive(true);
        GameAPP.PlaySound(135, 0.4f, 1f);
        GameAPP.PlaySound(40, 0.5f, 1f);
        ParticleManager.Instance?.SetParticle(100, transform.position, Mathf.Clamp(thePlantRow, 0, 11));
    }

    public virtual void DieEventMustExecute()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800); AoeDamage.MidBomb(transform.position, 2.5f, zombieLayer, thePlantRow, _portDmg, thePlantType); ParticleManager.Instance?.SetParticle(11, transform.position, Mathf.Clamp(thePlantRow, 0, 11)); GameAPP.PlaySound(40, 0.5f, 1f); } }
    }
    public virtual LineRenderer DrawLine(Vector2 start, Vector2 end, bool isExtra = false, GameObject prefab = null)
    {
        GameObject go = (prefab != null ? prefab : laserPrefab) != null
            ? Object.Instantiate(prefab != null ? prefab : laserPrefab, transform)
            : new GameObject("SniperLaser");
        if (!go.TryGetComponent<LineRenderer>(out var lr))
            lr = go.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);
        UnitVisualEffectBridge.GetOrAdd(go).SetSortingLayerAndOrder($"particle{Mathf.Clamp(thePlantRow, 0, 5)}", 20);
        allLasers.Add(lr);
        Destroy(lr.gameObject, 0.25f);
        return lr;
    }
    public virtual void DrawLines()
    {
        KillLine(true);
        Vector2 start = laserStart != null ? (Vector2)laserStart.position : (Vector2)transform.position + Vector2.right * 0.5f;
        for (int i = -1; i <= 1; i++)
        {
            float rad = (angle + i * 12f) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            DrawLine(start, start + dir * 16f, i != 0, laserPrefab);
        }
    }
    public virtual void FadeLine()
    {
        KillLine(false);
    }

    public virtual void HitZombies(Vector2 startPosition, float aimAngle, MixData.PlantType hitType = (MixData.PlantType)(-1))
    {
        Vector2 dir = new Vector2(Mathf.Cos(aimAngle * Mathf.Deg2Rad), Mathf.Sin(aimAngle * Mathf.Deg2Rad));
        int dmg = GetAttackDamage();
        RaycastHit2D[] hits = Physics2D.RaycastAll(startPosition, dir, 18f, zombieLayer);
        foreach (var h in hits)
        {
            if (h.collider != null && h.collider.TryGetComponent<Zombie>(out var z) && z.theStatus != 1 && !z.isMindControlled)
            {
                z.TakeDamage(0, dmg);
                if (Lawnf.TravelUltimate(20))
                    AoeDamage.MidBomb(z.transform.position, 1.5f, zombieLayer, z.theZombieRow, dmg / 2, (int)thePlantType);
                ParticleManager.Instance?.SetParticle(27, z.transform.position, Mathf.Clamp(z.theZombieRow, 0, 11));
            }
        }
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
    }
    public virtual void Instead()
    {
        if (thePlantHealth > 0) Recover(Mathf.Max(50, thePlantMaxHealth / 4));
    }

    public virtual void LookAtTargetPlant()
    {
        var nz = FindNearestZombieInRange(14f, true);
        if (nz != null && CanHitZombie(nz))
            CalculateAngle(nz.transform.position);
    }
    public virtual void OnClicked()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 107, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } }
        var a = anim; if (a != null) a.SetTrigger("shoot");
    }
    public virtual void OnCreate()
    {
        if (board != null) board.EnsureGridSystem();
    }
    protected virtual void OnFixedUpdate()
    {
        if (Lawnf.TravelAdvanced(0x2EFA) && this.IsPlantActive())
            PlantShootUpdate();
    }
    public virtual async void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
    {
        var token = this.GetCancellationTokenOnDestroy();
        if (await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow()) return;
        DrawLines();
    }
    protected virtual void OnUpdate()
    {
        if (headPos != null)
            headPos.rotation = Quaternion.Slerp(headPos.rotation, Quaternion.Euler(0f, 0f, angle), Time.deltaTime * 10f);
    }
    public virtual void RestShoots()
    {
        Vector2 start = laserStart != null ? (Vector2)laserStart.position : (Vector2)transform.position;
        HitZombies(start, angle, (MixData.PlantType)thePlantType);
    }
    public virtual void SetTargetByMouse()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 107, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } }
        var a = anim; if (a != null) a.SetTrigger("shoot");
    }
    public virtual Bullet Shoot1()
    {
        DrawLines();
        GameAPP.PlaySound(135, 0.35f, 1f);
        Vector2 start = laserStart != null ? (Vector2)laserStart.position : (Vector2)transform.position;
        HitZombies(start, angle, (MixData.PlantType)thePlantType);
        return null;
    }
    public virtual void ValidateTargetPlant()
    {
        var nz = FindNearestZombieInRange(14f, true);
        if (nz != null) CalculateAngle(nz.transform.position);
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

    private float ApplyLowHealthBonus(float dmg)
    {
        int lvl = Lawnf.TravelUltimateLevel(14);
        if (lvl == 2 && thePlantHealth < thePlantMaxHealth * 0.5f)
        {
            return dmg * 1.5f;
        }
        return dmg;
    }

    private float ApplyUltimateBuffs(float dmg)
    {
        if (Lawnf.TravelUltimate(15)) return dmg * 3.0f;
        return dmg;
    }

    protected virtual int GetDamage(int damage)
    {
        if (Lawnf.TravelUltimate(15) && thePlantHealth < thePlantMaxHealth)
        {
            return Mathf.Max(1, damage / 2);
        }
        return Mathf.Max(0, damage);
    }

    private float CalculateAngle(Vector2 targetPosition)
    {
        Vector2 start = headPos != null ? (Vector2)headPos.position : (Vector2)transform.position;
        Vector2 delta = targetPosition - start;
        float a = Lawnf.GetRotateFromSpeed(delta).eulerAngles.z;
        if (a > 180f) a -= 360f;
        angle = ClampAngle(a, maxAngle > 0f ? maxAngle : 60f);
        return angle;
    }

    private float ClampAngle(float a, float limit)
    {
        if (Lawnf.ValueBetween(a, -limit, limit)) return a;
        return a >= 0f ? limit : -limit;
    }

    private bool CanHitZombie(Zombie zombie)
    {
        if (zombie == null || zombie.isMindControlled) return false;
        int st = zombie.theStatus;
        return st != 7 && st != 12 && st != 1;
    }

    private void KillLine(bool quick)
    {
        if (allLasers == null) return;
        foreach (var lr in allLasers)
        {
            if (lr != null) Destroy(lr.gameObject, quick ? 0.02f : 0.25f);
        }
        allLasers.Clear();
    }

    private int GetAttackDamage()
    {
        float dmg = CalculateBaseDamage();
        dmg = ApplyLowHealthBonus(dmg);
        dmg = ApplyUltimateBuffs(dmg);
        if (Lawnf.TravelUltimate(14) && thePlantHealth == thePlantMaxHealth) dmg *= 3.0f;
        return Mathf.Max(1, Mathf.RoundToInt(dmg));
    }

    private float CalculateBaseDamage()
    {
        float ratio = thePlantMaxHealth > 0 ? (float)thePlantHealth / thePlantMaxHealth : 1f;
        float mult = Mathf.Clamp(2.0f - ratio, 1.0f, 3.0f);
        return Mathf.Max(20f, attackDamage * mult);
    }

    private void ConsumeHealthIfHigh()
    {
        if (thePlantHealth > thePlantMaxHealth * 0.5f)
        {
            TakeDamage(Mathf.Max(10, thePlantMaxHealth / 20));
        }
    }

    protected override void PlantShootUpdate()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        if (GameAPP.theGameStatus == 0 && SearchZombie() != null)
        base.PlantShootUpdate();
    }

    protected override GameObject SearchZombie()
    {
        Zombie z = Lawnf.GetNearestZombie(transform.position, -1, 18f);
        if (z != null) { angle = CalculateAngle(z.transform.position); return z.gameObject; }
        return null;
    }
}

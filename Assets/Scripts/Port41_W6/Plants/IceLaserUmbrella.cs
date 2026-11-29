using System.Collections.Generic;
using UnityEngine;

public class IceLaserUmbrella : CornUmbrella
{
    private readonly Dictionary<int, LineRenderer> lineRenderers = new Dictionary<int, LineRenderer>();

    public GameObject lanternShine;
    public GameObject lightPrefab;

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
        if (this == null) return;
        base.Start();
        GameAPP.PlaySound(85, 0.5f, 1f);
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

    public override void DieEventMustExecute(DieReason reason = DieReason.Default)
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800); AoeDamage.MidBomb(transform.position, 2.5f, zombieLayer, thePlantRow, _portDmg, thePlantType); ParticleManager.Instance?.SetParticle(11, transform.position, Mathf.Clamp(thePlantRow, 0, 11)); GameAPP.PlaySound(40, 0.5f, 1f); } }
    }

    public virtual void GetZombies()
    {
        var tz = Lawnf.GetNearestZombie(transform.position, thePlantRow, 8f);
        if (tz != null && tz.theStatus != 1) tz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 50));
    }
    public virtual void LightUpdate()
    {
        var zs = Lawnf.GetAllZombies(board);
        if (lanternShine != null) lanternShine.SetActive(zs != null && zs.Count > 0);
        if (zs == null || zs.Count == 0) return;
        foreach (var z in zs)
        {
            if (z == null || z.theStatus == 1) continue;
            var lr = GetLineRenderer(z.GetInstanceID());
            if (lr != null)
            {
                lr.positionCount = 2;
                lr.SetPosition(0, transform.position + Vector3.up * 0.5f);
                lr.SetPosition(1, z.transform.position);
            }
        }
    }
    protected override void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }
    public override void OnCreate(int theColumn, int theRow)
    {
        if (board != null) board.EnsureGridSystem();
    }
    public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
    {
        if (board != null) board.EnsureGridSystem();
    }

    private LineRenderer GetLineRenderer(int id)
    {
        if (lineRenderers.TryGetValue(id, out var existing) && existing != null)
            return existing;
        GameObject go = lightPrefab != null ? Instantiate(lightPrefab, transform.position, Quaternion.identity, transform) : new GameObject("IceLaser_" + id);
        if (lightPrefab == null) go.transform.SetParent(transform, false);
        if (!go.TryGetComponent<LineRenderer>(out var lr))
            lr = go.AddComponent<LineRenderer>();
        lineRenderers[id] = lr;
        return lr;
    }

    protected override void BlockEffect(Zombie z)
    {
        if (z != null) z.AddfreezeLevel(25);
        base.BlockEffect(z);
    }

    protected override GameObject SearchZombie()
    {
        if (this == null) return default;
        var zs = Lawnf.GetAllZombies(board);
        return (zs != null && zs.Count > 0) ? zs[0].gameObject : null;
    }

    public virtual void AnimShoot()
    {
        var zs = Lawnf.GetAllZombies(board);
        if (zs == null || zs.Count == 0) return;
        int dmg = attackDamage + 20 * Mathf.Clamp(this.GetLightLevel(), 0, 10);
        if (Lawnf.TravelAdvanced(22)) dmg = Mathf.RoundToInt(dmg * 1.5f);
        foreach (var z in zs)
        {
            if (z == null || z.theStatus == 1) continue;
            z.TakeDamage(3, dmg);
            z.AddfreezeLevel(Lawnf.TravelAdvanced(23) ? 25 : 15);
        }
        GameAPP.PlaySound(68, 0.5f, 1f);
    }
}

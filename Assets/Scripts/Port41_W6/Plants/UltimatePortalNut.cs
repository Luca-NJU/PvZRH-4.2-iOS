using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;

public class UltimatePortalNut : WallNut
{
    private const int BulletDamageToShieldPersent = 12;
    private static readonly List<BlackHole> blackHoles = new List<BlackHole>();
    public BlackHole blackHolePrefab;
    public GameObject holeVision;

    private readonly List<int> _healthHistory = new List<int>();
    private float _recordTimer;
    private float _blackHoleTimer;

    protected override void Awake()
    {
        base.Awake();
        isNut = true;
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
        RecordHealth();
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
        _recordTimer += Time.deltaTime;
        if (_recordTimer >= 1f)
        {
            _recordTimer = 0f;
            RecordHealth();
        }
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        OnFixedUpdate();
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void Backtrack()
    {
        if (_healthHistory.Count > 0)
        {
            int targetHp = _healthHistory[0];
            if (targetHp > thePlantHealth) Recover(targetHp - thePlantHealth);
        }
        else if (thePlantHealth > 0)
        {
            Recover(Mathf.Max(100, thePlantMaxHealth / 4));
        }
        GameAPP.PlaySound((int)SoundType.Portal);
    }

    public virtual void DecreateShield()
    {
        Backtrack();
    }

    public virtual void GetDamage()
    {
        if (thePlantHealth <= 0) return;
        if (thePlantHealth < thePlantMaxHealth / 3) Backtrack();
    }

    public virtual void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }

    public virtual void OnClicked()
    {
        OpenBlackHole();
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 0, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } }
        var a = anim; if (a != null) a.SetTrigger("shoot");
    }

    public virtual void OnFixedUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        _blackHoleTimer += Time.fixedDeltaTime;
        if (holeVision != null) holeVision.SetActive(_blackHoleTimer < 3f);
        if (board.bulletArray != null)
        {
            for (int i = 0; i < board.bulletArray.Count; i++)
            {
                var bGo = board.bulletArray[i];
                if (bGo == null || !bGo.TryGetComponent<Bullet>(out var b) || b.isZombieBullet) continue;
                if (Vector2.Distance(b.transform.position, transform.position) <= 1.2f)
                {
                    OnGetBullet(b);
                    b.theBulletDamage = Mathf.RoundToInt(b.theBulletDamage * 1.15f);
                }
            }
        }
    }

    public virtual void OnGetBullet(Bullet bullet)
    {
        if (GameAPP.theGameStatus != 0) return;
        if (bullet != null)
        {
            int add = Mathf.Max(5, bullet.theBulletDamage * BulletDamageToShieldPersent / 100);
            this.GetShield(add);
            bullet.theBulletDamage = Lawnf.MultiplyPercent(bullet.theBulletDamage, 115);
        }
        else
        {
            Recover(5);
        }
    }

    public virtual async void OpenBlackHole()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        var token = this.GetCancellationTokenOnDestroy();
        _blackHoleTimer = 0f;
        Vector3 center = transform.position + Vector3.right * 1.2f;
        if (holeVision != null) holeVision.SetActive(true);
        BlackHole bh = blackHolePrefab != null
            ? Instantiate(blackHolePrefab, center, Quaternion.identity, board.transform)
            : new GameObject("BlackHole").AddComponent<BlackHole>();
        bh.transform.position = center;
        bh.nut = true;
        bh.theDamage = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 120);
        blackHoles.Add(bh);
        float t = 0f;
        while (t < 3f && bh != null)
        {
            if (await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow()) break;
            t += Time.deltaTime;
        }
        blackHoles.Remove(bh);
        if (bh != null) Destroy(bh.gameObject);
        if (holeVision != null) holeVision.SetActive(false);
    }

    public virtual void RecordHealth()
    {
        _healthHistory.Add(thePlantHealth);
        if (_healthHistory.Count > 5) _healthHistory.RemoveAt(0);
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
}

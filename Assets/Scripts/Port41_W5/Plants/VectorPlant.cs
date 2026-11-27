using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;

public class VectorPlant : Plant
{
    public Corner corner;
    public SpriteRenderer r;

    private Corner generatedCorner;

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

    protected override async void Start()
    {
        base.Start();
        var token = this.GetCancellationTokenOnDestroy();
        bool cancelled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();
        if (cancelled || this == null) return;

        FindOrCreateCorner(thePlantColumn, thePlantRow);
        if (corner != null) UpdateTowrds(corner.towards);
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive()) return;
        if (r != null)
        {
            Color c = r.color;
            c.a = corner != null ? 1f : 0f;
            r.color = c;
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void DieEventMustExecute()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800); AoeDamage.MidBomb(transform.position, 2.5f, zombieLayer, thePlantRow, _portDmg, thePlantType); ParticleManager.Instance?.SetParticle(11, transform.position, Mathf.Clamp(thePlantRow, 0, 11)); GameAPP.PlaySound(40, 0.5f, 1f); } }
    }
    private void OnDestroy()
    {
        if (generatedCorner != null)
            Destroy(generatedCorner.gameObject);
    }

    public virtual void FindOrCreateCorner(int theColumn, int theRow)
    {
        if (board == null) return;
        var gs = GridSystem.GetOrCreate(board);
        var g = gs?.GetGrid(theColumn, theRow);
        if (corner == null)
        {
            var go = new GameObject($"Corner_{theColumn}_{theRow}");
            go.transform.SetParent(board.transform, false);
            go.transform.position = transform.position;
            generatedCorner = go.AddComponent<Corner>();
            corner = generatedCorner;
            corner.row = theRow;
            corner.targetRow = Mathf.Clamp(theRow + 1, 0, Mathf.Max(0, board.roadNum - 1));
            var bc = go.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            UpdateTowrds(corner.towards);
        }
    }
    public virtual void LoadTargetInfo()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        if (corner != null) UpdateTowrds(corner.towards);
    }
    public virtual void OnClicked()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 0, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } }
        var a = anim; if (a != null) a.SetTrigger("shoot");
    }
    public virtual void SaveTargetInfo()
    {
        if (GameAPP.theGameStatus != 0) return;
        if (corner == null) { this.GetExtraState().attributeCount = 0; return; }
        this.GetExtraState().attributeCount = corner.targetRow;
    }
    public virtual void SetTargetByMouse()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 0, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } }
        var a = anim; if (a != null) a.SetTrigger("shoot");
    }
    public virtual void UpdateTowrds(Corner.Towards towards)
    {
        float yaw = (float)towards;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        if (transform.childCount > 0) transform.GetChild(0).rotation = Quaternion.Euler(0f, yaw, 0f);
        if (r != null) r.flipX = towards == Corner.Towards.left;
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

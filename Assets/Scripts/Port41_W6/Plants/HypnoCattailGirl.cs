using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

public class HypnoCattailGirl : CattailGirl, ITouchSkillTarget
{
    private Zombie manualAimTarget;
    private bool isManualAiming;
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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 13, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot() { if (board == null) return null; int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); var _portGo = Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 13, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); return _portGo; }

    public virtual void DieEventMustExecute()
    {
        Lawnf.SetDroppedCard(transform.position, 0);
    }
    public virtual void OnClicked()
    {
        SetTargetByMouse();
        Shoot1();
    }
    public virtual void OnFixedUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        var nz = Lawnf.GetNearestZombie(transform.position, thePlantRow, 6f);
        if (nz != null) Recover(1);
    }
    public virtual void OnUpdate()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown - Time.deltaTime);
        if (thePlantHealth < thePlantMaxHealth && Lawnf.TravelAdvanced(40))
            Recover(1);
    }
    public virtual async void SetTargetByMouse()
    {
        var token = this.GetCancellationTokenOnDestroy();
        GameAPP.PlaySound(154, 0.5f, 1f);
        Vector2 center = manualAimTarget != null ? (Vector2)manualAimTarget.transform.position : (Vector2)transform.position;
        if (await UniTask.Delay(System.TimeSpan.FromSeconds(0.25f), cancellationToken: token).SuppressCancellationThrow()) return;
        float radius = Lawnf.TravelAdvanced(40) ? 2.5f : 1.5f;
        Collider2D[] cols = Physics2D.OverlapCircleAll(center, radius, zombieLayer);
        foreach (var col in cols)
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && Lawnf.InLandStatus(z.theStatus) && !z.isMindControlled)
                EffectManager.SetEffect(z, (int)EffectType.Love, 4f);
        }
    }
    public virtual void Shoot1() { { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 13, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } } }
    public virtual Bullet Shoot2()
    {
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 60);
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, transform.Find("Shoot"), new Vector3(0.4f, 0.45f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(origin.x, origin.y, thePlantRow, 228, 6, dmg);
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return go != null ? go.GetComponent<Bullet>() : null;
    }
    public virtual async void SpineShoot()
    {
        var token = this.GetCancellationTokenOnDestroy();
        AnimShoot();
        if (await UniTask.Delay(System.TimeSpan.FromSeconds(0.18f), cancellationToken: token).SuppressCancellationThrow()) return;
        if (this != null && this.IsPlantActive()) Shoot2();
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

    public virtual void OnTouchTap(Vector2 worldPos)
    {
        if (board == null || thePlantHealth <= 0) return;
        manualAimTarget = Lawnf.GetNearestZombie(worldPos, -1, 16f);
        OnClicked();
    }

    public virtual bool OnTouchLongPress(Vector2 worldPos)
    {
        if (board == null || thePlantHealth <= 0) return false;
        isManualAiming = true;
        manualAimTarget = Lawnf.GetNearestZombie(worldPos, -1, 16f);
        return true;
    }

    public virtual void OnTouchAimDrag(Vector2 worldPos)
    {
        if (!isManualAiming) return;
        manualAimTarget = Lawnf.GetNearestZombie(worldPos, -1, 16f);
    }

    public virtual void OnTouchAimRelease(Vector2 worldPos)
    {
        if (!isManualAiming) return;
        isManualAiming = false;
        manualAimTarget = Lawnf.GetNearestZombie(worldPos, -1, 16f);
        if (manualAimTarget != null && board != null)
        {
            var origin = transform.position + new Vector3(0.45f, 0.35f, 0f);
            int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300);
            var go = Port41BulletHelper.SpawnBullet(origin.x, origin.y, manualAimTarget.theZombieRow, 13, 0, dmg);
            if (go != null && go.TryGetComponent<Bullet>(out var b))
                b.theMovingWay = 20; // track target
        }
        else
        {
            SpineShoot();
        }
    }

    public virtual void OnTouchAimCancel()
    {
        isManualAiming = false;
    }

    protected override void PlantShootUpdate()
    {
        if (board == null || !this.IsPlantActive()) return;
        thePlantAttackCountDown -= Time.deltaTime;
        if (thePlantAttackCountDown > 0f || SearchZombie() == null) return;

        thePlantAttackCountDown = Mathf.Max(0.25f, thePlantAttackInterval);
        UnitVisualEffectBridge.GetOrAdd(gameObject).TryPlaySpineAttack();
        SpineShoot();
        EventManager.TriggerEvent(GameEvent.OnPlantShoot, this);
    }

    protected override bool Shootable() => base.Shootable() && Lawnf.GetNearestZombie(transform.position, thePlantRow, 18f) != null;
}

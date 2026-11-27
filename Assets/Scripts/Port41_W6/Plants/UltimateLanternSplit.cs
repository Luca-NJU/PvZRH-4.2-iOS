using System.Collections.Generic;
using UnityEngine;

public class UltimateLanternSplit : LanternPea
{
    public class DamageLine { public UltimateLanternSplit owner; public LineRenderer line; public DamageLine(UltimateLanternSplit o, LineRenderer l) { owner = o; line = l; } }

    private readonly Stack<DamageLine> _activeLines = new Stack<DamageLine>();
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
        EvolutionFogSystem.RegisterLightPlant(this, 1);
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
        if (_portAuraTimer > 0f) _portAuraTimer -= Time.deltaTime;
        if (_portAuraTimer <= 0f)
        {
            _portAuraTimer = 0.5f;
            EvolutionFogSystem.RegisterLightPlant(this, 1);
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot()
    {
        ActionOnZombie();
        return gameObject;
    }

    public override void ActionOnZombie()
    {
        var nz = Lawnf.GetNearestZombie(transform.position, thePlantRow, 12f);
        if (nz != null) ActionOnZombie(nz, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 90));
    }
    public virtual void CreateLineAndUpdateIt()
    {
        if (board == null) return;
        CreateLineObject(laserPrefab);
    }
    public virtual void DieEventMustExecute()
    {
        EvolutionFogSystem.UnregisterLightPlant(this);
        while (_activeLines.Count > 0)
        {
            var dl = _activeLines.Pop();
            if (dl != null && dl.line != null) Destroy(dl.line.gameObject);
        }
    }
    public virtual void OnClicked()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 0, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } }
        var a = anim; if (a != null) a.SetTrigger("shoot");
    }
    public virtual void OnFixedUpdate(float deltaTime)
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        if (_activeLines.Count > 0)
        {
            SimpleDamage();
            if (Lawnf.TravelAdvanced(0x2EEA)) Explode();
        }
    }
    public virtual void SetTargetByMouse()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 0, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } }
        var a = anim; if (a != null) a.SetTrigger("shoot");
    }
    public virtual void StartShoot()
    {
        { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 0, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } }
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

    protected virtual void ActionOnZombie(Zombie zombie, int damage)
    {
        if (zombie == null || zombie.theStatus == 1) return;
        zombie.AddfreezeLevel(15);
        zombie.TakeDamage(0, damage);
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(27, zombie.transform.position, zombie.theZombieRow);
        AoeDamage.MidBomb(zombie.transform.position, 2.2f, zombieLayer, zombie.theZombieRow, damage / 2, thePlantType);
        GameAPP.PlaySound(70, 0.5f, 1f);
    }

    private void CreateLineObject(LineRenderer prefab)
    {
        if (prefab == null) return;
        var lr = Instantiate(prefab, transform);
        _activeLines.Push(new DamageLine(this, lr));
    }

    private void SimpleDamage()
    {
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 60);
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z)) z.TakeDamage(0, dmg);
        }
    }

    private void Explode()
    {
        if (board == null) return;
        new BoardAction(board).CreateCherryExplode(transform.position, thePlantRow, damage: Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
    }
}

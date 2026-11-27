using System.Collections.Generic;
using UnityEngine;

public class Hamburger : Shooter
{
    public GameObject r1;
    public GameObject r2;
    public GameObject r3;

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
        if (targetZombie == null) targetZombie = FindNearestZombieInRange(14f, false)?.gameObject?.GetComponent<Zombie>();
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

    public override GameObject AnimShoot() { if (board == null) return null; int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); var _portGo = Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 0, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); return _portGo; }

    public virtual void AddStage()
    {
        var a = anim; if (a != null) a.SetTrigger("stage");
    }
    public virtual void AnimShoot2() { { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 0, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } } }
    public virtual void AnimShoot3() { { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 0, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } } }
    public virtual void AnimShoot4() { { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 0, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } } }
    public int GetMaxHealth(MixData.PlantType pt)
    {
        int id = (int)pt;
        if (id >= 0 && PlantData.plantData != null && id < PlantData.plantData.Length && PlantData.plantData[id].plantHealth > 0f)
            return Mathf.Max(300, Mathf.RoundToInt(PlantData.plantData[id].plantHealth));
        return thePlantMaxHealth;
    }
    public virtual void GetMaxHealth()
    {
        if (GameAPP.theGameStatus != 0) return;
        thePlantMaxHealth = GetMaxHealth((MixData.PlantType)thePlantType);
    }
    public virtual Bullet Shoot1()
    {
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, transform.Find("Shoot"), new Vector3(0.4f, 0.4f, 0f));
        int[] bTypes = { 0, 1, 2, 3, 4, 7 };
        int bType = bTypes[Random.Range(0, bTypes.Length)];
        var go = Port41BulletHelper.SpawnBullet(origin.x, origin.y, thePlantRow, bType, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return go != null ? go.GetComponent<Bullet>() : null;
    }
    public virtual void Shoot2() { { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 0, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } } }
    public virtual void SunBright()
    {
        if (GameAPP.theGameStatus != 0 || !gameObject.activeInHierarchy) return;
        StartCoroutine(SunBrightRoutine());
    }
    private System.Collections.IEnumerator SunBrightRoutine()
    {
        yield return new WaitForSeconds(1.0f);
        if (this != null && board != null) { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800); AoeDamage.MidBomb(transform.position, 2.5f, zombieLayer, thePlantRow, _portDmg, thePlantType); ParticleManager.Instance?.SetParticle(11, transform.position, Mathf.Clamp(thePlantRow, 0, 11)); GameAPP.PlaySound(40, 0.5f, 1f); } }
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

    public override void ProducerUpdate()
    {
        thePlantProduceCountDown -= Time.deltaTime;
        if (thePlantProduceCountDown <= 0f)
        {
            thePlantProduceCountDown = Mathf.Max(8f, thePlantProduceInterval) + Random.Range(-2f, 3f);
            ProduceSun();
        }
    }

    public virtual void ProduceSun()
    {
        GameAPP.PlaySound(Random.Range(3, 5), 0.3f, 1f);
        if (CreateItem.Instance != null)
            CreateItem.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position);
    }
}

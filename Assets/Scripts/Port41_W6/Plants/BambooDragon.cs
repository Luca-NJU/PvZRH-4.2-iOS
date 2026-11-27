using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;

public class BambooDragon : Shooter
{
    private FireLine fireLine;

    public GameObject fireLinePrefab;
    public GameObject flyingDragonPrefab;
    public SortingGroup particle;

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
        EvolutionSnowSystem.RegisterSnowImmunePlant(this);
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        if (board == null || board.zombieArray == null) return null;
        Zombie best = null;
        float bestDist = float.MaxValue;
        foreach (GameObject zGo in board.zombieArray)
        {
            if (zGo == null || !zGo.TryGetComponent<Zombie>(out var z)) continue;
            if (z.theStatus == 1 || z.isMindControlled) continue;
            if (!anyRow && z.theZombieRow != thePlantRow) continue;
            float dx = z.transform.position.x - transform.position.x;
            if (dx >= -1.2f && dx <= rangeX)
            {
                float d = Mathf.Abs(dx);
                if (d < bestDist) { bestDist = d; best = z; }
            }
        }
        return best;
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 200);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot()
    {
        var z = Lawnf.GetNearestZombie(transform.position, thePlantRow, 14f);
        if (z == null || board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        return Port41BulletHelper.SpawnBullet(transform.position.x + 0.4f, transform.position.y + 0.35f, thePlantRow, 2, 0, dmg);
    }

    public virtual void EndShooting()
    {
        if (fireLine != null) fireLine.Fade();
        if (anim != null) anim.SetBool("shoot", false);
        this.SetPlantStatus(PlantStatus.Default);
    }
    public virtual void StartShooting()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        if (fireLine == null && fireLinePrefab != null)
        {
            Transform muzzle = transform.Find("Shoot") ?? transform.Find("shoot") ?? transform;
            GameObject instance = Instantiate(fireLinePrefab, muzzle.position, Quaternion.identity, transform);
            if (!instance.TryGetComponent(out fireLine))
                Destroy(instance);
        }

        string particleLayer = $"particle{board.VisualRow(thePlantRow)}";
        if (fireLine != null)
        {
            fireLine.theFireRow = thePlantRow;
            fireLine.auto = false;
            if (fireLine.TryGetComponent<SortingGroup>(out var lineGroup))
            {
                lineGroup.sortingLayerName = particleLayer;
                lineGroup.sortAtRoot = true;
            }
            fireLine.InitFireLine();
        }
        if (particle != null) particle.sortingLayerName = particleLayer;
        if (anim != null) anim.SetBool("shoot", true);
        if (TryGetComponent<SortingGroup>(out var sg))
        {
            sg.sortingLayerName = $"plant{board.VisualRow(thePlantRow)}";
            sg.sortAtRoot = true;
        }
        SummonFlying();
    }
    public virtual void SummonFlying()
    {
        if (GameAPP.theGameStatus != 0) return;
        if (flyingDragonPrefab != null && board != null)
        {
            var go = Instantiate(flyingDragonPrefab, transform.position + new Vector3(0.5f, 0.8f, 0f), Quaternion.identity, board.transform);
            if (go != null && go.TryGetComponent<FlyingDragon>(out var fd))
            {
                fd.plant = this;
                fd.board = board;
            }
        }
    }

    protected void DoPortExplosion(float radius = 2.5f)
    {
        if (board != null && board.zombieArray != null)
        {
            int dmg = Mathf.Max(300, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 900));
            var list = new List<GameObject>(board.zombieArray);
            foreach (GameObject zGo in list)
            {
                if (zGo == null || !zGo.TryGetComponent<Zombie>(out var z)) continue;
                if (z.theStatus == 1 || z.isMindControlled) continue;
                if (Vector2.Distance(z.transform.position, transform.position) <= radius)
                {
                    z.TakeDamage(10, dmg);
                }
            }
        }
        GameAPP.PlaySound(40);
    }

    protected override GameObject SearchZombie()
    {
        var z = Lawnf.GetNearestZombie(transform.position, -1, 14f);
        return z != null ? z.gameObject : null;
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (!this.IsPlantActive() || board == null || GameAPP.theGameStatus != 0) return;
        if (Lawnf.TravelAdvanced(36) && attributeCountdown <= 0f)
        {
            attributeCountdown = 8f;
            GameAPP.PlaySound(61, 0.5f, 1f);
            new BoardAction(board).CreateCherryExplode(transform.position, thePlantRow, damage: Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

public class Paintingflower : TwinFlower
{
    public GameObject pen;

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
        if (thePlantProduceInterval <= 0f) thePlantProduceInterval = 18f;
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
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    protected override void ProduceSun()
    {
        base.ProduceSun();
    }

    public virtual void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        attributeCountdown = 8f;
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        foreach (var p in Lawnf.Get3x3Plants(thePlantColumn, thePlantRow))
        {
            if (p != null && p.thePlantHealth < p.thePlantMaxHealth) p.Recover(40);
        }
    }
    public virtual void OnClicked()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }
    public virtual void SetTargetByMouse()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }
    public void StartDrawPlant(Plant plant)
    {
        if (GameAPP.theGameStatus != (int)GameAPP.GameStatus.InGame || plant == null ||
            plant.board == null || UIModalInput.BlocksWorldInput) return;
        if (GameLevel.MaLiangModeInput.FindVisual(plant.gameObject) == null) return;

        var host = InGameUI.Instance;
        var drawing = host != null && host.isActiveAndEnabled
            ? host.PushPrefab(Resources.Load<GameObject>("ui/prefabs/MaLiangMenu")) as MaLiangMenu
            : UIResourcesLoader.Push<MaLiangMenu>(UIType.MaLiangMenu, out _);
        if (drawing == null) return;

        drawing.SetDrawingOnly(true);
        drawing.PauseBattle(plant.board);
        drawing.OnDrawingSubmitted += sprite =>
        {
            if (plant == null || plant.board == null)
            {
                GameLevel.MaLiangModeInput.ReleaseDrawing(sprite);
                return;
            }
            if (!plant.board.TryGetComponent<GameLevel.MaLiangModeInput>(out var session))
                session = plant.board.gameObject.AddComponent<GameLevel.MaLiangModeInput>();
            session.ReplaceDrawing(plant.gameObject, sprite);
        };
    }
    public virtual void StartDrawPlant()
    {
        if (GameAPP.theGameStatus != 0) return;
        StartDrawPlant(this);
    }
    public void TrackPlant(Plant plant)
    {
        if (GameAPP.theGameStatus != 0 || plant == null) return;
        transform.position = Vector3.Lerp(transform.position, plant.transform.position, Time.deltaTime * 5f);
    }
    public virtual void TrackPlant()
    {
        if (GameAPP.theGameStatus != 0) return;
        Plant best = null;
        float bestDist = float.MaxValue;
        foreach (var p in Lawnf.GetAllPlants(board))
        {
            if (p == null || p == this || p.thePlantHealth <= 0) continue;
            float d = (p.transform.position - transform.position).sqrMagnitude;
            if (p.thePlantRow == thePlantRow) d *= 0.25f;
            if (d < bestDist)
            {
                bestDist = d;
                best = p;
            }
        }
        if (best != null) TrackPlant(best);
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

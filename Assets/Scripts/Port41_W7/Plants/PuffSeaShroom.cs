using System.Collections.Generic;
using UnityEngine;

public class PuffSeaShroom : SmallPuff
{
    public List<Transform> shoots;
    public List<GameObject> head;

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
        this.SetAttributeCountdown(15f);
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive()) return;
        if (attributeCountdown <= 0f) AttributeEvent();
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
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot() => FirePuffVolley();

    private GameObject FirePuffVolley()
    {
        if (board == null || GameAPP.theGameStatus != 0 || CreateBullet.Instance == null
            || shoots == null || head == null) return null;

        GameObject first = null;
        int count = Mathf.Min(shoots.Count, head.Count);
        for (int i = 0; i < count; i++)
        {
            if (head[i] == null || !head[i].activeSelf || shoots[i] == null) continue;
            Vector3 origin = shoots[i].position;
            GameObject shot = CreateBullet.Instance.SetBullet(origin.x, origin.y, thePlantRow,
                (int)CreateBullet.BulletType.Puff, 3);
            if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
            {
                bullet.Damage = attackDamage;
                bullet.fromType = (MixData.PlantType)thePlantType;
                if (first == null) first = shot;
            }
        }
        GameAPP.PlaySound(57, 0.5f, 1f);
        return first;
    }

    public virtual void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        this.SetAttributeCountdown(15f);
        if (head != null && head.Count > 2 && head[2] != null && !head[2].activeSelf)
        {
            head[2].SetActive(true);
            return;
        }

        foreach (Plant plant in Lawnf.Get1x1Plants(thePlantColumn + 1, thePlantRow))
        {
            if (plant is SeaFume seaFume && seaFume != null && seaFume.board == board)
            {
                seaFume.Eat();
                return;
            }
        }
        Lawnf.SetDroppedCard(transform.position, MixData.PlantType.SeaShroom);
    }
    public new virtual void Shoot1() => FirePuffVolley();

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

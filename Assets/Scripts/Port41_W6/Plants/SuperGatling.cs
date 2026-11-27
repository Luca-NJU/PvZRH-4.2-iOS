using UnityEngine;

public class SuperGatling : SuperSnowGatling
{
    private static readonly int[] BurstProjectileTypes = { 0, 153, 15, 25 };

    protected override bool UsesNativeGatlingSequence => GetType() == typeof(SuperGatling);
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

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
    }

    public override GameObject AnimShoot()
    {
        if (UsesNativeGatlingSequence) return base.AnimShoot();
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform sTr = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 pos = sTr != null ? sTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(57, 0.5f, 1f);
        return go;
    }

    protected override int GetBulletType()
    {
        if (timer <= 0f) return 0;
        return BurstProjectileTypes[Random.Range(0, BurstProjectileTypes.Length)];
    }
}

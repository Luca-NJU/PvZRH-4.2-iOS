using UnityEngine;

public class SuperGatlingPumpkin : SuperGatling
{
    protected override void Awake()
    {
        base.Awake();
        isPumpkin = true;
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
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform sTr = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 pos = sTr != null ? sTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(57, 0.5f, 1f);
        return go;
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        ReplaceSprite();
    }

    protected virtual void ReplaceSprite()
    {
        if (transform.childCount < 3) return;
        int firstThreshold = thePlantMaxHealth / 3;
        int secondThreshold = (int)(2L * thePlantMaxHealth / 3);
        if (thePlantHealth == firstThreshold || thePlantHealth == secondThreshold) return;

        int activeStage = thePlantHealth > secondThreshold ? 0 : thePlantHealth > firstThreshold ? 1 : 2;
        for (int i = 0; i < 3; i++)
            transform.GetChild(i).gameObject.SetActive(i == activeStage);
    }
}

using UnityEngine;

public class NutFume : Shooter
{
    public Transform shoot;
    public Transform shoot2;

    protected override void Awake()
    {
        base.Awake();
        isNut = true;
    }

    public override GameObject AnimShoot()
    {
        Vector3 pos = Port41BulletHelper.GetShootOrigin(transform, shoot, new Vector3(0.4f, 0.4f, 0f));
        GameObject obj = Port41BulletHelper.SpawnBullet(pos.x + 0.1f, pos.y, thePlantRow, 171, 0, 80);
        GameAPP.PlaySound(58);
        return obj;
    }

    protected override void PlantShootUpdate()
    {
        if (!this.IsPlantActive() || board == null || GameAPP.theGameStatus != 0) return;
        thePlantAttackCountDown -= Time.deltaTime;
        if (thePlantAttackCountDown <= 0f && SearchZombie() != null)
        {
            thePlantAttackCountDown = thePlantAttackInterval > 0f ? thePlantAttackInterval : 1.4f;
            if (anim != null) anim.SetTrigger("shoot");
            else AnimShoot();
        }
    }

    protected virtual void ReplaceSprite()
    {
        float ratio = (float)thePlantHealth / Mathf.Max(1, thePlantMaxHealth);
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child == null) continue;
            if (child.name.Contains("1")) child.gameObject.SetActive(ratio <= 0.66f);
            else if (child.name.Contains("2")) child.gameObject.SetActive(ratio <= 0.33f);
        }
    }

    protected virtual Bullet Shoot1()
    {
        if (board == null || GameAPP.theGameStatus != 0) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform sTr = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 pos = sTr != null ? sTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 171, 171, dmg);
        if (go != null && go.TryGetComponent<Bullet>(out var b)) b.theMovingWay = 171;
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return go != null ? go.GetComponent<Bullet>() : null;
    }

    protected virtual bool Shootable()
    {
        if (this == null) return default;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        return base.enabled && Lawnf.GetNearestZombie(transform.position, thePlantRow, 14f) != null;
    }
}

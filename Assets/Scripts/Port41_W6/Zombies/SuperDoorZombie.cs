using System.Collections.Generic;
using UnityEngine;

public class SuperDoorZombie : DoorZombie
{
    private float attributeCountdown;

    protected override void Awake()
    {
        base.Awake();
        attributeCountdown = 0.5f;
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == (int)ZombieStatus.Dying || theSpeed == 0f
            || IsAwaitingVisibleEntrance || attributeCountdown <= 0f)
            return;

        attributeCountdown = Mathf.Max(0f, attributeCountdown - Time.deltaTime);
        if (attributeCountdown == 0f)
            AttributeEvent();
    }

    public virtual void AnimShoot()
    {
        if (theStatus == (int)ZombieStatus.Dying || beforeDying || isChangingRow)
            return;

        Transform muzzle = transform.Find("Shoot");
        if (muzzle == null)
            return;

        float offset = FacesRight ? 0.4f : -0.4f;
        FireDoorProjectile(muzzle.position + Vector3.right * offset, (int)CreateBullet.BulletType.IronPea, 80);
    }

    public virtual void AttributeEvent()
    {
        attributeCountdown = 1.5f;
        anim?.SetTrigger("shoot");
    }

    protected override void FirstArmorBroken()
    {
        if (theFirstArmor == null || !theFirstArmor.TryGetComponent<SpriteRenderer>(out var armorRenderer))
            return;

        if (theFirstArmorHealth < theFirstArmorMaxHealth * 2 / 3 && theFirstArmorBroken < 1)
        {
            theFirstArmorBroken = 1;
            armorRenderer.sprite = GameAPP.spritePrefab[3];
        }
        if (theFirstArmorHealth < theFirstArmorMaxHealth / 3 && theFirstArmorBroken < 2)
        {
            theFirstArmorBroken = 2;
            armorRenderer.sprite = GameAPP.spritePrefab[4];
        }
    }

    protected void SpawnBossReinforcement()
    {
        if (CreateZombie.Instance != null && Board.Instance != null)
        {
            int row = Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            int[] pool = new int[] { 0, 2, 4, 24, 35 };
            int zid = pool[Random.Range(0, pool.Length)];
            if (GameAPP.zombiePrefab[zid] != null) CreateZombie.Instance.SetZombie(9, row, zid, 7.5f, false);
        }
    }

    protected void TriggerBossCrush()
    {
        if (Board.Instance != null && Board.Instance.plantArray != null)
        {
            int row = Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            var plist = new List<GameObject>(Board.Instance.plantArray);
            foreach (var pGo in plist)
            {
                if (pGo != null && pGo.TryGetComponent<Plant>(out var p) && p.thePlantRow == row && p.thePlantColumn >= 6)
                    p.TakeDamage(500);
            }
        }
        GameAPP.PlaySound(74);
    }

    protected override void FirstArmorFall()
    {
        DropArmorParticle("LoseBucket", collideWithGround: true);
    }
}

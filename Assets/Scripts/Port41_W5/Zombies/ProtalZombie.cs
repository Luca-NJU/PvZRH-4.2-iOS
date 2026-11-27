using System.Collections.Generic;
using UnityEngine;

public class ProtalZombie : DoorZombie
{
    private static readonly int[] ReinforcementTypes = { 0, 2, 4, 8 };
    private int shootCount;
    private float attributeCountdown;

    protected override void Awake()
    {
        base.Awake();
        attributeCountdown = Random.Range(0.5f, 1.5f);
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
        Transform muzzle = shoot != null ? shoot : transform.Find("Shoot");
        if (!beforeDying && theStatus != (int)ZombieStatus.Dying && muzzle != null)
            FireDoorProjectile(muzzle.position, 114, 20);
    }

    public virtual void AttributeEvent()
    {
        Transform muzzle = shoot != null ? shoot : transform.Find("Shoot");
        if (theSecondArmor != null && ++shootCount == 4 && theSpeed != 0f)
        {
            shootCount = 0;
            if (muzzle != null && CreateZombie.Instance != null)
            {
                int type = ReinforcementTypes[Random.Range(0, ReinforcementTypes.Length)];
                CreateZombie.Instance.SpawnCombatZombie(theZombieRow, type, muzzle.position.x, isMindControlled);
                CreateParticle.SetParticle(11, muzzle.position, theZombieRow);
            }
        }
        attributeCountdown = 1.5f;
        anim?.SetTrigger("shoot");
    }

    public virtual GameObject DropArmor()
    {
        if (isMindControlled || board == null || shadow == null)
            return null;

        GameObject heart = Resources.Load<GameObject>("Items/PortalHeart");
        return heart != null ? Instantiate(heart, shadow.transform.position + Vector3.up, Quaternion.identity, board.transform) : null;
    }

    public virtual void LoseHeadEvent()
    {
        DropArmor();
    }

    protected override void BodyTakeDamage(int theDamage)
    {
        bool wasDying = theStatus == (int)ZombieStatus.Dying;
        base.BodyTakeDamage(theDamage);
        if (!wasDying && theStatus == (int)ZombieStatus.Dying)
            LoseHeadEvent();
    }

    protected override void SecondArmorBroken()
    {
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
}

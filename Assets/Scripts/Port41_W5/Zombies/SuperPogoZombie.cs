using System.Collections.Generic;
using UnityEngine;

public class SuperPogoZombie : PogoZombie
{
    private float waitTime;
    private bool jumped;
    private float jumpX;
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        if (!jumped && !isMindControlled && transform.position.x - jumpX <= 1.5f)
        {
            waitTime += Time.deltaTime;
            if (waitTime >= 5.0f && theStatus == 0)
            {
                jumped = true;
                theStatus = 19;
                if (TryGetComponent<Rigidbody2D>(out var rb)) rb.velocity = new Vector2(-4.25f, 6.0f);
                if (anim != null) anim.SetTrigger("jump");
            }
        }
        else if (jumped && theStatus == 0)
        {
            theStatus = 14;
        }
    }

    public virtual void BigJump()
    {
        if (GameAPP.theGameStatus != 0) return;
        if (theStatus != 1) theStatus = 20;
        if (shadow != null && shadow.TryGetComponent<Renderer>(out var sr)) sr.enabled = false;
    }
    protected virtual void FirstArmorBroken()
    {
        if (theFirstArmor != null && Lawnf.ValueBetween(theFirstArmorHealth, 0f, Mathf.Max(1f, theFirstArmorMaxHealth) * 0.5f))
            Lawnf.ChangeSprite(theFirstArmorHealth, Mathf.Max(1, theFirstArmorMaxHealth), theFirstArmor);
    }
    public override void PositionUpdate()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        base.PositionUpdate();
        if (GameAPP.theGameStatus == 0 && theStatus != 1 && theStatus != 20)
            AdjustPosition();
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

    protected override void Start()
    {
        base.Start();
        if (Lawnf.TravelDebuff(8)) theOriginSpeed *= 1.25f;
    }

    public new void LoseJumper()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        theOriginSpeed = 1f;
        AdjustPosition();
    }
}

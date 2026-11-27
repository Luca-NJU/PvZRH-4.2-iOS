using UnityEngine;

public class Shooter : Plant
{
    public int onShootTimes;
    protected float fastShootTimer;
    public bool fastShoot;

	public float dreamTime = 0.1f;

    private bool nextBaseShotAnnounced;

    private bool CanWork => board != null && GameAPP.theGameStatus == 0 && thePlantSpeed > 0f
        && this.IsPlantActive() && (anim == null || anim.speed != 0f);

    protected override void Update()
    {
        if (CanWork && (!board.isScaredyDream || thePlantType == 9))
        {
            // Preserve Odyssey's attack acceleration alongside the normal shooting timer.
            thePlantAttackCountDown -= Time.deltaTime * (EvolutionModeDirector.OdysseyAttackMultiplier - 1f);
            PlantShootUpdate();
        }
        base.Update();
    }

    protected override bool Shootable()
    {
        return SearchZombie() != null || (board.isScaredyDream && thePlantType == 9);
    }

    protected override void PlantShootUpdate()
    {
        thePlantAttackCountDown -= Time.deltaTime;
        if (thePlantAttackCountDown >= 0f) return;

        thePlantAttackCountDown = thePlantAttackInterval + Random.Range(-0.1f, 0.1f);
        if (!Shootable()) return;

        nextBaseShotAnnounced = true;
        OnShoot();
        if (UnitVisualEffectBridge.GetOrAdd(gameObject).TryPlaySpineAttack())
            AnimShoot();
        else
            anim?.SetTrigger("shoot");
    }

    public virtual GameObject AnimShoot()
    {
        return Shoot1()?.gameObject;
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (!CanWork) return;

        if (fastShoot)
        {
            fastShootTimer = Mathf.Max(0f, fastShootTimer - Time.fixedDeltaTime);
            if (fastShootTimer == 0f)
            {
                fastShoot = false;
                OnShoot();
            }
            bool scheduledShot = nextBaseShotAnnounced;
            nextBaseShotAnnounced = true;
            try
            {
                AnimShoot();
            }
            finally
            {
                nextBaseShotAnnounced = scheduledShot;
            }
        }

        dreamTime = Mathf.Max(0f, dreamTime - Time.fixedDeltaTime);
    }

    private void OnShoot()
    {
        if (fastShoot) return;
        onShootTimes++;
        int threshold = this is Thrower ? 25 : 50;
        if (onShootTimes > threshold
            && ((AdvantureData.Instance?.CheckTalent(TalentType.爽快射击) ?? false)
                || Lawnf.TravelAdvanced(AdvBuff.爽快射击)))
        {
            fastShootTimer = 1f;
            fastShoot = true;
            onShootTimes = 0;
        }
        EventManager.TriggerEvent(GameEvent.OnPlantShoot, this);
    }

    protected virtual Bullet Shoot1()
    {
        if (!nextBaseShotAnnounced) OnShoot();
        nextBaseShotAnnounced = false;
        if (board == null || CreateBullet.Instance == null) return null;
        Transform tr = transform.Find("Shoot") ?? transform;
        Vector3 pos = tr.position;
        GameObject go = CreateBullet.Instance.SetBullet(pos.x + 0.1f, pos.y, thePlantRow, 0, 0);
        if (go == null) return null;
        Bullet b = go.GetComponent<Bullet>();
        if (b != null) b.Damage = Mathf.Max(20, attackDamage);
        GameAPP.PlaySound(Random.Range(3, 5));
        return b;
    }

    protected virtual Bullet Shoot2()
    {
        return Shoot1();
    }
}

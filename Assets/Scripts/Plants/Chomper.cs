using UnityEngine;

public class Chomper : Plant
{
    protected GameObject zombie;
    protected Vector2 pos = new Vector2(-20f, 0f);
    protected float minX = float.PositiveInfinity;

    [SerializeField]
    public float swallowMaxCountDown = 40f;

    protected bool canToChew;
    protected Vector2 range = new Vector2(1.5f, 1.5f);
    protected Collider2D[] colliders;

    private int digestionLevel;

    protected virtual float ChompRange { get; set; } = 2f;
    protected virtual bool UsesDigestion => true;

    protected override void Start()
    {
        base.Start();
        if (AdvantureData.GetResult((int)AdvantureLevel.Day6, 1))
            this.AddAttributeSpeed(0.5f);
        if (AdvantureData.GetResult((int)AdvantureLevel.Day6, 2))
            ChompRange += 2f;
        if (board != null && board.boardTag.isFruitNinjia2)
            ChompRange += 2f;
    }

    protected virtual void SetAttackRange()
    {
        Vector3 origin = shadow != null ? shadow.transform.position : transform.position;
        pos = new Vector2(origin.x + ChompRange * 0.5f, origin.y + 1f);
        range = new Vector2(ChompRange, 2f);
    }

    protected override void Update()
    {
        float previousCountdown = attributeCountdown;
        base.Update();

        if (!UsesDigestion || GameAPP.theGameStatus != 0 || !this.IsPlantActive())
            return;

        int level = this.GetLevel();
        if (level > 0 && level != digestionLevel)
        {
            digestionLevel = level;
            swallowMaxCountDown = Mathf.Max(5f, (4 - level) * 10f);
        }

        if (previousCountdown <= 0f) return;

        attributeCountdown = Mathf.Max(0f, attributeCountdown - Time.deltaTime * (this.GetAttributeSpeed() - 1f));
        if (attributeCountdown == 0f)
        {
            Swallow();
            AdvantureMission.TryAddCount(AdvantureLevel.Day6);
        }
    }

    protected virtual void Swallow()
    {
        anim?.SetTrigger("swallow");
        anim?.SetBool("chew", false);
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive()
            || anim == null || anim.speed == 0f || !anim.GetCurrentAnimatorStateInfo(0).IsName("idle")
            || zombie != null || (UsesDigestion && attributeCountdown > 0f))
            return;

        ChomperSearchZombie();
    }

    public virtual void ChomperSearchZombie(Collider2D collision = null)
    {
        if (board == null || anim == null || zombie != null) return;

        if (board.zombieArray != null)
        {
            foreach (GameObject item in board.zombieArray)
            {
                if (item != null && item.TryGetComponent<Zombie>(out var target)
                    && target.theAttackTarget == gameObject && CanBiteTarget(target))
                {
                    BeginBite(target);
                    return;
                }
            }
        }

        SetAttackRange();
        colliders = Physics2D.OverlapBoxAll(pos, range, 0f, zombieLayer != 0 ? zombieLayer : ~0);
        minX = float.PositiveInfinity;
        Zombie selected = null;
        foreach (Collider2D hit in colliders)
        {
            if (hit == null || !hit.TryGetComponent<Zombie>(out var target)
                || target.theZombieRow != thePlantRow || !CanBiteTarget(target))
                continue;

            float x = target.shadow != null ? target.shadow.transform.position.x : target.transform.position.x;
            if (x >= minX) continue;
            minX = x;
            selected = target;
        }
        if (selected != null)
            BeginBite(selected);
    }

    protected virtual bool CanBiteTarget(Zombie target)
    {
        if (target == null || target.isMindControlled || target.beforeDying || target.IsAwaitingVisibleEntrance
            || target.HasBuff(EffectType.ZombieCurse))
            return false;

        switch ((ZombieStatus)target.theStatus)
        {
            case ZombieStatus.Dying:
            case ZombieStatus.Snokle_inWater:
            case ZombieStatus.Flying:
            case ZombieStatus.Miner_digging:
            case ZombieStatus.Imp_fly:
            case ZombieStatus.Polo_bigJump:
            case ZombieStatus.Boss:
            case ZombieStatus.Bungi_wating:
            case ZombieStatus.Bungi_down:
            case ZombieStatus.Bungi_up:
            case ZombieStatus.Bungi_awake:
                return false;
            default:
                return true;
        }
    }

    protected void BeginBite(Zombie target)
    {
        zombie = target.gameObject;
        anim.SetTrigger("bite");
    }

    public virtual void BiteEvent()
    {
        if (zombie != null && zombie.TryGetComponent<Zombie>(out var target)
            && !target.isMindControlled && !target.beforeDying)
        {
            if (TypeMgr.IsGargantuar(target.theZombieType))
                target.TakeSourcedDamage(DamageType.Shieldless, this.ScaleMaLiangDamage(40),
                    (MixData.PlantType)thePlantType);
            else if (target.theStatus < (int)ZombieStatus.Dying || target.theStatus > (int)ZombieStatus.Pol_jump)
            {
                ChompTarget(target);
                return;
            }
        }
        ChompBack();
    }

    protected virtual void ChompTarget(Zombie target)
    {
        float multiplier = this.GetMaLiangDamageMultiplier();
        if (multiplier >= 1f)
            target.Die(2);
        else
            target.TakeSourcedDamage(DamageType.Explode, Mathf.RoundToInt(target.theMaxHealth * multiplier),
                (MixData.PlantType)thePlantType);
        StartChewing();
        GameAPP.PlaySound(49);
    }

    protected void StartChewing()
    {
        attributeCountdown = swallowMaxCountDown;
        canToChew = true;
        zombie = null;
    }

    private void ChompBack()
    {
        zombie = null;
        anim?.SetTrigger("back");
        GameAPP.PlaySound(49);
    }

    protected void ResetCount()
    {
        attributeCountdown = 0f;
    }

    public void ToChew()
    {
        if (canToChew)
            anim?.Play("chew");
        canToChew = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(pos, range);
    }
}

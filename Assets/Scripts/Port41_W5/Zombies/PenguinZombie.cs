using System.Collections.Generic;
using UnityEngine;

public class PenguinZombie : Zombie
{
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        ZombieUpdate();
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        OnFixedUpdate();
    }

    public virtual void AnimCrash()
    {
        if (board == null || theStatus == (int)ZombieStatus.Dying || GameAPP.theGameStatus != 0) return;

        var hit = new HashSet<Component>();
        int layers = isMindControlled ? LayerMask.GetMask("Zombie") : LayerMask.GetMask("Plant", "MindControlledZombie");
        foreach (Collider2D collider in Physics2D.OverlapCircleAll(Position, 2f, layers))
        {
            if (BulletHitFilter.TryResolveZombie(collider, out var zombie))
            {
                if (zombie != this && zombie.board == board && zombie.theZombieRow == theZombieRow &&
                    zombie.isMindControlled != isMindControlled && zombie.theHealth > 0f &&
                    zombie.theStatus != (int)ZombieStatus.Dying && !TypeMgr.IsAirborneZombie(zombie) && hit.Add(zombie))
                    zombie.TakeDamage((int)DamageType.Squash, theAttackDamage);
            }
            else if (!isMindControlled)
            {
                var plant = collider.GetComponentInParent<Plant>();
                if (plant == null || plant.board != board || plant.thePlantRow != theZombieRow ||
                    plant.thePlantHealth <= 0 || plant.isFly || !hit.Add(plant))
                    continue;
                plant.TakeDamage(theAttackDamage);
                plant.FlashOnce();
            }
        }

        GameAPP.PlaySound(74, 0.5f, 1f);
        ScreenShake.TriggerShake();
    }

    public override void Buttered(float time = 4f, bool sprite = true)
    {
        if (theStatus != (int)ZombieStatus.Raised) base.Buttered(time, sprite);
    }

    public virtual void CanAttack()
    {
        if (theStatus == (int)ZombieStatus.Raised) anim?.SetBool("isAttacking", false);
    }

    public override bool CanAttack(IDamageable target) =>
        theStatus != (int)ZombieStatus.Raised && base.CanAttack(target);

    public virtual void OnFixedUpdate()
    {
        if (GameAPP.theGameStatus != 0 || board == null || theStatus != (int)ZombieStatus.Default ||
            (!IsOnIce() && !HasSnowstorm()))
            return;

        theAttackTarget = null;
        isAttacking = false;
        anim?.SetBool("isAttacking", false);
        anim?.Play("skating");
        ChangeStatus((int)ZombieStatus.Raised);
    }

    protected virtual void ZombieUpdate()
    {
        if (GameAPP.theGameStatus != 0 || theStatus != (int)ZombieStatus.Raised || IsOnIce() || HasSnowstorm())
            return;

        anim?.Play("walk");
        ParticleManager.Instance?.SetParticle(11, Position + Vector2.up * 0.6f, theZombieRow);
        ChangeStatus((int)ZombieStatus.Default);
    }

    private bool IsOnIce() =>
        board != null && board.iceRoadX != null && board.iceRoadFadeTime != null &&
        theZombieRow >= 0 && theZombieRow < board.iceRoadX.Length && theZombieRow < board.iceRoadFadeTime.Length &&
        board.iceRoadFadeTime[theZombieRow] > 0f && Position.x > board.iceRoadX[theZombieRow];

    private bool HasSnowstorm()
    {
        var snow = SnowMap.Instance;
        return snow != null && snow.Board == board &&
            (snow.bigSnow || (this is SuperPenguinZombie && board == Board.Instance));
    }

    protected override void OnTriggerStay2D(Collider2D collision)
    {
        if (theStatus != (int)ZombieStatus.Raised)
        {
            base.OnTriggerStay2D(collision);
            return;
        }
        if (GameAPP.theGameStatus != 0 || isMindControlled || collision == null) return;

        var plant = collision.GetComponentInParent<Plant>();
        if (plant == null || plant.board != board || plant.thePlantRow != theZombieRow ||
            plant.thePlantHealth <= 0 || plant.isFly || plant.isShort)
            return;

        plant.Crashed(this);
        RealKnockBack(-1f);
    }

    protected override void BodyTakeDamage(int damage)
    {
        theHealth -= damage;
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

    protected override void DieEvent()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        GameAPP.PlaySound(43, 0.5f, 1f);
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, theZombieRow);
    }
}

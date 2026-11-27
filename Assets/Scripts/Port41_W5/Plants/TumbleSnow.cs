using System.Collections.Generic;
using UnityEngine;

public class TumbleSnow : Plant
{
    public List<Zombie> zombies = new List<Zombie>();

    private bool rolling;
    private Transform strikeOrigin;

    protected override void Awake()
    {
        if (transform.Find("Shadow") == null)
        {
            var shadowObject = new GameObject("Shadow");
            shadowObject.transform.SetParent(transform, false);
        }
        base.Awake();
        strikeOrigin = transform.Find("body");
        attributeCountdown = 1f;
    }

    protected override void Start()
    {
        base.Start();
        foreach (Plant plant in Lawnf.Get1x1Plants(thePlantColumn, thePlantRow))
        {
            if (plant != null && plant.thePlantType == (int)MixData.PlantType.PineFurnace)
                plant.attributeCountdown = 0.01f;
        }
    }

    protected override void Update()
    {
        base.Update();
        if (rolling || attributeCountdown > 0f || !CanFight()) return;

        rolling = true;
        anim?.CrossFade("walk", 0.1f);
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (!rolling || !CanFight()) return;

        UpdateTarget();
        anim?.SetBool("isAttacking", targetZombie != null);
        float x = transform.position.x;
        var layout = board.SceneLayout;
        int lastColumn = (layout?.Columns ?? board.boxType.GetLength(0)) - 1;
        float leftBoundary = layout?.WorldX(-1) ?? Lawnf.GetBoxXFromColumn(-1);
        float rightBoundary = (layout?.WorldX(lastColumn) ?? Lawnf.GetBoxXFromColumn(lastColumn)) + 2.35f;
        if (x < leftBoundary || x > rightBoundary)
        {
            Die();
            return;
        }
        thePlantColumn = Lawnf.GetColumnFromX(x);

        if (targetZombie == null) TrySearchZombie();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Zombie>(out var zombie))
            zombies.Add(zombie);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Zombie>(out var zombie))
            zombies.Remove(zombie);
    }

    private bool CanFight()
    {
        return board != null && GameAPP.theGameStatus == 0 && this.IsPlantActive();
    }

    private bool CanStrike(Zombie zombie)
    {
        return Lawnf.InLandStatus(zombie) && zombie.theZombieRow == thePlantRow;
    }

    private void UpdateTarget()
    {
        targetZombie = null;
        zombies.RemoveAll(zombie => zombie == null);
        float bestDistance = float.MaxValue;
        foreach (Zombie zombie in zombies)
        {
            if (!CanStrike(zombie)) continue;

            float distance = Mathf.Abs(zombie.transform.position.x - transform.position.x);
            if (distance >= bestDistance) continue;
            targetZombie = zombie;
            bestDistance = distance;
        }
    }

    public virtual void TrySearchZombie()
    {
        if (!CanFight()) return;

        bool facingLeft = HasZombieInDirection(Vector2.left);
        bool found = facingLeft || HasZombieInDirection(Vector2.right);
        transform.rotation = facingLeft ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity;
        anim?.SetFloat("rollSpeed", found ? 1f : 0.2f);
    }

    private bool HasZombieInDirection(Vector2 direction)
    {
        // PC searches a 10 by 3 box starting at the plant in each direction.
        Vector2 center = StrikePosition + direction * 5f;
        foreach (Collider2D hit in Physics2D.OverlapBoxAll(center, new Vector2(10f, 3f), 0f, zombieLayer))
        {
            if (hit.TryGetComponent<Zombie>(out var zombie) && CanStrike(zombie))
                return true;
        }
        return false;
    }

    public virtual void AnimAttack()
    {
        AttackZombie();
    }

    public virtual void AttackZombie()
    {
        if (!CanFight() || !CanStrike(targetZombie)) return;
        AttackZombie(targetZombie);
    }

    protected virtual void AttackZombie(Zombie zombie)
    {
        zombie.TakeSourcedDamage(DamageType.NormalAll, attackDamage, (MixData.PlantType)thePlantType);
        PlayStrikeEffects(ParticleType.SnowPeaSplat);
    }

    protected void PlayStrikeEffects(ParticleType particleType)
    {
        ParticleManager.Instance?.SetParticle(particleType, StrikePosition, thePlantRow);
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
    }

    protected Vector2 StrikePosition => strikeOrigin != null ? strikeOrigin.position : transform.position;
}

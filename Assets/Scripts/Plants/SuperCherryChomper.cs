using System.Collections.Generic;
using UnityEngine;

public class SuperCherryChomper : SuperChomper
{
    private int swallowedCount;
    private float healthDecayTimer;

    protected override bool UsesHealthTargetSelection => true;

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0) return;

        healthDecayTimer -= Time.deltaTime;
        if (healthDecayTimer >= 0f) return;

        healthDecayTimer = 1f;
        if (thePlantHealth > thePlantMaxHealth)
        {
            thePlantHealth = Mathf.Max(thePlantMaxHealth, thePlantHealth - (int)(thePlantMaxHealth * 0.1f));
            ReplaceSprite();
        }
    }

    public override void BiteEvent()
    {
        if (zombie != null && zombie.TryGetComponent<Zombie>(out var target) && !target.isMindControlled)
            Bite(zombie);

        SetAttackRange();
        var hitTargets = new HashSet<Zombie>();
        foreach (Collider2D hit in Physics2D.OverlapBoxAll(pos, range, 0f, zombieLayer != 0 ? zombieLayer : ~0))
        {
            if (hit == null || hit.gameObject == zombie || !hit.TryGetComponent<Zombie>(out var nearby)
                || nearby.theZombieRow != thePlantRow || !CanBiteTarget(nearby) || !hitTargets.Add(nearby))
                continue;
            Bite(hit.gameObject);
        }

        zombie = null;
        GameAPP.PlaySound(49);
    }

    public override void AnimShoot()
    {
        if (board == null || CreateBullet.Instance == null) return;

        Vector3 position = (transform.Find("Shoot") ?? transform).position;
        GameObject shot = CreateBullet.Instance.SetBullet(position.x, position.y, thePlantRow,
            (int)CreateBullet.BulletType.SuperCherry, 0);
        if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
        {
            bullet.Damage = (int)((long)attackDamage * 3 / 10);
            bullet.fromType = (MixData.PlantType)thePlantType;
        }
        GameAPP.PlaySound(Random.Range(3, 5));
    }

    protected override void Bite(GameObject targetObject)
    {
        Zombie target = targetObject.GetComponent<Zombie>();
        var source = (MixData.PlantType)thePlantType;
        if (attributeCountdown <= 0f)
        {
            if (TypeMgr.IsBossZombie(target.theZombieType))
                target.TakeDamage((int)DamageType.MaxDamage, 1000000);
            else
                target.Die(2);

            attributeCountdown = Lawnf.TravelUltimate(1) ? 15f : 40f;
            swallowedCount = Mathf.Min(485, swallowedCount + 1);
            Recover((int)System.Math.Min(int.MaxValue, (long)thePlantMaxHealth * 4));
        }
        else
        {
            int damage = attackDamage;
            float biteBonus = (3f + swallowedCount * 0.2f)
                * ((long)target.theMaxHealth + target.theFirstArmorMaxHealth) * 0.01f;
            if (board != null && board.boardTag.isTravel)
            {
                float travelDamage = damage + damage * 0.001f * biteBonus;
                target.TakeSourcedDamage(DamageType.NormalAll, (int)travelDamage, source);
                Recover((int)travelDamage);
            }
            else
            {
                target.TakeSourcedDamage(DamageType.NormalAll, damage, source);
                Recover(damage);
                if (TravelRogueManager.IsLevel)
                    target.TakeSourcedDamage(DamageType.NormalAll, (int)(damage * (1f + swallowedCount * 0.05f)), source);
                else
                    target.TakeDamage((int)DamageType.NormalAll, (int)biteBonus);
            }
        }
        GameAPP.PlaySound(49);
    }

    public override void Recover(int health)
    {
        RecoverWithCap(health, System.Math.Min(1000000000L, (long)thePlantMaxHealth * 4));
    }
}

using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

public class UltimateGloom : IceGloom
{
    private const float RingRadius = 1.5f;
    private const float SporeRadius = 1f;
    private const int RingPoints = 8;
    private bool deathBlastStarted;

    protected override void AttackZombie()
    {
        if (center == null)
        {
            return;
        }
        bool hitAny = false;
        colliders = Physics2D.OverlapCircleAll(center.transform.position, 3.2f, zombieLayer);
        foreach (Collider2D c in colliders)
        {
            if (c != null && c.TryGetComponent<Zombie>(out var z) && Mathf.Abs(z.theZombieRow - thePlantRow) <= 1 && SearchUniqueZombie(z))
            {
                hitAny = true;
                zombieList.Add(z);
            }
        }
        int damage = attackDamage;
        for (int i = zombieList.Count - 1; i >= 0; i--)
        {
            Zombie z = zombieList[i];
            if (z != null)
            {
                z.TakeSourcedDamage(DamageType.IceAll, damage, (MixData.PlantType)thePlantType);
                z.AddfreezeLevel(5);
            }
        }
        zombieList.Clear();
        if (hitAny)
        {
            GameAPP.PlaySound(Random.Range(0, 3));
        }
    }

    public override void StarUp() => OnStarUp();

    public void OnStarUp()
    {
        if (starUp) return;
        base.StarUp();
        anim?.SetBool("starUp", true);
        AddSpeed(0.5f);
    }

    public virtual async void StarShoot(Vector2 center, int depth, bool spread = true)
    {
        if (board == null || depth < 0) return;

        var targets = new HashSet<Zombie>();
        foreach (var hit in Physics2D.OverlapCircleAll(center, depth > 0 ? RingRadius : SporeRadius, zombieLayer))
        {
            if (!TryFindTarget(hit, targets, out var target)) continue;

            target.TakeSourcedDamage(DamageType.IceAll, attackDamage * 2, (MixData.PlantType)thePlantType);
            target.AddfreezeLevel(5);
            if (spread && depth > 0)
                StarShoot(hit.bounds.center, 1, false);
        }

        if (targets.Count != 0) GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        if (depth == 0) return;

        ParticleManager.Instance?.SetParticle((int)ParticleType.SuperGloom, center);
        GameAPP.PlaySound(57, 0.5f, 1f);
        if (await UniTask.Delay(500, cancellationToken: this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow())
            return;

        foreach (var point in Lawnf.GetCirclePoints(center, RingRadius, RingPoints))
            StarShoot(point, depth - 1, spread);
    }

    public new virtual Bullet Shoot1()
    {
        if (board == null || center == null) return null;

        Vector2 origin = center.transform.position;
        if (starUp)
        {
            StarShoot(origin, 2);
        }
        else
        {
            ParticleManager.Instance?.SetParticle((int)ParticleType.SuperGloom, origin, thePlantRow);
            Vector2[] points = Lawnf.GetCirclePoints(origin, RingRadius, RingPoints)
                .ConvertAll(point => (Vector2)point).ToArray();
            AttackZombie();
            AttackZombie2(points, SporeRadius);
        }
        return null;
    }

    public virtual void CheckDie()
    {
        if (thePlantHealth <= 0) Die();
    }

    public void AttributeEvent()
    {
        Recover(Mathf.Max(20, thePlantMaxHealth / 20));
    }

    public override void Die(int reason = 0)
    {
        if (reason != (int)DieReason.ByMix && reason != (int)DieReason.Hid)
            DieEvent();
        base.Die(reason);
    }

    public void DieEvent()
    {
        if (board == null || deathBlastStarted) return;
        deathBlastStarted = true;

        if (Lawnf.TravelUltimate(10))
            board.boardAction.SetDoom(thePlantColumn, thePlantRow, false, iceDoom: true, damage: 1000000,
                effect: 3, fromType: thePlantType);

        int damage = Lawnf.TravelAdvanced(12005) ? 1000000 : 1800;
        board.boardAction.SetDoom(thePlantColumn, thePlantRow, false, iceDoom: true, damage: damage, fromType: thePlantType);
    }

    public void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }

    public override GameObject AnimShoot()
    {
        Shoot1();
        return gameObject;
    }

    public virtual async void AttackZombie2(Vector2[] vectors, float range)
    {
        if (vectors == null || board == null) return;
        if (await UniTask.Delay(500, cancellationToken: this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow())
            return;
        if (board == null) return;

        GameAPP.PlaySound(57, 0.5f, 1f);
        var targets = new HashSet<Zombie>();
        foreach (var point in vectors)
        {
            targets.Clear();
            foreach (var hit in Physics2D.OverlapCircleAll(point, range, zombieLayer))
            {
                if (!TryFindTarget(hit, targets, out var target)) continue;

                target.TakeSourcedDamage(DamageType.IceAll, attackDamage, (MixData.PlantType)thePlantType);
                target.AddfreezeLevel(5);
            }
        }
    }

    private bool TryFindTarget(Collider2D hit, HashSet<Zombie> targets, out Zombie target)
    {
        target = null;
        return hit != null && hit.TryGetComponent(out target) && target.board == board &&
            SearchUniqueZombie(target) && Squash.IsThrowLandStatus(target) && targets.Add(target);
    }
}

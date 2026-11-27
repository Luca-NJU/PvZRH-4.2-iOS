using System.Collections.Generic;
using UnityEngine;

public class Bullet_winterMelon_ultimate : Bullet_cabbage
{
    public bool existBlackHole;
    public GameObject holePrefab;

    public override void InitData()
    {
        base.InitData();
        transform.localScale = Vector3.one * 0.9f;
    }

    public override void HitLand()
    {
        if (IsDestructionRequested) return;
        SpawnBlackHole(theBulletRow, transform.position);
        FinishImpact(theBulletRow);
    }

    protected override void HitZombie(GameObject zombie)
    {
        if (IsDestructionRequested) return;
        if (zombie == null || !zombie.TryGetComponent<Zombie>(out var direct))
        {
            HitLand();
            return;
        }

        int row = direct.theZombieRow;
        bool concentrated = Lawnf.TravelUltimate(41);
        int damage = concentrated ? theBulletDamage * 6 : theBulletDamage;
        float radius = concentrated ? 0.75f : 1.5f;
        Vector3 feet = direct.shadow != null ? direct.shadow.transform.position : direct.transform.position;
        float ground = Mouse.Instance?.GetLandY(feet.x, row) ?? feet.y;
        SpawnBlackHole(row, new Vector3(feet.x, ground + 0.35f, feet.z));

        ApplyImpact(direct, damage, true);
        var hit = new HashSet<Zombie> { direct };
        foreach (var collider in Physics2D.OverlapCircleAll(transform.position, radius, zombieLayer))
        {
            if (!BulletHitFilter.TryResolveZombie(collider, out var target)
                || Mathf.Abs(target.theZombieRow - row) > 1 || !Lawnf.ThrowLandStatus(target.theStatus)
                || !BulletHitFilter.CanHitZombie(this, target, sameLane: false) || !hit.Add(target)) continue;
            ApplyImpact(target, damage, false);
        }

        if (parentPlant != null && parentPlant.TryGetComponent<UltimateWinterMelon>(out var source))
        {
            source.AddAttributeCount(1);
            source.UpdateStage();
        }
        FinishImpact(theBulletRow);
    }

    private void ApplyImpact(Zombie target, int damage, bool directHit)
    {
        target.SetCold(10f);
        target.AddfreezeLevel(20);
        if (directHit && target.HasBuff(EffectType.Freeze)) damage *= 4;
        target.TakeSourcedDamage(DamageType.IceAll, damage, fromType);
    }

    private void SpawnBlackHole(int row, Vector3 position)
    {
        Board owner = Board.Instance;
        if (existBlackHole || owner == null || holePrefab == null || !holePrefab.TryGetComponent<BlackHole>(out var prefab))
            return;

        existBlackHole = true;
        var hole = Instantiate(prefab, position, Quaternion.identity, owner.transform);
        hole.Row = row;
    }

    private void FinishImpact(int row)
    {
        int visualRow = Board.Instance?.VisualRow(row) ?? row;
        ParticleManager.Instance?.SetParticle(56, transform.position, Mathf.Clamp(visualRow, 0, 11));
        GameAPP.PlaySound(Random.Range(104, 106), 0.5f, 1f);
        Die();
    }
}

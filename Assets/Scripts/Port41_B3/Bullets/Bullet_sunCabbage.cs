using System.Collections.Generic;
using UnityEngine;

public class Bullet_sunCabbage : Bullet_pierce
{
    private int _bouncesLeft = -1;
    private bool _droppedSun;
    private readonly HashSet<int> _hitIds = new HashSet<int>();

    private bool IsSunCabbage => GetType() == typeof(Bullet_sunCabbage);

    private void EnsureBouncesInit(Board owner)
    {
        if (_bouncesLeft >= 0) return;

        int sunBonus = owner != null ? owner.theSun / 200 : 0;
        _bouncesLeft = IsSunCabbage
            ? Mathf.Clamp(1 + sunBonus, 2, 6) - 1
            : Mathf.Min(5, 1 + Mathf.Max(0, sunBonus));
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsSunCabbage || isZombieBullet)
        {
            base.OnTriggerEnter2D(collision);
            return;
        }

        // Arc completion resolves the intended target and rearms subsequent bounces.
        if (hasHitTarget || IsDestructionRequested || GetComponent<Port41LobbedBulletMover>() != null
            || !BulletHitFilter.TryResolveZombie(collision, out var target)
            || !BulletHitFilter.CanHitZombie(this, target, requireSameLane, allowAirborne)
            || _hitIds.Contains(target.gameObject.GetInstanceID()))
            return;

        hasHitTarget = true;
        HitZombie(target.gameObject);
    }

    public void SetPenetrationTime(int count)
    {
        _bouncesLeft = Mathf.Clamp(count, 0, 5);
    }

    public override void HitLand()
    {
        if (IsDestructionRequested) return;

        ParticleManager.Instance?.SetParticle(84, transform.position, theBulletRow);
        DropLittleSun(GetComponentInParent<Board>() ?? Board.Instance);
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        base.HitLand();
    }

    protected override void HitZombie(GameObject zombie)
    {
        Board owner = GetComponentInParent<Board>() ?? Board.Instance;
        EnsureBouncesInit(owner);
        if (!IsSunCabbage) DropSmallSunOnce();
        if (zombie == null || !zombie.TryGetComponent<Zombie>(out var z))
        {
            Die();
            return;
        }

        if (!_hitIds.Add(zombie.GetInstanceID())) return;
        z.TakeSourcedDamage(DamageType.Shieldless, theBulletDamage, fromType);
        PlaySound(z);
        if (IsSunCabbage)
        {
            DropLittleSun(owner);
            ParticleManager.Instance?.SetParticle(84, transform.position, z.theZombieRow);
        }
        if (_bouncesLeft > 0 && owner != null)
        {
            GameObject next = FindNextBounceTarget(owner, zombie);
            if (next != null)
            {
                _bouncesLeft--;
                hasHitTarget = false;
                theMovingWay = -1;
                Port41LobbedBulletMover oldMover = GetComponent<Port41LobbedBulletMover>();
                if (oldMover != null) Destroy(oldMover);
                var mover = gameObject.AddComponent<Port41LobbedBulletMover>();
                Vector3 dst = next.TryGetComponent<Zombie>(out var nz) && nz.shadow != null
                    ? nz.shadow.transform.position + new Vector3(0f, 0.35f, 0f)
                    : next.transform.position;
                mover.InitArc(transform.position, dst, next, 0.9f, 0.45f);
                return;
            }
        }
        Die();
    }

    private GameObject FindNextBounceTarget(Board owner, GameObject current)
    {
        GameObject best = null;
        float bestDist = float.MaxValue;
        foreach (GameObject item in owner.zombieArray)
        {
            if (item == null || item == current || _hitIds.Contains(item.GetInstanceID())) continue;
            if (!item.TryGetComponent<Zombie>(out var z)
                || !BulletHitFilter.CanHitZombie(this, z, sameLane: false, allowAirborne: true))
                continue;
            if (Mathf.Abs(z.theZombieRow - theBulletRow) > 1) continue;
            float d = Vector2.Distance(transform.position, item.transform.position);
            if (d < 4.5f && d < bestDist)
            {
                bestDist = d;
                best = item;
            }
        }
        return best;
    }

    private void DropLittleSun(Board owner)
    {
        if (owner == null || owner != Board.Instance) return;
        CreateItem.Instance?.SetCoin(0, 0, (int)ItemType.LittleSun, 0, transform.position);
    }

    private void DropSmallSunOnce()
    {
        if (_droppedSun || Board.Instance == null || CreateCoin.Instance == null) return;
        _droppedSun = true;
        if (GameAPP.coinPrefab[2] != null)
        {
            CreateCoin.Instance.SetCoin(0, 0, 2, 0, transform.position);
        }
        else if (GameAPP.coinPrefab[0] != null)
        {
            CreateCoin.Instance.SetCoin(0, 0, 0, 0, transform.position);
        }
    }

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        transform.Rotate(0f, 0f, -360f * Time.fixedDeltaTime);
    }
}

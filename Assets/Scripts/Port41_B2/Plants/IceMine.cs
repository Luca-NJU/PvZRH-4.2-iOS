using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class IceMine : Plant
{
    public Transform shoot;
    public Transform shoot2;
    private bool _armed;
    private bool _exploded;
    private bool _freezeInProgress;

    protected override void Awake()
    {
        base.Awake();
        attributeCountdown = UnityEngine.Random.Range(14f, 16f);
    }

    protected override void Update()
    {
        base.Update();
        if (attributeCountdown <= 0f)
            AttributeEvent();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!_armed || _exploded || board == null || GameAPP.theGameStatus != 0
            || !this.IsPlantActive() || !BulletHitFilter.TryResolveZombie(collision, out var zombie)
            || zombie.theZombieRow != thePlantRow || !IsEnemy(zombie)
            || !BulletHitFilter.CanHitGroundZombie(zombie)
            || (zombie is PolevaulterZombie jumper && jumper.polevaulterStatus != 2))
            return;

        _exploded = true;
        IceBurst(1800);
        Die();
    }

    private bool IsEnemy(Zombie zombie)
    {
        return zombie.board == board && zombie.theHealth > 0 && SearchUniqueZombie(zombie);
    }

    private void IceBurst(int dmg)
    {
        if (board == null) return;
        Vector2 pos = shadow != null ? (Vector2)shadow.transform.position : (Vector2)transform.position;
        var damaged = new HashSet<Zombie>();
        foreach (var contact in Physics2D.OverlapCircleAll(pos, 2.6f, zombieLayer))
        {
            if (!BulletHitFilter.TryResolveZombie(contact, out var zombie)
                || !IsEnemy(zombie) || !damaged.Add(zombie))
                continue;

            zombie.TakeSourcedDamage(DamageType.Explode, dmg, (MixData.PlantType)thePlantType);
            if (zombie != null && zombie.theHealth > 0)
                zombie.SetFreeze(4f);
        }
        if (GameAPP.particlePrefab[28] != null)
        {
            Instantiate(GameAPP.particlePrefab[28], pos + new Vector2(0f, 0.5f), Quaternion.identity, board.transform);
        }
        GameAPP.PlaySound(67);
    }

    protected override void Start()
    {
        base.Start();
        if (anim != null) anim.Play("idle");
    }

    public void AttributeEvent()
    {
        if (_armed || _exploded || board == null || GameAPP.theGameStatus != 0
            || !this.IsPlantActive())
            return;

        GameAPP.PlaySound(48, 0.5f, 1f);
        _armed = true;
        if (anim != null) anim.SetTrigger("rise");
        OnFlash();
        Freeze();
    }

    public async void OnFlash()
    {
        if (!TryGetComponent<SpriteRenderer>(out var renderer))
            return;

        var token = this.GetCancellationTokenOnDestroy();
        Color original = renderer.color;
        renderer.color = new Color(0.75f, 0.92f, 1f, 1f);
        bool cancelled = await UniTask.Delay(TimeSpan.FromSeconds(0.25f), cancellationToken: token)
            .SuppressCancellationThrow();
        if (!cancelled && renderer != null)
            renderer.color = original;
    }

    public async void Freeze()
    {
        if (_freezeInProgress || _exploded || board == null)
            return;

        _freezeInProgress = true;
        try
        {
            var token = this.GetCancellationTokenOnDestroy();
            Vector2 center = shadow != null ? (Vector2)shadow.transform.position : (Vector2)transform.position;
            ParticleManager.Instance?.SetParticle(85, center, Mathf.Clamp(thePlantRow, 0, 11));
            var frozen = new HashSet<Zombie>();
            var seenThisPulse = new HashSet<Zombie>();
            for (int pulse = 0; pulse < 3 && !_exploded && board != null; pulse++)
            {
                seenThisPulse.Clear();
                foreach (var contact in Physics2D.OverlapCircleAll(center, 2.8f, zombieLayer))
                {
                    if (!BulletHitFilter.TryResolveZombie(contact, out var zombie)
                        || !IsEnemy(zombie) || !seenThisPulse.Add(zombie))
                        continue;

                    if (frozen.Add(zombie))
                    {
                        zombie.SetFreeze(4f);
                        zombie.TakeSourcedDamage(DamageType.Explode, 300, (MixData.PlantType)thePlantType);
                    }
                    else
                    {
                        zombie.SetCold(5f);
                    }
                }

                if (pulse < 2 && await UniTask.Delay(TimeSpan.FromSeconds(1f), cancellationToken: token)
                    .SuppressCancellationThrow())
                    break;
            }
        }
        finally
        {
            _freezeInProgress = false;
        }
    }
}

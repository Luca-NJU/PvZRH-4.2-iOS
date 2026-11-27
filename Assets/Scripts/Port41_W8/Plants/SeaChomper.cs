using Cysharp.Threading.Tasks;
using UnityEngine;

public class SeaChomper : Chomper
{
    private const int MaximumSwallows = 3;

    protected override void Start()
    {
        base.Start();
        UpdateScale();
    }

    protected override void SetAttackRange()
    {
        base.SetAttackRange();
        float bonus = (this.GetAttributeCount() - 1) * 0.5f;
        pos.x += bonus * 0.5f;
        range.x += bonus;
    }

    public virtual void UpdateScale()
    {
        int count = this.GetAttributeCount();
        swallowMaxCountDown = Mathf.Max(5f, (4 - count) * 10f);
        ModifyScaleAsync(Mathf.Min(0.5f, 0.2f + 0.1f * count), 0.5f).Forget();
        if (count >= 2) isShort = false;
    }

    protected override async void Swallow()
    {
        base.Swallow();
        this.SetAttributeCount(Mathf.Min(MaximumSwallows, this.GetAttributeCount() + 1));
        bool canceled = await UniTask.Delay(1000, cancellationToken: this.GetCancellationTokenOnDestroy())
            .SuppressCancellationThrow();
        if (!canceled && this != null)
            UpdateScale();
    }

    public override void BiteEvent()
    {
        if (zombie != null && zombie.TryGetComponent<Zombie>(out var target))
        {
            int count = this.GetAttributeCount();
            bool tooLarge = TypeMgr.IsBossZombie(target.theZombieType)
                || (count < MaximumSwallows && TypeMgr.IsGargantuar(target.theZombieType));
            if (tooLarge)
            {
                target.TakeSourcedDamage(DamageType.Shieldless, this.ScaleMaLiangDamage(40),
                    (MixData.PlantType)thePlantType);
            }
            else if (target.theStatus is not (1 or 2 or 3) && !target.isMindControlled && !target.beforeDying)
            {
                float multiplier = this.GetMaLiangDamageMultiplier();
                if (multiplier >= 1f)
                    target.Die(2);
                else
                    target.TakeSourcedDamage(DamageType.Explode, Mathf.RoundToInt(target.theMaxHealth * multiplier),
                        (MixData.PlantType)thePlantType);

                this.SetAttributeCountdown(Mathf.Max(5f, (4 - count) * 10f));
                canToChew = true;
                zombie = null;
                GameAPP.PlaySound(49);
                return;
            }
        }
        zombie = null;
        anim?.SetTrigger("back");
        GameAPP.PlaySound(49);
    }
}

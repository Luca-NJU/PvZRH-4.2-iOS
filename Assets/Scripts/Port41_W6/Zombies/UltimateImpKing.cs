using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;

public class UltimateImpKing : BoatImp
{
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public override void AnimPop()
    {
        if (CreateZombie.Instance == null || Board.Instance == null) return;
        int row = GetZombieRow();
        var go = CreateZombie.Instance.SpawnCombatZombie(row, 235, transform.position.x - 0.8f, isMindControlled);
        if (go != null && go.TryGetComponent<ImpZombie>(out var imp))
        {
            Board.Instance.SetHealthInTravel(imp);
            imp.Thrown();
        }
        GameAPP.PlaySound(Random.Range(110, 112), 0.5f, 1f);
    }
    public override void Buttered(float time = 4f, bool sprite = true) { }

    public override void SetMindControl(bool mustControl = false) { }
    public virtual void CanAttack()
    {
        var a = anim; if (a != null) a.SetBool("isAttacking", false); // 4.1 non-biting guard
    }

    public override void GetReason()
    {
        GetReason(0);
    }
    protected virtual void OnDodge()
    {
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        if (Lawnf.TravelDebuff(1012))
        {
            Recover(500f);
        }
    }
    public override void SetKelped(float time = 4f, bool land = false) { }

    public override long GetDamage(long theDamage, DamageType theDamageType, bool fix = false, MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        long damage = base.GetDamage(theDamage, theDamageType, fix, fromType);
        return theDamageType == DamageType.MaxDamage ? System.Math.Min(damage, 5000L) : damage;
    }

    protected override int AdjustIncomingDamage(DamageType type, int damage)
    {
        return (int)System.Math.Min(int.MaxValue, GetDamage(damage, type));
    }

    public override void Charred()
    {
        TakeDamage((int)DamageType.Explode, 1800);
    }

    protected override void Start()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        base.Start();
        if (anim != null && Board.Instance != null)
        {
        anim.Play(Board.Instance.GetBoxType(Column, theZombieRow) == BoxType.Water ? "swim" : "walk");
        }
    }

    protected virtual int GetReason(int reason)
    {
        return reason;
    }

    protected override async void DieEvent()
    {
        var token = this.GetCancellationTokenOnDestroy();
        if (await UniTask.Delay(120, cancellationToken: token).SuppressCancellationThrow()) return;
        AnimPop();
    }

    public override void DestoryZombie()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        GameAPP.PlaySound(43, 0.5f, 1f);
        Destroy(gameObject);
    }
}

using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

public class LostSnowMonster : Zombie, IGreenSign
{
    private bool isBroken;

    protected override void Awake()
    {
        base.Awake();
        if (anim != null) anim.SetTrigger("idle");
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public virtual async void OnBreakDown()
    {
        if (isBroken || beforeDying || theHealth <= 0f || theStatus == (int)ZombieStatus.Dying ||
            GameAPP.theGameStatus != 0)
            return;

        isBroken = true;
        GameAPP.PlaySound(64, 0.5f, 1f);
        CreateParticle.SetParticle(107, Position + Vector2.up, 0, setLayer: false);
        anim?.CrossFade("idle", 0.2f);
        anim?.SetTrigger("blue");

        var token = this.GetCancellationTokenOnDestroy();
        if (await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow()) return;
        ParticleManager.Instance?.SetParticle(165, Position + Vector2.up * 1.5f, theZombieRow);
        if (await UniTask.Delay(4000, cancellationToken: token).SuppressCancellationThrow()) return;
        if (beforeDying || theHealth <= 0f || theStatus == (int)ZombieStatus.Dying) return;
        anim?.CrossFade("walk2", 0.2f);
        if (isMindControlled || await UniTask.Delay(6000, cancellationToken: token).SuppressCancellationThrow()) return;

        isBroken = false;
        if (beforeDying || theHealth <= 0f || theStatus == (int)ZombieStatus.Dying) return;
        anim?.CrossFade("walk", 0.2f);
        anim?.SetTrigger("green");
    }
    public virtual void PlayEatSound2() { GameAPP.PlaySound(Random.Range(0, 3)); }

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

    protected override void BodyTakeDamage(int theDamage)
    {
        theHealth -= theDamage;
        CrackStatus stage = Lawnf.GetCrackStatus(theHealth, theMaxHealth);
        SetCrackStage(transform.Find("body1"), stage);
        SetCrackStage(transform.Find("head1"), stage);
    }

    private static void SetCrackStage(Transform part, CrackStatus stage)
    {
        if (part == null || part.childCount < 2 || !part.TryGetComponent<SpriteRenderer>(out var original))
            return;

        original.enabled = stage == CrackStatus.Good;
        part.GetChild(0).gameObject.SetActive(stage == CrackStatus.Normal);
        part.GetChild(1).gameObject.SetActive(stage == CrackStatus.Bad);
    }

    protected override void DieEvent()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(164, transform.position, theZombieRow);
        GameAPP.PlaySound(7, 0.5f, 1f);
    }

    public virtual void BreakDown(int column, int row)
    {
        OnBreakDown();
    }
}

using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

public class LostMachine : Zombie
{
    public GameObject iceUpper;
    public GameObject iceInner;
    protected GameObject outterIce;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public virtual void AnimShoot()
    {
        if (CreateBullet.Instance != null && Board.Instance != null)
        {
            var bGo = CreateBullet.Instance.SetBullet(transform.position.x - 0.5f, transform.position.y + 0.4f, theZombieRow, 0, 0);
            if (bGo != null && bGo.TryGetComponent<Bullet>(out var b)) { b.isZombieBullet = true; b.theBulletDamage = Mathf.Max(20, theAttackDamage); }
        }
    }
    public virtual void FirstArmorBroken()
    {
        if (theFirstArmor == null) return;
        int innerHealth = theFirstArmorMaxHealth / 3;
        if (outterIce != null && theFirstArmorHealth > innerHealth)
        {
            Lawnf.ChangeSprite(theFirstArmorHealth - innerHealth, theFirstArmorMaxHealth - innerHealth, outterIce);
            return;
        }

        if (outterIce != null) outterIce.SetActive(false);
        Lawnf.ChangeSprite(theFirstArmorHealth, outterIce != null ? innerHealth : theFirstArmorMaxHealth, theFirstArmor);
    }

    protected override int FirstArmorTakeDamage(int damage)
    {
        if (damage < theFirstArmorHealth)
        {
            theFirstArmorHealth -= damage;
            FirstArmorBroken();
            return 0;
        }

        int remaining = damage - theFirstArmorHealth;
        Destroy(theFirstArmor);
        theFirstArmor = null;
        theFirstArmorHealth = 0;
        theFirstArmorType = 0;
        return remaining;
    }

    protected override int SecondArmorTakeDamage(int damage)
    {
        if (theSecondArmor == null) return damage;
        if (damage < theSecondArmorHealth)
        {
            theSecondArmorHealth -= damage;
            return 0;
        }

        int remaining = damage - theSecondArmorHealth;
        Destroy(theSecondArmor);
        SecondArmorFall();
        theSecondArmor = null;
        theSecondArmorHealth = 0;
        theSecondArmorType = 0;
        UpdateHealthText();
        return remaining;
    }

    public virtual void OnBigSnow()
    {
        if (beforeDying || theStatus == 1 || theHealth <= 0f) return;
        if (theSecondArmor != null)
            theSecondArmorHealth = Mathf.Min(theSecondArmorMaxHealth, theSecondArmorHealth + 200);
        if (iceInner == null) return;

        bool reinforced = theFirstArmor != null;
        if (reinforced)
        {
            Destroy(theFirstArmor);
            Destroy(outterIce);
            if (iceUpper != null)
            {
                outterIce = Instantiate(iceUpper, iceUpper.transform.parent);
                outterIce.SetActive(true);
            }
        }

        theFirstArmor = Instantiate(iceInner, iceInner.transform.parent);
        theFirstArmor.SetActive(true);
        theFirstArmorHealth = theFirstArmorMaxHealth = (int)((long)theMaxHealth * (reinforced ? 1100 : 370) / 500);
        UpdateHealthText();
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

    protected override void Start()
    {
        base.Start();
        EventManager.AddListener(GameEvent.OnBigSnow, OnBigSnow, this);
        if (theSecondArmor != null) ModifyArmor(ArmorBonus.Self, 400f);
        if (Random.Range(0, 3) == 0)
        {
            OnBigSnow();
            if (Random.Range(0, 3) == 0) OnBigSnow();
        }
    }

    protected override void DieEvent()
    {
        EventManager.RemoveListener(GameEvent.OnBigSnow, OnBigSnow);
        base.DieEvent();
    }

    protected override async void SecondArmorFall()
    {
        base.SecondArmorFall();
        var token = this.GetCancellationTokenOnDestroy();
        if (await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow()) return;
        ModifyArmor(ArmorBonus.Self, 0f);
    }

    public override void DestoryZombie()
    {
        GameAPP.PlaySound(7, 0.5f, 1f);
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(163, transform.position, theZombieRow);
        Destroy(gameObject);
    }
}

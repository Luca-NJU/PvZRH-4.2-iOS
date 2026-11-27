using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;

public class UltimateBigGatling : BigGatling
{
    public ParticleSystem shootFire;
    public ParticleSystem shootFire2;
    public Color startColor1;
    public Color startColor2;
    public Color endColor1;
    public Color endColor2;

    protected override void Awake()
    {
        base.Awake();
        Transform sh = transform.Find("Shoot");
        if (sh == null) sh = transform.Find("shoot");
        if (sh == null && transform.Find("Shadow") == null)
        {
            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
        }
    }

    protected override void Start()
    {
        base.Start();
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
    }

    public override GameObject AnimShoot()
    {
        Shoot1();
        return gameObject;
    }

    private void CheckCollidersInSector()
    {
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 160);
        foreach (var col in Physics2D.OverlapCircleAll(transform.position + Vector3.right * 2f, 3.2f))
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && Lawnf.InLandStatus(z))
                z.TakeDamage(0, dmg);
        }
    }
    public virtual void DieEventMustExecute()
    {
        EventManager.RemoveOwner(this);
    }
    public virtual void EndBigShoot()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        if (shootFire2 != null) shootFire2.Stop();
    }
    public virtual void GetEnergy()
    {
        var a = anim; if (a != null) a.SetTrigger("bigShoot");
    }
    public override void ModifyAttackSpeed()
    {
        thePlantSpeed = Mathf.Max(0.5f, thePlantSpeed);
        Shoot1();
    }
    private async void MoreShoot(CancellationTokenSource token)
    {
        var linked = token != null ? token.Token : this.GetCancellationTokenOnDestroy();
        for (int i = 0; i < 3; i++)
        {
            if (await UniTask.Delay(100, cancellationToken: linked).SuppressCancellationThrow()) return;
            Shoot1();
        }
    }
    public virtual void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }
    public virtual void OnBigShoot()
    {
        if (shootFire != null) shootFire.Play();
        CheckCollidersInSector();
    }
    public virtual void OnPlantInjued()
    {
        GetEnergy();
    }
    public virtual void Shoot()
    {
        Shoot1();
    }
    public override void Shoot1()
    {
        if (board == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 60);
        Vector3 origin = transform.position + new Vector3(0.45f, 0.35f, 0f);
        for (int i = 0; i < 4; i++)
            Port41BulletHelper.SpawnBullet(origin.x + i * 0.12f, origin.y, thePlantRow, 0, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
    }
    public virtual void ShootInterval()
    {
        if (board == null) return;
        new BoardAction(board).CreateFireLine(thePlantRow, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
        Shoot1();
    }
    public virtual void StartBigShoot()
    {
        if (this == null) return;
        if (thePlantRow < 0) thePlantRow = 0;
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
        if (board != null && thePlantHealth > 0 && Time.time < 0f) board.EnsureGridSystem();
        if (shootFire2 != null) shootFire2.Play();
        MoreShoot(null);
    }
}

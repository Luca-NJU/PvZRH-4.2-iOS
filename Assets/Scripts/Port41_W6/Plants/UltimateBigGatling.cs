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

    protected override GameObject FireShot()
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
    public override void DieEventMustExecute(DieReason reason = DieReason.Default)
    {
        EventManager.RemoveOwner(this);
    }
    public virtual void EndBigShoot()
    {
        if (this == null) return;
        if (shootFire2 != null) shootFire2.Stop();
    }
    public virtual void GetEnergy()
    {
        var a = anim; if (a != null) a.SetTrigger("bigShoot");
    }
    public override void ModifyAttackSpeed()
    {
        // This variant sets its own firing speed inside Shoot1.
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
    protected override void OnAfterInitText()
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
    protected override Bullet Shoot1()
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 60);
        Vector3 origin = transform.position + new Vector3(0.45f, 0.35f, 0f);
        Bullet first = null;
        for (int i = 0; i < 4; i++)
        {
            var go = Port41BulletHelper.SpawnBullet(origin.x + i * .12f, origin.y, thePlantRow, 93, 0, dmg);
            if (go != null && go.TryGetComponent<Bullet>(out var shot))
            {
                shot.fromType = (MixData.PlantType)thePlantType;
                if (i == 0) first = shot;
            }
        }
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        return first;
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
        if (shootFire2 != null) shootFire2.Play();
        MoreShoot(null);
    }
}

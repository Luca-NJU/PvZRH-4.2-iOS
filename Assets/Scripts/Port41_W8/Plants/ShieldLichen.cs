using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine.Rendering;
using System.Collections.Generic;
using UnityEngine;

public class ShieldLichen : Lichen
{
    private bool zhanhou;
    protected override void Awake()
    {
        base.Awake();
        isNut = true;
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
        EvolutionSnowSystem.RegisterSnowImmunePlant(this);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
    }

    public override void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var col in Physics2D.OverlapCircleAll(transform.position, 3.2f))
        {
            if (col != null && col.TryGetComponent<Zombie>(out var z) && Lawnf.InLandStatus(z))
            {
                SummonWeapon(z);
                break;
            }
        }
    }
    public virtual async void SummonWeapon(Zombie zombie)
    {
        if (zombie == null || weapon == null) return;
        var token = this.GetCancellationTokenOnDestroy();
        GameObject copy = Instantiate(weapon, zombie.transform.position, Quaternion.identity);
        try
        {
            if (copy.TryGetComponent<SortingGroup>(out var sg))
            {
                sg.sortAtRoot = true;
                sg.sortingLayerName = $"zombie{zombie.theZombieRow}";
            }
            float timer = 0f;
            while (timer < 0.35f && copy != null && zombie != null)
            {
                if (await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow()) return;
                if (copy == null || zombie == null) break;
                timer += Time.deltaTime;
                copy.transform.localScale = Vector3.Lerp(Vector3.one * 0.4f, Vector3.one, timer / 0.35f);
            }
        }
        finally
        {
            if (copy != null) Destroy(copy);
        }
        if (zombie != null && zombie.theStatus != 1)
        {
            zombie.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 180));
            zombie.Launch(5f);
        }
    }

    public virtual async void AnimShoot()
    {
        if (board == null) return;
        var token = this.GetCancellationTokenOnDestroy();
        if (await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow()) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 220);
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 3.5f)
            {
                z.TakeDamage(0, dmg);
                z.Launch(6f);
            }
        }
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
    }
}

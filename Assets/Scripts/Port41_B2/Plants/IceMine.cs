using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceMine : PotatoMine
{

    protected override void Awake()
    {
        base.Awake();
        this.SetPlantStatus(PlantStatus.Potato_waiting);
    }

    protected override void Start()
    {
        base.Start();
        anim.Play("Unearthed");
    }

    protected override void UpdateMine() { }

    public override void AttributeEvent()
    {
        if (board == null || this.GetPlantStatus() != PlantStatus.Potato_waiting) return;
        this.SetPlantStatus(PlantStatus.Potato_rising);
        isAshy = true;
        GameAPP.PlaySound(48);
        anim.SetTrigger("rise");
        StartCoroutine(Rise());
    }

    private IEnumerator Rise()
    {
        yield return new WaitForSeconds(0.5f);
        isAready = true;
        this.SetPlantStatus(PlantStatus.Default);
        StartCoroutine(Freeze());
    }

    protected override void OnTriggerStay2D(Collider2D collision)
    {
        if (exploded || this.GetPlantStatus() != PlantStatus.Default || !isAready || board == null
            || !BulletHitFilter.TryResolveZombie(collision, out var target) || target.theZombieRow != thePlantRow
            || !PotatoSearchZombie(target)) return;
        Explode();
    }

    public override void Crashed()
    {
        if (TravelRoguePlant.HasCrushProtection(this) || this.TryProtectByCaltropPumpkin(currentCrashAttacker)) return;
        if (!OnCrash()) base.Crashed();
    }

    public override bool OnCrash()
    {
        if (!isAready) return false;
        Explode();
        return true;
    }

    protected override void Explode()
    {
        if (exploded || board == null) return;
        exploded = true;
        StartCoroutine(Freeze());
        Vector2 origin = shadow.transform.position;
        Die();
        AoeDamage.SmallBombPotato(origin, 1f, zombieLayer, thePlantRow, attackDamage, thePlantType);
        ParticleManager.Instance?.SetParticle(149, origin);
        GameAPP.PlaySound(47);
        ScreenShake.TriggerShake(0.15f);
    }

    private IEnumerator Freeze()
    {
        var seen = new HashSet<Zombie>();
        var queue = new Queue<Zombie>();
        FreezeNeighbors(thePlantColumn, thePlantRow, shadow.transform.position + Vector3.up * 0.5f, seen, queue);
        while (queue.Count > 0)
        {
            yield return new WaitForSeconds(0.15f);
            int count = queue.Count;
            while (count-- > 0)
            {
                Zombie frozen = queue.Dequeue();
                if (frozen == null) continue;
                FreezeNeighbors(frozen.Column, frozen.theZombieRow, frozen.Position + Vector2.up * 0.5f, seen, queue);
            }
        }
    }

    private void FreezeNeighbors(int column, int row, Vector2 origin, HashSet<Zombie> seen, Queue<Zombie> queue)
    {
        ParticleManager.Instance?.SetParticle(85, origin, row);
        foreach (var hit in Physics2D.OverlapCircleAll(origin, 2f, zombieLayer))
        {
            if (!BulletHitFilter.TryResolveZombie(hit, out var target) || !Lawnf.InPcLandStatus(target.theStatus)
                || target.isMindControlled || Mathf.Abs(target.Column - column) > 1 || Mathf.Abs(target.theZombieRow - row) > 1
                || !seen.Add(target)) continue;
            target.SetFreeze(4f);
            target.TakeSourcedDamage(DamageType.IceAll, attackDamage / 3, (MixData.PlantType)thePlantType);
            queue.Enqueue(target);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

public class MixBomb : Plant
{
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
        Invoke(nameof(AnimExplode), 0.75f);
    }

    public virtual void AnimExplode() { { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800); AoeDamage.MidBomb(transform.position, 2.5f, zombieLayer, thePlantRow, _portDmg, thePlantType); ParticleManager.Instance?.SetParticle(11, transform.position, Mathf.Clamp(thePlantRow, 0, 11)); GameAPP.PlaySound(40, 0.5f, 1f); } } }
    public override void AttributeEvent()
    {
        CreateParticle.SetParticle(11, transform.position, Mathf.Clamp(thePlantRow, 0, 5));
        var here = Lawnf.Get1x1Plants(thePlantColumn, thePlantRow);
        int fused = 0;
        if (here != null)
        {
            foreach (var p in here)
            {
                if (p == null || p == this) continue;
                fused++;
                Lawnf.SetDroppedCard(transform.position, (MixData.PlantType)p.thePlantType, 0);
                GameAPP.PlaySound(125, 0.5f, 1f);
                InGameText.Instance?.ShowText($"融合解析：{Lawnf.GetName(p.thePlantType)}", 2f);
                break;
            }
        }
        if (fused == 0) AnimExplode();
        Die();
    }
}

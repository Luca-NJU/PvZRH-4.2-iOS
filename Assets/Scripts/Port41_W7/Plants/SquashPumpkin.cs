using System.Collections.Generic;
using UnityEngine;

public class SquashPumpkin : Pumpkin
{
    public GameObject squashPrefab;
    public GameObject squashPrefab_jala;
    public GameObject squashPrefab_lour;
    public GameObject squashPrefab_melon;
    public GameObject squashPrefab_nuclear;
    public GameObject squashPrefab_corn;

    protected override void Awake()
    {
        base.Awake();
        isPumpkin = true;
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
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    public override void AttributeEvent()
    {
        this.SetAttributeCountdown(2.5f);
        var z = FindNearestZombieInRange(4f, false);
        if (z == null) return;
        GameObject prefab = squashPrefab;
        var inside = Lawnf.Get1x1Plants(thePlantColumn, thePlantRow);
        if (inside != null)
        {
            foreach (var ip in inside)
            {
                if (ip == null || ip == this) continue;
                if (ip.thePlantType == 16 && squashPrefab_jala != null) prefab = squashPrefab_jala;
                else if (ip.thePlantType == 40 && squashPrefab_melon != null) prefab = squashPrefab_melon;
                else if (ip.thePlantType == 15 && squashPrefab_nuclear != null) prefab = squashPrefab_nuclear;
                else if (ip.thePlantType == 34 && squashPrefab_corn != null) prefab = squashPrefab_corn;
                else if (squashPrefab_lour != null && Random.Range(0, 4) == 0) prefab = squashPrefab_lour;
            }
        }
        if (prefab != null && board != null)
            Object.Instantiate(prefab, transform.position, Quaternion.identity, board.transform);
        else
            z.TakeDamage(0, 1800);
        CreateParticle.SetParticle(1, transform.position, Mathf.Clamp(thePlantRow, 0, 5));
        GameAPP.PlaySound(22, 0.5f, 1f);
    }
}

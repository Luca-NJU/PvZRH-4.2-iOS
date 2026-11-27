using System.Collections.Generic;
using UnityEngine;

public class IronConeZombie : Zombie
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


    protected override int FirstArmorTakeDamage(int damage)
    {
        if (damage < theFirstArmorHealth)
        {
            theFirstArmorHealth -= damage;
            FirstArmorBroken();
            return 0;
        }

        int overflow = damage - theFirstArmorHealth;
        Destroy(theFirstArmor);
        FirstArmorFall();
        theFirstArmorHealth = 0;
        theFirstArmorType = 0;
        theFirstArmor = null;
        return overflow;
    }

    protected override void FirstArmorFall()
    {
        AddBodyPartCollisionPlane(ZombieArmorCrackVisual.ShowFall(this));
    }

    public virtual void FirstArmorBroken()
    {
        ZombieArmorCrackVisual.Apply(theFirstArmor, theFirstArmorHealth, theFirstArmorMaxHealth);
    }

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
}

internal static class ZombieArmorCrackVisual
{
    internal static ParticleSystem ShowFall(Zombie zombie)
    {
        Transform fall = zombie.transform.Find("FAF");
        if (fall == null) return null;
        fall.gameObject.SetActive(true);
        if (fall.TryGetComponent<ParticleSystemRenderer>(out var renderer))
        {
            int row = zombie.board?.VisualRow(zombie.theZombieRow) ?? zombie.theZombieRow;
            renderer.sortingLayerName = $"zombie{row}";
            var sortingGroup = zombie.GetComponent<UnityEngine.Rendering.SortingGroup>();
            renderer.sortingOrder = (sortingGroup != null ? sortingGroup.sortingOrder : zombie.baseLayer) + 1;
        }
        return fall.GetComponent<ParticleSystem>();
    }

    internal static void Apply(GameObject armor, float health, float maxHealth)
    {
        if (armor == null || !armor.TryGetComponent<SpriteRenderer>(out var renderer)) return;
        float third = maxHealth / 3f;
        bool uncracked = health > third * 2f;
        bool lightlyCracked = !uncracked && health >= third;
        renderer.enabled = uncracked;

        Transform stages = armor.transform;
        if (stages.childCount > 0) stages.GetChild(0).gameObject.SetActive(lightlyCracked);
        if (stages.childCount > 1) stages.GetChild(1).gameObject.SetActive(!uncracked && !lightlyCracked);
    }
}

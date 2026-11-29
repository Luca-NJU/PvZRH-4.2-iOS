using UnityEngine;

public class TreasureMine : Plant
{
    private const float SearchInterval = 30f;
    private float timer = SearchInterval;
    private float flashTimer;
    private int restPlant = 3;

    private bool HasTreasure => board.EnsureGridSystem().GetGrid(thePlantColumn, thePlantRow)?.existTreasure == true;

    protected override void OnUpdate()
    {
        timer -= Time.deltaTime * (HasTreasure ? 1.5f : 1f);
        if (timer <= 0f)
        {
            timer = SearchInterval;
            anim.SetTrigger("rise");
            GameAPP.PlaySound(48, .5f, 1f);
        }
        flashTimer -= Time.deltaTime;
        if (flashTimer <= 0f)
        {
            flashTimer = timer / 3f;
            anim.SetTrigger("flash");
        }
    }

    public void AnimGive()
    {
        if (board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive()) return;
        int roll = Random.Range(0, 100);
        bool treasure = HasTreasure;
        if (!treasure && roll == 0) DropZombie();
        else if (roll < (treasure ? 33 : 11)) DropCard();
        else DropResources();
    }

    public override void DieEvent(DieReason reason = DieReason.Default)
    {
        if (board == null || board != Board.Instance || GameAPP.theGameStatus != 0) return;
        Vector3 position = transform.position;
        AoeDamage.SmallBombPotato(position, 1f, zombieLayer, thePlantRow, attackDamage, thePlantType);
        ParticleManager.Instance?.SetParticle(8, position);
        GameAPP.PlaySound(47, .5f, 1f);
        ScreenShake.TriggerShake();
    }

    private void DropCard()
    {
        var candidates = GameAPP.plantPrefab.GetRegisteredIds();
        candidates.RemoveAll(id => id == 918 || !GameAPP.unlockMixPlant[id] || !GameAPP.plantPrefab[id]);
        if (candidates.Count == 0) return;
        var seed = (MixData.PlantType)candidates[Random.Range(0, candidates.Count)];
        Lawnf.SetDroppedCard(shadow.transform.position + Vector3.up, seed);
        GameAPP.PlaySound(125, .5f, 1f);
        if (--restPlant == 0) Die();
    }

    private void DropResources()
    {
        var position = shadow.transform.position;
        CreateItem.Instance?.SetCoin(thePlantColumn, thePlantRow, (int)ItemType.NormalSun, 0, position);
        CreateItem.Instance?.SetCoin(thePlantColumn, thePlantRow, (int)ItemType.SilverCoin, 0, position);
        GameAPP.PlaySound(66, .5f, 1f);
    }

    private void DropZombie()
    {
        var position = shadow.transform.position;
        Die();
        var spawned = board.createZombie.SetZombie(thePlantColumn, thePlantRow, 105, position.x);
        if (spawned != null && spawned.TryGetComponent<Zombie>(out var target))
        {
            target.theFirstArmorHealth = 0;
            target.TakeDamage((int)DamageType.Normal, 1);
        }
        GameAPP.PlaySound(47, .5f, 1f);
    }
}

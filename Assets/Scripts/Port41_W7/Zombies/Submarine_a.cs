using System.Collections.Generic;
using UnityEngine;

public class Submarine_a : Zombie
{
    [SerializeField] private List<Transform> changeSprites = new List<Transform>();

    protected override void Awake()
    {
        base.Awake();
        inWater = true;
    }

    protected override void Start()
    {
        base.Start();
        theOriginSpeed *= this.GetExtraState().uniqueSpeed;
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1 || attributeCountDown <= 0f) return;
        attributeCountDown = Mathf.Max(0f, attributeCountDown - Time.deltaTime);
        if (attributeCountDown == 0f) AttributeEvent();
    }

    public virtual void AttributeEvent() { }

    public virtual void CanAttack()
    {
        isAttacking = false;
    }

    public override bool CanAttack(IDamageable target) => false;

    protected override void BodyTakeDamage(int theDamage)
    {
        theHealth -= theDamage;
        foreach (Transform part in changeSprites)
        {
            if (part != null) RefreshDamageSprite(part);
        }
    }

    private void RefreshDamageSprite(Transform part)
    {
        float ratio = theMaxHealth > 0 ? theHealth / theMaxHealth : 1f;
        if (!part.TryGetComponent<SpriteRenderer>(out var sprite)) return;
        sprite.enabled = ratio > 2f / 3f;
        if (part.childCount > 0)
            part.GetChild(0).gameObject.SetActive(ratio <= 2f / 3f && ratio >= 1f / 3f);
        if (part.childCount > 1)
            part.GetChild(1).gameObject.SetActive(ratio < 1f / 3f);
    }

    public override void Die(int reason = 0) => base.Die(reason == 1 ? 1 : 2);

    protected override void DieEvent() => ShowExplosion(this);

    protected override void OnTriggerStay2D(Collider2D collision) => CrushContact(this, collision);

    internal static void ShowExplosion(Zombie submarine)
    {
        GameAPP.PlaySound(43, 0.5f);
        if (submarine.board == null || GameAPP.particlePrefab[34] == null) return;
        Vector3 foot = submarine.shadow != null ? submarine.shadow.transform.position : submarine.transform.position;
        Instantiate(GameAPP.particlePrefab[34], new Vector2(foot.x, foot.y + 0.6f),
            Quaternion.identity, submarine.board.transform);
    }

    internal static void CrushContact(Zombie submarine, Collider2D collision)
    {
        Board board = submarine.board;
        if (GameAPP.theGameStatus != 0 || submarine.theStatus == 1 ||
            board == null || collision == null || submarine.IsAwaitingVisibleEntrance)
            return;

        if (!submarine.isMindControlled && collision.TryGetComponent<Plant>(out var plant))
        {
            if (plant.thePlantRow != submarine.theZombieRow || plant.thePlantHealth <= 0 ||
                TypeMgr.IsCaltrop(plant.thePlantType) ||
                (board.isTowerDefense && board.GetBoxType(plant.thePlantColumn, plant.thePlantRow) == BoxType.Grass))
                return;

            bool uncrashable = TypeMgr.UncrashablePlant(plant);
            bool obsidianNut = plant.thePlantType == (int)MixData.PlantType.ObsidianWallNut;
            if (!uncrashable && !obsidianNut && plant.TryProtectByCaltropPumpkin(submarine))
            {
                PushBack(submarine);
                return;
            }

            if (uncrashable || obsidianNut)
            {
                if (obsidianNut && !uncrashable)
                    GameAPP.PlaySound(77, 0.5f);
                plant.FlashOnce();
                plant.TakeDamage(500, (int)DamageType.Crash);
                PushBack(submarine);
                return;
            }

            Vector2 foot = plant.shadow != null ? plant.shadow.transform.position : plant.transform.position;
            Lawnf.SetWaterSplat(foot - Vector2.up * 0.4f, Vector2.one * 0.5f, plant.thePlantRow);
            GameAPP.PlaySound(75, 0.5f);
            plant.Crashed(submarine);
            return;
        }

        if (collision.TryGetComponent<Zombie>(out var zombie) && zombie.theZombieRow == submarine.theZombieRow &&
            zombie.isMindControlled != submarine.isMindControlled && zombie.theStatus is not (1 or 10 or 12))
            zombie.TakeDamage((int)DamageType.Shieldless, 20);
    }

    private static void PushBack(Zombie submarine)
    {
        float distance = Lawnf.TravelDebuff(TravelDebuff.死追不放) ? 0.5f : 1f;
        submarine.transform.Translate(distance, 0f, 0f);
        GameAPP.PlaySound(Random.Range(72, 74), 0.5f);
    }
}

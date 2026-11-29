using UnityEngine;
using UnityEngine.Rendering;

public class SolarCabbage : Thrower
{
    public GameObject solarBombPrefab;
    private SortingGroup back;

    protected override void Awake()
    {
        base.Awake();
        back = transform.Find("back")?.GetComponent<SortingGroup>();
        flightTime = 1f;
        attributeCountdown = 10f;
    }

    protected override int GetBulletType() => 53;

    public override void AttributeEvent()
    {
        if (board == null || !board.boardTag.isFruitNinjia2) return;
        attributeCountdown = 3f;
        flightTime = Mathf.Max(.2f, 1f / this.GetAttributeSpeed());
        for (int i = 0; i <= this.GetAttributeCount() && solarBombPrefab != null; i++)
        {
            var go = Instantiate(solarBombPrefab, board.transform);
            if (!go.TryGetComponent<SolarBomb>(out var bomb)) continue;
            bomb.dmg = attackDamage;
            bomb.count = this.GetAttributeCount();
        }
        if (Solar.Instance != null) Solar.Instance.SetDamage();
    }

    protected override void UniqueEffect(Bullet bullet)
    {
        if (board == null || bullet == null) return;
        if (Lawnf.TravelUltimate(22) && board.theSun > 15000)
        {
            int spent = (board.theSun - 15000) / 200;
            board.UseSun(spent);
            bullet.Damage += spent * 20;
        }
        if (board.boardTag.isFruitNinjia2) bullet.Damage *= 2;
    }

    protected bool BeginSuper()
    {
        if (board == null || flashCountDown > 0f || shadow == null) return false;
        CreateParticle.SetParticle(69, shadow.transform.position + Vector3.up * .75f, thePlantRow);
        Recover(thePlantMaxHealth);
        GameAPP.PlaySound(66);
        flashCountDown = 2f;
        return true;
    }

    public override bool SuperSkill()
    {
        if (!BeginSuper()) return false;
        if (Solar.Instance != null && Solar.Instance.deathTime >= 0f)
        {
            anim?.SetTrigger("super");
            Solar.Instance.SetDamage();
        }
        else board.solarCountDown = Mathf.Min(board.solarCountDown, .5f);
        return true;
    }

    public override void OnCreate(int theColumn, int theRow) => PotEffects.CabbagePotEffect(this);
    public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow) => PotEffects.CabbagePotEffect(this);

    public void SuperStart()
    {
        this.SetPlantStatus(PlantStatus.Solar_super);
        if (back != null) back.sortingOrder = 30;
    }

    public void SuperEnd()
    {
        this.SetPlantStatus(PlantStatus.Default);
        if (back != null) back.sortingOrder = 1;
    }
}

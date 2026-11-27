using System.Collections.Generic;
using UnityEngine;

public class JalaPumpkin : Pumpkin
{
    private CrackStatus crackStatus;

    public GameObject fire3;
    public GameObject back;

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
        EventManager.AddListener_obj(GameEvent.ZombieDeath, OnZombieDeath, this);
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
    }

    protected void ProducePortResource()
    {
        if (CreateCoin.Instance != null)
        {
            CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position);
        }
    }

    protected GameObject FirePortBullet(int altOffsetY = 0)
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 2, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public virtual void DieEvent()
    {
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        GameAPP.PlaySound(57, 0.5f, 1f);
        if (board != null) new BoardAction(board).CreateCherryExplode(transform.position, thePlantRow, damage: 900);
    }
    public virtual void DieEventMustExecute()
    {
        EventManager.RemoveOwner(this);
        EvolutionFogSystem.UnregisterLightPlant(this);
        if (board != null)
            AoeDamage.SmallBomb(transform.position, 2.0f, LayerMask.GetMask("Zombie"), thePlantRow, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300), thePlantType);
    }
    public virtual void EatEnergy()
    {
        Recover(25);
        thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown);
    }
    public virtual void OnAfterInitText()
    {
        var slider = GetComponentInChildren<HealthSlider>(true);
        if (slider != null) slider.RegisterText(Color.white, () => $"{thePlantHealth}/{thePlantMaxHealth}");
    }
    public virtual void OnClicked()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }
    public virtual bool OnEat(Zombie zombie)
    {
        crackStatus = Lawnf.GetCrackStatus(thePlantHealth, Mathf.Max(1, thePlantMaxHealth));
        float mult = 1.0f + Mathf.Max(0, thePlantMaxHealth - thePlantHealth) / 600.0f;
        if (crackStatus == CrackStatus.Normal) mult *= 0.66667f;
        else if (crackStatus == CrackStatus.Bad) mult *= 0.33333f;
        if (zombie == null || zombie.theStatus == 1) return false;
        zombie.SetJalaed();
        zombie.TakeDamage(0, Mathf.Max(20, Mathf.RoundToInt(40f * mult)));
        return true;
    }

    public virtual void OnEat()
    {
        OnEat(FindNearestZombieInRange(2.0f));
    }

    private void OnZombieDeath(object obj)
    {
        if (obj is Zombie z && z != null && z.theZombieRow == thePlantRow && z.HasBuff(1))
        {
            EatEnergy();
        }
    }

    public virtual void OnZombieDeath()
    {
        EatEnergy();
    }

    protected void DoPortExplosion(float radius = 2.5f)
    {
        if (board == null) return;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && z.theStatus != 1 && Vector2.Distance(z.transform.position, transform.position) <= radius)
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
        }
    }

    protected override void ReplaceSprite()
    {
        float ratio = (float)thePlantHealth / Mathf.Max(1, thePlantMaxHealth);
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child == null) continue;
            if (child.name.Contains("1")) child.gameObject.SetActive(ratio <= 0.66f);
            else if (child.name.Contains("2")) child.gameObject.SetActive(ratio <= 0.33f);
        }
    }
}

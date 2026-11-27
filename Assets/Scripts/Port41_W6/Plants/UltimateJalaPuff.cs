using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class UltimateJalaPuff : UltimateJalapeno
{
    private SortingGroup shield;
    private int shieldRow;

    public GameObject shieldPrefab;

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
        if (shieldPrefab != null && board != null)
        {
            var go = Instantiate(shieldPrefab, transform.position + new Vector3(0.2f, 0f, 0f), Quaternion.identity, board.transform);
            shield = go.GetComponent<SortingGroup>();
            if (shield != null) shield.sortingLayerName = string.Format("plant{0}", Mathf.Clamp(thePlantRow, 0, 5));
        }
        shieldRow = thePlantRow;
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
    }

    public virtual void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        attributeCountdown = 8f;
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        foreach (var p in Lawnf.Get3x3Plants(thePlantColumn, thePlantRow))
        {
            if (p != null && p.thePlantHealth < p.thePlantMaxHealth) p.Recover(40);
        }
    }
    public override void DieEventMustExecute()
    {
        CreateParticle.SetParticle(11, transform.position, Mathf.Clamp(thePlantRow, 0, 5));
    }
    public virtual void DontSet()
    {
        UdpateSheildPosition();
    }
    protected override void LimCount()
    {
        if (GameAPP.theGameStatus != 0) return;
        if (Lawnf.GetPlantCount(thePlantType, board) > 10)
        {
            Lawnf.SetDroppedCard(transform.position + new Vector3(0f, 0.5f, 0f), thePlantType);
            if (InGameText.Instance != null)
                InGameText.Instance.ShowText("已达场上数量上限", 3.0f, -400f);
            Die(0);
        }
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
    public override void OnDeath()
    {
        if (board != null) new BoardAction(board).CreateFireLine(2, 1800);
    }
    public virtual void OnFixedUpdate()
    {
        UdpateSheildPosition();
    }
    public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
    {
        if (board != null)
        {
            PotEffects.CabbagePotEffect(this);
            PotEffects.MelonPotEffect(this);
        }
        Recover(20);
    }
    public override void RecoverAll()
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
    public virtual void SetTargetByMouse()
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
    public virtual void UdpateSheildPosition()
    {
        if (GameAPP.theGameStatus != 0 || shield == null) return;
        shieldRow = thePlantRow;
        shield.sortingLayerName = string.Format("plant{0}", Mathf.Clamp(shieldRow, 0, 5));
        shield.transform.position = transform.position + new Vector3(0.2f, 0f, 0f);
        shield.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
    }
}

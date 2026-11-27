using UnityEngine;

public class BigSunNut : BigWallNut
{
    private int scaleLevel;
    protected override void Awake()
    {
        base.Awake();
        attributeCountdown = 3f;
    }

    protected override void Start()
    {
        base.Start();
        if (transform.childCount > 1)
        {
            var glow = transform.GetChild(1);
            if (glow != null)
            {
                glow.gameObject.SetActive(true);
                if (glow.TryGetComponent<SpriteRenderer>(out var sr)) sr.enabled = true;
            }
        }
        thePlantMaxHealth = Mathf.Max(thePlantMaxHealth, 4000);
        thePlantHealth = Mathf.Min(thePlantMaxHealth, Mathf.Max(thePlantHealth, 4000));
        UpdateText();
    }
    protected virtual void AttributeEvent()
    {
        if (anim != null) anim.SetTrigger("Round");
    }
    protected virtual void Round() { }
    public virtual void Larger()
    {
        attributeCountdown = 4f;
        scaleLevel = Mathf.Min(6, scaleLevel + 1);
        float mult = 1f + scaleLevel * 0.12f;
        transform.localScale = new Vector3(mult, mult, 1f);
        AdjustPositionY(scaleLevel * 0.05f);
        thePlantMaxHealth += 400;
        Recover(400);
        if (board != null && CreateCoin.Instance != null)
            CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position);
        if (anim != null) anim.Play("BigSunNut_larger", 0, 0f);
    }
}

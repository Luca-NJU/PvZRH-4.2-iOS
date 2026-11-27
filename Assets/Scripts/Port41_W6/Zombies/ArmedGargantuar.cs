using System.Collections.Generic;
using UnityEngine;

public class ArmedGargantuar : Gargantuar
{
    private bool full1;

    public SpriteRenderer head;
    public List<Sprite> headSprites;
    public SpriteRenderer helmet;
    public List<Sprite> helmetSprites;

    private float _portSmashCooldown;

    protected override void Awake()
    {
        base.Awake();
        SetEyeType();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        if (_portSmashCooldown > 0f) _portSmashCooldown -= Time.deltaTime;
    }

    public override void AddPoisonLevel() { base.AddPoisonLevel(); }
    public virtual void AnimCrash2() { AnimCrash(); }
    public override void Buttered(float time = 4f, bool sprite = true) { base.Buttered(time, sprite); }
    public virtual void CrashPlant()
    {
        if (theStatus == 1 || board == null) return;
        foreach (var p in Lawnf.Get1x1Plants(Lawnf.GetColumnFromX(transform.position.x), theZombieRow))
        {
            if (p != null) { p.TakeDamage(20); break; }
        }
    }
    public virtual void FirstArmorBroken()
    {
        if (theFirstArmor != null) Lawnf.ChangeSprite(theFirstArmorHealth, Mathf.Max(1, theFirstArmorMaxHealth), theFirstArmor);
    }
    public override void KnockBack(float distance = 1f, int reason = 0)
    {
        AdjustPosition();
    }
    public virtual void SetEyeType()
    {
        full1 = Lawnf.TravelDebuff(1005);
        int idx = UnityEngine.Random.Range(0, Mathf.Max(1, headSprites != null ? headSprites.Count : 1));
        if (head != null && headSprites != null && headSprites.Count > 0)
            head.sprite = headSprites[idx % headSprites.Count];
        if (helmet != null && helmetSprites != null && helmetSprites.Count > 0)
            helmet.sprite = helmetSprites[idx % helmetSprites.Count];
    }
    public override void SetPoison(float time = 10f) { base.SetPoison(time); }
    public virtual void SetWeapon()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            var c = transform.GetChild(i);
            if (c != null && c.name.Contains("Weapon")) c.gameObject.SetActive(i == 0);
        }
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

    public new void AnimCrash()
    {
        base.AnimCrash();
        TriggerBossCrush();
    }

    protected override void BodyTakeDamage(int theDamage)
    {
        base.BodyTakeDamage(theDamage);
        Lawnf.ChangeSprite(theHealth, Mathf.Max(1f, theMaxHealth), gameObject);
    }
}

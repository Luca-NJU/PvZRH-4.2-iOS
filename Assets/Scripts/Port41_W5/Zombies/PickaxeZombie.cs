using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering;

public class PickaxeZombie : ConeZombie
{
    public Transform pickaxe;
    public Transform hat;
    public TextMeshPro progressText;
    public int pickaxeType;
    private SortingGroup textGroup;

    protected override void Awake()
    {
        base.Awake();
        if (progressText != null)
        {
            textGroup = progressText.GetComponent<SortingGroup>();
            if (textGroup != null) textGroup.sortAtRoot = true;
            progressText.gameObject.SetActive(false);
        }
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
    }

    public virtual void CancelAttack()
    {
        this.GetExtraState().digProgress = 0f;
        if (progressText != null) progressText.gameObject.SetActive(false);
    }
    public virtual void ChangeArmSpirte()
    {
        Lawnf.ChangeSprite(theHealth, Mathf.Max(1f, theMaxHealth), gameObject);
    }
    public virtual void ChangeStatus()
    {
        if (GameAPP.theGameStatus != 0) return;
    }
    protected override void FirstArmorBroken()
    {
        if (theFirstArmor != null) Lawnf.ChangeSprite(theFirstArmorHealth, Mathf.Max(1, theFirstArmorMaxHealth), theFirstArmor);
    }
    public float GetLevelSpeed(int health)
    {
        if (pickaxeType == 0) return health <= 16000 ? 50f : 10f;
        if (pickaxeType == 1) return health <= 4000 ? 50f : 10f;
        return 10f;
    }
    public virtual void GetLevelSpeed()
    {
        if (GameAPP.theGameStatus != 0) return;
        this.GetExtraState().digSpeed = GetLevelSpeed((int)theHealth);
    }
    public virtual void PlayEatSound2() { GameAPP.PlaySound(Random.Range(0, 3)); }
    public virtual void ZombieUpdate()
    {
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        var st = this.GetExtraState();
        if (theAttackTarget != null && theAttackTarget.TryGetComponent<Plant>(out var pl))
        {
            st.digProgress = Mathf.Min(1f, st.digProgress + GetLevelSpeed((int)theHealth) * 0.01f * Time.deltaTime);
            if (progressText != null)
            {
                progressText.gameObject.SetActive(true);
                progressText.text = $"{Mathf.RoundToInt(st.digProgress * 100f)}%";
                progressText.transform.position = pl.transform.position + new Vector3(0f, 0.5f, 0f);
            }
            if (textGroup != null) textGroup.sortingLayerName = $"zombie{theZombieRow}";
        }
        else if (progressText != null)
        {
            progressText.gameObject.SetActive(false);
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
}

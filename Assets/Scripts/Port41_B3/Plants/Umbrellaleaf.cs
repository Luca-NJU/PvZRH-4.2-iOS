using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class Umbrellaleaf : Plant
{
    public Bullet bullet;
    public SortingGroup _sortingGroup;
    public bool blocking;

    private float _cooldown;

    protected override void Awake()
    {
        base.Awake();
        _sortingGroup = GetComponent<SortingGroup>();
    }

    public virtual void BlockStart()
    {
        blocking = true;
        if (_sortingGroup == null) _sortingGroup = GetComponent<SortingGroup>();
        if (_sortingGroup != null)
        {
            _sortingGroup.sortingLayerName = "fog";
            _sortingGroup.sortAtRoot = true;
        }
    }

    public void BlockOver()
    {
        blocking = false;
        if (_sortingGroup == null) _sortingGroup = GetComponent<SortingGroup>();
        if (_sortingGroup != null)
        {
            _sortingGroup.sortingLayerName = "Default";
            _sortingGroup.sortAtRoot = false;
        }
    }

    public void AllBlockOver()
    {
        blocking = false;
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0)
        {
            return;
        }
        if (_cooldown > 0f)
        {
            _cooldown -= Time.deltaTime;
        }
        if (Board.Instance == null || Board.Instance.bulletArray == null)
        {
            return;
        }
        for (int i = Board.Instance.bulletArray.Count - 1; i >= 0; i--)
        {
            Bullet b = Board.Instance.bulletArray[i];
            if (b != null && b.isZombieBullet && Mathf.Abs(b.theBulletRow - thePlantRow) <= 1 && Vector2.Distance(b.transform.position, transform.position) <= 2.4f)
            {
                bullet = b;
                b.Die();
                Block();
                break;
            }
        }
    }

    public virtual void Block()
    {
        if (_cooldown <= 0f)
        {
            _cooldown = 0.25f;
            blocking = true;
            if (anim != null) anim.SetTrigger("block");
            if (isActiveAndEnabled) StartCoroutine(DelayBlock(bullet));
        }
    }

    public virtual void Block(Bullet bullet)
    {
        this.bullet = bullet;
        if (bullet != null) bullet.Die();
        Block();
    }

    protected virtual IEnumerator DelayBlock(Bullet bullet)
    {
        if (GameAPP.theGameStatus < -2) yield break;
        if (Time.timeScale < -1f) yield break;
        if (Board.Instance == null && Time.time < -1f) yield break;
        yield return new WaitForFixedUpdate();
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        if (bullet != null) bullet.Die();
    }

    public Plant UmbrellaPot => GetUmbrellaPot();
    protected Plant GetUmbrellaPot()
    {
        foreach (var p in Lawnf.Get1x1Plants(thePlantColumn, thePlantRow))
            if (p != null && p.isPot) return p;
        return null;
    }
}

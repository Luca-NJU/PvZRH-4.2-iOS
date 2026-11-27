using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class SuperLevatation : Zombie
{
    private LineRenderer lineRenderer;

    public GameObject LinePrefab;
    public ParticleSystem attrackParticle;

    protected override void Awake()
    {
        base.Awake();
        theStatus = 10;
        attributeCountDown = 2.0f;
        if (shoot != null) shoot.gameObject.SetActive(false);
        if (attrackParticle != null) attrackParticle.Stop();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        if (lineRenderer != null && shoot != null)
        {
            lineRenderer.SetPosition(0, shoot.position);
        }
    }

    public virtual void AnimShoot()
    {
        if (CreateBullet.Instance != null && Board.Instance != null)
        {
            var bGo = CreateBullet.Instance.SetBullet(transform.position.x - 0.5f, transform.position.y + 0.4f, theZombieRow, 0, 0);
            if (bGo != null && bGo.TryGetComponent<Bullet>(out var b)) { b.isZombieBullet = true; b.theBulletDamage = Mathf.Max(20, theAttackDamage); }
        }
    }
    public virtual void AttributeEvent()
    {
        Plant p = GetPlant();
        if (p != null)
        {
            p.TakeDamage(150);
            p.FlashOnce();
            GameAPP.PlaySound(127, 0.4f, 1f);
            if (LinePrefab != null)
            {
                var go = Instantiate(LinePrefab, transform.position, Quaternion.identity);
                if (go != null && go.TryGetComponent<LineRenderer>(out var lr))
                {
                    lr.SetPosition(0, transform.position + new Vector3(0f, 0.6f, 0f));
                    lr.SetPosition(1, p.transform.position);
                    StartCoroutine(LaserFade(lr));
                }
            }
        }
    }
    public override bool CanAttack(IDamageable target) => false;

    protected override void OnTriggerStay2D(Collider2D collision) { }

    public virtual void CanAttack()
    {
        var a = anim; if (a != null) a.SetBool("isAttacking", false); // 4.1 non-biting guard
    }
    public virtual Plant GetPlant()
    {
        if (this == null) return default;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        foreach (var p in Lawnf.GetAllPlants(board))
        {
        if (p != null && !TypeMgr.IsPickaxeStar(p.thePlantType)) return p;
        }
        return null;
    }
    private IEnumerator LaserFade(LineRenderer lr)
    {
        float timer = 0.4f;
        while (timer > 0f && lr != null)
        {
            timer -= Time.deltaTime;
            Color c = new Color(1f, 0.3f, 0.8f, Mathf.Clamp01(timer / 0.4f));
            lr.startColor = c;
            lr.endColor = c;
            yield return null;
        }
        if (lr != null) Destroy(lr.gameObject);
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

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        var cellPlants = Lawnf.Get1x1Plants(Column, theZombieRow);
        cellPlants.RemoveAll(p => p == null || TypeMgr.IsPickaxeStar(p.thePlantType));
        if (Lawnf.TravelDebuff(23))
        {
            foreach (var p in Lawnf.Get3x3Plants(Column, theZombieRow))
                if (p != null) p.FlashOnce();
        }
        AdjustPosition();
    }

    protected override void BodyTakeDamage(int theDamage)
    {
        base.BodyTakeDamage(theDamage);
        float maxHp = Mathf.Max(1f, theMaxHealth);
        if (Lawnf.ValueBetween(theHealth, 0f, maxHp * 0.67f))
        {
            for (int i = 0; i < Mathf.Min(transform.childCount, 2); i++)
            {
                var c = transform.GetChild(i);
                if (c != null && c.TryGetComponent<Renderer>(out var r) && c.name.Contains("arm"))
                    r.enabled = false;
            }
        }
        if (Lawnf.ValueBetween(theHealth, 0f, maxHp * 0.33f))
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                var c = transform.GetChild(i);
                if (c != null && c.name.Contains("outer"))
                    c.gameObject.SetActive(false);
            }
        }
    }

    public override void DestoryZombie()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        GameAPP.PlaySound(43, 0.5f, 1f);
        CreateParticle.SetParticle(34, transform.position, theZombieRow);
        Destroy(gameObject);
    }
}

using UnityEngine;
using UnityEngine.Rendering;

public class BungiZombie : Zombie
{
    public GameObject BungeeCord;
    public GameObject bungeeTarget;
    public int targetColumn;
    public SpriteRenderer s;
    public bool setZombie;
    public ZombieType theSetZombieType;

    public void SetZombie()
    {
        setZombie = true;
        theSetZombieType = Lawnf.GetRandomBungiType();
    }

    private const int BossDescent = 23;
    private const int BossAscent = 24;
    private bool _bossPayload;
    private float _bossGroundY;
    private bool _finished;

    internal void SetBossTarget(ZombieBoss source, int column)
    {
        _bossPayload = true;
        setZombie = false;
        targetColumn = column;
        var targets = Lawnf.GetAllPlants(source.board);
        targets.RemoveAll(p => p == null || p.thePlantHealth <= 0 || p.thePlantColumn != column);
        theZombieRow = targets.Count == 0 ? Random.Range(0, source.board.roadNum)
            : targets[Random.Range(0, targets.Count)].thePlantRow;
    }

    private float _descendTimer = 2.0f;

    protected override void Awake()
    {
        base.Awake();
        theStatus = 7;
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        if (_bossPayload)
        {
            UpdateBossPayload();
            return;
        }

        if (_finished) return;
        _descendTimer -= Time.deltaTime;
        if (_descendTimer <= 0f)
        {
            _finished = true;
            if (FindUmbrellaNearby())
            {
                Blocked();
            }
            else
            {
                if (anim != null) anim.SetTrigger("steal");
                AnimCatch();
            }
        }
    }

    private void UpdateBossPayload()
    {
        var position = transform.position;
        if (theStatus == BossDescent && !_finished)
        {
            position.y = Mathf.MoveTowards(position.y, _bossGroundY + 0.5f, 10.8f * Time.deltaTime);
            transform.position = position;
            if (position.y > _bossGroundY + 0.5f) return;
            foreach (var nearby in Lawnf.Get3x3Plants(targetColumn, theZombieRow))
            {
                if (nearby == null || nearby.thePlantHealth <= 0) continue;
                if (nearby is BloverUmbrella blover && nearby.thePlantColumn == targetColumn && nearby.thePlantRow == theZombieRow)
                {
                    GameAPP.PlaySound(106, 0.5f, 1f);
                    blover.GetComponent<Animator>()?.SetTrigger("block");
                    Blocked();
                    return;
                }
                if (nearby is Umbrellaleaf umbrella && umbrella.thePlantSpeed > 0f)
                {
                    umbrella.Block();
                    Blocked();
                    return;
                }
            }

            _finished = true;
            if (anim != null) anim.SetTrigger("steal");
            else AnimCatch();
        }
        else if (theStatus == BossAscent)
        {
            transform.position += Vector3.up * (15.6f * Time.deltaTime);
            if (transform.position.y > 10f) Die(2);
        }
    }

    private bool FindUmbrellaNearby()
    {
        if (Board.Instance == null || Board.Instance.plantArray == null) return false;
        foreach (GameObject pGo in Board.Instance.plantArray)
        {
            if (pGo != null && pGo.TryGetComponent<Umbrellaleaf>(out var u))
            {
                if (Mathf.Abs(u.thePlantRow - theZombieRow) <= 1 && Vector2.Distance(pGo.transform.position, transform.position) <= 2.6f)
                {
                    u.Block();
                    return true;
                }
            }
        }
        return false;
    }

    public void Blocked()
    {
        if (setZombie && CreateZombie.Instance != null)
        {
            CreateZombie.Instance.SetZombie(0, theZombieRow, (int)theSetZombieType, transform.position.x, false);
        }
        Die(2);
    }

    public void AnimCatch()
    {
        if (_bossPayload)
        {
            if (theStatus != BossDescent || !_finished) return;
            var victims = Lawnf.Get1x1Plants(targetColumn, theZombieRow);
            victims.RemoveAll(p => !Stealable(p) || p.thePlantHealth <= 0);
            if (victims.Count > 0)
            {
                victims[Random.Range(0, victims.Count)].Die(5);
                GameAPP.PlaySound(62, 0.5f, 1f);
            }
            if (TryGetComponent<Collider2D>(out var collider)) collider.enabled = false;
            theStatus = BossAscent;
            return;
        }

        if (FindUmbrellaNearby())
        {
            Blocked();
            return;
        }
        if (Board.Instance != null && Board.Instance.plantArray != null)
        {
            Plant victim = null;
            float bestD = float.MaxValue;
            foreach (GameObject pGo in Board.Instance.plantArray)
            {
                if (pGo != null && pGo.TryGetComponent<Plant>(out var p) && p.thePlantRow == theZombieRow)
                {
                    float d = Vector2.Distance(pGo.transform.position, transform.position);
                    if (d <= 1.2f && (p.isPumpkin || d < bestD))
                    {
                        bestD = d;
                        victim = p;
                        if (p.isPumpkin) break;
                    }
                }
            }
            if (victim != null)
            {
                victim.Die();
            }
        }
        if (setZombie && CreateZombie.Instance != null)
        {
            CreateZombie.Instance.SetZombie(0, theZombieRow, (int)theSetZombieType, transform.position.x, false);
        }
        Die(2);
    }

    public virtual void Scream()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        GameAPP.PlaySound(Random.Range(8, 10), 0.5f, 1f);
    }

    public override long GetDamage(long theDamage, DamageType theDamageType, bool fix = false, MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        if (Lawnf.TravelDebuff(20)) theDamage = (long)(theDamage * 0.7f);
        return base.GetDamage(theDamage, theDamageType, fix, fromType);
    }

    public virtual bool Stealable(Plant plant)
    {
        if (this == null) return default;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        return plant != null && !TypeMgr.IsCaltrop((MixData.PlantType)plant.thePlantType);
    }

    public virtual bool FindUmbrella()
    {
        if (this == null) return default;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        return FindUmbrellaNearby();
    }

    public virtual void SetTarget()
    {
        var plants = Lawnf.GetAllPlants(board);
        var stealable = new System.Collections.Generic.List<Plant>();
        foreach (var p in plants) if (Stealable(p)) stealable.Add(p);
        if (stealable.Count > 0)
        {
            var picked = stealable[Random.Range(0, stealable.Count)];
            bungeeTarget = picked.gameObject;
            targetColumn = picked.thePlantColumn;
            theZombieRow = picked.thePlantRow;
            MoveToTarget();
        }
    }

    public virtual void GetZombiePlace()
    {
        targetColumn = Random.Range(3, 8);
        theZombieRow = Random.Range(0, Mathf.Max(1, board != null ? board.roadNum : 5));
        MoveToTarget();
    }

    public virtual void MoveToTarget()
    {
        float x = Lawnf.GetBoxXFromColumn(targetColumn);
        float y = Mouse.Instance != null ? Mouse.Instance.GetLandY(x, theZombieRow) : Lawnf.GetBoxYFromRow(theZombieRow);
        transform.position = new Vector3(x, y + 4f, transform.position.z);
        UnitVisualEffectBridge.GetOrAdd(gameObject).SetSortingLayerAndOrder($"zombie{Mathf.Clamp(theZombieRow, 0, 5)}", 200);
        AdjustPosition();
    }

    public virtual void BungeeTargetPositonUpdate()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        if (bungeeTarget != null)
        bungeeTarget.transform.position = transform.position;
        GameAPP.PlaySound(50, 0.5f, 1f);
    }

    public virtual void AnimPutZombie()
    {
        if (setZombie && CreateZombie.Instance != null)
        {
            var go = CreateZombie.Instance.SetZombie(theZombieRow, (int)theSetZombieType, transform.position.x, false);
            if (go != null && go.TryGetComponent<Zombie>(out var nz) && board != null)
                board.SetHealthInTravel(nz);
        }
    }

    public virtual void PositionUpdate()
    {
        float landY = Mouse.Instance != null ? Mouse.Instance.GetLandY(transform.position.x, theZombieRow) : Lawnf.GetBoxYFromRow(theZombieRow);
        if (transform.position.y > landY)
        {
            transform.position += Vector3.down * (6f * Time.deltaTime);
            if (transform.position.y <= landY)
            {
                if (!FindUmbrella()) AnimCatch();
                else Die(2);
            }
        }
    }

    protected override void Start()
    {
        base.Start();
        Scream();
        if (_bossPayload)
        {
            theStatus = BossDescent;
            bungeeTarget?.SetActive(false);
            float x = Lawnf.GetBoxXFromColumn(targetColumn);
            _bossGroundY = board?.SceneLayout?.HeightAtX(theZombieRow, x)
                ?? (Mouse.Instance != null ? Mouse.Instance.GetLandY(x, theZombieRow) : Lawnf.GetBoxYFromRow(theZombieRow));
            transform.position = new Vector3(x, 10f, transform.position.z);
            UnitVisualEffectBridge.GetOrAdd(gameObject).SetSortingLayerAndOrder($"zombie{board?.VisualRow(theZombieRow) ?? theZombieRow}", 200);
            return;
        }
        if (setZombie) GetZombiePlace();
        else SetTarget();
    }
}

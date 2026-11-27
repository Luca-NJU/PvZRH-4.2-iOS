using System.Collections;
using UnityEngine;

public class Grave : GridItem, IDamageable
{
    public float health = 800f;

    [SerializeReference]
    private IEffect ability;

    public int Row => theItemRow;
    public Team Team { get; set; } = Team.AI;
    public override bool CanPlant(int seedType) => IsRetiring || seedType == 239 || seedType == 361;

    protected override void Start()
    {
        base.Start();
        if (itemType == 0)
        {
            theItemType = GridItemType.Grave;
            itemType = (int)GridItemType.Grave;
        }
        if (!TryGetComponent<Collider2D>(out var collider))
        {
            var box = gameObject.AddComponent<BoxCollider2D>();
            var scale = transform.lossyScale;
            box.size = new Vector2(0.85f / Mathf.Max(0.01f, Mathf.Abs(scale.x)),
                1.1f / Mathf.Max(0.01f, Mathf.Abs(scale.y)));
            box.isTrigger = true;
            collider = box;
        }
        if (board != null && board.boardTag.isBrick)
        {
            collider.isTrigger = false;
            if (!TryGetComponent<Rigidbody2D>(out var body))
                body = gameObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            var material = Resources.Load<PhysicsMaterial2D>("Board/Game/BrickGame/paddle");
            body.sharedMaterial = material;
            collider.sharedMaterial = material;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (IsRetiring || !collision.TryGetComponent<Bullet>(out var bullet)
            || bullet.hasHitTarget || bullet.isZombieBullet || bullet.theMovingWay == (int)BulletMoveWay.Throw)
            return;

        bool crossLane = bullet.FreeAim || bullet.theMovingWay == (int)BulletMoveWay.SuperGatling;
        if (!crossLane && bullet.theBulletRow != Row)
            return;

        int damage = bullet.Damage;
        bullet.hasHitTarget = true;
        bullet.HitLand();
        TakeDamage(damage);
    }

    public void TakeDamage(int value, IDamageMaker damageFrom, DamageType damageType = DamageType.Normal,
        int reportType = -1, bool fix = false) => TakeDamage(value);

    public void TakeDamage(int value)
    {
        if (value <= 0 || IsRetiring)
            return;
        ability?.Main();
        health = Mathf.Max(0f, health - value);
        if (health <= 0f)
            Die();
    }

    private void FixedUpdate()
    {
        if (!IsRetiring) ability?.OnFixedUpdate();
    }

    protected override void DieEvent()
    {
        board?.gridSystem?.RemoveGrave(theItemColumn, theItemRow);
        if (board != null && board.boardTag.isBrick && BrickManager.Instance != null)
            BrickManager.Instance.OnGraveDestroyed(this);
        if (!Application.isPlaying)
            return;
        var effect = GameAPP.particlePrefab[(int)ParticleType.GraveSplat];
        if (effect != null)
            Instantiate(effect, transform.position, Quaternion.identity, board != null ? board.transform : null);
    }

    public void SetZombie()
    {
        if (IsRetiring || CreateZombie.Instance == null) return;
        var activeBoard = board ?? Board.Instance;
        int wave = activeBoard != null ? activeBoard.theWave : 1;
        int zType = activeBoard != null && activeBoard.boardTag.rogueShooting
            ? (int)GameLevel.RogueShooting.ShootingManager.GetZombieType(wave)
            : 0;
        CreateZombie.Instance.SetZombie(0, theItemRow, zType, transform.position.x, false);
    }

    private IEnumerator MoveAndSummonZombie()
    {
        Vector3 start = transform.position;
        Vector3 up = start + new Vector3(0f, 0.2f, 0f);
        float elapsed = 0f;
        while (elapsed < 0.35f && !IsRetiring)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(start, up, elapsed / 0.35f);
            yield return null;
        }
        if (!IsRetiring) SetZombie();
        elapsed = 0f;
        while (elapsed < 0.25f && !IsRetiring)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(up, start, elapsed / 0.25f);
            yield return null;
        }
        if (!IsRetiring) transform.position = start;
    }
}

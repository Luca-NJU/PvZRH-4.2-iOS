using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class LittleSquash : MonoBehaviour
{
    private enum Status { Idle, StartingJump, Jumping, Crashing, Retired }

    private const float MoveSpeed = 13f;
    private const float RecoveryTime = 0.3f;
    private Status status;
    private float timer = RecoveryTime;
    private LayerMask zombieLayer;
    private Animator anim;
    private Vector3 jumpTargetPosition;
    private int crashCount;

    public Transform axis;
    public int theRow;
    public int theDamage;
    [SerializeField] private int thePlantType = -1;
    public Board board;
    public int maxCrashCount;

    protected virtual void Awake()
    {
        if (axis == null) axis = transform.Find("axis");
        anim = GetComponent<Animator>();
        zombieLayer = LayerMask.GetMask("Zombie");
    }

    protected virtual void Start()
    {
        Plant parentPlant = GetComponentInParent<Plant>();
        if (thePlantType < 0 && parentPlant != null) thePlantType = parentPlant.thePlantType;
        if (board == null) board = parentPlant != null ? parentPlant.board : GetComponentInParent<Board>();
        if (board == null) board = Board.Instance;
        if (maxCrashCount <= 0) maxCrashCount = 2;
        if (theDamage <= 0) theDamage = 900;
        if (board == null) return;
        Vector3 ground = AxisPosition;
        ground.y = board.SceneLayout?.HeightAtX(theRow, ground.x)
            ?? (Mouse.Instance != null ? Mouse.Instance.GetLandY(ground.x, theRow) : ground.y);
        AdjustPosition(ground);
        if (TryGetComponent<SortingGroup>(out var sortingGroup))
            sortingGroup.sortingLayerName = $"plant{board.VisualRow(theRow)}";
    }

    private Vector3 AxisPosition => axis != null ? axis.position : transform.position;

    public virtual void AdjustPosition(Vector3 targetPosition)
    {
        transform.position += targetPosition - AxisPosition;
    }

    public virtual void AdjustPosition() => AdjustPosition(transform.position);

    public virtual void AnimCrash()
    {
        if (status != Status.Crashing || board == null || GameAPP.theGameStatus != 0) return;

        var hitZombies = new HashSet<Zombie>();
        foreach (Collider2D contact in Physics2D.OverlapCircleAll(AxisPosition, 0.5f, zombieLayer))
        {
            if (BulletHitFilter.TryResolveZombie(contact, out var target) && target.board == board
                && target.theZombieRow == theRow && !target.isMindControlled && !target.IsAwaitingVisibleEntrance
                && !Lawnf.InDodgeStatus(target) && hitZombies.Add(target))
                target.TakeSourcedDamage(DamageType.NormalAll, theDamage, (MixData.PlantType)thePlantType);
        }

        GameAPP.PlaySound(74);
        CrashEvent();
    }

    public virtual void AnimJump()
    {
        if (status == Status.StartingJump) status = Status.Jumping;
    }

    public virtual void AnimShoot() => GameAPP.PlaySound(Random.Range(3, 5));

    public virtual void CrashEvent()
    {
        if (status != Status.Crashing) return;
        if (++crashCount >= maxCrashCount)
        {
            LastEvent();
            return;
        }

        if (thePlantType == (int)MixData.PlantType.NuclearSquash)
            board?.boardAction?.CreateCherryExplode(AxisPosition, theRow, damage: theDamage, fromType: thePlantType);
        status = Status.Idle;
        timer = RecoveryTime;
    }

    public virtual void Die()
    {
        LastEvent();
    }

    public virtual void LastEvent()
    {
        if (status == Status.Retired) return;
        status = Status.Retired;

        if (board != null && thePlantType == (int)MixData.PlantType.NuclearSquash)
        {
            Vector3 position = AxisPosition;
            board.boardAction?.CreateCherryExplode(position, theRow, damage: theDamage, fromType: thePlantType);
            if (board == Board.Instance && GameAPP.bulletPrefab[181] != null)
            {
                for (int angle = 0; angle < 360; angle += 30)
                {
                    Vector2 heading = Quaternion.Euler(0f, 0f, angle) * Vector3.right;
                    var shot = Port41BulletHelper.SpawnDirectionalBullet(position.x, position.y,
                        theRow, heading, 181, theDamage, 10f, rotateRoot: true);
                    if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
                        bullet.fromType = (MixData.PlantType)thePlantType;
                }
            }
        }
        Destroy(gameObject);
    }

    public virtual void NextStatus()
    {
        if (status != Status.Idle || timer > 0f) return;
        Zombie target = SearchZombie();
        if (target == null) return;

        jumpTargetPosition = target.shadow != null ? target.shadow.transform.position : target.transform.position;
        jumpTargetPosition.z = AxisPosition.z;
        status = Status.StartingJump;
        if (anim != null) anim.SetTrigger("jump");
        else AnimJump();
    }

    public virtual void PositionUpdate()
    {
        if (status != Status.Jumping) return;
        Vector3 position = Vector3.MoveTowards(AxisPosition, jumpTargetPosition, MoveSpeed * Time.deltaTime);
        AdjustPosition(position);
        if ((position - jumpTargetPosition).sqrMagnitude > 0.0001f) return;

        status = Status.Crashing;
        if (anim != null) anim.SetTrigger("pop");
        else AnimCrash();
    }

    public virtual Zombie SearchZombie()
    {
        foreach (Collider2D contact in Physics2D.OverlapCircleAll(AxisPosition, 1.5f, zombieLayer))
        {
            if (BulletHitFilter.TryResolveZombie(contact, out var target) && target.board == board
                && target.theZombieRow == theRow && !target.isMindControlled && !target.IsAwaitingVisibleEntrance
                && Lawnf.InLandStatus(target) && !Lawnf.InDodgeStatus(target))
                return target;
        }
        return null;
    }

    protected virtual void Update()
    {
        if (GameAPP.theGameStatus != 0) return;
        timer -= Time.deltaTime;
        NextStatus();
        PositionUpdate();
    }
}

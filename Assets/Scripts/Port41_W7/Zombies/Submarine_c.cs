using UnityEngine;

public class Submarine_c : Submarine_b
{
    public Transform shoot2;

    protected override void Awake()
    {
        base.Awake();
        theStatus = 7;
    }

    public override void AttributeEvent()
    {
        if (theStatus == 0) anim?.SetTrigger("shoot");
        attributeCountDown = 1.5f;
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (GameAPP.theGameStatus != 0 || theStatus == 1 || board == null || shadow == null ||
            shadow.transform.position.x >= Lawnf.GetBoxXFromColumn(board.columnNum - 1))
            return;

        bool rise = !isMindControlled && SearchPlant() != null;
        ChangeStatus(rise ? 0 : 7);
        anim?.SetBool("rise", rise);
    }

    private Plant SearchPlant()
    {
        if (board == null || shadow == null) return null;
        var grid = board.EnsureGridSystem();
        float x = shadow.transform.position.x;
        for (int column = 0; column < board.columnNum; column++)
        {
            var cell = grid?.GetGrid(column, theZombieRow);
            if (cell == null) continue;
            foreach (var plant in cell.plants)
            {
                if (plant != null && !plant.isFly && plant.shadow != null && plant.shadow.transform.position.x < x)
                    return plant;
            }
        }
        return null;
    }

    public override void AnimShoot()
    {
        if (GameAPP.theGameStatus != 0 || theStatus != 0 || isMindControlled) return;
        var target = SearchPlant();
        if (target == null) return;

        Vector2 targetPosition = target.shadow.transform.position;
        if (shoot != null) SetBullet(shoot.position, targetPosition + Vector2.left * 0.5f);
        if (shoot2 != null) SetBullet(shoot2.position, targetPosition + Vector2.right * 0.5f);
    }

    public virtual void SetBullet() => AnimShoot();

    public virtual void SetBullet(Vector2 startPosition, Vector2 targetPosition)
    {
        if (board == null || CreateZombie.Instance == null) return;
        var instance = CreateZombie.Instance.SpawnCombatZombie(theZombieRow, (int)ZombieType.ProjectileZombie,
            startPosition.x, mindControlled: false);
        if (instance == null || !instance.TryGetComponent<ProjectileZombie>(out var projectile)) return;

        const float flightTime = 2.5f;
        const float gravity = 5f;
        projectile.transform.position = (Vector3)startPosition;
        projectile.v = Lawnf.CalculateProjectileWithGravity(startPosition, targetPosition, flightTime, gravity);
        projectile.a = new Vector2(0f, -gravity);
    }
}

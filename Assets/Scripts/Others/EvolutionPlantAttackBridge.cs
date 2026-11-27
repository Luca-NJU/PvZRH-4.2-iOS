using System.Reflection;
using UnityEngine;
using UnityEngine.Scripting;

// Connect the authored walk/attack states to the board and keep their gameplay events.
internal sealed class EvolutionPlantAttackBridge : MonoBehaviour
{
    private static readonly int Walk = Animator.StringToHash("walk");
    private static readonly int IsAttacking = Animator.StringToHash("isAttacking");
    private static readonly MethodInfo LegionShot = typeof(Leigon).GetMethod(
        "FirePortBullet", BindingFlags.Instance | BindingFlags.NonPublic);
    private static readonly object[] DefaultShotOffset = { 0 };

    private Plant plant;
    private Animator animator;
    private Leigon legion;
    private bool started;

    private void Awake()
    {
        plant = GetComponent<Plant>();
        animator = GetComponent<Animator>();
        legion = plant as Leigon;
    }

    private void Update()
    {
        if (!CanAttack() || animator == null || !animator.isInitialized || animator.runtimeAnimatorController == null)
            return;

        if (!started)
        {
            // The supplied controllers enter idle by default; their gameplay transitions start from walk.
            if (!animator.HasState(0, Walk))
                return;
            animator.Play(Walk, 0, 0f);
            started = true;
        }

        animator.SetBool(IsAttacking, HasTargetInLane());
    }

    private bool CanAttack()
    {
        return GameAPP.theGameStatus == (int)GameAPP.GameStatus.InGame && plant != null
            && plant.thePlantHealth > 0 && plant.board != null && plant.board == Board.Instance;
    }

    private bool HasTargetInLane()
    {
        float x = plant.transform.position.x;
        foreach (var candidate in plant.board.zombieArray)
        {
            if (candidate == null || !candidate.activeInHierarchy || !candidate.TryGetComponent<Zombie>(out var zombie)
                || zombie.isMindControlled || zombie.theHealth <= 0 || zombie.IsAwaitingVisibleEntrance
                || zombie.theZombieRow != plant.thePlantRow || zombie.theStatus == 1
                || zombie.theStatus == 3 || zombie.theStatus == 7 || zombie.theStatus == 9
                || TypeMgr.IsAirborneZombie(zombie))
                continue;

            float distance = zombie.transform.position.x - x;
            if (distance >= -1.2f && distance <= 14f)
                return true;
        }
        return false;
    }

    [Preserve]
    public void AnimAttack()
    {
        // SnowBird already handles this event. Legion's authored clip lacks its receiver.
        if (legion != null && CanAttack() && HasTargetInLane())
            LegionShot?.Invoke(legion, DefaultShotOffset);
    }
}

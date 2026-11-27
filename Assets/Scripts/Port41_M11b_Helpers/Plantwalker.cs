using System.Collections.Generic;
using UnityEngine;

public class Plantwalker : Plant
{
    public List<Zombie> zombies = new List<Zombie>();
    protected bool animDie;
    protected bool startMove;
    public float speed = 1.2f;
    public bool Reverse;

    protected virtual void RotationUpdate()
    {
        if (targetZombie != null)
            Reverse = targetZombie.transform.position.x < transform.position.x;
        SetRotation(Quaternion.identity);
    }

    protected override void Awake() { base.Awake(); }
    protected virtual void AttributeEvent()
    {
        var nz = Lawnf.GetNearestZombie(transform.position, thePlantRow, 3.5f);
        if (nz != null && nz.theStatus != 1) nz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40));
    }
    public virtual void OnCreate(int theColumn, int theRow)
    {
        thePlantColumn = Mathf.Clamp(theColumn, 0, 8);
        thePlantRow = Mathf.Clamp(theRow, 0, 5);
    }
    protected virtual void OnFixedUpdate()
    {
        RotationUpdate();
        if (GameAPP.theGameStatus != 0 || animDie) return;
        TrySearchZombie();
        UpdateGetTargetZombie();
        if (targetZombie != null && targetZombie.theStatus != 1 && !targetZombie.isMindControlled)
        {
            float dirX = targetZombie.transform.position.x >= transform.position.x ? 1f : -1f;
            float moveX = transform.position.x + dirX * speed * Time.fixedDeltaTime;
            float minX = Lawnf.GetBoxXFromColumn(0);
            float maxX = Lawnf.GetBoxXFromColumn(9);
            transform.position = new Vector3(Mathf.Clamp(moveX, minX, maxX), transform.position.y, transform.position.z);
            thePlantColumn = Mathf.Clamp(Lawnf.GetColumnFromX(transform.position.x), 0, 9);
        }
    }
    public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
    {
        thePlantColumn = newColumn;
        thePlantRow = newRow;
        if (Mouse.Instance != null)
        {
            float x = Mouse.Instance.GetBoxXFromColumn(newColumn);
            float y = Mouse.Instance.GetLandY(x, newRow);
            transform.position = new Vector3(x, y, transform.position.z);
        }
    }

    protected bool WalkerCanAttack(Zombie zombie)
    {
        return zombie != null && zombie.theStatus != 1 && !zombie.isMindControlled;
    }

    protected virtual void AnimAttack()
    {
        var nz = Lawnf.GetNearestZombie(transform.position, thePlantRow, 3.5f);
        if (nz != null && nz.theStatus != 1) nz.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 60));
    }
    protected virtual void AttackZombie(Zombie zombie)
    {
        if (WalkerCanAttack(zombie)) zombie.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40));
    }
    protected virtual void TrySearchZombie()
    {
        if (board == null || board.zombieArray == null) return;
        Zombie best = null;
        float bestDist = float.MaxValue;
        foreach (var go in board.zombieArray)
        {
            if (go == null || !go.TryGetComponent<Zombie>(out var z) || z.theStatus == 1 || z.isMindControlled) continue;
            if (z.theZombieRow != thePlantRow) continue;
            float d = Vector2.Distance(transform.position, z.transform.position);
            if (d < bestDist) { bestDist = d; best = z; }
        }
        targetZombie = best;
    }
    protected virtual void UpdateGetTargetZombie()
    {
        zombies.RemoveAll(z => z == null || z.theStatus == 1 || z.isMindControlled);
        if (targetZombie == null || targetZombie.theStatus == 1 || targetZombie.isMindControlled)
            targetZombie = zombies.Count > 0 ? zombies[0] : null;
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.TryGetComponent<Zombie>(out var z) && !zombies.Contains(z))
            zombies.Add(z);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision != null && collision.TryGetComponent<Zombie>(out var z))
            zombies.Remove(z);
    }

    private void SetRotation(Quaternion target)
    {
        Vector3 pos = transform.position;
        if (transform.rotation != target)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, Time.fixedDeltaTime * 360f);
        }
        float scaleX = Reverse ? -Mathf.Abs(transform.localScale.x) : Mathf.Abs(transform.localScale.x);
        if (!Mathf.Approximately(transform.localScale.x, scaleX))
        {
            transform.localScale = new Vector3(scaleX, transform.localScale.y, transform.localScale.z);
        }
        transform.position = pos;
    }
}

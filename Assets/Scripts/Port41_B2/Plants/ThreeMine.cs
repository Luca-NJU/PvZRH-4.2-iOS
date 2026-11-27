using System.Collections.Generic;
using UnityEngine;

public class ThreeMine : Shooter
{
    public Transform shoot;
    public Transform shoot2;
    private bool _armed;
    private bool _exploded;
    private bool IsRaised => _armed && this.GetPlantStatus() == PlantStatus.Potato_raised;

    protected override void Awake()
    {
        base.Awake();
        attributeCountdown = Random.Range(14f, 16f);
    }

    protected override void Update()
    {
        base.Update();
        if (attributeCountdown <= 0f)
            AttributeEvent();
    }

    protected override GameObject SearchZombie()
    {
        if (!IsRaised || _exploded || board == null || board.zombieArray == null) return null;

        float origin = shadow != null ? shadow.transform.position.x : transform.position.x;
        float entrance = IOSDisplayAdapter.UsesLetterbox
            ? Mathf.Max(9.2f, CreateZombie.GetDefaultEntranceX(board) + 0.05f) : 9.2f;
        foreach (GameObject item in board.zombieArray)
        {
            if (item == null || !item.TryGetComponent<Zombie>(out var zombie)
                || zombie.board != board || Mathf.Abs(zombie.theZombieRow - thePlantRow) > 1
                || !SearchUniqueZombie(zombie))
                continue;

            float x = zombie.shadow != null ? zombie.shadow.transform.position.x : zombie.transform.position.x;
            if (x > origin && x < entrance)
                return item;
        }
        return null;
    }

    public override GameObject AnimShoot()
    {
        if (!IsRaised || _exploded || board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive())
            return null;

        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, shoot, new Vector3(0.4f, 0.3f, 0f));
        float ground = board.SceneLayout?.HeightAtX(thePlantRow, origin.x) ?? Lawnf.GetBoxYFromRow(thePlantRow);
        float shootHeight = origin.y - ground;
        int damage = attackDamage > 0 ? attackDamage : this.CalculateAttackDamage(40);
        GameAPP.PlaySound(Random.Range(3, 5));
        GameObject center = null;
        for (int row = Mathf.Max(0, thePlantRow - 1); row <= Mathf.Min(board.roadNum - 1, thePlantRow + 1); row++)
        {
            float y = (board.SceneLayout?.HeightAtX(row, origin.x) ?? Lawnf.GetBoxYFromRow(row)) + shootHeight;
            GameObject projectile = Port41BulletHelper.SpawnBullet(origin.x, y, row, 7, 0, damage);
            if (projectile != null && projectile.TryGetComponent<Bullet>(out var bullet))
                bullet.fromType = (MixData.PlantType)thePlantType;
            if (row == thePlantRow)
                center = projectile;
        }
        return center;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!IsRaised || _exploded || board == null || GameAPP.theGameStatus != 0
            || !this.IsPlantActive() || !BulletHitFilter.TryResolveZombie(collision, out var zombie)
            || zombie.board != board || zombie.theZombieRow != thePlantRow
            || !BulletHitFilter.CanHitGroundZombie(zombie))
            return;

        Explode();
    }

    public virtual void AttributeEvent()
    {
        if (_armed || _exploded || board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive())
            return;

        _armed = true;
        if (anim != null && anim.runtimeAnimatorController != null)
        {
            this.SetPlantStatus(PlantStatus.Potato_rising);
            anim.SetTrigger("rise");
        }
        else
        {
            this.SetPlantStatus(PlantStatus.Potato_raised);
        }
        GameAPP.PlaySound(48, 0.5f, 1f);
        ParticleManager.Instance?.SetParticle(9, transform.position, thePlantRow);
    }

    public virtual void Explode()
    {
        if (_exploded || board == null) return;
        _exploded = true;
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(8, transform.position, thePlantRow);
        GameAPP.PlaySound(47, 0.5f, 1f);
        ScreenShake.TriggerShake(0.1f);
        var damaged = new HashSet<Zombie>();
        foreach (var contact in Physics2D.OverlapCircleAll(transform.position, 2.2f, zombieLayer))
        {
            if (!BulletHitFilter.TryResolveZombie(contact, out var zombie) || zombie.board != board
                || zombie.theZombieRow != thePlantRow || !BulletHitFilter.CanHitGroundZombie(zombie)
                || !damaged.Add(zombie))
                continue;

            zombie.TakeSourcedDamage(DamageType.Explode, 1800, (MixData.PlantType)thePlantType);
        }
        Die();
    }

    public override void Crashed()
    {
        if (TravelRoguePlant.HasCrushProtection(this)) return;
        Explode();
    }
}

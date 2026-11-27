using UnityEngine;
using UnityEngine.Rendering;

public class PeaFume : Shooter
{
    public Transform shoot;
    public Transform shoot2;
    public SortingGroup fume;
    private bool _shooting;

    protected override GameObject SearchZombie()
    {
        if (board == null) return null;
        foreach (GameObject item in board.zombieArray)
        {
            if (item == null) continue;
            Zombie z = item.GetComponent<Zombie>();
            if (z != null && z.theZombieRow == thePlantRow && z.shadow.transform.position.x > shadow.transform.position.x && z.shadow.transform.position.x < 9.2f && SearchUniqueZombie(z))
            {
                return item;
            }
        }
        return null;
    }

    public void StartShooting()
    {
        if (_shooting || board == null || GameAPP.theGameStatus != 0 || !this.IsPlantActive())
            return;

        _shooting = true;
        if (fume != null) fume.sortingLayerName = $"particle{board.VisualRow(thePlantRow)}";
        AnimShoot();
    }

    public virtual void EndShooting()
    {
        _shooting = false;
    }

    private void OnDisable()
    {
        _shooting = false;
    }

    public override GameObject AnimShoot()
    {
        if (board == null) return null;
        Vector3 pos = Port41BulletHelper.GetShootOrigin(transform, shoot, new Vector3(0.4f, 0.4f, 0f));
        if (GameAPP.particlePrefab[19] != null)
        {
            var go = Object.Instantiate(GameAPP.particlePrefab[19], pos, Quaternion.Euler(0f, 90f, 0f), board.transform);
            if (go.TryGetComponent<ParticleSystem>(out var ps))
            {
                ps.GetComponent<Renderer>().sortingLayerName = $"particle{thePlantRow}";
            }
        }
        GameAPP.PlaySound(58);
        foreach (GameObject item in board.zombieArray)
        {
            if (item == null) continue;
            Zombie z = item.GetComponent<Zombie>();
            if (z != null && z.theZombieRow == thePlantRow && z.shadow.transform.position.x >= shadow.transform.position.x && SearchUniqueZombie(z))
            {
                z.TakeDamage(1, 20);
            }
        }
        foreach (Bullet b in board.bulletArray)
        {
            if (b != null && !b.isZombieBullet && b.theBulletRow == thePlantRow && b.transform.position.x > transform.position.x)
            {
                b.theBulletDamage += 10;
            }
        }
        return null;
    }

    protected virtual void AddDamage()
    {
        foreach (var contact in Physics2D.OverlapCircleAll(transform.position, 2.2f, zombieLayer))
        {
            if (!BulletHitFilter.TryResolveZombie(contact, out var zombie) || zombie.board != board
                || zombie.theZombieRow != thePlantRow || !BulletHitFilter.CanHitGroundZombie(zombie))
                continue;

            zombie.TakeSourcedDamage(DamageType.Normal, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 20),
                (MixData.PlantType)thePlantType);
            break;
        }
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (_shooting && this.IsPlantActive() && board != null && GameAPP.theGameStatus == 0)
            AddDamage();
    }

    protected virtual Bullet Shoot1()
    {
        if (board == null || GameAPP.theGameStatus != 0) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80);
        Transform sTr = transform.Find("Shoot") ?? transform.Find("shoot");
        Vector3 pos = sTr != null ? sTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 9, 0, dmg);
        if (go != null && go.TryGetComponent<Bullet>(out var b)) b.theMovingWay = 0;
        GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
        return go != null ? go.GetComponent<Bullet>() : null;
    }
}

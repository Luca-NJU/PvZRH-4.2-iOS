using UnityEngine;

public class Cabbage : Shooter
{
    protected virtual int GetBulletType()
    {
        return 52;
    }

    protected override GameObject SearchZombie()
    {
        if (Board.Instance == null)
        {
            return null;
        }
        foreach (GameObject item in Board.Instance.zombieArray)
        {
            if (item == null || !item.TryGetComponent<Zombie>(out var z)) continue;
            if (z.theZombieRow == thePlantRow && z.shadow != null && z.shadow.transform.position.x < 9.5f && z.shadow.transform.position.x > shadow.transform.position.x && SearchUniqueZombie(z))
            {
                return item;
            }
        }
        return null;
    }

    public override GameObject AnimShoot()
    {
        Vector3 origin = Port41BulletHelper.GetShootOrigin(transform, null, new Vector3(0.35f, 0.75f, 0f));
        GameObject target = SearchZombie();
        GameAPP.PlaySound(Random.Range(3, 5));
        int dmg = attackDamage;
        GameObject bGo = Port41BulletHelper.SpawnLobbedBullet(origin.x, origin.y, thePlantRow, target, GetBulletType(), dmg, 1.6f, 0.8f);
        if (bGo != null && bGo.TryGetComponent<Bullet>(out var b))
        {
            b.Damage = dmg;
            b.parentPlant = gameObject;
            b.fromType = (MixData.PlantType)thePlantType;
        }
        return bGo;
    }
}

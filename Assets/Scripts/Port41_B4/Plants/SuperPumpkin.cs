using UnityEngine;

public class SuperPumpkin : BloverPumpkin
{
    private float _fireTimer = 4f;

    protected override void PlantUpdate()
    {
        base.PlantUpdate();
        if (GameAPP.theGameStatus != 0) return;
        _fireTimer -= Time.deltaTime;
        if (_fireTimer <= 0f)
        {
            _fireTimer = 3f;
            if (Board.Instance != null && Board.Instance.zombieArray != null)
            {
                foreach (GameObject item in Board.Instance.zombieArray)
                {
                    if (item != null && item.TryGetComponent<Zombie>(out var z) && !z.isMindControlled && z.theZombieRow == thePlantRow && z.theStatus != 1)
                    {
                        Port41BulletHelper.SpawnBullet(transform.position.x + 0.4f, transform.position.y + 0.5f, thePlantRow, 37, 0, 30);
                        break;
                    }
                }
            }
        }
    }

    public override void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        attributeCountdown = 8f;
        if (ParticleManager.Instance != null) ParticleManager.Instance.SetParticle(11, transform.position, thePlantRow);
        foreach (var p in Lawnf.Get3x3Plants(thePlantColumn, thePlantRow))
        {
            if (p != null && p.thePlantHealth < p.thePlantMaxHealth) p.Recover(40);
        }
    }

    protected virtual void CreateFly()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }

    protected override void Start()
    {
        base.Start();
        if (attributeCountdown <= 0f) attributeCountdown = 5f;
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }
}

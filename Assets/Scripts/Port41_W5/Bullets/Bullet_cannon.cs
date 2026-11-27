using UnityEngine;

public class Bullet_cannon : Bullet
{
    private bool targetedFlight;
    private bool descending;
    private int laneCount;

    internal void LaunchAt(Vector2 target, int rows)
    {
        targetPosition = target;
        laneCount = rows;
        targetedFlight = true;
        Vx = 0f;
        Vy = rows * 1.5f;
        if (transform.childCount > 0)
            transform.GetChild(0).rotation = Quaternion.Euler(0f, 0f, -90f);
        if (TryGetComponent<Collider2D>(out var collider)) collider.enabled = false;
    }

    protected override void Update()
    {
        if (!targetedFlight)
        {
            base.Update();
            return;
        }
        if (GameAPP.theGameStatus != 0 || hasHitTarget) return;

        float previousAge = theExistTime;
        theExistTime += Time.deltaTime;
        Vector3 position = transform.position;
        if (!descending && theExistTime >= 1f)
        {
            position.y += Vy * Mathf.Max(0f, 1f - previousAge);
            position.x = targetPosition.x;
            descending = true;
            Vy = laneCount * -3f;
            if (transform.childCount > 0)
                transform.GetChild(0).rotation = Quaternion.Euler(0f, 0f, 90f);
            position.y += Vy * (theExistTime - 1f);
        }
        else
        {
            position.y += Vy * Time.deltaTime;
        }

        if (descending && position.y <= targetPosition.y)
        {
            position.y = targetPosition.y;
            transform.position = position;
            ResolveLobbedImpact(null);
            return;
        }
        transform.position = position;
    }

    protected override void FixedUpdate()
    {
        // An aimed shell passes above the board before it drops onto the selected tile.
        if (!targetedFlight) base.FixedUpdate();
    }

    public override void InitData()
    {
        base.InitData();
        if (transform.childCount > 0)
        {
            var c = transform.GetChild(0);
            if (c != null) c.gameObject.SetActive(true);
        }
        if (TryGetComponent<Collider2D>(out var col)) col.enabled = true;
    }

    public void FireDoomAction()
    {
        var b = Board.Instance;
        if (b != null)
            new BoardAction(b).SetDoom(Lawnf.GetColumnFromX(transform.position.x), theBulletRow, false, position: transform.position, damage: Mathf.Max(theBulletDamage, 1800));
    }

    protected virtual bool CannonEffect() => false;

    public override void HitLand()
    {
        if (!CannonEffect())
        {
            var b = Board.Instance;
            if (b != null)
            {
                int damage = targetedFlight ? theBulletDamage : Mathf.Max(theBulletDamage, 900);
                new BoardAction(b).CreateCherryExplode(transform.position, theBulletRow, damage: damage,
                    fromType: targetedFlight ? (int)fromType : -1);
                CreateParticle.SetParticle((int)ParticleType.CannonSplat, transform.position, Mathf.Clamp(theBulletRow, 0, 5));
            }
        }
        Die();
    }

    protected override void HitZombie(GameObject zombie)
    {
        if (zombie == null || !zombie.TryGetComponent<Zombie>(out var z))
        {
            HitLand();
            return;
        }
        z.TakeDamage(0, theBulletDamage);
        PlaySound(z);
        HitLand();
    }
}

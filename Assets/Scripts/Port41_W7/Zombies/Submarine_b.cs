using UnityEngine;

public class Submarine_b : Submarine_a
{
    public GameObject bulletPrefab;

    protected override void Awake()
    {
        base.Awake();
        attributeCountDown = 1.5f;
    }

    public override void AttributeEvent()
    {
        if (!isMindControlled) anim?.SetTrigger("shoot");
        attributeCountDown = 1.5f;
    }

    public virtual void AnimShoot()
    {
        if (isMindControlled || board == null || shoot == null || bulletPrefab == null ||
            GameAPP.theGameStatus != 0 || theStatus == 1)
            return;

        var shot = Instantiate(bulletPrefab, shoot.position, Quaternion.identity, board.transform);
        if (!shot.TryGetComponent<SpiderWeapon>(out var weapon))
        {
            Destroy(shot);
            return;
        }
        Vector2 velocity = TryGetComponent<Rigidbody2D>(out var body) ? body.velocity : Vector2.zero;
        velocity.x += Random.Range(-5f, -4f);
        velocity.y = Random.Range(2f, 4f);
        weapon.LaunchFromSubmarine(board, theZombieRow, velocity);
    }
}

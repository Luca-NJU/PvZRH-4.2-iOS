public class GatlingPaperZombie_b : GatlingPaperZombie_a
{
    protected override void Awake()
    {
        base.Awake();
        attributeCountDown = 1.5f;
    }

    public override void AnimShoot() => ShootCherry(1000);

    public override void AttributeEvent()
    {
        if (theStatus != (int)ZombieStatus.Paper_losePaper) anim?.SetTrigger("shoot");
        attributeCountDown = theStatus == (int)ZombieStatus.Paper_angry ? 0.5f : 1.5f;
    }
}

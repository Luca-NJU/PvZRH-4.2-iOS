public class LandSubmarineZombie : SubmarineZombie
{
    protected override void Update()
    {
        base.Update();
        if (!isMindControlled) beforeDying = true;
    }
}

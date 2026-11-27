using UnityEngine;

public class SunCaltrop : Caltrop
{
    public Transform shoot;
    public Transform shoot2;

    protected override void AnimAttack()
    {
        base.AnimAttack();
        CreateItem.Instance?.SetCoin(thePlantColumn, thePlantRow, (int)ItemType.LittleSun, 0);
    }
}

using System.Collections.Generic;
using UnityEngine;

public class SunJalapeno : Jalapeno
{
    public Transform shoot;
    public Transform shoot2;

    protected override void Start()
    {
        base.Start();
    }

    public new void AnimExplode()
    {
        if (board == null)
        {
            Die();
            return;
        }
        int extraDamage = 0;
        GameObject[] plants = board.plantArray;
        foreach (GameObject pGo in plants)
        {
            if (pGo == null || pGo == gameObject) continue;
            if (!pGo.TryGetComponent<Plant>(out var p) || p.thePlantRow != thePlantRow) continue;
            extraDamage += 500;
            board.theSun += 50;
            if (p.thePlantHealth <= 100 && Random.Range(0, 3) == 0)
            {
                p.thePlantHealth = 1;
            }
            else
            {
                p.TakeDamage(100);
            }
        }

        List<Zombie> rowZombies = new List<Zombie>();
        foreach (GameObject zGo in board.zombieArray)
        {
            if (zGo != null && zGo.TryGetComponent<Zombie>(out var z) && z.theZombieRow == thePlantRow && !z.isMindControlled)
            {
                rowZombies.Add(z);
            }
        }
        foreach (Zombie z in rowZombies)
        {
            board.theSun += 25;
            if (extraDamage > 0)
            {
                z.TakeDamage(10, extraDamage);
            }
        }

        board.CreateFireLine(thePlantRow);
        Die();
    }

    private void Action(Zombie zombie)
    {
        if (zombie == null || CreateCoin.Instance == null) return;
        CreateCoin.Instance.SetCoin(0, 0, 2, 0, zombie.transform.position);
    }

    public virtual void Crashed(int level = 0, int soundID = 0, Zombie zombie = null)
    {
        if (TravelRoguePlant.HasCrushProtection(this)) return;
        AnimExplode();
    }
}

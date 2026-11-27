using System.Collections.Generic;
using UnityEngine;

public class HypnoJalapenoZombie : JalapenoZombie
{
    protected override void Awake()
    {
        base.Awake();
        attributeCountDown = Random.Range(4.4f, 7.54f);
        _portActionTimer = float.PositiveInfinity;
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == (int)ZombieStatus.Dying || isMindControlled
            || IsAwaitingVisibleEntrance || isFrozen || isStopped)
            return;

        attributeCountDown -= Time.deltaTime;
        if (attributeCountDown <= 0f) AttributeEvent();
    }

    public override void AnimShoot() => AttributeEvent();

    public override void AttributeEvent()
    {
        Board owner = board;
        if (owner == null || owner != Board.Instance || theStatus == (int)ZombieStatus.Dying
            || beforeDying || isMindControlled || theZombieRow < 0 || theZombieRow >= owner.roadNum)
            return;

        int row = theZombieRow;
        Die(2);
        new BoardAction(owner).CreateFireLineVision(row);
        foreach (Zombie target in Lawnf.GetAllZombies(owner))
        {
            if (target != null && target.isMindControlled && target.theZombieRow == row && target.theStatus != (int)ZombieStatus.Dying)
                target.TakeDamage((int)DamageType.Carred, 1800);
        }
    }

    protected void SpawnBossReinforcement()
    {
        if (CreateZombie.Instance != null && Board.Instance != null)
        {
            int row = Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            int[] pool = new int[] { 0, 2, 4, 24, 35 };
            int zid = pool[Random.Range(0, pool.Length)];
            if (GameAPP.zombiePrefab[zid] != null) CreateZombie.Instance.SetZombie(9, row, zid, 7.5f, false);
        }
    }

    protected void TriggerBossCrush()
    {
        if (Board.Instance != null && Board.Instance.plantArray != null)
        {
            int row = Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            var plist = new List<GameObject>(Board.Instance.plantArray);
            foreach (var pGo in plist)
            {
                if (pGo != null && pGo.TryGetComponent<Plant>(out var p) && p.thePlantRow == row && p.thePlantColumn >= 6)
                    p.TakeDamage(500);
            }
        }
        GameAPP.PlaySound(74);
    }
}

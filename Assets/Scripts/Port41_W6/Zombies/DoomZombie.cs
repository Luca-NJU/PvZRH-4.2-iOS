using System.Collections.Generic;
using UnityEngine;

public class DoomZombie : Zombie
{
    protected override void Awake()
    {
        base.Awake();
        attributeCountDown = Random.Range(0, 100) < 5
            ? Random.Range(4.4f, 7.54f)
            : Random.Range(13.22f, 22.68f);
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || board == null || theStatus == 1
            || theSpeed == 0f || attributeCountDown <= 0f)
            return;

        attributeCountDown = Mathf.Max(0f, attributeCountDown - Time.deltaTime);
        if (attributeCountDown == 0f)
            AttributeEvent();
    }

    public virtual void AttributeEvent()
    {
        if (beforeDying || theStatus == 1 || board == null || shadow == null) return;

        Vector2 position = (Vector2)shadow.transform.position + Vector2.up * 0.8f;
        Team team = isMindControlled ? Team.Player : Team.AI;
        Die(2);
        board.boardAction?.SetSmallDoom(position, theZombieRow, team, 1800);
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

using System.Collections.Generic;
using UnityEngine;

public class SolarBomb : MonoBehaviour
{
    public int row;
    public int dmg;
    public int count;
    private bool impactResolved;

    protected virtual void Start()
    {
        var a = GetComponent<Animator>(); if (a != null) a.enabled = true;
    }
    public virtual void SetStartPosition()
    {
        if (GameAPP.theGameStatus != 0) return;
        Board b = GetComponentInParent<Board>();
        if (b == null) b = Board.Instance;
        float targetX = Lawnf.GetBoxXFromColumn(7) + 0.5f;
        int targetRow = row;
        float bestHp = -1f;
        if (b != null && b.zombieArray != null)
        {
            foreach (GameObject zGo in b.zombieArray)
            {
                if (zGo == null || !zGo.TryGetComponent<Zombie>(out var z)) continue;
                if (z.theStatus == 1 || z.isMindControlled) continue;
                if (z.CurrentFirstHealth > bestHp)
                {
                    bestHp = z.CurrentFirstHealth;
                    targetX = z.transform.position.x;
                    targetRow = z.theZombieRow;
                }
            }
        }
        row = targetRow;
        float baseY = Mouse.Instance != null ? Mouse.Instance.GetBoxYFromRow(targetRow) : 0f;
        float dx = count > 0 ? Random.Range(-0.5f, 0.5f) : 0f;
        float dy = count > 0 ? Random.Range(-0.5f, 0.5f) : 0f;
        transform.position = new Vector3(targetX + dx, baseY + 1.0f + dy, transform.position.z);
    }

    protected virtual void Update()
    {
        if (impactResolved || GameAPP.theGameStatus != 0) return;
        transform.Rotate(0f, 0f, -180f * Time.deltaTime);
        transform.position += Vector3.down * (4f * Time.deltaTime);
        float groundY = Mouse.Instance != null ? Mouse.Instance.GetBoxYFromRow(row) : -1.5f;
        if (transform.position.y <= groundY)
        {
            impactResolved = true;
            Board owner = GetComponentInParent<Board>();
            if (owner == null) owner = Board.Instance;
            var damaged = new HashSet<Zombie>();
            foreach (var hit in Physics2D.OverlapCircleAll(transform.position, 2.5f))
            {
                if (BulletHitFilter.TryResolveZombie(hit, out var zombie) && zombie.board == owner &&
                    Lawnf.InLandStatus(zombie) && damaged.Add(zombie))
                    zombie.TakeDamage(10, dmg > 0 ? dmg : 1800);
            }
            GameAPP.PlaySound(41, 0.5f, 1f);
            ScreenShake.TriggerShake(0.12f);
            CreateParticle.SetParticle(49, transform.position, Mathf.Clamp(row, 0, 5));
            Destroy(gameObject);
        }
    }
}

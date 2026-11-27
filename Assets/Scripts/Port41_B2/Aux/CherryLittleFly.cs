using System.Collections.Generic;
using UnityEngine;

public class CherryLittleFly : MonoBehaviour
{
    public Transform shoot;
    public int dmg = 300;
    public int row;

    private Animator _anim;
    private Board _board;
    private bool _retired;
    private float _lifeTimer;
    private float _shootCooldown = 1.2f;

    private void Awake()
    {
        _anim = GetComponent<Animator>();
        _board = GetComponentInParent<Board>();
        if (_board == null) _board = Board.Instance;
        if (shoot == null)
        {
            shoot = Port41BulletHelper.FindChildRecursive(transform, "Shoot");
        }
    }

    private void Update()
    {
        if (_retired) return;
        if (_board == null || _board != Board.Instance)
        {
            Die();
            return;
        }
        if (GameAPP.theGameStatus != 0) return;
        _lifeTimer += Time.deltaTime;
        Zombie target = FindTargetZombie();
        if (target != null)
        {
            Vector3 targetPos = target.transform.position + new Vector3(0f, 1.0f, 0f);
            transform.position = Vector3.MoveTowards(transform.position, targetPos, 3.5f * Time.deltaTime);
            _shootCooldown -= Time.deltaTime;
            if (_shootCooldown <= 0f)
            {
                _shootCooldown = 1.5f;
                if (_anim != null && _anim.isActiveAndEnabled && _anim.runtimeAnimatorController != null)
                    _anim.SetTrigger("shoot");
                else AnimShoot();
            }
            if (Vector2.Distance(transform.position, targetPos) <= 0.6f)
            {
                ExplodeAndDie(target);
                return;
            }
        }
        if (_lifeTimer >= 12f)
        {
            Die();
        }
    }

    public void AnimShoot()
    {
        if (_retired || _board == null || _board != Board.Instance || GameAPP.theGameStatus != 0) return;
        Vector3 origin = shoot != null ? shoot.position : transform.position;
        Port41BulletHelper.SpawnBullet(origin.x, origin.y, row, 1, 0, Mathf.Max(40, dmg / 4));
    }

    private Zombie FindTargetZombie()
    {
        if (_board == null || _board.zombieArray == null) return null;
        float best = float.MaxValue;
        Zombie bestZ = null;
        foreach (GameObject zGo in _board.zombieArray)
        {
            if (zGo == null) continue;
            if (!zGo.TryGetComponent<Zombie>(out var z) || z.board != _board || !Lawnf.InLandStatus(z)) continue;
            float d = Vector2.Distance(transform.position, z.transform.position);
            if (d < best)
            {
                best = d;
                bestZ = z;
            }
        }
        return bestZ;
    }

    private void ExplodeAndDie(Zombie z)
    {
        if (_retired) return;
        Die();
        if (z != null)
        {
            row = z.theZombieRow;
        }
        if (GameAPP.particlePrefab[14] != null && _board != null)
        {
            GameObject fx = Object.Instantiate(GameAPP.particlePrefab[14], transform.position, Quaternion.identity, _board.transform);
            if (fx.TryGetComponent<BombCherry>(out var bc))
            {
                bc.bombRow = row;
                bc.bombType = 2;
            }
        }
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 1.6f);
        var seen = new HashSet<Zombie>();
        foreach (Collider2D col in hits)
        {
            if (BulletHitFilter.TryResolveZombie(col, out var hz) && hz.CompareTag("Zombie") && hz.board == _board
                && Lawnf.InLandStatus(hz) && seen.Add(hz))
            {
                hz.TakeDamage(10, Mathf.Max(300, dmg));
            }
        }
        GameAPP.PlaySound(40, 0.45f);
    }

    public virtual void Die()
    {
        if (_retired) return;
        _retired = true;
        Destroy(gameObject);
    }
}

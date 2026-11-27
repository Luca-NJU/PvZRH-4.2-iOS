using System.Collections.Generic;
using UnityEngine;

public class StarBlover : Blover
{
    private bool attracting = true;
    protected List<Bullet_star> starBullets = new List<Bullet_star>();
    private Vector2 center;
    private readonly float radius = 1.1f;
    private readonly float transitionSpeed = 8f;
    private GameObject head;
    protected int maxBullets = 20;

    private float _releaseTimer = 1.5f;

    protected override void Awake()
    {
        base.Awake();
        center = transform.position;
        head = gameObject;
    }

    protected override void Start()
    {
        base.Start();
        CancelInvoke("AnimBlow");
        CancelInvoke("DelayDie");
        center = transform.position + new Vector3(0f, 0.4f, 0f);
        maxBullets = HasStarPumpkin() ? 80 : 20;
    }

    public override void AnimBlow()
    {
        BlowZombie();
        attracting = true;
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0)
        {
            return;
        }
        StarsUpdate();
    }

    private void StarsUpdate()
    {
        center = transform.position + new Vector3(0f, 0.4f, 0f);
        maxBullets = HasStarPumpkin() ? 80 : 20;
        if (attracting && starBullets.Count < maxBullets && Board.Instance != null && Board.Instance.bulletArray != null)
        {
            foreach (Bullet b in Board.Instance.bulletArray)
            {
                if (starBullets.Count >= maxBullets) break;
                if (b != null && b is Bullet_star sb && !sb.isZombieBullet && !sb.hasHitTarget && !sb.movingToCircle && !sb.track)
                {
                    if (Vector2.Distance(sb.transform.position, center) <= 3.2f)
                    {
                        sb.CaptureBeforeBlover(this);
                        if (sb.theBulletType == 48 || sb is Bullet_superStar)
                        {
                            sb.theBulletDamage = Mathf.RoundToInt(sb.theBulletDamage * 1.5f);
                        }
                        sb.angle = Random.Range(0f, 360f);
                        starBullets.Add(sb);
                    }
                }
            }
        }

        for (int i = starBullets.Count - 1; i >= 0; i--)
        {
            Bullet_star sb = starBullets[i];
            if (sb == null || sb.hasHitTarget || !sb.IsCapturedBy(this))
            {
                starBullets.RemoveAt(i);
                continue;
            }
            sb.angle += sb.angularSpeed * Time.deltaTime;
            float rad = sb.angle * Mathf.Deg2Rad;
            Vector2 desired = center + new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * radius;
            sb.transform.position = Vector2.MoveTowards(sb.transform.position, desired, transitionSpeed * Time.deltaTime);
        }

        if (starBullets.Count > 0)
        {
            _releaseTimer -= Time.deltaTime;
            if (_releaseTimer <= 0f)
            {
                _releaseTimer = 1.5f;
                for (int i = starBullets.Count - 1; i >= 0; i--)
                {
                    Bullet_star sb = starBullets[i];
                    if (sb != null && sb.IsCapturedBy(this))
                    {
                        sb.ReleaseFromBlover();
                    }
                }
                starBullets.Clear();
            }
        }
    }

    private bool HasStarPumpkin()
    {
        if (board == null || board.plantArray == null) return false;
        foreach (GameObject pGo in board.plantArray)
        {
            if (pGo != null && pGo.TryGetComponent<Plant>(out var p) && p.thePlantType == 1089 && p.thePlantColumn == thePlantColumn && p.thePlantRow == thePlantRow)
            {
                return true;
            }
        }
        return false;
    }

    public override void Die(int reason = 0)
    {
        for (int i = starBullets.Count - 1; i >= 0; i--)
        {
            Bullet_star sb = starBullets[i];
            if (sb != null && sb.IsCapturedBy(this))
            {
                sb.ReleaseFromBlover();
            }
        }
        starBullets.Clear();
        base.Die(reason);
    }

    protected virtual void AddNode()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }

    protected virtual void DieEventMustExecute()
    {
        EventManager.RemoveOwner(this);
        EvolutionFogSystem.UnregisterLightPlant(this);
        if (board != null)
            AoeDamage.SmallBomb(transform.position, 2.0f, LayerMask.GetMask("Zombie"), thePlantRow, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300), thePlantType);
    }

    protected virtual void MoveToCircle()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }

    protected virtual void RotateOnCircle()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }

    protected virtual void SetAccelerateTime()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var z in Lawnf.GetZombiesByRow(thePlantRow))
        {
            if (z != null && Lawnf.InLandStatus(z) && Mathf.Abs(z.transform.position.x - transform.position.x) <= 4f)
            {
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 80));
                break;
            }
        }
    }
}

using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class SuperThreePeater_sp : SuperThreePeater
{
    protected override void Awake()
    {
        base.Awake();
        Transform sh = transform.Find("Shoot");
        if (sh == null) sh = transform.Find("shoot");
        if (sh == null && transform.Find("Shadow") == null)
        {
            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
        }
    }

    protected override void Start()
    {
        base.Start();
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected Zombie FindNearestZombieInRange(float rangeX = 14f, bool anyRow = false)
    {
        return Lawnf.GetNearestZombie(transform.position, anyRow ? -1 : thePlantRow, rangeX);
    }

    protected override void Update()
    {
        base.Update();
        if (board == null || GameAPP.theGameStatus != 0) return;
    }

    protected void ProducePortResource()
    {
        if (CreateCoin.Instance != null)
        {
            CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, transform.position);
        }
    }

    protected GameObject FirePortBullet(int altOffsetY = 0)
    {
        if (board == null) return null;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 180);
        Transform shootTr = transform.Find("Shoot");
        if (shootTr == null) shootTr = transform.Find("shoot");
        Vector3 pos = shootTr != null ? shootTr.position : (transform.position + new Vector3(0.45f, 0.35f + altOffsetY * 0.12f, 0f));
        GameObject go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, thePlantRow, 107, 0, dmg);
        Port41BulletHelper.SpawnBullet(pos.x + 0.2f, pos.y + 0.05f, thePlantRow, 107, 0, dmg);
        GameAPP.PlaySound(Random.Range(3, 5));
        return go;
    }

    public override GameObject AnimShoot()
    {
        Bullet b = Shoot2();
        return b != null ? b.gameObject : null;
    }

    public virtual async void DieEvent()
    {
        if (board == null) return;
        var token = this.GetCancellationTokenOnDestroy();
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 1800);
        if (await UniTask.Delay(100, cancellationToken: token).SuppressCancellationThrow()) return;
        new BoardAction(board).CreateFireLine(thePlantRow, dmg);
        float y = Mouse.Instance != null ? Mouse.Instance.GetBoxYFromRow(thePlantRow) : transform.position.y;
        Port41BulletHelper.SpawnBullet(transform.position.x, y, thePlantRow, 87, 0, dmg);
    }
    public virtual async void Shoot(int row)
    {
        if (board == null) return;
        var token = this.GetCancellationTokenOnDestroy();
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40);
        for (int i = 0; i < 3; i++)
        {
            if (await UniTask.Delay(90, cancellationToken: token).SuppressCancellationThrow()) return;
            float y = Mouse.Instance != null ? Mouse.Instance.GetBoxYFromRow(row) : transform.position.y;
            Port41BulletHelper.SpawnBullet(transform.position.x + 0.4f, y, row, 0, 0, dmg);
        }
    }
    public virtual void Shoot1() { { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 107, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } } }
    public virtual Bullet Shoot2()
    {
        if (board == null) return null;
        Bullet first = null;
        for (int r = Mathf.Max(0, thePlantRow - 1); r <= Mathf.Min(5, thePlantRow + 1); r++)
        {
            Shoot(r);
            float y = Mouse.Instance != null ? Mouse.Instance.GetBoxYFromRow(r) : transform.position.y;
            var go = Port41BulletHelper.SpawnBullet(transform.position.x + 0.4f, y, r, 0, 0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40));
            if (first == null && go != null) first = go.GetComponent<Bullet>();
        }
        return first;
    }
    public virtual async void Zhnahou8()
    {
        if (board == null) return;
        var token = this.GetCancellationTokenOnDestroy();
        if (await UniTask.Delay(200, cancellationToken: token).SuppressCancellationThrow()) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 900);
        new BoardAction(board).CreateFireLine(thePlantRow, dmg);
    }

    private IEnumerator BurstRoutine()
    {
        for (int i = 0; i < 3; i++)
        {
            { if (board != null) { int _portDmg = Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 40); Transform _portTr = transform.Find("Shoot") ?? transform.Find("shoot"); Vector3 _portOrig = _portTr != null ? _portTr.position : (transform.position + new Vector3(0.45f, 0.35f, 0f)); Port41BulletHelper.SpawnBullet(_portOrig.x, _portOrig.y, thePlantRow, 107, 0, _portDmg); GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f); } }
            yield return new WaitForSeconds(0.12f);
        }
    }

    protected void DoPortExplosion(float radius = 2.5f)
    {
        if (board == null) return;
        foreach (var z in Lawnf.GetAllZombies(board))
        {
            if (z != null && z.theStatus != 1 && Vector2.Distance(z.transform.position, transform.position) <= radius)
                z.TakeDamage(0, Port41ContentBootstrap.GetPlantAttackDamage(thePlantType, 300));
        }
    }

    protected override GameObject SearchZombie()
    {
        for (int r = Mathf.Max(0, thePlantRow - 1); r <= Mathf.Min(5, thePlantRow + 1); r++)
        {
            var z = Lawnf.GetNearestZombie(transform.position, r, 14f);
            if (z != null) return z.gameObject;
        }
        return null;
    }
}

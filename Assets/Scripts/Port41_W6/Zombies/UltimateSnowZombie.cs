using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class UltimateSnowZombie : Zombie
{
    [SerializeField] private List<Transform> changeSprites = new List<Transform>();
    public List<Transform> shoots;
    public GameObject bigSnowBall;
    public bool boss;

    private float bossTimer = 30f;
    private bool CanUseAbilities => GameAPP.theGameStatus == 0 && theStatus != 1 && board != null;

    protected override void Awake()
    {
        base.Awake();
        attributeCount = 100;
        attributeCountDown = 3f;
    }

    protected override void Update()
    {
        base.Update();
        if (!CanUseAbilities || anim == null) return;

        if (boss)
        {
            anim.SetBool("stand", Column <= 9);
            bossTimer -= Time.deltaTime;
            if (bossTimer < 0f)
            {
                Garliced();
                bossTimer = 30f;
            }
        }

        attributeCountDown -= Time.deltaTime;
        if (attributeCountDown <= 0f) AttributeEvent();
    }

    public virtual void AttributeEvent()
    {
        if (!CanUseAbilities || anim == null) return;
        attributeCount++;
        if (attributeCount == 5) anim.SetTrigger("shoot3");

        int volleyLimit = theHealth < theMaxHealth / 3 ? 2
            : theHealth < theMaxHealth / 2 ? 10 : 20;
        if (attributeCount > volleyLimit)
        {
            attributeCount = 0;
            anim.SetTrigger("shoot2");
            GameAPP.PlaySound(138, 0.5f, 1f);
        }
        else if (SearchPlant() != null)
        {
            anim.SetTrigger("shoot1");
        }
        attributeCountDown = board.boardTag.rogueShooting ? 5f : 3f;
    }

    public virtual Plant SearchPlant()
    {
        if (board == null) return null;
        var grid = GridSystem.GetOrCreate(board)?.GetGrid(Column, theZombieRow);
        if (grid?.plants != null)
        {
            foreach (var plant in grid.plants)
            {
                if (IsTarget(plant)) return plant;
            }
        }
        foreach (var plant in Lawnf.GetAllPlants(board))
        {
            if (IsTarget(plant)) return plant;
        }
        return null;
    }

    private static bool IsTarget(Plant plant) => plant != null && plant.thePlantHealth > 0
        && !TypeMgr.IsPickaxeStar(plant.thePlantType);

    public virtual void AnimShoot1()
    {
        if (!CanUseAbilities) return;
        GameAPP.PlaySound(68, 0.5f, 1f);
        var target = SearchPlant();
        if (target != null && shoots != null)
        {
            foreach (var muzzle in shoots)
            {
                if (muzzle == null) continue;
                var position = muzzle.position;
                var shot = Port41BulletHelper.SpawnBullet(position.x, position.y, target.thePlantRow, 143, 8, theAttackDamage);
                if (shot == null || !shot.TryGetComponent<Bullet>(out var bullet)) continue;
                bullet.isZombieBullet = !isMindControlled;
                bullet.ThrowTo(target, duration: 0.5f);
            }
        }

        var shooting = GameLevel.RogueShooting.ShootingManager.Instance;
        if (shooting != null && board.boardTag.rogueShooting) shooting.BossSpawn(null);
    }

    public virtual void AnimShoot2()
    {
        if (!CanUseAbilities) return;
        GameAPP.PlaySound(133, 0.5f, Random.Range(1.3f, 1.8f));
        float x = shadow != null ? shadow.transform.position.x : transform.position.x;
        bool hit = false;
        foreach (var plant in Lawnf.GetAllPlants(board))
        {
            if (!BigSnowBall.CanHitPlant(plant)) continue;
            float plantX = plant.shadow != null ? plant.shadow.transform.position.x : plant.transform.position.x;
            if (plantX >= x) continue;
            plant.TakeDamage(theAttackDamage, (int)DamageType.MaxDamage);
            plant.TryBeDisable(5f, false);
            hit = true;
        }
        if (hit) GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
    }

    public virtual void AnimGetSword()
    {
        if (!CanUseAbilities) return;
        Vector3 center = TryGetComponent<Collider2D>(out var hitbox) ? hitbox.bounds.center : transform.position;
        CreateParticle.SetParticle(97, center, theZombieRow);
        GameAPP.PlaySound(133, 0.5f, Random.Range(1.3f, 1.8f));
        if (bigSnowBall == null || !bigSnowBall.TryGetComponent<BigSnowBall>(out _)) return;

        float x = shadow != null ? shadow.transform.position.x : transform.position.x;
        for (int row = 0; row < board.roadNum; row++)
        {
            var position = new Vector3(x + Random.Range(3f, 5f), Random.Range(5f, 7f), 0f);
            var instance = Instantiate(bigSnowBall, position, Quaternion.identity, board.transform);
            var snowBall = instance.GetComponent<BigSnowBall>();
            snowBall.theRow = row;
            snowBall.damage = theAttackDamage;
            snowBall.velocity = new Vector2((row + Random.Range(-5, -7)) * 3f, -15f);
            if (instance.TryGetComponent<SortingGroup>(out var sortingGroup))
                sortingGroup.sortingLayerName = $"bullet{board.VisualRow(row)}";
        }
    }

    public virtual void AnimShoot3()
    {
        if (CanUseAbilities) StartCoroutine(ShootBarrage());
    }

    private IEnumerator ShootBarrage()
    {
        int columns = board.boxType.GetLength(0);
        float x = Lawnf.GetBoxXFromColumn(columns);
        int volleys = board.boardTag.rogueShooting ? 8 : 2;
        int shotCount = board.boardTag.rogueShooting ? 10 : 5;
        for (int volley = 0; volley < volleys; volley++)
        {
            if (!CanUseAbilities || Mouse.Instance == null) yield break;
            for (int i = 0; i < shotCount; i++)
            {
                int row = Random.Range(0, board.roadNum);
                int column = Random.Range(0, Mathf.Max(1, columns - 3));
                float targetX = Lawnf.GetBoxXFromColumn(column);
                float targetY = Mouse.Instance.GetLandY(targetX, row);
                float y = Mouse.Instance.GetLandY(x, row) + 1f + Random.value;
                var shot = Port41BulletHelper.SpawnBullet(x + Random.value, y, row, 101, 8, 50);
                if (shot == null || !shot.TryGetComponent<Bullet>(out var bullet)) continue;
                bullet.isZombieBullet = true;
                bullet.ThrowTo(new Vector2(targetX, targetY), duration: Random.Range(1f, 2f));
            }
            if (volley + 1 < volleys) yield return new WaitForSeconds(0.3f);
        }
    }

    public override bool CanAttack(IDamageable target) => false;

    protected override void OnTriggerStay2D(Collider2D collision)
    {
        if (CanUseAbilities) CrashEntity(collision);
    }

    public override void SetCold(float time) { }
    public override void SetFreeze(float time) { }
    public override void Buttered(float time = 4f, bool sprite = true) { }
    public override void KnockBack(float distance = 1f, int reason = 0) { }
    public override void SetMindControl(bool mustControl = false) { }

    public override long GetDamage(long theDamage, DamageType theDamageType, bool fix = false, MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        long damage = base.GetDamage(theDamage, theDamageType, fix, fromType);
        return theDamageType == DamageType.MaxDamage ? System.Math.Min(damage, 5000L) : damage;
    }

    protected override int AdjustIncomingDamage(DamageType type, int damage)
    {
        return (int)System.Math.Min(int.MaxValue, GetDamage(damage, type));
    }

    public override void Charred()
    {
        TakeDamage((int)DamageType.Explode, 1800);
    }

    protected override void BodyTakeDamage(int theDamage)
    {
        base.BodyTakeDamage(theDamage);
        if (changeSprites == null) return;
        CrackStatus stage = theHealth > theMaxHealth * (2f / 3f) ? CrackStatus.Good
            : theHealth >= theMaxHealth / 3f ? CrackStatus.Normal : CrackStatus.Bad;
        foreach (var part in changeSprites)
        {
            if (part == null) continue;
            if (part.TryGetComponent<SpriteRenderer>(out var renderer)) renderer.enabled = stage == CrackStatus.Good;
            if (part.childCount > 0) part.GetChild(0).gameObject.SetActive(stage == CrackStatus.Normal);
            if (part.childCount > 1) part.GetChild(1).gameObject.SetActive(stage == CrackStatus.Bad);
        }
    }
}

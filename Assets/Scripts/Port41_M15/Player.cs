using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.Pool;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using SortingGroup = UnityEngine.Rendering.SortingGroup;
using SkeletonRenderer = Spine.Unity.SkeletonRenderer;
using PlantType = MixData.PlantType;
using Towards = Corner.Towards;
using BulletType = CreateBullet.BulletType;
using Layer = PlaceRule.Layer;
using BoardTag = Board.BoardTag;
using BLiveConfig = OpenBLive.Runtime.BLiveConfig;
using WorkView = HoverGardenInterface.WorkView;
using Indicator = HoverGardenInterface.Indicator;
using Core;
using GameLevel;
using GameLevel.Scene;
using GameLevel.IZ;
using GameLevel.Abyss;
using GameLevel.Tower;
using GameLevel.OnLine;
using GameLevel.EventNodes;
using GameLevel.RogueShooting;
using GameLevel.RogueShooting.CurseBuffs;
using AdvBuffData;
using ZenGarden;
using UI;

public class Player : Entity
{
    public List<PlayerWeapon> playerWeapons = new List<PlayerWeapon>();
    public List<Transform> weaponTransforms = new List<Transform>();
    public Transform center;
    public Transform backShoot;
    public SpriteSlider healthSlider;
    public float moveSpeed;
    public float basicDamage;
    public float defence;
    public float fireDamage;
    public float moreDamageByColumn;
    public float moreDamagePerColumn;
    public float strikeRate;
    public float strikeDamage;
    public int currentHealth;
    public int maxHealth;
    public int level;
    public int refreshCount;
    public bool cameraFollow;
    public bool moving;
    public Towards towards;
    public Dictionary<PlayerBuff, int> BuffCountDic = new Dictionary<PlayerBuff, int>();
    private IEffect flash;
    private Transform mainCamera;
    private SortingGroup sortingGroup;
    private float timer_summonZombie;
    private float timer_invisiable;

    private RogueShootingTouch touchControls;
    private float nextAimedSkill;
    private readonly List<LineRenderer> weaponBeams = new List<LineRenderer>();

    public int Column => Board.Instance?.SceneLayout?.NearestColumn(transform.position.x) ?? 0;
    public override int Row => Board.Instance?.SceneLayout?.NearestRow(transform.position) ?? 0;
    public Vector3 AimOrigin => center != null ? center.position : transform.position;

    internal void BindTouchControls(RogueShootingTouch controller)
    {
        touchControls = controller;
        if (TryGetComponent<Rigidbody2D>(out var body))
        {
            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0f;
            body.velocity = Vector2.zero;
            body.angularVelocity = 0f;
        }
    }

    public bool TryUseAimedSkill(Vector2 direction)
    {
        if (touchControls == null || !touchControls.CanOperate || Time.time < nextAimedSkill
            || direction.sqrMagnitude <= 0.0001f) return false;
        Vector3 origin = AimOrigin;
        var projectile = Port41BulletHelper.SpawnDirectionalBullet(origin.x, origin.y, Row,
            direction, 0, Mathf.Max(1, Mathf.RoundToInt(40f * basicDamage)), speed: 7f, rotateRoot: true);
        if (projectile == null) return false;
        if (projectile.TryGetComponent<Bullet>(out var bullet)) bullet.FreeAim = true;
        ShootingManager.SortProjectile(projectile);
        nextAimedSkill = Time.time + 0.25f;
        return true;
    }

    public Player()
    {
    }
    private void CameraUpdate()
    {
        if (!cameraFollow) return;
        var cam = Camera.main;
        if (cam == null) return;
        var cpos = cam.transform.position;
        cpos.x = Mathf.Lerp(cpos.x, Mathf.Clamp(transform.position.x, -2.5f, 2.5f), Time.deltaTime * 6f);
        cam.transform.position = cpos;
    }
    private void CheckPresent()
    {
        var b = Board.Instance;
        if (b == null || b.plantArray == null) return;
        for (int i = b.plantArray.Length - 1; i >= 0; i--)
        {
            var go = b.plantArray[i];
            if (go == null) continue;
            if ((go.transform.position - transform.position).sqrMagnitude <= 1.2f && go.TryGetComponent<Present>(out var present) && present.buff)
            {
                b.plantArray[i] = null;
                var vals = (PlayerBuff[])Enum.GetValues(typeof(PlayerBuff));
                if (vals.Length > 0) GetBuff(vals[UnityEngine.Random.Range(0, vals.Length)]);
                GameAPP.PlaySound(30);
                Destroy(go);
                break;
            }
        }
    }
    private void Die()
    {
        currentHealth = 0;
        moving = false;
        UIMgr.EnterLoseMenu("你被僵尸撞死了");
    }
    private void FixedUpdate()
    {
        flash?.OnFixedUpdate();
        if (GameAPP.theGameStatus != 0) return;
        if (level > 1 && currentHealth < maxHealth)
            Recover((int)((level - 1) * 100f * Time.fixedDeltaTime));
        if (healthSlider != null && maxHealth > 0)
            healthSlider.value = Mathf.Clamp01((float)currentHealth / maxHealth);
    }
    private void GetBuff(PlayerBuff playerBuff)
    {
        if (BuffCountDic.ContainsKey(playerBuff)) BuffCountDic[playerBuff] += 1;
        else BuffCountDic[playerBuff] = 1;
        if (playerBuff == PlayerBuff.Invincible) timer_invisiable = 15f;
        moveSpeed = Mathf.Max(2.5f, moveSpeed);
    }
    public int GetBuffCount(PlayerBuff playerBuff)
    {
        return BuffCountDic != null && BuffCountDic.TryGetValue(playerBuff, out var c) ? c : 0;
    }
    private void MoveUpdate()
    {
        if (GameAPP.theGameStatus != 0) return;
        Vector2 keyAxis = new Vector2(
            (GameAPP.GetKey(KeyCode.D) ? 1f : 0f) - (GameAPP.GetKey(KeyCode.A) ? 1f : 0f),
            (GameAPP.GetKey(KeyCode.W) ? 1f : 0f) - (GameAPP.GetKey(KeyCode.S) ? 1f : 0f));
        Vector2 axis = touchControls != null
            ? touchControls.Movement
            : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")) + keyAxis;
        if (axis.sqrMagnitude > 1f) axis.Normalize();
        if (touchControls != null || axis.sqrMagnitude > 0.001f) moving = axis.sqrMagnitude > 0f;
        if (!moving && touchControls == null) return;
        if (moving && Mathf.Abs(axis.x) > 0.01f)
            towards = axis.x > 0f ? Towards.right : Towards.left;
        float speed = moveSpeed > 0f ? moveSpeed : 4.5f;
        Vector3 pos = transform.position;
        pos += (Vector3)(axis * (speed * Time.deltaTime));
        Rect bounds = Board.Instance?.SceneLayout?.Bounds ?? Rect.MinMaxRect(-6.5f, -3.8f, 6.5f, 3.8f);
        float margin = Mathf.Min(0.2f, 0.25f * Mathf.Min(bounds.width, bounds.height));
        pos.x = Mathf.Clamp(pos.x, bounds.xMin + margin, bounds.xMax - margin);
        pos.y = Mathf.Clamp(pos.y, bounds.yMin + margin, bounds.yMax - margin);
        transform.position = pos;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (GameAPP.theGameStatus != 0 || currentHealth <= 0
            || !BulletHitFilter.TryResolveZombie(collision, out var zombie)
            || zombie.isMindControlled || zombie.theHealth <= 0f || zombie.theZombieRow != Row
            || !Lawnf.InLandStatus(zombie)) return;

        if (timer_invisiable > 0f)
        {
            zombie.Die();
            return;
        }

        float resistance = Mathf.Max(0.01f, defence);
        float contactHealth = zombie.CurrentFirstHealth;
        if (contactHealth <= currentHealth * resistance) zombie.Die();
        int damage = (int)Mathf.Min(currentHealth, contactHealth / resistance);
        TakeDamage(damage, null);
    }
    private void Recover(int value)
    {
        if (value <= 0 || currentHealth <= 0) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + value);
        if (healthSlider != null && maxHealth > 0)
            healthSlider.value = Mathf.Clamp01((float)currentHealth / maxHealth);
    }
    private void Start()
    {
        sortingGroup = GetComponent<UnityEngine.Rendering.SortingGroup>();
        mainCamera = Camera.main != null ? Camera.main.transform : null;
        if (maxHealth <= 0) maxHealth = 300;
        if (currentHealth <= 0) currentHealth = maxHealth;
        if (moveSpeed <= 0f) moveSpeed = 4.5f;
        if (basicDamage <= 0f) basicDamage = 1f;
        if (defence <= 0f) defence = 1f;
        if (flash == null)
            flash = new FlashEffect(GetComponentsInChildren<SpriteRenderer>(true).ToList());
    }
    private void SummonZombieUpdate()
    {
        if (GameAPP.theGameStatus != 0) return;
        timer_summonZombie += Time.deltaTime;
        if (timer_summonZombie >= 8f)
        {
            timer_summonZombie = 0f;
            if (CreateZombie.Instance != null && Board.Instance != null && GetBuffCount(0) > 0)
                CreateZombie.Instance.SetZombieWithMindControl(9, Row, 0, transform.position.x, false);
        }
    }
    public virtual void TakeDamage(int value, IDamageMaker damageFrom, DamageType DamageType = 0, PlantType reportType = (PlantType)(-1), bool fix = false)
    {
        if (value <= 0 || currentHealth <= 0) return;
        currentHealth = Mathf.Max(0, currentHealth - value);
        flash?.Main();
        if (healthSlider != null && maxHealth > 0)
            healthSlider.value = Mathf.Clamp01((float)currentHealth / maxHealth);
        if (currentHealth <= 0)
            Die();
    }
    public bool TryGetWeapon(PlayerWeaponType playerWeaponType, out PlayerWeapon playerWeapon)
    {
        if (playerWeapons != null)
        {
            foreach (var w in playerWeapons)
            {
                if (w != null && w.theWeaponType == playerWeaponType)
                {
                    playerWeapon = w;
                    return true;
                }
            }
        }
        playerWeapon = null;
        return false;
    }
    private void Update()
    {
        if (GameAPP.theGameStatus != (int)GameAPP.GameStatus.InGame) return;
        MoveUpdate();
        CameraUpdate();
        SummonZombieUpdate();
        CheckPresent();
        timer_invisiable = Mathf.Max(0f, timer_invisiable - Time.deltaTime);
        UpdateWeaponFire();
    }
    internal void EquipShootingWeapon(PlayerWeapon weapon)
    {
        // The shared weapon also updates itself. The shooting player owns its magazine cadence.
        weapon.enabled = false;
        playerWeapons ??= new List<PlayerWeapon>();
        playerWeapons.Add(weapon);
    }

    private void UpdateWeaponFire()
    {
        float elapsed = Time.deltaTime;
        if (playerWeapons == null || elapsed <= 0f) return;
        foreach (var weapon in playerWeapons)
        {
            if (weapon == null || weapon.enabled || !weapon.gameObject.activeInHierarchy) continue;
            if (weapon.magazine <= 0)
            {
                weapon.loadingTimer -= elapsed * weapon.loadingSpeed;
                if (weapon.loadingTimer > 0f) continue;
                weapon.magazine = weapon.maxMagazine;
                weapon.shootTimer = 0f;
            }

            bool fires = weapon.shootTimer <= elapsed * weapon.shootSpeed;
            float weaponDamageAdder = weapon.damageAdder;
            try
            {
                weapon.damageAdder *= basicDamage;
                weapon.OnUpdate();
            }
            finally
            {
                weapon.damageAdder = weaponDamageAdder;
            }
            if (fires && --weapon.magazine == 0) weapon.loadingTimer = weapon.loadingInterval;
        }
    }

    private void LateUpdate()
    {
        if (playerWeapons == null) return;
        foreach (var weapon in playerWeapons)
        {
            if (weapon == null) continue;
            if (weapon is Weapon_laser || weapon is Weapon_laser2)
            {
                weapon.GetComponentsInChildren<LineRenderer>(weaponBeams);
                foreach (var beam in weaponBeams) ShootingManager.SortWeaponEffect(beam);
            }
            if (weapon is Weapon_fume fume)
            {
                if (fume.particle != null && fume.particle.TryGetComponent<ParticleSystemRenderer>(out var particle))
                    ShootingManager.SortWeaponEffect(particle);
                if (fume.fireParticle != null && fume.fireParticle.TryGetComponent<ParticleSystemRenderer>(out var fireParticle))
                    ShootingManager.SortWeaponEffect(fireParticle);
            }
        }
    }

    public void Upgrade()
    {
        level++;
        basicDamage = Mathf.Max(1f, basicDamage) + 0.1f;
        maxHealth += 5000;
        currentHealth = Mathf.Min(maxHealth, currentHealth + 5000);
        refreshCount++;
        InGameText.Instance?.ShowText("武器上限+1（最多4），所有武器等级上限+2，全体伤害+10%\n生命恢复+100/秒生命上限+5000，免费刷新次数+1", 7f);
    }
}

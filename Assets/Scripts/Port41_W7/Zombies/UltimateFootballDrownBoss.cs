using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;

public class UltimateFootballDrownBoss : Zombie
{
    public Transform weapon;
    public Transform weaponTip;
    public float tridentStayTime;
    public float summonInterval;
    public float lightningDuration;
    public float lightningInterval;
    public int lightningDamage;
    public float dashDuration;
    public int lightningRushCount;
    public float lightningRushStepTime;
    public float lightningRushRadius;
    public float tridentFlightSpeed;
    public float tridentArcHeight;
    public float stormFadeInTime;
    public float stormFadeOutTime;
    public float stormRainVolume;
    public float stormThunderVolume;

    [SerializeField] private List<Transform> changeSprites = new List<Transform>();

    protected float _portActionTimer = 2.5f;

    private enum SkillState
    {
        Idle,
        Throwing,
        Channeling,
        Dashing,
        Rushing,
        PickingUp
    }

    private sealed class StormWeatherState
    {
        public GameObject root;
        public SpriteRenderer shade;
        public SpriteRenderer flash;
        public Texture2D solidTexture;
        public Sprite solidSprite;
        public readonly HashSet<UltimateFootballDrownBoss> bosses = new HashSet<UltimateFootballDrownBoss>();
        public float flashTimer;
    }

    private static StormWeatherState _stormWeather;

    private SkillState _skillState;
    private float _stateTimer;
    private float _summonTimer;
    private float _lightningTimer;
    private int _rushStep;
    private Vector3 _homePos;
    private Vector3 _tridentPos;
    private Transform _armUpper;
    private Transform _armLower;
    private Transform _armHand;
    private GameObject _ballGlowGo;
    private SpriteRenderer _ballGlowRenderer;
    private Texture2D _ballGlowTex;
    private Sprite _ballGlowSprite;
    private readonly List<Plant> _plantBuffer = new List<Plant>();
    private readonly List<SpriteRenderer> _rushHiddenSprites = new List<SpriteRenderer>();

    public bool HasBallLightning => _ballGlowGo != null && _ballGlowGo.activeSelf;
    public bool HasActiveStorm => _stormWeather != null && _stormWeather.bosses.Contains(this);
    public bool TridentThrown => _skillState == SkillState.Channeling || _skillState == SkillState.Throwing;

    protected override void Awake()
    {
        base.Awake();
        theMaxHealth = Mathf.Max(theMaxHealth, 40000);
        if (theHealth <= 0f) theHealth = theMaxHealth;
        if (tridentStayTime <= 0f) tridentStayTime = 9f;
        if (summonInterval <= 0f) summonInterval = 3f;
        if (lightningDuration <= 0f) lightningDuration = 3f;
        if (lightningInterval <= 0f) lightningInterval = 0.25f;
        if (lightningDamage <= 0) lightningDamage = 120;
        if (dashDuration <= 0f) dashDuration = 0.32f;
        if (lightningRushCount <= 0) lightningRushCount = 10;
        if (lightningRushStepTime <= 0f) lightningRushStepTime = 0.18f;
        if (lightningRushRadius <= 0f) lightningRushRadius = 0.65f;
        if (tridentFlightSpeed <= 0f) tridentFlightSpeed = 15f;
        if (tridentArcHeight <= 0f) tridentArcHeight = 1.15f;
        if (weapon == null) weapon = transform.Find("Weapon");
        if (weaponTip == null && weapon != null) weaponTip = weapon.Find("LightningTip");
        _homePos = transform.position;
        BindArmPose();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        _portActionTimer -= Time.deltaTime;
        if (_portActionTimer <= 0f)
        {
            _portActionTimer = 6.0f;
            if (anim != null && anim.runtimeAnimatorController != null &&
                anim.HasState(0, Animator.StringToHash("summon")))
                anim.SetTrigger("summon");
            else
                AnimSpawn();
        }
        ZombieUpdate();
    }

    public virtual void AcquireStormWeather()
    {
        if (theStatus == 1) return;
        if (_stormWeather == null)
        {
            var weather = new StormWeatherState();
            weather.root = new GameObject("DrownBossStormWeather");
            weather.solidTexture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var cols = new Color[16];
            for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
            weather.solidTexture.SetPixels(cols);
            weather.solidTexture.Apply();
            weather.solidSprite = Sprite.Create(weather.solidTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);

            var shadeGo = new GameObject("StormShade");
            shadeGo.transform.SetParent(weather.root.transform, false);
            shadeGo.transform.localScale = new Vector3(32f, 20f, 1f);
            weather.shade = shadeGo.AddComponent<SpriteRenderer>();
            weather.shade.sprite = weather.solidSprite;
            weather.shade.color = new Color(0.06f, 0.14f, 0.25f, 0.22f);
            weather.shade.sortingOrder = 500;

            var flashGo = new GameObject("StormFlash");
            flashGo.transform.SetParent(weather.root.transform, false);
            flashGo.transform.localScale = new Vector3(32f, 20f, 1f);
            weather.flash = flashGo.AddComponent<SpriteRenderer>();
            weather.flash.sprite = weather.solidSprite;
            weather.flash.color = new Color(0.75f, 0.92f, 1f, 0f);
            weather.flash.sortingOrder = 501;

            _stormWeather = weather;
        }
        _stormWeather.bosses.Add(this);
        if (_stormWeather.root != null) _stormWeather.root.SetActive(true);
    }

    public virtual void AlignArmPose()
    {
        if (_armUpper == null || _armLower == null || _armHand == null) return;
        if (_skillState == SkillState.Channeling || _skillState == SkillState.Throwing)
        {
            Vector3 target = TipPosition();
            Vector3 dir = target - _armUpper.position;
            if (dir.sqrMagnitude > 0.001f)
            {
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                _armUpper.rotation = Quaternion.Euler(0f, 0f, angle * 0.35f);
                _armLower.rotation = Quaternion.Euler(0f, 0f, angle * 0.55f);
            }
        }
    }

    public virtual void AnimCallLightning()
    {
        Bolt();
    }

    public virtual void AnimFinishPickup()
    {
        BeginDash();
    }

    public virtual void AnimFinishRecover()
    {
        BeginThrow();
    }

    public virtual void AnimFinishSummon()
    {
        SetState();
        _summonTimer = summonInterval;
        GameAPP.PlaySound((int)SoundType.ThunderLightning);
    }

    public virtual void AnimFinishThrow()
    {
        _skillState = SkillState.Channeling;
        _stateTimer = lightningDuration;
        ShowBallLightning();
    }

    public virtual void AnimPickupTrident()
    {
        _skillState = SkillState.PickingUp;
        _stateTimer = 0.35f;
        if (weapon != null)
        {
            weapon.SetParent(transform, true);
            weapon.localPosition = Vector3.zero;
            weapon.localRotation = Quaternion.identity;
        }
        ClearBallLightning();
        GameAPP.PlaySound((int)SoundType.Swing);
    }

    public virtual void AnimRv() { TriggerBossCrush(); }

    public virtual void AnimShoot()
    {
        if (CreateBullet.Instance != null && Board.Instance != null)
        {
            var bGo = CreateBullet.Instance.SetBullet(transform.position.x - 0.5f, transform.position.y + 0.4f, theZombieRow, 0, 0);
            if (bGo != null && bGo.TryGetComponent<Bullet>(out var b)) { b.isZombieBullet = true; b.theBulletDamage = Mathf.Max(20, theAttackDamage); }
        }
    }

    public virtual void AnimSpawn() { SpawnBossReinforcement(); }

    public virtual void AnimSummonDrown()
    {
        CreateParticle.SetParticle((int)ParticleType.BigWaterSplats, transform.position, Mathf.Clamp(theZombieRow, 0, 5));
        SpawnBossReinforcement();
    }

    public virtual void AnimThrowTrident()
    {
        AlignArmPose();
        GatherPlants();
        BeginThrow();
        GameAPP.PlaySound((int)SoundType.RVthrow);
    }

    public virtual void AnimationFinished()
    {
        AnimationTimedOut();
    }

    public virtual void AnimationTimedOut()
    {
        if (_stateTimer > 0f) _stateTimer = Mathf.Max(0f, _stateTimer - Time.deltaTime);
        if (_skillState != SkillState.Idle && _stateTimer <= 0f)
        {
            ClearBallLightning();
            RestoreRushSprites();
            _skillState = SkillState.Idle;
        }
    }

    public virtual void AttackUpdate()
    {
        if (theStatus == 1 || GameAPP.theGameStatus != 0) return;
        if (theHealth > 0f)
        {
            theSpeed = Mathf.Max(0.35f, theSpeed);
            transform.position += Vector3.left * (theSpeed * Time.deltaTime);
        }
    }

    public virtual void BeginDash()
    {
        _skillState = SkillState.Dashing;
        _stateTimer = dashDuration;
        if (board != null) UltimateFootballDrownBossEffect.Afterimage(this, board.transform, theZombieRow);
    }

    public virtual void BeginRush()
    {
        _skillState = SkillState.Rushing;
        _rushStep = 0;
        _stateTimer = lightningRushStepTime;
        TriggerBossCrush();
        NextRushSegment();
    }

    public virtual void BeginThrow()
    {
        _skillState = SkillState.Throwing;
        _stateTimer = 0.6f;
        GatherPlants();
        Vector3 dst = _plantBuffer.Count > 0 && _plantBuffer[0] != null
            ? _plantBuffer[0].transform.position
            : transform.position + new Vector3(-4.2f, 0f, 0f);
        _tridentPos = dst;
        if (weapon != null)
        {
            weapon.position = dst;
        }
        ShowBallLightning();
    }

    public virtual void BindArmPose()
    {
        _armUpper = transform.Find("ArmUpper") ?? transform.Find("UpperArm") ?? transform.Find("Arm");
        _armLower = _armUpper != null ? (_armUpper.Find("ArmLower") ?? _armUpper.Find("LowerArm")) : null;
        _armHand = _armLower != null ? (_armLower.Find("Hand") ?? _armLower.Find("WeaponSlot")) : weapon;
    }

    public virtual void Bolt()
    {
        Vector3 start = TipPosition();
        Vector3 end = _plantBuffer.Count > 0 && _plantBuffer[0] != null
            ? _plantBuffer[0].transform.position
            : transform.position + new Vector3(-4.5f, 0f, 0f);
        if (board != null)
            UltimateFootballDrownBossEffect.Lightning(board.transform, start, end, theZombieRow, 0.25f, 0.08f);
        if (_plantBuffer.Count > 0 && _plantBuffer[0] != null && _plantBuffer[0].thePlantHealth > 0)
            _plantBuffer[0].TakeDamage(Mathf.Max(40, lightningDamage));
        GameAPP.PlaySound((int)SoundType.Lighting);
    }

    public override void Buttered(float time = 4f, bool sprite = true) { }

    public override void SetFreeze(float time) { }

    public override void SetMindControl(bool mustControl = false) { }

    public override void EatGarlic(Plant plant, float time = 1f, bool withSound = true) { }

    public override void Charred() => TakeDamage((int)DamageType.Explode, 1800);

    public override bool CanAttack(IDamageable target) => false;

    protected override void OnTriggerStay2D(Collider2D collision) { }

    public override long GetDamage(long theDamage, DamageType theDamageType, bool fix = false, MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        long damage = base.GetDamage(theDamage, theDamageType, fix, fromType);
        return theDamageType == DamageType.MaxDamage ? System.Math.Min(damage, 5000L) : damage;
    }

    protected override int AdjustIncomingDamage(DamageType type, int damage) =>
        Lawnf.ToInt(GetDamage(damage, type));

    public virtual void CanAttack()
    {
        var a = anim; if (a != null) a.SetBool("isAttacking", false);
    }

    public virtual void ClearBallLightning()
    {
        if (_ballGlowGo != null)
        {
            if (Application.isPlaying) Destroy(_ballGlowGo);
            else DestroyImmediate(_ballGlowGo);
            _ballGlowGo = null;
            _ballGlowRenderer = null;
        }
        if (_ballGlowSprite != null)
        {
            if (Application.isPlaying) Destroy(_ballGlowSprite);
            else DestroyImmediate(_ballGlowSprite);
            _ballGlowSprite = null;
        }
        if (_ballGlowTex != null)
        {
            if (Application.isPlaying) Destroy(_ballGlowTex);
            else DestroyImmediate(_ballGlowTex);
            _ballGlowTex = null;
        }
    }

    public virtual void ClearSkill()
    {
        RestoreRushSprites();
        ClearBallLightning();
        _plantBuffer.Clear();
        _skillState = SkillState.Idle;
    }

    public virtual void EatGarlic()
    {
        if (theStatus == 1) return; // 4.1 boss immunity
    }

    public virtual void FaceDirection()
    {
        MoveTo();
    }

    public virtual void GatherPlants()
    {
        _plantBuffer.Clear();
        var b = board != null ? board : Board.Instance;
        if (b == null || b.plantArray == null) return;
        foreach (var go in b.plantArray)
        {
            if (go == null || !go.TryGetComponent<Plant>(out var p) || p.thePlantHealth <= 0) continue;
            if (Mathf.Abs(p.thePlantRow - theZombieRow) <= 1 && p.transform.position.x <= transform.position.x + 1.5f)
                _plantBuffer.Add(p);
        }
        _plantBuffer.Sort((a, c) =>
        {
            float da = Vector2.SqrMagnitude((Vector2)a.transform.position - (Vector2)transform.position);
            float dc = Vector2.SqrMagnitude((Vector2)c.transform.position - (Vector2)transform.position);
            return da.CompareTo(dc);
        });
    }

    public virtual void GetDamage()
    {
        if (theHealth <= 0) return;
        if (_stormWeather != null && _stormWeather.flash != null)
            _stormWeather.flashTimer = 0.08f;
    }

    public virtual void GetGroundPosition()
    {
        _homePos = new Vector3(transform.position.x, Lawnf.GetBoxYFromRow(Mathf.Clamp(theZombieRow, 0, 5)), transform.position.z);
        _tridentPos = _homePos + new Vector3(-3.5f, 0f, 0f);
    }

    public override void KnockBack(float distance = 1f, int reason = 0) { }

    public virtual void LateUpdate()
    {
        AlignArmPose();
    }

    public virtual void MakeBallSprite()
    {
        if (_ballGlowTex == null)
        {
            const int size = 64;
            _ballGlowTex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "BossBallLightningGlow" };
            var pixels = new Color[size * size];
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - r);
                    pixels[y * size + x] = new Color(0.45f, 0.88f, 1f, a * a);
                }
            }
            _ballGlowTex.SetPixels(pixels);
            _ballGlowTex.Apply();
        }
        if (_ballGlowSprite == null)
            _ballGlowSprite = Sprite.Create(_ballGlowTex, new Rect(0, 0, _ballGlowTex.width, _ballGlowTex.height), new Vector2(0.5f, 0.5f), 64f);
    }

    public virtual void MoveTo()
    {
        if (theStatus != 1 && GameAPP.theGameStatus == 0 && TryGetComponent<Rigidbody2D>(out var _rb))
            _rb.velocity = new Vector2(-Mathf.Max(0.4f, theSpeed), 0f);
    }

    public virtual void NextRushSegment()
    {
        int count = lightningRushCount;
        if (_rushStep >= count)
        {
            RestoreRushSprites();
            _skillState = SkillState.Idle;
            return;
        }
        _rushStep++;
        _stateTimer = lightningRushStepTime;
        Vector3 prev = transform.position;
        Vector3 next = prev + new Vector3(-1.35f, 0f, 0f);
        transform.position = next;
        if (board != null)
        {
            UltimateFootballDrownBossEffect.Afterimage(this, board.transform, theZombieRow);
            UltimateFootballDrownBossEffect.Lightning(board.transform, prev, next, theZombieRow, 0.22f, 0.09f);
        }
        float rad = lightningRushRadius;
        foreach (var p in Lawnf.GetAllPlants(board))
        {
            if (p != null && p.thePlantHealth > 0 && Vector2.Distance(p.transform.position, next) <= rad)
                p.TakeDamage(Mathf.Max(80, lightningDamage));
        }
    }

    protected override void OnAnimatorMove()
    {
        if (anim != null && GameAPP.theGameStatus == 0 && !isStopped && !isFrozen)
        {
            Vector3 delta = anim.deltaPosition;
            if (Mathf.Abs(delta.x) > 0f)
                transform.position += new Vector3(delta.x, 0f, 0f);
        }
        MoveYUpdate();
    }

    public virtual void OnDestroy()
    {
        ReleaseStormWeather();
        ClearSkill();
    }

    public virtual void OnDisable()
    {
        ReleaseStormWeather();
    }

    public virtual void OnEnable()
    {
        AcquireStormWeather();
    }

    public virtual void ReleaseStormWeather()
    {
        if (_stormWeather == null) return;
        _stormWeather.bosses.Remove(this);
        if (_stormWeather.bosses.Count == 0)
        {
            if (_stormWeather.root != null)
            {
                if (Application.isPlaying) Destroy(_stormWeather.root);
                else DestroyImmediate(_stormWeather.root);
            }
            if (_stormWeather.solidSprite != null)
            {
                if (Application.isPlaying) Destroy(_stormWeather.solidSprite);
                else DestroyImmediate(_stormWeather.solidSprite);
            }
            if (_stormWeather.solidTexture != null)
            {
                if (Application.isPlaying) Destroy(_stormWeather.solidTexture);
                else DestroyImmediate(_stormWeather.solidTexture);
            }
            _stormWeather = null;
        }
    }

    public virtual void RestoreRushSprites()
    {
        foreach (var sr in _rushHiddenSprites)
            if (sr != null) sr.enabled = true;
        _rushHiddenSprites.Clear();
    }

    public virtual void SetState()
    {
        _skillState = SkillState.Idle;
        _stateTimer = 0f;
    }

    public virtual void ShowBallLightning()
    {
        MakeBallSprite();
        if (_ballGlowGo == null)
        {
            _ballGlowGo = new GameObject("BossBallLightning");
            _ballGlowGo.transform.SetParent(board != null ? board.transform : transform, false);
            _ballGlowRenderer = _ballGlowGo.AddComponent<SpriteRenderer>();
            _ballGlowRenderer.sprite = _ballGlowSprite;
            _ballGlowRenderer.sortingLayerName = $"particle{Mathf.Clamp(theZombieRow, 0, 5)}";
            _ballGlowRenderer.sortingOrder = 150;
        }
        _ballGlowGo.transform.position = TipPosition();
        _ballGlowGo.SetActive(true);
    }

    public virtual Vector3 TipPosition()
    {
        if (weaponTip != null) return weaponTip.position;
        if (weapon != null) return weapon.position;
        return _tridentPos != Vector3.zero ? _tridentPos : transform.position + new Vector3(-0.9f, 0.7f, 0f);
    }

    public virtual void UpdateBallLightning()
    {
        if (!HasBallLightning) return;
        _ballGlowGo.transform.position = TipPosition();
        float pulse = 1.15f + Mathf.Sin(Time.time * 12f) * 0.25f;
        _ballGlowGo.transform.localScale = new Vector3(pulse, pulse, 1f);
        _lightningTimer += Time.deltaTime;
        float iv = lightningInterval;
        if (_lightningTimer >= iv)
        {
            _lightningTimer = 0f;
            GatherPlants();
            Bolt();
        }
    }

    public virtual void UpdateChannel()
    {
        if (theStatus == 1 || GameAPP.theGameStatus != 0) return;
        if (_skillState == SkillState.Channeling)
        {
            UpdateBallLightning();
            _stateTimer -= Time.deltaTime;
            if (_stateTimer <= 0f) AnimPickupTrident();
        }
    }

    public virtual void UpdateDash()
    {
        if (board != null && Time.frameCount % 6 == 0)
            UltimateFootballDrownBossEffect.Afterimage(this, board.transform, theZombieRow);
        if (_skillState == SkillState.Dashing)
        {
            _stateTimer -= Time.deltaTime;
            if (_stateTimer <= 0f) _skillState = SkillState.Idle;
        }
    }

    public virtual void UpdateFlight()
    {
        CreateParticle.SetParticle((int)ParticleType.RandomCloud_small, TipPosition(), Mathf.Clamp(theZombieRow, 0, 5));
        if (weapon != null && _tridentPos != Vector3.zero)
            weapon.position = Vector3.MoveTowards(weapon.position, _tridentPos, tridentFlightSpeed * Time.deltaTime);
    }

    public virtual void UpdatePickupAttachment()
    {
        if (_skillState == SkillState.PickingUp && weapon != null)
            weapon.position = Vector3.MoveTowards(weapon.position, transform.position + new Vector3(-0.35f, 0.45f, 0f), 14f * Time.deltaTime);
    }

    public virtual void UpdateRush()
    {
        if (theStatus == 1 || GameAPP.theGameStatus != 0) return;
        if (_skillState == SkillState.Rushing)
        {
            _stateTimer -= Time.deltaTime;
            if (_stateTimer <= 0f) NextRushSegment();
        }
    }

    public virtual void UpdateWaiting()
    {
        if (theStatus == 1 || GameAPP.theGameStatus != 0) return;
        _summonTimer -= Time.deltaTime;
        if (_summonTimer <= 0f)
        {
            _summonTimer = summonInterval;
            AnimSummonDrown();
        }
    }

    public virtual void ZombieUpdate()
    {
        if (_stormWeather != null && _stormWeather.flash != null)
        {
            if (_stormWeather.flashTimer > 0f)
            {
                _stormWeather.flashTimer -= Time.deltaTime;
                _stormWeather.flash.color = new Color(0.75f, 0.92f, 1f, Mathf.Clamp01(_stormWeather.flashTimer * 4f) * 0.45f);
            }
            else if (_stormWeather.flash.color.a > 0f)
            {
                _stormWeather.flash.color = new Color(0.75f, 0.92f, 1f, 0f);
            }
        }
        UpdatePickupAttachment();
        UpdateChannel();
        UpdateRush();
        AnimationTimedOut();
    }

    protected void SpawnBossReinforcement()
    {
        if (CreateZombie.Instance != null && Board.Instance != null)
        {
            int row = UnityEngine.Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            int[] pool = new int[] { 0, 2, 4, 24, 35 };
            int zid = pool[UnityEngine.Random.Range(0, pool.Length)];
            if (GameAPP.zombiePrefab[zid] != null) CreateZombie.Instance.SetZombie(9, row, zid, 7.5f, false);
        }
    }

    protected void TriggerBossCrush()
    {
        if (Board.Instance != null && Board.Instance.plantArray != null)
        {
            int row = UnityEngine.Random.Range(0, Mathf.Max(1, Board.Instance.roadNum));
            var plist = new List<GameObject>(Board.Instance.plantArray);
            foreach (var pGo in plist)
            {
                if (pGo != null && pGo.TryGetComponent<Plant>(out var p) && p.thePlantRow == row && p.thePlantColumn >= 6)
                    p.TakeDamage(500);
            }
        }
        GameAPP.PlaySound(74);
    }

    protected override void Start()
    {
        base.Start();
        AcquireStormWeather();
        StormWeatherUpdate();
    }

    protected override void DieEvent()
    {
        ReleaseStormWeather();
        ClearSkill();
        base.DieEvent();
    }

    protected override void BodyTakeDamage(int theDamage)
    {
        theHealth -= theDamage;
        float ratio = theMaxHealth > 0 ? theHealth / theMaxHealth : 1f;
        foreach (Transform part in changeSprites)
        {
            if (part == null || !part.TryGetComponent<SpriteRenderer>(out var sprite)) continue;
            sprite.enabled = ratio > 2f / 3f;
            if (part.childCount > 0)
                part.GetChild(0).gameObject.SetActive(ratio <= 2f / 3f && ratio >= 1f / 3f);
            if (part.childCount > 1)
                part.GetChild(1).gameObject.SetActive(ratio < 1f / 3f);
        }
    }

    protected virtual SpriteRenderer CreateWeatherSprite(string spriteName, Sprite sprite, int order)
    {
        var go = new GameObject(spriteName);
        if (_stormWeather != null && _stormWeather.root != null) go.transform.SetParent(_stormWeather.root.transform, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingLayerName = "particle5";
        sr.sortingOrder = order;
        return sr;
    }

    private float flashTimer;

    protected virtual AudioClip CreateRainSound()
    {
        int sr = 8000;
        var clip = AudioClip.Create("StormRain", sr, 1, sr, false);
        float[] samples = new float[sr];
        for (int i = 0; i < sr; i++) samples[i] = UnityEngine.Random.Range(-0.08f, 0.08f);
        clip.SetData(samples, 0);
        return clip;
    }

    protected virtual ParticleSystem CreateStormParticles(string pName, Material mat, bool ripple)
    {
        var go = new GameObject(pName);
        if (_stormWeather != null && _stormWeather.root != null) go.transform.SetParent(_stormWeather.root.transform, false);
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 0.6f;
        main.startSpeed = ripple ? 0f : 12f;
        return ps;
    }

    protected virtual void CreateStormWeather() => AcquireStormWeather();

    protected virtual void DisposeStormWeather() => ReleaseStormWeather();

    protected virtual void PlayStormThunder() => GameAPP.PlaySound((int)SoundType.ThunderLightning, Mathf.Max(0.2f, stormThunderVolume), 1f);

    protected virtual void UpdateStormVisuals()
    {
        if (_stormWeather != null && _stormWeather.flash != null)
        {
            flashTimer += Time.unscaledDeltaTime;
            float a = Mathf.PingPong(flashTimer * 0.4f, 0.12f);
            _stormWeather.flash.color = new Color(0.75f, 0.92f, 1f, a);
        }
    }

    public async void StormWeatherUpdate()
    {
        var token = this.GetCancellationTokenOnDestroy();
        while (!token.IsCancellationRequested && theStatus != 1 && HasActiveStorm)
        {
            UpdateStormVisuals();
            if (UnityEngine.Random.Range(0, 180) == 0) PlayStormThunder();
            if (await Cysharp.Threading.Tasks.UniTask.Yield(Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token)
                .SuppressCancellationThrow()) return;
        }
    }
}

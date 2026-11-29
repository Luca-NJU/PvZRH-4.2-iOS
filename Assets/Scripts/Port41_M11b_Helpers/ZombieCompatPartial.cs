using System.Collections;
using PlantType = MixData.PlantType;
using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Zombie
{
    public bool isGold;
    public bool travelHealthApplied;
    // The shared runtime timer must not shadow the serialized timers in legacy shooters.
    [NonSerialized] public float theZombieAttackCountDown;
    [NonSerialized] public Vector2 centerPosition;
    public Action<Zombie> onDeath;
    private readonly HashSet<int> zombieBuffs = new HashSet<int>();
    private float poisonTime;
    private float poisonTick;
    private bool ultiEmbered;
    private PlantType damageReportSource = (PlantType)(-1);
    private int sourcedDamageForEvent;
    internal int PoisonLevel { get; set; }
    internal float PoisonTime => poisonTime;

    public bool isFrozen => theFreezeCountDown > 0f || freezeSpeed == 0f;
    public Team Team => isMindControlled ? Team.Player : Team.AI;
    public void ChangeStatus(int status) => EvoCompatExtensions.ChangeStatus(this, status);
    public void ModifyArmor(float mult) => EvoCompatExtensions.ModifyArmor(this, mult);
    public int GetColumn() => Column;
    public virtual void SetMindControl(int flag) => SetMindControl(flag != 0);

    public bool HasBuff(EffectType buffType) => HasBuff((int)buffType);

    public bool HasBuff(int buffId)
    {
        if (buffId == (int)EffectType.Poison) return poisonTime > 0f;
        if (zombieBuffs.Contains(buffId)) return true;
        switch (buffId)
        {
            case 0: return theSlowCountDown > 0f || coldSpeed < 1f;
            case 1: return isJalaed;
            case 2: return theFreezeCountDown > 0f || freezeSpeed == 0f;
            case (int)EffectType.Butter: return theButterCountDown > 0f;
            case (int)EffectType.Kelp: return _kelpedTimer > 0f;
            default: return false;
        }
    }

    public void AddBuff(int buffId)
    {
        if (zombieBuffs.Add(buffId) && buffId == (int)EffectType.Ember)
            RefreshControlTint();
    }

    public void AddBuff(EffectType buffType) => AddBuff((int)buffType);
    public void RemoveBuff(int buffId)
    {
        bool removed = zombieBuffs.Remove(buffId);
        if (removed && buffId == (int)EffectType.Ember)
            RefreshControlTint();
        if (buffId == (int)EffectType.Poison && poisonTime > 0f)
        {
            poisonTime = 0f;
            poisonTick = 0f;
            PoisonLevel = 0;
            if (HasBuff(EffectType.Ember)) RefreshControlTint();
        }
    }

    public float CurrentFirstHealth => theHealth;

    public virtual void SetGold()
    {
        isGold = true;
        if (HasBuff(EffectType.Ember)) RefreshControlTint();
        else UnitVisualEffectBridge.GetOrAdd(gameObject).SetTintColor(new Color(1f, 0.85f, 0.25f, 1f));
    }

    public long CurrentAllHealth =>
        (long)Mathf.Max(0f, theHealth)
        + Math.Max(0, theFirstArmorHealth)
        + Math.Max(0, theSecondArmorHealth);

    public long TotalAllHealth =>
        (long)Math.Max(1, theMaxHealth)
        + Math.Max(0, theFirstArmorMaxHealth)
        + Math.Max(0, theSecondArmorMaxHealth);

    public Vector2 Position => shadow != null
        ? new Vector2(shadow.transform.position.x, shadow.transform.position.y)
        : new Vector2(transform.position.x, transform.position.y);

    public int Column => Lawnf.GetColumnFromX(transform.position.x);

    public void Recover(float amount)
    {
        if (amount <= 0f || theStatus == 1) return;
        theHealth = Mathf.Min(theMaxHealth, theHealth + amount);
    }

    public void AdjustPosition()
    {
        if (Mouse.Instance == null || isChangingRow) return;
        float footX = shadow != null ? shadow.transform.position.x : transform.position.x;
        float targetY = Mouse.Instance.GetLandY(footX, theZombieRow) + 0.1f;
        if (inWater) targetY += 0.3f;
        if (shadow != null)
        {
            float deltaY = targetY - shadow.transform.position.y;
            transform.position = new Vector3(transform.position.x, transform.position.y + deltaY, transform.position.z);
        }
        else
        {
            transform.position = new Vector3(transform.position.x, targetY, transform.position.z);
        }
    }

    public void AdjustPosition(Vector3 position)
    {
        if (shadow != null)
        {
            Vector3 delta = position - shadow.transform.position;
            transform.position += delta;
        }
        else
        {
            transform.position = position;
        }
    }

    protected bool CheckExist(ZombieType zombieType) => CheckExist((int)zombieType);

    protected bool CheckExist(int zombieType)
    {
        Board b = board != null ? board : Board.Instance;
        if (b == null || b.zombieArray == null) return false;
        foreach (GameObject go in b.zombieArray)
        {
            if (go != null && go.TryGetComponent<Zombie>(out var z) && z.theStatus != 1 && !z.isMindControlled && z.theZombieType == zombieType)
                return true;
        }
        return false;
    }

    public Transform shoot;
    public int attributeCount;
    public float attributeCountDown;
    public bool beforeDying;
    public bool isSplited;

    public float GetTimer(ZombieTimer timer) =>
        _compatTimerDict.TryGetValue(timer, out float value) ? value : 0f;

    public virtual void KnockBack(float distance = 1f, int reason = 0)
    {
        if (theStatus == 1 || theStatus == 3 || theStatus == 9) return;
        float dir = isMindControlled ? -1f : 1f;
        transform.position += new Vector3(dir * distance, 0f, 0f);
        AdjustPosition();
    }

    public virtual void SetKelped(float time = 4f, bool land = false)
    {
        if (theStatus == 1 || time <= 0f || HasBuff(EffectType.Immune)) return;
        _kelpedTimer = Mathf.Max(_kelpedTimer, time);
        _kelpedSpeed = Mathf.Min(_kelpedSpeed, land ? 0.55f : 0.35f);
        RefreshControlTint();
    }

    internal void ClearKelp()
    {
        if (_kelpedTimer <= 0f) return;
        _kelpedTimer = 0f;
        _kelpedSpeed = 1f;
        RefreshControlTint();
    }

    public virtual void Launch(float speedY = 6f)
    {
        if (TypeMgr.IsDriverZombie((ZombieType)theZombieType) || TypeMgr.IsBossZombie(theZombieType)) return;
        if (TryGetComponent<Rigidbody2D>(out var rb) && !rb.isKinematic)
        {
            rb.velocity = new Vector2(rb.velocity.x, speedY);
        }
        else
        {
            transform.position += Vector3.up * Mathf.Clamp(speedY * 0.08f, 0.2f, 1.5f);
            AdjustPosition();
        }
    }

    public virtual void SetEmbered(bool ulti = false)
    {
        if (theStatus == 1) return;
        AddBuff(EffectType.Ember);
        if (ulti) ultiEmbered = true;
    }

    public virtual void SetPoison(float time = 10f)
    {
        if (theStatus == 1 || time <= 0f) return;
        ApplyPoison(time);
        int cap = Lawnf.TravelUltimateLevel(13) switch
        {
            1 => 120,
            2 => 10000000,
            _ => 30
        };
        PoisonLevel = Mathf.Min(cap, PoisonLevel + (ultiEmbered ? 2 : 1));
    }

    internal bool SetPoisonTime(float time)
    {
        if (time <= 0f)
        {
            RemoveBuff((int)EffectType.Poison);
            return true;
        }

        if (theStatus == (int)ZombieStatus.Dying) return false;
        if (poisonTime <= 0f) SetPoison(time);
        if (poisonTime <= 0f) return false;
        poisonTime = time;
        return true;
    }

    public virtual void AddPoisonLevel()
    {
        if (theStatus == 1) return;
        if (PoisonLevel > 5 || Lawnf.TravelUltimate(13))
        {
            SetPoison(10f);
            return;
        }

        if (PoisonLevel == 5) ApplyPoison(5f);
        else PoisonLevel++;
    }

    private void ApplyPoison(float time)
    {
        poisonTime += time;
        ClearJalaed();
        if (HasBuff(EffectType.Ember)) RefreshControlTint();
    }

    internal void ClearJalaed()
    {
        bool wasHeated = isJalaed;
        isJalaed = false;
        RemoveBuff((int)EffectType.Jala);
        if (wasHeated) RefreshControlTint();
    }

    private void UpdatePoison(float deltaTime)
    {
        if (poisonTime <= 0f || theStatus == 1 || GameAPP.theGameStatus != 0) return;

        if (!HasBuff(EffectType.Ember))
        {
            if (poisonTime <= deltaTime)
            {
                RemoveBuff((int)EffectType.Poison);
                return;
            }
            poisonTime -= deltaTime;
        }

        poisonTick -= deltaTime;
        if (poisonTick > 0f) return;
        poisonTick = 1f;
        DamagedByPoison();
    }

    // The older ultimate Doom projectile still calls the integer compatibility overload.
    public void DamagedByPoison(int damage)
    {
        AddPoisonLevel();
        TakeDamage((int)DamageType.NormalAll, Mathf.Max(1, damage));
    }

    public void DamagedByPoison(float damageMultiplier = 1f)
    {
        if (AdvantureData.GetResult(52, 1)) damageMultiplier *= 1.2f;
        TakeDamage((int)DamageType.Shieldless, (int)(20f * PoisonLevel * damageMultiplier));
    }

    internal void TakeSourcedDamage(DamageType type, int damage, PlantType source)
    {
        if (source == (PlantType)(-1) || board == null)
        {
            TakeDamage((int)type, damage);
            return;
        }

        long healthBefore = CurrentAllHealth;
        PlantType previousSource = damageReportSource;
        int previousEventDamage = sourcedDamageForEvent;
        int eventDamage;
        damageReportSource = source;
        sourcedDamageForEvent = 0;
        try
        {
            TakeDamage((int)type, damage);
            eventDamage = sourcedDamageForEvent;
        }
        finally
        {
            damageReportSource = previousSource;
            sourcedDamageForEvent = previousEventDamage;
        }

        long healthLost = healthBefore - CurrentAllHealth;
        if (healthLost > 0)
        {
            board.EnsureDamageReporter().Report(source, healthLost, Position);
            if (TravelRogueManager.IsLevel && !isMindControlled)
                TravelRogueManager.Run?.RecordDamage(source, healthLost);
        }
        if (eventDamage > 0)
        {
            EventManager.TriggerEventOnZombieTakeDamage(new DamageInfo
            {
                zombie = this,
                thePlantType = source,
                damage = eventDamage
            });
        }
    }

    public virtual long GetDamage(long theDamage, DamageType theDamageType, bool fix = false, MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        float dmg = theDamage;
        if (!fix && _compatFragiles.Count > 0)
        {
            float fMult = 1f;
            foreach (var kv in _compatFragiles) fMult += kv.Value;
            dmg *= Mathf.Max(0.1f, fMult);
        }
        if (EffectiveFreezeSpeed < 1f && theDamageType == DamageType.Ice) dmg *= 1.1f;
        return (long)Mathf.Max(0f, dmg);
    }

    public virtual void Buttered(float time = 4f, bool sprite = true)
    {
        if (theStatus == 1 || beforeDying || time <= 0f || HasBuff(EffectType.Immune)) return;
        if (theStatus == TypeMgr.AirborneZombieStatus && TypeMgr.IsAirborneZombie(this)) return;

        switch (theZombieType)
        {
            case 14:
            case 16:
            case 18:
            case 44:
            case 46:
            case 200:
            case 201:
            case 222:
            case 237:
            case 310:
            case 311:
            case 312:
            case 313:
            case 314:
                return;
        }
        switch (theStatus)
        {
            case 3:
            case 9:
            case 10:
            case 12:
            case 13:
            case 14:
            case 19:
            case 20:
            case 22:
            case 23:
            case 24:
            case 44:
                return;
        }

        if (AdvantureData.GetResult(51, 1)) time *= 1.2f;
        theButterCountDown = Mathf.Max(theButterCountDown, time);
        AdvantureMission.TryAddCount((AdvantureLevel)51);
    }

    private readonly Dictionary<ZombieTimer, float> _compatTimerDict = new Dictionary<ZombieTimer, float>();
    private readonly Dictionary<ZombieFragile, float> _compatFragiles = new Dictionary<ZombieFragile, float>();
    private readonly Dictionary<ArmorBonus, float> _compatArmorBonuses = new Dictionary<ArmorBonus, float>();
    private float _garlicExpireTime;
    private float _kelpedTimer;
    private float _kelpedSpeed = 1f;

    private float EffectiveFreezeSpeed => portalRemaining > 0f ? 0f : _kelpedTimer > 0f ? Mathf.Min(freezeSpeed, _kelpedSpeed) : freezeSpeed;

    public void AddTimer(ZombieTimer zombieTimer, float value)
    {
        _compatTimerDict[zombieTimer] = (_compatTimerDict.TryGetValue(zombieTimer, out float prev) ? prev : 0f) + value;
    }

    protected virtual void AnimLoseActive(Transform obj)
    {
        if (obj == null) return;
        obj.gameObject.SetActive(false);
        foreach (Transform child in obj) if (child != null) child.gameObject.SetActive(false);
    }

    protected virtual void AttackEffect(Plant plant)
    {
        if (plant != null && theAttackDamage > 0) plant.TakeDamage(theAttackDamage, 0);
    }

    protected virtual void AttackUpdate()
    {
        if (!isAttacking) return;
        if (theAttackTarget != null && theAttackTarget.TryGetComponent<Plant>(out var targetPlant) && targetPlant.thePlantHealth > 0)
        {
            AttackEffect(targetPlant);
            return;
        }
        if (board != null && board.plantArray != null)
        {
            Plant closest = null;
            float best = 1.15f;
            for (int i = 0; i < board.plantArray.Length; i++)
            {
                var go = board.plantArray[i];
                if (go == null || !go.TryGetComponent<Plant>(out var p) || p.thePlantHealth <= 0 || p.thePlantRow != theZombieRow) continue;
                float d = Mathf.Abs(p.transform.position.x - transform.position.x);
                if (d < best) { best = d; closest = p; }
            }
            if (closest != null) { theAttackTarget = closest.gameObject; AttackEffect(closest); }
        }
    }

    public virtual void BeSmall(float scale = 0.7f)
    {
        float s = Mathf.Clamp(scale, 0.2f, 2f);
        transform.localScale = new Vector3(s, s, 1f);
        AdjustPosition();
    }

    public virtual bool CanAttack(IDamageable target)
    {
        if (target == null || target.Team == Team || theStatus == 1 || theStatus == 3 || theStatus == 9) return false;
        if (target is Plant p)
        {
            if (p.thePlantHealth <= 0 || p.thePlantRow != theZombieRow) return false;
            if (p.isShort && theStatus != 7) return false;
        }
        return true;
    }

    protected virtual void ChangeArmSpirte(GameObject arm)
    {
        if (arm != null && arm.TryGetComponent<SpriteRenderer>(out var sr)) sr.enabled = false;
    }

    protected virtual Plant CrashEntity(Collider2D collision, bool inWater = false, float knockBack = 1f)
    {
        if (collision == null || !collision.TryGetComponent<Plant>(out var p)) return null;
        if (p.thePlantRow == theZombieRow && p.thePlantHealth > 0)
        {
            p.Crashed(this);
            if (knockBack != 0f) RealKnockBack(-Mathf.Abs(knockBack));
        }
        return p;
    }

    protected Plant CrashLandVehicle(Collider2D collision, float knockBack, Action puncture)
    {
        if (!isMindControlled && collision.TryGetComponent<Plant>(out var plant))
        {
            if (plant.thePlantRow != theZombieRow || plant.thePlantHealth <= 0 || TypeMgr.IsCaltrop(plant.thePlantType) ||
                (board.isTowerDefense && board.GetBoxType(plant.thePlantColumn, plant.thePlantRow) == BoxType.Grass))
                return null;

            bool obsidianNut = plant.thePlantType == (int)PlantType.ObsidianWallNut;
            bool caltropNut = plant.thePlantType == (int)PlantType.CaltropNut;
            bool uncrashable = TypeMgr.UncrashablePlant(plant);
            bool protectedByPumpkin = (caltropNut || !obsidianNut && !uncrashable) && plant.TryProtectByCaltropPumpkin(this);
            if (obsidianNut || caltropNut)
            {
                GameAPP.PlaySound(77, 0.5f);
                puncture();
            }
            if (!protectedByPumpkin && !obsidianNut && !caltropNut && !uncrashable)
            {
                GameAPP.PlaySound(UnityEngine.Random.Range(8, 10), 0.5f);
                plant.Crashed(this);
                return plant;
            }
            if (!protectedByPumpkin)
            {
                plant.FlashOnce();
                plant.TakeDamage(500, 20);
            }
            float distance = Lawnf.TravelDebuff(TravelDebuff.死追不放) ? knockBack * 0.5f : knockBack;
            transform.Translate(distance, 0f, 0f);
            GameAPP.PlaySound(UnityEngine.Random.Range(72, 74), 0.5f);
            return plant;
        }

        if (collision.TryGetComponent<Zombie>(out var zombie) && zombie.theZombieRow == theZombieRow &&
            zombie.isMindControlled != isMindControlled && zombie.theStatus != (int)ZombieStatus.Dying &&
            zombie.theStatus != (int)ZombieStatus.Flying && zombie.theStatus != (int)ZombieStatus.Miner_digging)
            zombie.TakeDamage(4, 20);
        return null;
    }

    private void DropCard()
    {
        if (board == null || CreateCoin.Instance == null) return;
        if (board.isTravel) DropCardInRandomTravel();
        else if (board.boardTag.isGarden) DropGardenPlant();
        else if (UnityEngine.Random.value < 0.08f) DropKilledAward();
    }

    private void DropCardInRandomTravel()
    {
        if (board != null && CreateCoin.Instance != null)
            CreateCoin.Instance.SetCoin(Lawnf.GetColumnFromX(transform.position.x), theZombieRow, 0, 0, transform.position);
    }

    private void DropGardenPlant()
    {
        if (board == null) return;
        Vector3 spawnPos = shadow != null ? shadow.transform.position : transform.position;
        int col = Lawnf.GetColumnFromX(spawnPos.x);
        if (board.boardTag.isGarden && CreateItem.Instance != null && UnityEngine.Random.value < 0.25f)
        {
            var money = CreateItem.SetMoney(spawnPos, ItemType.GoldCoin, board.transform, 0.6f);
            if (money != null) money.transform.position = new Vector3(spawnPos.x, spawnPos.y + 0.2f, 0f);
        }
        else if (CreateCoin.Instance != null && UnityEngine.Random.value < 0.18f)
        {
            var coin = CreateCoin.Instance.SetCoin(col, theZombieRow, 0, 0, spawnPos);
            if (coin != null) coin.transform.SetParent(board.transform, true);
        }
    }

    private void DropKilledAward()
    {
        if (CreateCoin.Instance != null && UnityEngine.Random.value < 0.25f)
            CreateCoin.Instance.SetCoin(Lawnf.GetColumnFromX(transform.position.x), theZombieRow, 1, 0, transform.position);
    }

    private void DropWheat()
    {
        if (CreateCoin.Instance != null && UnityEngine.Random.value < 0.15f)
            CreateCoin.Instance.SetCoin(Lawnf.GetColumnFromX(transform.position.x), theZombieRow, 2, 0, transform.position);
    }

    private bool EatEffect(Plant plant)
    {
        if (plant == null || plant.thePlantHealth <= 0) return false;
        plant.TakeDamage(theAttackDamage, 0);
        if (plant.thePlantType == 8 || plant.thePlantType == 1020) EatGarlic(plant, 1f, true);
        return true;
    }

    public virtual void EatGarlic(Plant plant, float time = 1f, bool withSound = true)
    {
        if (TypeMgr.IsDriverZombie((ZombieType)theZombieType) || TypeMgr.IsBossZombie(theZombieType)) return;
        if (plant != null) plant.FlashOnce();
        if (withSound) GameAPP.PlaySound((int)SoundType.Yuck, 0.5f, 1.0f);
        if (board != null && !board.boardTag.isTowerDefence)
        {
            Garliced(withSound, false);
        }
        _garlicExpireTime = Time.time + Mathf.Max(0.2f, time);
    }

    private void EmberExplode()
    {
        Vector3 position = shadow != null ? shadow.transform.position : transform.position;
        position.y += 0.7f;
        position.z = 0f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(position, 4f, plantLayer);
        foreach (var collider in hits)
        {
            if (collider == null || collider.contactCaptureLayers.value == 0 ||
                !collider.TryGetComponent<Plant>(out var plant) || plant.thePlantHealth <= 0)
                continue;

            if (plant.thePlantType == (int)PlantType.DoomTorch && plant is DoomTorch torch)
            {
                torch.Charge(10f);
                plant.FlashOnce();
            }
            else if (plant.thePlantType == (int)PlantType.DoomNut)
            {
                plant.Recover(100);
            }
        }

        GameAPP.PlaySound(40, 0.2f, 1f);
        CreateParticle.SetParticle(ParticleType.BrownCloud_small, position, board?.VisualRow(theZombieRow) ?? theZombieRow);
    }

    protected IEnumerator FadeDeath()
    {
        float alpha = 1f;
        var renderers = GetComponentsInChildren<SpriteRenderer>();
        while (alpha > 0f)
        {
            alpha -= Time.deltaTime * 1.5f;
            foreach (var sr in renderers)
            {
                if (sr != null)
                {
                    var c = sr.color;
                    c.a = Mathf.Clamp01(alpha);
                    sr.color = c;
                }
            }
            yield return null;
        }
        DestoryZombie();
    }

    private void FindAndDestoryZombieHand(GameObject obj)
    {
        if (obj == null) return;
        foreach (Transform child in obj.transform)
            if (child != null && child.name.IndexOf("hand", StringComparison.OrdinalIgnoreCase) >= 0)
                ChangeArmSpirte(child.gameObject);
    }

    protected void FindAndDestoryZombieHead(GameObject obj)
    {
        if (obj == null) return;
        var head = FindZombieHead();
        if (head != null) AnimLoseActive(head.transform);
    }

    protected virtual void FindAndReplaceArmUpperSprite(GameObject obj)
    {
        if (obj == null) return;
        foreach (Transform t in obj.transform)
        {
            if (t != null && (t.CompareTag("ZombieArm") || t.name.IndexOf("arm", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                if (t.TryGetComponent<SpriteRenderer>(out var sr)) sr.enabled = false;
            }
        }
        if (obj.TryGetComponent<SpriteRenderer>(out var rootSr)) rootSr.enabled = false;
    }

    private void FindJaw()
    {
        var q = new Queue<Transform>();
        q.Enqueue(transform);
        while (q.Count > 0)
        {
            var cur = q.Dequeue();
            if (cur == null) continue;
            if (cur.name.IndexOf("jaw", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                cur.gameObject.SetActive(false);
            }
            foreach (Transform c in cur) q.Enqueue(c);
        }
    }

    private GameObject FindZombieHead()
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (child != null && (child.CompareTag("ZombieHead") || child.name == "Zombie_head" || child.name == "Head"))
                return child.gameObject;
        }
        return null;
    }

    public void FireFlyed(int count)
    {
        SetJalaed();
        int stacks = Mathf.Clamp(count, 1, 10);
        for (int i = 0; i < stacks; i++) TakeDamage(1, 20);
        if (ParticleManager.Instance != null)
            ParticleManager.Instance.SetParticle(ParticleType.Fire, transform.position, theZombieRow);
    }

    protected virtual void FirstArmorFall()
    {
        theFirstArmorHealth = 0;
        if (theFirstArmor != null)
        {
            theFirstArmor.SetActive(false);
            foreach (Transform t in theFirstArmor.transform)
                if (t != null) t.gameObject.SetActive(false);
        }
        PlayFallSound();
    }

    public void ForceCarred(PlantType fromType) => TakeDamage(12, 1800);

    public virtual void Garliced(bool playSound = false, bool certainRow = false)
    {
        if (playSound) GameAPP.PlaySound((int)SoundType.Yuck, 0.5f, 1.0f);
        int nextRow = GetAvaliableRow(theZombieRow);
        if (nextRow != theZombieRow) ChangeRow(nextRow);
    }

    protected int GetAvaliableRow(int originalRow)
    {
        int rows = board != null ? board.roadNum : 5;
        if (rows <= 1) return originalRow;
        if (originalRow <= 0) return 1;
        if (originalRow >= rows - 1) return rows - 2;
        return UnityEngine.Random.value < 0.5f ? originalRow - 1 : originalRow + 1;
    }

    private GameObject GetHealth(string name, int order)
    {
        Transform t = transform.Find(name);
        if (t == null) return null;
        if (t.TryGetComponent<UnityEngine.Rendering.SortingGroup>(out var sg))
        {
            sg.sortingLayerID = SortingLayer.NameToID($"zombie{Mathf.Clamp(theZombieRow, 0, 5)}");
            sg.sortingOrder = order;
        }
        return t.gameObject;
    }

    protected virtual bool GetLadder(Plant plant) => false;

    private void InitArmor()
    {
        theFirstArmorMaxHealth = Mathf.Max(theFirstArmorMaxHealth, theFirstArmorHealth);
        theSecondArmorMaxHealth = Mathf.Max(theSecondArmorMaxHealth, theSecondArmorHealth);
        if (theFirstArmorHealth > 0 && theFirstArmor != null) theFirstArmor.SetActive(true);
        if (theSecondArmorHealth > 0 && theSecondArmor != null) theSecondArmor.SetActive(true);
        UpdateHealthText();
    }

    public void InitHealth()
    {
        theMaxHealth = Mathf.Max(theMaxHealth, (int)theHealth);
        theHealth = theMaxHealth;
        UpdateHealthText();
    }

    public void JalaedExplode(bool jala = true, int damage = 100, bool ob = false)
    {
        if (board == null) return;
        Vector3 pos = shadow != null ? shadow.transform.position : transform.position;
        Collider2D[] colliders = Physics2D.OverlapCircleAll(pos, 1.8f);
        foreach (Collider2D col in colliders)
        {
            if (col == null) continue;
            if (col.TryGetComponent<Zombie>(out var z) && z != null && z.theStatus != 1 && z.isMindControlled == isMindControlled)
            {
                z.TakeDamage(0, damage);
                if (jala) z.SetJalaed();
            }
        }
        if (GameAPP.particlePrefab[73] != null)
            UnityEngine.Object.Instantiate(GameAPP.particlePrefab[73], pos, Quaternion.identity, board.transform);
        GameAPP.PlaySound(UnityEngine.Random.Range(35, 38), 0.5f, 1.0f);
    }

    public void ModifyArmor(ArmorBonus bonusType, float value, bool add = false, float lim = 0f)
    {
        _compatArmorBonuses[bonusType] = add && _compatArmorBonuses.TryGetValue(bonusType, out float prev) ? prev + value : value;
        if (lim > 0f && _compatArmorBonuses[bonusType] > lim) _compatArmorBonuses[bonusType] = lim;
    }

    public void ModifyFragile(ZombieFragile type, float value)
    {
        if (!_compatFragiles.TryGetValue(type, out float prev) || value > prev)
            _compatFragiles[type] = value;
        float sum = 1f;
        foreach (var kv in _compatFragiles) sum += kv.Value;
        UpdateHealthText();
    }

    protected bool IsInAirborneOrJumpTransition()
    {
        if (isChangingRow) return true;
        if (TypeMgr.IsAirborneZombie(this)) return true;
        if (this is PolevaulterZombie pv && (pv.polevaulterStatus == 1 || theStatus == 3)) return true;
        if (this is DolphinriderZ && (theStatus == 9 || (anim != null && anim.GetCurrentAnimatorStateInfo(0).IsName("dolphinjump")))) return true;
        if (this is PogoZombie && theStatus != 0) return true;
        if (this is ImpZombie imp && imp.IsAirborne) return true;
        if (this is HorseBoss hb && hb.jumping) return true;
        if (this is Jackbox_b && theStatus == 20) return true;
        if (this is BungiZombie) return true;
        return false;
    }

    protected void MoveYUpdate()
    {
        if (Mouse.Instance == null || theStatus == 1 || isChangingRow || IsInAirborneOrJumpTransition()) return;
        float footX = shadow != null ? shadow.transform.position.x : transform.position.x;
        float footY = shadow != null ? shadow.transform.position.y : transform.position.y;
        float targetY = Mouse.Instance.GetLandY(footX, theZombieRow) + 0.1f + (inWater ? 0.3f : 0f);
        float diff = targetY - footY;
        if (Mathf.Abs(diff) > 0.005f)
        {
            float step = diff * Mathf.Clamp01(Time.deltaTime * 8f);
            if (step == 0f) step = diff;
            transform.position = new Vector3(transform.position.x, transform.position.y + step, transform.position.z);
        }
    }

    private void NotifyTravelRogueDamage(long healthBefore, PlantType reportType)
    {
        long delta = Math.Max(0, healthBefore - (long)theHealth);
        if (delta > 0 && TravelRogueManager.IsLevel && board != null && board.TryGetComponent<DamageReporter>(out var rep))
            rep.Report(reportType, delta, transform.position);
    }

    protected virtual void OnAnimatorMove()
    {
        if (GameAPP.theGameStatus != 0 || anim == null) return;
        if (isMoving && !isStopped && !isFrozen)
        {
            Vector3 delta = anim.deltaPosition;
            if (Mathf.Abs(delta.x) > 0f)
            {
                // Rotate(0, 180, 0) already flips Animator.deltaPosition.x in world space.
                transform.position += new Vector3(delta.x, 0f, 0f);
            }
        }
        MoveYUpdate();
    }

    protected virtual void OnConerMove()
    {
        if (board == null || !board.boardTag.isTowerDefence) return;
        float step = (anim != null && anim.deltaPosition.magnitude > 0.001f) ? anim.deltaPosition.magnitude : theSpeed * Time.fixedDeltaTime;
        if (TryGetComponent<Rigidbody2D>(out var rb) && !rb.isKinematic)
            rb.MovePosition(rb.position + Vector2.left * step);
        else
            transform.Translate(Vector3.left * step);
    }

    protected virtual void OnFixedUpdate()
    {
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        UpdateCenterPosition();
        RecoverGarliced();
        if (TryGetComponent<Rigidbody2D>(out var rb) && !rb.isKinematic && isMoving && !isStopped && !isAttacking)
        {
            float dir = isMindControlled ? 1f : -1f;
            rb.MovePosition(rb.position + new Vector2(dir * theSpeed * 0.45f * Time.fixedDeltaTime, 0f));
        }
    }

    private void OnTakeDamage()
    {
        UpdateHealthText();
        if (theHealth <= 0 && CreateItem.Instance != null && board != null && board.boardTag.isGarden && UnityEngine.Random.value < 0.1f)
            CreateItem.Instance.SetCoin(Lawnf.GetColumnFromX(transform.position.x), theZombieRow, 0, 0, transform.position);
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.TryGetComponent<Plant>(out var p) && p.thePlantRow == theZombieRow && p.thePlantHealth > 0)
            p.FlashOnce();
    }

    protected virtual void PlayEatSound2() => PlayEatSound();

    public virtual void RealKnockBack(float x)
    {
        transform.position += new Vector3(x, 0f, 0f);
        UpdateCenterPosition();
    }

    private void RecoverGarliced()
    {
        if (_garlicExpireTime > 0f && Time.time >= _garlicExpireTime) _garlicExpireTime = 0f;
    }

    private void RemoveFromLink()
    {
        if (board != null && board.zombieArray != null) board.zombieArray.Remove(gameObject);
        theAttackTarget = null;
        isAttacking = false;
    }

    public void Scared(float speeder = 2f)
    {
        theOriginSpeed = Mathf.Max(0.2f, theOriginSpeed * speeder);
        UpdateSpeed();
    }

    protected virtual void SecondArmorFall()
    {
        theSecondArmorHealth = 0;
        if (theSecondArmor != null)
        {
            theSecondArmor.SetActive(false);
            if (theSecondArmor.TryGetComponent<SpriteRenderer>(out var sr)) sr.sortingOrder -= 1;
        }
        PlayFallSound();
    }

    private float portalRemaining;
    private float portalElapsed;
    private Particle portalGlow;

    public virtual void SetPortaled(float timer = 1.5f)
    {
        if (theStatus == (int)ZombieStatus.Dying || beforeDying || timer <= 0f) return;
        if (TypeMgr.IsBossZombie(theZombieType))
        {
            int damage = Lawnf.TravelUltimate(41) ? (int)(100 + (theHealth + theFirstArmorHealth) * .01f * timer) : 100;
            TakeDamage((int)DamageType.Normal, damage);
            return;
        }
        if (portalRemaining <= 0f)
        {
            portalElapsed = 0f;
            AddBuff(EffectType.Portal);
            Vector2 position = BulletHitFilter.TryGetAimPoint(this, out var point) ? (Vector2)point : (Vector2)transform.position;
            portalGlow = ParticleManager.Instance?.SetParticle(110, position, theZombieRow);
            if (portalGlow != null) portalGlow.transform.SetParent(transform, true);
        }
        portalRemaining = Mathf.Max(portalRemaining, timer);
    }

    private void UpdatePortal(float deltaTime)
    {
        if (portalRemaining <= 0f || GameAPP.theGameStatus != 0) return;
        portalElapsed += deltaTime;
        portalRemaining = Mathf.Max(0f, portalRemaining - deltaTime);
        bool banish = portalElapsed > CurrentAllHealth / 30;
        if (!banish && portalRemaining > 0f) return;
        portalRemaining = 0f;
        RemoveBuff((int)EffectType.Portal);
        if (portalGlow != null) Destroy(portalGlow.gameObject);
        if (banish) Die(1);
        else TakeDamage((int)DamageType.Shieldless, (int)(portalElapsed * 30f));
        portalElapsed = 0f;
    }

    private void ShootingDropSun()
    {
        if (CreateCoin.Instance != null)
            CreateCoin.Instance.SetCoin(Lawnf.GetColumnFromX(transform.position.x), theZombieRow, 0, 0, transform.position);
    }

    protected BoxCollider2D EnsureTriggerBoxCollider(Vector2 fallbackOffset, Vector2 fallbackSize)
    {
        if (TryGetComponent<BoxCollider2D>(out var existing))
        {
            existing.isTrigger = true;
            return existing;
        }
        Vector2 offset = fallbackOffset;
        Vector2 size = fallbackSize;
        if (TryGetComponent<PolygonCollider2D>(out var poly))
        {
            bool any = false;
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
            Vector2 max = new Vector2(float.MinValue, float.MinValue);
            for (int p = 0; p < poly.pathCount; p++)
            {
                var pts = poly.GetPath(p);
                for (int i = 0; i < pts.Length; i++)
                {
                    any = true;
                    min = Vector2.Min(min, pts[i]);
                    max = Vector2.Max(max, pts[i]);
                }
            }
            if (any)
            {
                offset = (min + max) * 0.5f + poly.offset;
                size = Vector2.Max(max - min, new Vector2(0.5f, 0.5f));
            }
            poly.enabled = false;
        }
        var box = gameObject.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = offset;
        box.size = size;
        return box;
    }

    private void UpdateCenterPosition()
    {
        // Syncs centerPosition from collider bounds (or shadow + 0.5f) without mutating shadow.localPosition.
        if (TryGetComponent<Collider2D>(out var col) && col != null && col.enabled)
        {
            var c = col.bounds.center;
            centerPosition = new Vector2(c.x, c.y);
        }
        else if (shadow != null)
        {
            var p = shadow.transform.position;
            centerPosition = new Vector2(p.x, p.y + 0.5f);
        }
        else
        {
            var p = transform.position;
            centerPosition = new Vector2(p.x, p.y + 0.5f);
        }
    }

    public virtual void UpdateColor(ZombieColor zombieColor = ZombieColor.Default)
    {
        if (HasBuff(EffectType.Ember))
        {
            SetColor(gameObject, (int)zombieColor);
            return;
        }

        Color target = Color.white;
        switch (zombieColor)
        {
            case ZombieColor.Cold: target = new Color(0.55f, 0.78f, 1f, 1f); break;
            case ZombieColor.MindConrolled: target = new Color(1f, 0.6f, 0.95f, 1f); break;
            case ZombieColor.Jalaed: target = new Color(1f, 0.6f, 0.45f, 1f); break;
            case ZombieColor.Doom: target = new Color(0.65f, 0.45f, 0.9f, 1f); break;
        }
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>(true))
            if (sr != null) sr.color = target;
    }

    public virtual void UpdateHealthText()
    {
        var tmp = GetComponentInChildren<TMPro.TextMeshPro>(true);
        if (tmp == null) return;
        bool show = board != null && board.boardTag.rShowHealth && theHealth > 0f;
        if (tmp.gameObject.activeSelf != show) tmp.gameObject.SetActive(show);
        if (show)
        {
            int armor = Mathf.Max(0, theFirstArmorHealth) + Mathf.Max(0, theSecondArmorHealth);
            tmp.text = armor > 0 ? $"{Mathf.CeilToInt(theHealth)}+{armor}" : $"{Mathf.CeilToInt(theHealth)}";
        }
    }

    private void UpdateShooting(ref float lastDamage, PlantType fromType)
    {
        if (lastDamage > 0f) NotifyTravelRogueDamage((long)(theHealth + lastDamage), fromType);
    }

    private void UpdateSpeed()
    {
        theSpeed = Mathf.Max(0.05f, theOriginSpeed * freezeSpeed * coldSpeed * grapSpeed);
        if (anim != null) anim.speed = theSpeed;
    }

    private void WhenLeaderDie()
    {
        if (board?.zombieArray == null) return;
        for (int i = 0; i < board.zombieArray.Count; i++)
        {
            var go = board.zombieArray[i];
            if (go != null && go.TryGetComponent<Zombie>(out var z) && z.theStatus != 1 && z != this) z.UpdateSpeed();
        }
    }
}

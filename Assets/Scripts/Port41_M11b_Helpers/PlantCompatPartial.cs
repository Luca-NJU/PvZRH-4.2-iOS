using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

public partial class Plant : MonoBehaviour
{
    public float theFreezeCountDown;
    internal int firstFusionParent = -1;
    internal int secondFusionParent = -1;
    public bool isCaltrop => TypeMgr.IsCaltrop(thePlantType);
    public virtual void TakeDamage(int damage, int damageType) => TakeDamage(damage);
    protected Zombie currentCrashAttacker;
    public void Crashed(Zombie attacker)
    {
        Zombie previous = currentCrashAttacker;
        currentCrashAttacker = attacker;
        try { Crashed(); }
        finally { currentCrashAttacker = previous; }
    }

    internal Plant GetProtectingPumpkin()
    {
        var gridSystem = board?.gridSystem;
        if (gridSystem == null) return null;

        var onTile = gridSystem.GetGrid(thePlantColumn, thePlantRow)?.GetPlantsOnLayer(PlaceRule.Layer.Pumpkin);
        if (onTile != null)
            foreach (var pumpkin in onTile)
                if (pumpkin != null && pumpkin.thePlantHealth > 0)
                    return pumpkin;

        if (thePlantColumn <= 1) return null;
        var leftTile = gridSystem.GetGrid(thePlantColumn - 1, thePlantRow)?.GetPlantsOnLayer(PlaceRule.Layer.Pumpkin);
        if (leftTile != null)
            foreach (var pumpkin in leftTile)
                if (pumpkin != null && pumpkin.thePlantHealth > 0 && pumpkin.thePlantType == (int)MixData.PlantType.BigPumpkin)
                    return pumpkin;

        return null;
    }

    private readonly Dictionary<PlantSpeedAdder, float> _speedAdders = new Dictionary<PlantSpeedAdder, float>();
    private float _tempDamageExpireTime;
    private float _tempDamageValue;

    public void AddSpeed(float value)
    {
        float drawing = this.GetExtraState().maLiangSpeedMultiplier;
        thePlantSpeed = Mathf.Clamp(thePlantSpeed / drawing + value, .1f, 8f) * drawing;
        if (anim != null) anim.speed = thePlantSpeed;
    }

    public void AddSpeed(PlantSpeedAdder index, float value, float? max = null)
    {
        float next = (_speedAdders.TryGetValue(index, out float prev) ? prev : 0f) + value;
        if (max.HasValue && next > max.Value) next = max.Value;
        _speedAdders[index] = next;
        float mult = 1f;
        foreach (var kv in _speedAdders) mult += kv.Value;
        thePlantSpeed = Mathf.Clamp(mult, .1f, 8f) * this.GetExtraState().maLiangSpeedMultiplier;
        if (anim != null) anim.speed = thePlantSpeed;
    }

    public void AdjustDamage()
    {
        var state = this.GetExtraState();
        state.useAdjustDamageFormula = true;
        state.resolvedAttackDamage = null;
    }

    public void AdjustPosition(Vector3 targetPosition)
    {
        transform.position = targetPosition;
        if (shadow != null) shadow.transform.position = new Vector3(targetPosition.x, targetPosition.y, shadow.transform.position.z);
    }

    public void AdjustPositionY(float y) => AdjustPosition(new Vector3(transform.position.x, transform.position.y + y, transform.position.z));
    public void AdjustY(float y) => AdjustPositionY(y);

    protected bool CheckJackbox()
    {
        if (TypeConfiguration.HasPlantCategory(thePlantType, PlantCategory.UncrashablePlants)) return true;
        if (board?.gridSystem != null)
        {
            var g = board.gridSystem.GetGrid(thePlantColumn, thePlantRow);
            if (g != null)
            {
                foreach (var p in g.plants)
                {
                    if (p != null && TypeConfiguration.HasPlantCategory(p.thePlantType, PlantCategory.MagnetPlants))
                    {
                        if (MagnetSystem.GetPlants(p).Count > 1) return true;
                    }
                }
            }
        }
        return false;
    }

    public virtual void Connected(Plant plant)
    {
        if (plant == null) return;
        if (Lawnf.TravelAdvanced(AdvBuff.磁力护盾))
            ModifyDamage(PlantDamageAdder.Connect, 0.25f, false);
    }

    protected void CreateCannonTarget(Mouse mouse)
    {
        if (mouse != null && board != null) mouse.BeginPlantTarget(this);
    }

    public virtual void SetTargetByMouse(Mouse mouse) { }

    protected virtual void DecreaseHealth(int value)
    {
        thePlantHealth = Mathf.Max(0, thePlantHealth - Mathf.Max(0, value));
        UpdateText();
        if (thePlantHealth <= 0) Die(0);
    }

    private bool FindPineFunrce()
    {
        foreach (var p in Lawnf.Get1x1Plants(thePlantColumn, thePlantRow))
            if (p != null && (p.thePlantType == 1029 || p.thePlantType == 1044)) return true;
        return false;
    }

    protected virtual int GetDamage(int damage)
    {
        float mult = this.GetDamageMultiplier();
        if (TravelMgr.Instance != null && TravelMgr.Instance.DamageAmplification > 0f)
            mult += TravelMgr.Instance.DamageAmplification;
        if (Lawnf.TravelAdvanced(AdvBuff.强力打击)) mult += 0.2f;
        return Mathf.RoundToInt(damage * Mathf.Max(0.1f, mult));
    }

    public virtual void GetShield(float value) => EvoCompatExtensions.GetShield(this, value);

    public virtual void InfluenceByIceShroom() { }
    public virtual void InfluenceByJalapeno() { }

    public void InitText()
    {
        UpdateText();
        if (board != null && board.showPlantHealth > 0)
        {
            var tmp = GetComponentInChildren<TextMeshPro>(true);
            if (tmp != null) tmp.text = $"{thePlantHealth}/{thePlantMaxHealth}";
        }
        OnAfterInitText();
    }

    protected virtual bool Instead(int theDamage)
    {
        var status = Lawnf.GetCrackStatus(thePlantHealth - theDamage, Mathf.Max(1, thePlantMaxHealth));
        if (status == CrackStatus.Bad && Lawnf.TravelAdvanced(AdvBuff.强心针))
        {
            return InsteadRecover();
        }
        return false;
    }

    private bool InsteadRecover()
    {
        if (thePlantHealth >= thePlantMaxHealth) return false;
        Recover(Mathf.Max(5, thePlantMaxHealth / 20));
        return true;
    }

    public void ModifyDamage(PlantDamageAdder index, float value, bool add = false, float? max = null)
        => EvoCompatExtensions.ModifyDamage(this, index, value, add, max);

    public virtual void ModifyHealth(PlantHealthAdder index, float value, bool add = false)
    {
        var pd = PlantDataManager.GetPlantData((MixData.PlantType)thePlantType);
        if (pd.plantHealth > 0f) this.GetExtraState().baseMaxHealth = Mathf.RoundToInt(pd.plantHealth);
        EvoCompatExtensions.ModifyHealth(this, index, value, add);
        UpdateText();
    }

    public async UniTask ModifyScaleAsync(float target, float timer)
    {
        Vector3 startScale = transform.localScale;
        Vector3 endScale = Vector3.one * Mathf.Max(0.1f, target);
        float dur = Mathf.Max(0.01f, timer);
        float elapsed = 0f;
        while (elapsed < dur && this != null)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale, endScale, Mathf.Clamp01(elapsed / dur));
            await UniTask.Yield();
        }
        if (this != null) transform.localScale = endScale;
    }

    public void ModifySpeed(PlantSpeedAdder index, float value)
    {
        _speedAdders[index] = value;
        float mult = 1f;
        foreach (var kv in _speedAdders) mult += kv.Value;
        thePlantSpeed = Mathf.Clamp(mult, .1f, 8f) * this.GetExtraState().maLiangSpeedMultiplier;
        if (anim != null) anim.speed = thePlantSpeed;
    }

    public void ModifyTempDamage(PlantDamageAdder index, float value, float during, bool stack = true)
    {
        _tempDamageValue = stack ? _tempDamageValue + value : value;
        _tempDamageExpireTime = Time.time + Mathf.Max(0.1f, during);
        ModifyDamage(index, _tempDamageValue, false);
        RefreshTempDamage(index, _tempDamageValue, during);
    }

    private async void RefreshTempDamage(PlantDamageAdder index, float value, float during)
    {
        await UniTask.Delay(TimeSpan.FromSeconds(Mathf.Max(0.05f, during)));
        if (this != null && Time.time >= _tempDamageExpireTime - 0.02f)
        {
            ModifyDamage(index, 0f, false);
            _tempDamageValue = 0f;
        }
    }

    public void MoveBox(int theColumn, int theRow)
    {
        int originalColumn = thePlantColumn, originalRow = thePlantRow;
        thePlantColumn = Mathf.Clamp(theColumn, 0, 9);
        thePlantRow = Mathf.Clamp(theRow, 0, 5);
        if (Mouse.Instance != null)
        {
            float x = Mouse.Instance.GetBoxXFromColumn(thePlantColumn);
            float y = Mouse.Instance.GetLandY(x, thePlantRow);
            MovePosition(new Vector2(x, y));
        }
        if (originalColumn != thePlantColumn || originalRow != thePlantRow)
            OnMove(originalColumn, originalRow, thePlantColumn, thePlantRow);
    }

    private void MovePosition(Vector2 position)
    {
        Vector3 target = new Vector3(position.x, position.y, transform.position.z);
        Vector3 step = Vector3.MoveTowards(transform.position, target, Time.deltaTime * 12f * Mathf.Max(0.1f, Time.timeScale));
        AdjustPosition(step);
    }

    private void PositionUpdate() => AdjustPosition(transform.position);

    protected virtual Zombie SearchBoss()
    {
        if (board?.zombieArray == null) return null;
        foreach (var go in board.zombieArray)
            if (go != null && go.TryGetComponent<Zombie>(out var z) && z.theStatus != 1 && TypeMgr.IsBossZombie(z.theZombieType))
                return z;
        return null;
    }

    protected bool SearchGoldMagnet()
    {
        if (board?.plantArray == null) return false;
        foreach (var go in board.plantArray)
            if (go != null && go.TryGetComponent<Plant>(out var p) && p.thePlantHealth > 0 && p.thePlantType == 1041)
                return true;
        return false;
    }

    private void SetAttributeCountdownValue(float value) => attributeCountdown = Mathf.Max(0f, value);
    public void SetWheat() => isFromWheat = true;
    protected virtual bool Shootable() => GameAPP.theGameStatus == 0 && thePlantHealth > 0;
    public virtual bool SuperSkill()
    {
        if (flashCountDown > 0f || board == null || shadow == null) return false;
        CreateParticle.SetParticle(69, shadow.transform.position + Vector3.up * .75f, thePlantRow);
        Recover(thePlantMaxHealth);
        GameAPP.PlaySound(66);
        if (anim != null)
        {
            foreach (var parameter in anim.parameters)
                if (parameter.name == "super" && parameter.type == AnimatorControllerParameterType.Trigger)
                {
                    anim.SetTrigger(parameter.nameHash);
                    break;
                }
        }
        return true;
    }

    public void TryBeActive(bool force = false)
    {
        if (!force && GameAPP.theGameStatus != 0) return;
        if (FindPineFunrce())
        {
            Recover(Mathf.Max(5, thePlantMaxHealth / 20));
            AddSpeed(0.05f);
        }
        if (board != null && GameAPP.particlePrefab[11] != null)
        {
            UnityEngine.Object.Instantiate(GameAPP.particlePrefab[11], transform.position, Quaternion.identity, board.transform);
        }
        if (anim != null) anim.speed = Mathf.Max(0.1f, thePlantSpeed);
        FlashOnce();
        UpdateText();
    }

    public bool TryProtectByCaltropPumpkin(Zombie attacker)
    {
        foreach (var p in Lawnf.Get1x1Plants(thePlantColumn, thePlantRow))
        {
            if (p != null && TypeMgr.IsPumpkin(p.thePlantType) && TypeMgr.IsCaltrop(p.thePlantType))
            {
                if (attacker != null && attacker.theStatus != 1)
                    attacker.TakeDamage(0, 20);
                return true;
            }
        }
        return false;
    }

    protected virtual void UpdateAttackCountDown()
    {
        if (thePlantAttackCountDown > 0f)
            thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown - Time.deltaTime * Mathf.Max(0.1f, thePlantSpeed));
    }

    private void UpdateStarIcon()
    {
        int lvl = this.GetLevel();
        var icon = transform.Find("StarIcon");
        if (icon != null) icon.gameObject.SetActive(lvl > 0);
        UpdateText();
    }

    public bool Upgrade(int targetLevel, bool free = false, bool abyss = false)
    {
        bool ok = EvoCompatExtensions.Upgrade(this, targetLevel, free, abyss);
        if (ok)
        {
            float scale = 1f + 0.08f * Mathf.Clamp(this.GetLevel(), 0, 3);
            transform.localScale = new Vector3(scale, scale, 1f);
            UpdateStarIcon();
            if (!free && InGameText.Instance != null) InGameText.Instance.EnableText($"Lv.{this.GetLevel()}", 1.5f);
        }
        return ok;
    }

    public virtual bool UseItem(BucketType type, Bucket bucket)
    {
        if (board == null) return false;
        if (!board.boardTag.isShooting)
        {
            if (Bucket.Recipes.TryGetValue((thePlantType, type), out int result))
            {
                var pos = shadow != null ? shadow.transform.position : transform.position;
                Die((int)DieReason.ByMix);
                if (board.createPlant.SetPlant(thePlantColumn, thePlantRow, result, isFreeSet: true) == null)
                    Lawnf.SetDroppedCard(pos + Vector3.up * .5f, (MixData.PlantType)result);
            }
            else
            {
                if (thePlantType is not (935 or 940 or 942 or 943 or 945 or 957 or 961 or 976 or 985 or 986 or 991 or
                    1020 or 1028 or 1029 or (>= 1094 and <= 1099) or 1129 or 1152 or 1159 or 1160 or 1169 or
                    1208 or 1210 or 1211 or 1215 or 1253 or 1306 or 1315 or 1316 or 1490 or 1491)) return false;
                bool half = type == BucketType.Bucket && thePlantType is 1029 or 1097 or 935;
                Recover(half ? thePlantMaxHealth / 2 : type == BucketType.Helmet && thePlantType == 1028 ? thePlantMaxHealth : 500);
            }
        }
        if (bucket != null) Destroy(bucket.gameObject);
        return true;
    }
}

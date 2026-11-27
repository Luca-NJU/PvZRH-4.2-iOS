using System;
using System.Collections.Generic;
using Port41.M11a;
using UnityEngine;

public static class Lawnf
{
    public static bool TravelAdvanced(AdvBuff buff) => TravelMgr.Instance != null && TravelMgr.Instance.HasNormalBuff(buff);
    public static bool TravelAdvanced(int idx) => TravelMgr.Instance != null && TravelMgr.Instance.HasNormalBuff(idx);
    public static bool TravelUltimate(UltiBuff buff) => TravelMgr.Instance != null && TravelMgr.Instance.HasUltiBuff((int)buff);
    public static bool TravelUltimate(int idx) => TravelMgr.Instance != null && TravelMgr.Instance.HasUltiBuff(idx);
    public static int TravelUltimateLevel(UltiBuff buff) => TravelMgr.Instance != null ? TravelMgr.Instance.GetUltiLevel((int)buff) : 0;
    public static int TravelUltimateLevel(int idx) => TravelMgr.Instance != null ? TravelMgr.Instance.GetUltiLevel(idx) : 0;
    public static bool TravelDebuff(TravelDebuff d) => TravelMgr.Instance != null && TravelMgr.Instance.HasDebuff(d);
    public static bool TravelDebuff(int idx) => TravelMgr.Instance != null && TravelMgr.Instance.HasDebuff(idx);
    public static bool TravelInvest(InvestBuff buff) => TravelMgr.Instance != null && TravelMgr.Instance.data != null
        && ((TravelMgr.Instance.data.investBuffs != null && TravelMgr.Instance.data.investBuffs.Contains(buff))
            || (TravelMgr.Instance.data.investmentBuffs != null && TravelMgr.Instance.data.investmentBuffs.Contains(buff)));
    public static bool TravelInvest(int idx) => TravelInvest((InvestBuff)idx);
    public static bool TravelCurse() => TravelMgr.Instance != null && TravelMgr.Instance.data != null
        && (TravelMgr.Instance.data.curseMode || TravelMgr.Instance.data.travelDifficulty == TravelDifficulty.Curse);
    public static T[] GetEnumValues<T>() where T : Enum => (T[])Enum.GetValues(typeof(T));
    public static bool TravelHell(int idx = 0) => TravelDebuff(idx);
    public static void TravelUnlock(TravelUnlocks unlock) => TravelUnlock((int)unlock);
    public static void TravelUnlock(int id = 0)
    {
        if (TravelMgr.Instance != null)
        {
            TravelMgr.Instance.UnlockPlant((TravelUnlocks)id);
        }
        if (id >= 0)
        {
            GameAPP.unlockMixPlant[id] = true;
        }
    }
    public static bool EveBalaced() => Board.Instance != null && GameAPP.theBoardType == 3;

    public static CrackStatus GetCrackStatus(float value, float fullValue)
    {
        if (fullValue <= 0f) return CrackStatus.Good;
        float ratio = value / fullValue;
        if (ratio > 0.66f) return CrackStatus.Good;
        if (ratio > 0.33f) return CrackStatus.Normal;
        return CrackStatus.Bad;
    }

    public static CrackStatus ChangeSprite(CrackStatus last, float value, float fullValue, SpriteRenderer r)
    {
        var next = GetCrackStatus(value, fullValue);
        if (r != null) r.enabled = value > 0f;
        return next;
    }

    public static void ChangeSprite(float value, float fullValue, GameObject obj)
    {
        if (obj == null) return;
        float ratio = fullValue > 0f ? value / fullValue : 1f;
        int stage = ratio > 0.66f ? 0 : (ratio > 0.33f ? 1 : 2);
        if (obj.transform.childCount >= 3)
        {
            for (int i = 0; i < 3; i++)
                obj.transform.GetChild(i).gameObject.SetActive(i == stage);
        }
        else if (obj.TryGetComponent<SpriteRenderer>(out var sr))
        {
            sr.enabled = value > 0f;
        }
    }

    public static string GetName(int plantType)
    {
        if (AlmanacMgr.TryGetPlantInfo(plantType, out var entry) && !string.IsNullOrEmpty(entry.name))
            return entry.name;
        if (Port41CatalogIds.PlantIdToName.TryGetValue(plantType, out var n)) return n;
        return $"Plant_{plantType}";
    }

    public static string GetName(MixData.PlantType plantType) => GetName((int)plantType);

    public static string Before(string text, string delimiter)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(delimiter)) return text ?? string.Empty;
        int idx = text.IndexOf(delimiter, System.StringComparison.Ordinal);
        return idx < 0 ? text : text.Substring(0, idx);
    }

    public static string After(string text, string delimiter)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(delimiter)) return string.Empty;
        int idx = text.IndexOf(delimiter, System.StringComparison.Ordinal);
        return idx < 0 ? string.Empty : text.Substring(idx + delimiter.Length);
    }

    public static float GetBoxXFromColumn(int col) => Mouse.Instance != null ? Mouse.Instance.GetBoxXFromColumn(col) : (-5.5f + col * 1.35f);
    public static float GetBoxYFromRow(int row) => Mouse.Instance != null ? Mouse.Instance.GetBoxYFromRow(row) : (2.6f - row * 1.4f);
    public static int GetColumnFromX(float x) => Mouse.Instance != null ? Mouse.Instance.GetColumnFromX(x) : Mathf.Clamp(Mathf.RoundToInt((x + 5.5f) / 1.35f), 0, 8);
    public static int GetRowFromY(float y) => Mouse.Instance != null ? Mouse.Instance.GetRowFromY(y) : Mathf.Clamp(Mathf.RoundToInt((2.6f - y) / 1.4f), 0, 5);

    public static List<Plant> Get1x1Plants(int col, int row)
    {
        var result = new List<Plant>();
        var board = Board.Instance;
        if (board == null || board.plantArray == null) return result;
        foreach (var go in board.plantArray)
        {
            if (go != null && go.TryGetComponent<Plant>(out var p) && p.thePlantColumn == col && p.thePlantRow == row)
                result.Add(p);
        }
        return result;
    }

    public static List<Plant> Get3x3Plants(int col, int row)
    {
        var result = new List<Plant>();
        var board = Board.Instance;
        if (board == null || board.plantArray == null) return result;
        foreach (var go in board.plantArray)
        {
            if (go != null && go.TryGetComponent<Plant>(out var p)
                && Mathf.Abs(p.thePlantColumn - col) <= 1 && Mathf.Abs(p.thePlantRow - row) <= 1)
                result.Add(p);
        }
        return result;
    }

    public static int GetMagnetValue(int col, int row)
    {
        int total = 0;
        foreach (var p in Get3x3Plants(col, row))
        {
            if (p != null && TypeData.MagnetPlants.Contains(p.thePlantType))
                total++;
        }
        return total;
    }

    public static List<Plant> GetAllPlants(Board board = null)
    {
        var result = new List<Plant>();
        var b = board ?? Board.Instance;
        if (b == null || b.plantArray == null) return result;
        foreach (var go in b.plantArray)
            if (go != null && go.TryGetComponent<Plant>(out var p)) result.Add(p);
        return result;
    }

    public static List<Plant> GetPlants(Predicate<Plant> pred = null)
    {
        var result = new List<Plant>();
        foreach (var p in GetAllPlants())
            if (pred == null || pred(p)) result.Add(p);
        return result;
    }

    public static List<Plant> GetPlants(int theSeedType, Board board = null, bool alloc = false)
    {
        var result = new List<Plant>();
        foreach (var p in GetAllPlants(board))
            if (p != null && (theSeedType < 0 || p.thePlantType == theSeedType)) result.Add(p);
        return result;
    }

    public static List<Plant> GetPlants(MixData.PlantType theSeedType, Board board = null, bool alloc = false)
        => GetPlants((int)theSeedType, board, alloc);

    public static List<Plant> GetPlantsByRow(int row)
    {
        var result = new List<Plant>();
        foreach (var p in GetAllPlants())
            if (p.thePlantRow == row) result.Add(p);
        return result;
    }

    public static List<Plant> GetRangePlants(int col, int row, int rangeCol = 1, int rangeRow = 1)
    {
        var result = new List<Plant>();
        foreach (var p in GetAllPlants())
            if (Mathf.Abs(p.thePlantColumn - col) <= rangeCol && Mathf.Abs(p.thePlantRow - row) <= rangeRow)
                result.Add(p);
        return result;
    }

    public static int GetPlantCount(int plantType = -1)
    {
        int count = 0;
        foreach (var p in GetAllPlants())
            if (plantType < 0 || p.thePlantType == plantType) count++;
        return count;
    }

    public static int GetPlantCount(int plantType, Board board)
    {
        int count = 0;
        foreach (var p in GetAllPlants(board))
            if (plantType < 0 || p.thePlantType == plantType) count++;
        return count;
    }

    public static int GetPlantCount(MixData.PlantType theSeedType, Board board = null)
        => GetPlantCount((int)theSeedType, board);

    public static int GetPlantCount(Board board) => GetAllPlants(board).Count;

    public static Plant GetCertainPlant(int col, int row, int plantType)
    {
        foreach (var p in Get1x1Plants(col, row))
            if (p.thePlantType == plantType) return p;
        return null;
    }

    public static Plant GetRandomPlant(Board board = null)
    {
        var all = GetAllPlants(board);
        return all.Count > 0 ? all[UnityEngine.Random.Range(0, all.Count)] : null;
    }

    public static List<Plant> GetUltimatePlants()
    {
        var res = new List<Plant>();
        foreach (var p in GetAllPlants())
            if (IsUltiPlant(p.thePlantType)) res.Add(p);
        return res;
    }

    public static Vector3 GetPlantPosition(Plant p) => p != null ? p.transform.position : Vector3.zero;
    public static bool IsUltiPlant(int plantType) => TypeConfiguration.HasPlantCategory(plantType, PlantCategory.RedPlant);
    public static bool IsUltiPlant(MixData.PlantType plantType) => IsUltiPlant((int)plantType);
    public static bool IsSuperPlant(int plantType) => TypeConfiguration.HasPlantCategory(plantType, PlantCategory.PurplePlants);
    public static bool IsBasicPlant(int plantType) => Port41CatalogIds.BasicPlantIds.Contains(plantType);
    public static bool IsBasicPlant(MixData.PlantType plantType) => IsBasicPlant((int)plantType);
    public static bool IsLandPlant(int plantType) => !TypeConfiguration.HasPlantCategory(plantType, PlantCategory.WaterPlants);
    public static bool IsSecondPlant(int plantType)
    {
        if (plantType < 0 || IsBasicPlant(plantType) || IsSuperPlant(plantType) || IsUltiPlant(plantType))
            return false;
        if (MixData.TryGetParents(plantType, out _, out _))
            return true;
        return plantType >= 1000 && plantType < 2000;
    }

    public static List<Zombie> GetAllZombies(Board board = null)
    {
        var result = new List<Zombie>();
        var b = board ?? Board.Instance;
        if (b == null || b.zombieArray == null) return result;
        foreach (var go in b.zombieArray)
            if (go != null && go.TryGetComponent<Zombie>(out var z)) result.Add(z);
        return result;
    }

    public static List<Zombie> GetZombiesByRow(int row)
    {
        var result = new List<Zombie>();
        foreach (var z in GetAllZombies())
            if (z.theZombieRow == row && z.theStatus != 1 && !z.isMindControlled) result.Add(z);
        return result;
    }

    public static List<Zombie> GetZombiesByRows(params int[] rows)
    {
        var set = new HashSet<int>(rows);
        var result = new List<Zombie>();
        foreach (var z in GetAllZombies())
            if (set.Contains(z.theZombieRow) && z.theStatus != 1 && !z.isMindControlled) result.Add(z);
        return result;
    }

    public static List<Zombie> GetCertainZombies(Predicate<Zombie> pred)
    {
        var res = new List<Zombie>();
        foreach (var z in GetAllZombies())
            if (pred == null || pred(z)) res.Add(z);
        return res;
    }

    public static Zombie GetNearestZombie(Vector3 pos, int row = -1, float maxDist = 20f)
    {
        Zombie best = null;
        float bestD = maxDist;
        foreach (var z in GetAllZombies())
        {
            if (z.theStatus == 1 || z.isMindControlled) continue;
            if (row >= 0 && z.theZombieRow != row) continue;
            float d = Vector2.Distance(pos, z.transform.position);
            if (d < bestD) { bestD = d; best = z; }
        }
        return best;
    }

    public static Zombie GetMostHealthZombie(Board board) => GetMostHealthZombie(-1);
    public static Zombie GetMostHealthZombie(int row = -1)
    {
        Zombie best = null;
        float bestHp = -1f;
        foreach (var z in GetAllZombies())
        {
            if (z.theStatus == 1 || z.isMindControlled) continue;
            if (row >= 0 && z.theZombieRow != row) continue;
            float total = z.theHealth + z.theFirstArmorHealth + z.theSecondArmorHealth;
            if (total > bestHp) { bestHp = total; best = z; }
        }
        return best;
    }

    public static float GetZombieY(Zombie z) => z != null ? z.transform.position.y : 0f;
    public static bool InLandStatus(Zombie z) => z != null && z.theStatus != 1 && !z.isMindControlled;
    public static bool InLandStatus(int theStatus) => theStatus != 1;

    internal static bool InPcLandStatus(int status)
    {
        switch ((ZombieStatus)status)
        {
            case ZombieStatus.Dying:
            case ZombieStatus.Pol_jump:
            case ZombieStatus.Snokle_inWater:
            case ZombieStatus.Dolphinrider_jump:
            case ZombieStatus.Flying:
            case ZombieStatus.Miner_digging:
            case ZombieStatus.Miner_rising:
            case ZombieStatus.Imp_fly:
            case ZombieStatus.Polo_bigJump:
            case ZombieStatus.Boss:
            case ZombieStatus.Bungi_down:
            case ZombieStatus.Bungi_up:
            case ZombieStatus.Bungi_awake:
                return false;
            default:
                return true;
        }
    }

    public static bool InDodgeStatus(Zombie z) => false;
    public static bool InNotWudiStatus(Zombie z) => z != null && z.theStatus != 1;
    public static bool InUpStatus(Zombie z) => z != null && z.theStatus != 1;
    public static bool ThrowLandStatus(Zombie z) => z != null && z.theStatus != 1;
    public static bool ThrowLandStatus(int theStatus) => theStatus != 1;
    public static bool ZombieWithIron(Zombie z) => z != null && (z.theFirstArmorType == 2 || z.theSecondArmorType == 2);

    public static void SetZombieHealth(Zombie z, float ratio)
    {
        if (z == null) return;
        float mult = Mathf.Max(0.01f, ratio);
        z.theMaxHealth = Mathf.Max(1, Mathf.RoundToInt(z.theMaxHealth * mult));
        z.theHealth = Mathf.Max(1f, z.theHealth * mult);
        if (z.theFirstArmorMaxHealth > 0)
        {
            z.theFirstArmorMaxHealth = Mathf.Max(1, Mathf.RoundToInt(z.theFirstArmorMaxHealth * mult));
            z.theFirstArmorHealth = Mathf.Max(0, Mathf.RoundToInt(z.theFirstArmorHealth * mult));
        }
        if (z.theSecondArmorMaxHealth > 0)
        {
            z.theSecondArmorMaxHealth = Mathf.Max(1, Mathf.RoundToInt(z.theSecondArmorMaxHealth * mult));
            z.theSecondArmorHealth = Mathf.Max(0, Mathf.RoundToInt(z.theSecondArmorHealth * mult));
        }
    }

    public static void ZombieExplode(Zombie z, int damage = 1800)
    {
        if (z == null) return;
        AoeDamage.MidBomb(z.transform.position, 2.2f, 0, z.theZombieRow, damage);
    }

    public static void ZombieExplode(Vector2 position, int row, float radius, int damage)
        => ZombieExplode(position, radius, damage, true, false);

    public static void ZombieExplode(Vector2 position, float radius = 2.2f, int damage = 500, bool hurtPlant = true, bool hurtZombie = false)
    {
        if (hurtPlant && Board.Instance != null && Board.Instance.plantArray != null)
        {
            foreach (var p in GetAllPlants(Board.Instance))
            {
                if (p != null && Vector2.Distance(p.transform.position, position) <= radius)
                    p.TakeDamage(damage);
            }
        }
        if (hurtZombie)
        {
            foreach (var z in GetAllZombies(Board.Instance))
            {
                if (z != null && z.theStatus != 1 && Vector2.Distance(z.transform.position, position) <= radius)
                    z.TakeDamage(10, damage);
            }
        }
    }

    public static GameObject SetDroppedCard(Vector3 pos, int cardId)
    {
        var card = SetDroppedCard(new Vector2(pos.x, pos.y), (MixData.PlantType)cardId, 0);
        return card != null ? card.gameObject : null;
    }

    public static DroppedCard SetDroppedCard(Vector2 position, MixData.PlantType theSeedType, int theSeedCost, System.Action<Plant> onPlant)
    {
        var card = SetDroppedCard(position, theSeedType, theSeedCost);
        if (card != null && onPlant != null)
            card.plantAction += onPlant;
        return card;
    }

    public static DroppedCard SetDroppedCard(Vector2 position, MixData.PlantType theSeedType, int theSeedCost = 0)
    {
        var prefab = Resources.Load<GameObject>("Items/DroppedCard");
        if (prefab == null || !prefab.TryGetComponent<DroppedCard>(out var template)) return null;
        var board = Board.Instance;
        var card = UnityEngine.Object.Instantiate(template, new Vector3(position.x, position.y, -0.1f),
            Quaternion.identity, board != null ? board.transform : null);
        card.ConfigureWorldPickup((int)theSeedType, theSeedCost);
        return card;
    }

    public static DroppedCard SetDroppedCard(Vector3 pos, MixData.PlantType theSeedType, int theSeedCost = 0)
        => SetDroppedCard(new Vector2(pos.x, pos.y), theSeedType, theSeedCost);

    public static DroppedCard SetDroppedCard(Vector3 pos, MixData.PlantType theSeedType, int theSeedCost, System.Action<Plant> onPlant)
        => SetDroppedCard(new Vector2(pos.x, pos.y), theSeedType, theSeedCost, onPlant);

    public static void SetWaterSplat(Vector2 pos, Vector2 scale, int row = 2)
        => SetWaterSplat(new Vector3(pos.x, pos.y, 0f), row);

    public static void SetWaterSplat(Vector3 pos, int row = 2)
    {
        CreateParticle.SetParticle((int)ParticleType.WaterSplats, pos, Mathf.Clamp(row, 0, 5));
    }

    public static void SetMusic(int musicId) => GameAPP.ChangeMusic(musicId);

    public static bool ValueBetween(float val, float min, float max) => val >= min && val <= max;
    public static bool InRange(float val, float min, float max) => val >= min && val <= max;
    public static bool LessThan(float a, float b) => a < b;
    public static int Multiply(int v, float factor) => Mathf.RoundToInt(v * factor);
    public static int MultiplyPercent(int v, float pct) => (int)(v * pct * 0.01f);
    public static long MultiplyPercent(long v, float pct) => (long)(v * pct * 0.01f);
    public static int ToInt(long v) => (int)Math.Max(int.MinValue, Math.Min(int.MaxValue, v));

    public static Vector2 CalculateProjectileWithSpeed(Vector2 start, Vector2 target, float speed, float gravity = 9.8f)
    {
        float dist = Vector2.Distance(start, target);
        float t = Mathf.Max(0.25f, dist / Mathf.Max(0.5f, speed));
        return CalculateProjectileWithGravity(start, target, t, gravity);
    }

    public static Vector2 CalculateProjectileWithGravity(Vector2 start, Vector2 target, float time, float gravity = 9.8f)
    {
        float t = Mathf.Max(0.1f, time);
        float vx = (target.x - start.x) / t;
        float vy = (target.y - start.y + 0.5f * gravity * t * t) / t;
        return new Vector2(vx, vy);
    }

    public static Quaternion GetRotateFromSpeed(Vector2 speed)
    {
        float ang = Mathf.Atan2(speed.y, speed.x) * Mathf.Rad2Deg;
        return Quaternion.Euler(0f, 0f, ang);
    }

    public static Vector2 GetVectorFromQuaternion(Quaternion q)
    {
        Vector3 v = q * Vector3.right;
        return new Vector2(v.x, v.y);
    }

    public static Vector2 Bounce(Vector2 dir, Vector2 normal) => Vector2.Reflect(dir, normal.normalized);

    public static List<Vector3> GetCirclePoints(Vector3 center, float radius, int count)
    {
        var pts = new List<Vector3>(Mathf.Max(0, count));
        for (int i = 0; i < count; i++)
        {
            float a = (2f * Mathf.PI * i) / Mathf.Max(1, count);
            pts.Add(center + new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f));
        }
        return pts;
    }

    public static List<Transform> GetChilds(Transform parent)
    {
        var list = new List<Transform>();
        if (parent == null) return list;
        for (int i = 0; i < parent.childCount; i++) list.Add(parent.GetChild(i));
        return list;
    }

    public static Collider2D[] GetBoxCollidersFromOrigin(Vector2 origin, Vector2 size, int layerMask = ~0)
        => Physics2D.OverlapBoxAll(origin, size, 0f, layerMask);

    public static Collider2D[] GetBoxCollidersFromOrigin(Vector2 origin, Vector2 size, float unusedLayer)
        => Physics2D.OverlapBoxAll(origin, size, 0f, ~0);

    public static AirProjectile GetAirProjectile(Vector2 center, float r, LayerMask layerMask)
    {
        int mask = layerMask.value != 0 ? layerMask.value : ~0;
        foreach (var c in Physics2D.OverlapCircleAll(center, r, mask))
            if (c != null && c.TryGetComponent<AirProjectile>(out var ap)) return ap;
        return null;
    }

    public static List<AirProjectile> GetAirProjectiles(Vector2 center, float r, LayerMask layerMask)
    {
        var res = new List<AirProjectile>();
        int mask = layerMask.value != 0 ? layerMask.value : ~0;
        foreach (var c in Physics2D.OverlapCircleAll(center, r, mask))
            if (c != null && c.TryGetComponent<AirProjectile>(out var ap)) res.Add(ap);
        return res;
    }

    public static List<Vector2Int> GetRandomFreeBoxes(Board board = null)
    {
        var free = new List<Vector2Int>();
        var b = board ?? Board.Instance;
        if (b == null) return free;
        for (int c = 0; c < 9; c++)
            for (int r = 0; r < b.roadNum; r++)
                if (Get1x1Plants(c, r).Count == 0) free.Add(new Vector2Int(c, r));
        return free;
    }

    public static T With<T>(T obj, Action<T> fn) { if (obj != null) fn?.Invoke(obj); return obj; }
    public static void FromTo(int from, int to, Action<int> fn)
    {
        int step = from <= to ? 1 : -1;
        for (int i = from; i != to + step; i += step) fn?.Invoke(i);
    }
    public static void Foreach<T>(IEnumerable<T> seq, Action<T> fn)
    {
        if (seq == null || fn == null) return;
        foreach (var item in seq) fn(item);
    }

    public static List<MixData.PlantType> GetAllPlantTypes()
    {
        var list = new List<MixData.PlantType>();
        foreach (MixData.PlantType pt in Enum.GetValues(typeof(MixData.PlantType)))
            if ((int)pt >= 0) list.Add(pt);
        return list;
    }

    public static int GetScaryPotNum(Board board)
    {
        if (board == null || board.griditemArray == null) return 0;
        int count = 0;
        for (int i = 0; i < board.griditemArray.Length; i++)
        {
            var go = board.griditemArray[i];
            if (go == null) continue;
            if (!go.TryGetComponent<GridItem>(out var item)) continue;
            int t = (int)item.theItemType;
            if ((t >= 4 && t <= 6) || (t >= 9 && t <= 12))
                count++;
        }
        return count;
    }

    public static PrizeMgr SetAward(Board board, Vector2 position, bool killZombie = false, bool fake = false)
    {
        if (board == null) return null;
        string path = fake ? "Board/Award/FakeTrophyPrefab" : "Board/Award/TrophyPrefab";
        var prefab = Resources.Load<GameObject>(path) ?? Resources.Load<GameObject>("Board/Award/TrophyPrefab");
        if (prefab == null) return null;
        var go = UnityEngine.Object.Instantiate(prefab, new Vector3(position.x, position.y, 0f), Quaternion.identity, board.transform);
        if (!go.TryGetComponent<PrizeMgr>(out var prize))
            prize = go.AddComponent<PrizeMgr>();
        prize.isTrophy = !fake;

        var camera = Camera.main;
        if (camera != null)
        {
            Vector3 viewport = camera.WorldToViewportPoint(go.transform.position);
            float x = Mathf.Clamp(viewport.x, 0.2f, 0.8f);
            float y = Mathf.Clamp(viewport.y, 0.2f, 0.8f);
            if (x != viewport.x || y != viewport.y)
            {
                Vector3 safePosition = camera.ViewportToWorldPoint(new Vector3(x, y, viewport.z));
                go.transform.position = new Vector3(safePosition.x, safePosition.y, 0f);
            }
        }

        if (killZombie)
        {
            // Death callbacks can award another trophy while ending the wave.
            board.over = true;
            var zombies = GetAllZombies(board);
            for (int i = zombies.Count - 1; i >= 0; i--)
            {
                var zombie = zombies[i];
                if (zombie != null && zombie.theStatus != 1)
                    zombie.Die();
            }
        }
        return prize;
    }

    public static ZombieType GetRandomBungiType(bool ultimate = false)
    {
        if (TravelDebuff(20) && UnityEngine.Random.Range(0, 3) == 0)
        {
            var pool = new int[] { 201, 202, 203, 204, 225, 207, 208, 209, 210, 213, 258, 216, 217 };
            return (ZombieType)pool[UnityEngine.Random.Range(0, pool.Length)];
        }
        var normal = new int[] { 0, 2, 4, 33, 9, 32 };
        return (ZombieType)normal[UnityEngine.Random.Range(0, normal.Length)];
    }

    public static HashSet<MixData.PlantType> GetPlantTypes(Board board = null)
    {
        var set = new HashSet<MixData.PlantType>();
        foreach (var p in GetAllPlants(board))
        {
            if (p != null)
                set.Add((MixData.PlantType)p.thePlantType);
        }
        return set;
    }

    public static List<MixData.PlantType> GetUltimatePlantTypes()
    {
        var list = new List<MixData.PlantType>();
        var reds = TypeConfiguration.GetPlants(PlantCategory.RedPlant);
        if (reds != null)
        {
            foreach (int id in reds)
                list.Add((MixData.PlantType)id);
        }
        return list;
    }

    public static ZombieType GetRandomUltimateZombie(List<ZombieType> excludeTypes = null, List<ZombieType> extraTypes = null)
    {
        var pool = new List<ZombieType>();
        foreach (int zId in TypeConfiguration.GetZombies(ZombieCategory.UltimateZombie))
        {
            var zt = (ZombieType)zId;
            if (zId == 210) continue;
            if (TypeMgr.BannedInRandomZombies(zt) || TypeMgr.UltiZombie_level(zt) || TypeMgr.WaterZombie(zt)) continue;
            pool.Add(zt);
        }
        if (excludeTypes != null)
            pool.RemoveAll(z => excludeTypes.Contains(z));
        if (extraTypes != null)
        {
            foreach (var ex in extraTypes)
                if (!pool.Contains(ex)) pool.Add(ex);
        }
        if (pool.Count == 0) return (ZombieType)204;
        return pool[UnityEngine.Random.Range(0, pool.Count)];
    }

    public static float GetRandomLogSymmetric(float min, float max)
    {
        if (min <= 0f) min = 0.01f;
        if (max <= 0f) max = 0.01f;
        if (max < min) (min, max) = (max, min);
        return Mathf.Exp(UnityEngine.Random.Range(Mathf.Log(min), Mathf.Log(max))) - 1f;
    }

    public static float GetRandomWithMean(float min, float max, float mean)
    {
        if (min >= mean) return min;
        if (mean >= max) return max;
        float pLower = (max - mean) / (max - min);
        if (UnityEngine.Random.value < pLower)
        {
            if (min <= 0f) return UnityEngine.Random.Range(min, mean);
            return Mathf.Exp(UnityEngine.Random.Range(Mathf.Log(min), Mathf.Log(mean)));
        }
        return Mathf.Exp(UnityEngine.Random.Range(Mathf.Log(mean), Mathf.Log(max)));
    }

    internal static IZECard CreateZombieCardCard(ZombieType type, Vector2 position, bool worldPickup)
    {
        if (!worldPickup) return CreateZombieCardCard(type, position);
        var board = Board.Instance;
        var prefab = Resources.Load<GameObject>("Items/ZombieCard");
        if (board == null || prefab == null || !prefab.TryGetComponent<IZECard>(out var template)) return null;
        var card = UnityEngine.Object.Instantiate(template, new Vector3(position.x, position.y, -0.1f),
            Quaternion.identity, board.transform);
        card.ConfigureMindControlReward(type);
        return card;
    }

    public static IZECard CreateZombieCardCard(ZombieType theZombieType, Vector2 position)
    {
        GameObject prefab = Resources.Load<GameObject>("UI/InGame/IZECard")
            ?? Resources.Load<GameObject>("UI/IZ/IZECard")
            ?? Resources.Load<GameObject>("Items/IZECard");
        if (prefab != null)
        {
            Transform parent = GameAPP.canvas != null ? GameAPP.canvas.transform : null;
            var go = UnityEngine.Object.Instantiate(prefab, new Vector3(position.x, position.y, 0f), Quaternion.identity, parent);
            if (go != null && go.TryGetComponent<IZECard>(out var card))
            {
                card.theZombieType = (int)theZombieType;
                return card;
            }
        }
        var initBoard = Board.Instance != null ? Board.Instance.GetComponent<InitBoard>() : null;
        if (initBoard != null)
        {
            var card = initBoard.CreateCard(theZombieType);
            if (card != null)
            {
                card.transform.position = new Vector3(position.x, position.y, 0f);
                return card;
            }
        }
        return null;
    }

    public static string GetName(ZombieType zombieType)
    {
        return TypeMgr.GetZombieName(zombieType);
    }

    public static void SetGlow(GameObject go, bool enabled = true)
    {
        if (go == null) return;
        UnitVisualEffectBridge.GetOrAdd(go).SetBrightness(enabled ? 1.35f : 1f);
    }

    public static void ResetGlow(GameObject go)
    {
        if (go == null) return;
        UnitVisualEffectBridge.GetOrAdd(go).SetBrightness(1f);
    }

}


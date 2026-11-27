using System.Collections;
using System.Collections.Generic;
using PlantType = MixData.PlantType;
using System;
using UnityEngine;

public class BoardAction
{
    public Board board;

    public BoardAction() { }
    public BoardAction(Board b) { board = b; }

    private Board ResolveBoard() => board != null ? board : Board.Instance;

    public BombCherry CreateCherryExplode(Vector2 v, int theRow, CherryBombType bombType = CherryBombType.Normal, int damage = 1800, int fromType = -1, Action<Zombie> action = null, bool immediately = true)
    {
        var b = ResolveBoard();
        CreateParticle.SetParticle((int)ParticleType.BombCloud, new Vector3(v.x, v.y, 0f), Mathf.Clamp(theRow, 0, 5));
        GameAPP.PlaySound(40);
        PetPaper.NotifyCherryExplosion(b, v, theRow, 2.5f, 1);
        if (b != null && b.zombieArray != null)
        {
            var hits = Physics2D.OverlapCircleAll(v, 2.5f);
            var seen = new System.Collections.Generic.HashSet<Zombie>();
            foreach (var col in hits)
            {
                if (col != null && col.TryGetComponent<Zombie>(out var z) && z.theStatus != 1 && !z.isMindControlled && seen.Add(z))
                {
                    if (bombType == CherryBombType.IceCharry) z.SetFreeze(4f);
                    z.TakeDamage(10, damage);
                    action?.Invoke(z);
                }
            }
        }
        return null;
    }

    public void CreateFireLine(int theFireRow, int damage = 1800, bool fromZombie = false, bool fix = false, bool shake = true, Action<Zombie> action = null, int fromType = -1)
    {
        var b = ResolveBoard();
        if (b == null || theFireRow < 0 || theFireRow >= b.roadNum) return;
        CreateFireLineVision(theFireRow);
        if (shake) ScreenShake.TriggerShake(0.15f);
        GameAPP.PlaySound(42, shake ? 0.5f : 0.2f);

        if (!fromZombie)
        {
            ZombieBall.RemoveCounteredBalls(b, Obstacle.ObstacleType.IceBall, theFireRow);
            foreach (var plant in Lawnf.GetAllPlants(b))
                if (plant != null && plant.thePlantRow == theFireRow && plant.thePlantHealth > 0
                    && plant.thePlantType == (int)PlantType.TallFireNut)
                    plant.Recover(3000);
            b.StartCoroutine(FireLineDamage(b, theFireRow, damage, action, (PlantType)fromType));
            return;
        }

        if (b.zombieArray == null) return;
        for (int i = b.zombieArray.Count - 1; i >= 0; i--)
        {
            var zGo = b.zombieArray[i];
            if (zGo == null || !zGo.TryGetComponent<Zombie>(out var z) ||
                z.theZombieRow != theFireRow || z.theStatus == 1) continue;
            z.TakeDamage((int)DamageType.Explode, damage);
            action?.Invoke(z);
        }
    }

    public void CreateFireLineVision(int theRow)
    {
        float y = Mouse.Instance != null ? Mouse.Instance.GetBoxYFromRow(theRow) : (1.5f - theRow * 1.4f);
        CreateParticle.SetParticle((int)ParticleType.Fire, new Vector3(0f, y, 0f), Mathf.Clamp(theRow, 0, 5));
    }

    public void CreateFreeze(Vector2 pos, float timer = 4f, bool sprit = true)
    {
        var b = ResolveBoard();
        ZombieBall.RemoveCounteredBalls(b, Obstacle.ObstacleType.FireBall);
        UltimateFurnace.AddIceShroomEssence(b);
        GameAPP.PlaySound(41);
        CreateParticle.SetParticle((int)ParticleType.IceDoom, new Vector3(pos.x, pos.y, 0f), 0);
        if (b == null || b.zombieArray == null) return;
        for (int i = b.zombieArray.Count - 1; i >= 0; i--)
        {
            var zGo = b.zombieArray[i];
            if (zGo != null && zGo.TryGetComponent<Zombie>(out var z) && z.theStatus != 1 && !z.isMindControlled)
            {
                z.SetFreeze(timer);
            }
        }
    }

    public Bullet FirePeas(Bullet ob, Plant torch, int damage, int theBulletType, bool sound = true)
    {
        if (ob == null) return null;
        if (theBulletType == Bullet_nuclear.TypeId)
            return ReplaceWithNuclear(ob, torch, damage, sound);

        ob.theBulletType = theBulletType;
        ob.theBulletDamage = damage;
        if (sound) GameAPP.PlaySound(14);
        return ob;
    }

    internal BombCherry CreateConfiguredCherryBlast(Vector2 position, int row, CherryBombType type, int damage,
        PlantType source, bool fromZombie = false, bool physicalCherry = false)
    {
        Board owner = ResolveBoard();
        GameObject prefab = GameAPP.particlePrefab[type == CherryBombType.Normal ? 2 : 14];
        if (owner == null || prefab == null || !prefab.TryGetComponent<BombCherry>(out _)) return null;

        GameObject effect = UnityEngine.Object.Instantiate(prefab, position, Quaternion.identity, owner.transform);
        effect.name = prefab.name;
        var blast = effect.GetComponent<BombCherry>();
        blast.bombRow = row;
        blast.bombType = (int)type;
        blast.isFromZombie = fromZombie;
        blast.projectileSource = source;
        blast.physicalCherry = physicalCherry;
        blast.projectileDamage = damage;
        if (type == CherryBombType.Normal) blast.projectileRadius = 2f;
        GameAPP.PlaySound(40, 0.2f);
        return blast;
    }

    private Bullet ReplaceWithNuclear(Bullet original, Plant torch, int damage, bool sound)
    {
        var owner = ResolveBoard();
        var prefab = GameAPP.bulletPrefab[Bullet_nuclear.TypeId];
        if (owner == null || owner != Board.Instance || prefab == null ||
            !prefab.TryGetComponent<Bullet_nuclear>(out _))
            return null;

        Vector3 point = original.transform.position;
        int movement = original.theMovingWay;
        Vector2 launchVelocity = Vector2.zero;
        if (original is SuperCherryBullet cherry && cherry.TryGetBallisticVelocity(out var ballisticVelocity))
            launchVelocity = ballisticVelocity;
        else if (original.TryGetComponent<Rigidbody2D>(out var originalBody))
            launchVelocity = originalBody.velocity;

        GameObject spawned = Port41BulletHelper.SpawnBullet(point.x, point.y, original.theBulletRow,
            Bullet_nuclear.TypeId, movement);
        if (spawned == null || !spawned.TryGetComponent<Bullet_nuclear>(out var nuclear)) return null;

        nuclear.transform.SetPositionAndRotation(point, original.transform.rotation);
        nuclear.theBulletDamage = original.theBulletDamage + damage;
        nuclear.isZombieBullet = original.isZombieBullet;
        nuclear.fromType = original.fromType;
        nuclear.parentPlant = original.parentPlant;
        nuclear.torchWood = torch != null ? torch.gameObject : null;
        nuclear.zombie = original.zombie;
        nuclear.FreeAim = original.FreeAim;
        nuclear.currentDireciton = original.currentDireciton;
        nuclear.isLand = original.isLand;
        if (movement == -1 && launchVelocity.sqrMagnitude > 0f)
        {
            var mover = spawned.AddComponent<Port41DirectionalBulletMover>();
            mover.direction = launchVelocity.normalized;
            mover.speed = launchVelocity.magnitude;
        }
        else if (movement == -1)
        {
            nuclear.theMovingWay = 0;
        }

        if (sound) GameAPP.PlaySound(61);
        original.Die();
        return nuclear;
    }

    internal void CreateDoomProjectileBlast(int column, int row, int damage, PlantType source, bool showParticle)
    {
        SetDoom(column, row, false, damage: damage, existParticle: showParticle, fromType: (int)source);
    }

    public Crater SetDoom(int theColumn, int theRow, bool setPit, bool iceDoom = false, Vector2 position = default, int damage = 1800, int effect = 0, Action<Zombie> action = null, bool existParticle = true, int fromType = -1, int id = 25)
    {
        var owner = ResolveBoard();
        if (owner == null) return null;

        Vector2 center;
        if (position.sqrMagnitude >= 1e-10f)
            center = position + new Vector2(-0.3f, 0.3f);
        else
        {
            float x = Lawnf.GetBoxXFromColumn(theColumn) - 0.3f;
            float y = Mouse.Instance != null ? Mouse.Instance.GetLandY(x, theRow) : Lawnf.GetBoxYFromRow(theRow);
            center = new Vector2(x, y + 0.5f);
        }

        if (existParticle && GameAPP.config?.distablexplodeFlash != true)
            Doom.ShowProjectileParticle(iceDoom ? (int)ParticleType.IceDoom : id, center, theRow);

        if (iceDoom)
        {
            if (effect == 1) owner.iceDoomFreezeTime = 10f;
            var targets = new List<Zombie>();
            foreach (var unit in owner.zombieArray)
                if (unit != null && unit.TryGetComponent<Zombie>(out var zombie) &&
                    zombie.theStatus != 1 && !zombie.isMindControlled)
                    targets.Add(zombie);

            foreach (var target in targets)
            {
                if (target == null || target.theStatus == 1) continue;
                target.SetFreeze(5f);
                int amount = damage;
                if (effect == 2)
                    amount = TravelRogueManager.IsLevel ? damage * 10 :
                        damage + (int)((target.theMaxHealth + target.theFirstArmorMaxHealth) * 0.3f);
                var type = effect == 3 ? DamageType.MaxDamage : DamageType.Carred;
                target.TakeSourcedDamage(type, amount, (PlantType)fromType);
            }

            for (int i = owner.griditemArray.Length - 1; i >= 0; i--)
            {
                var entry = owner.griditemArray[i];
                if (entry != null && entry.TryGetComponent<GridItem>(out var item))
                    ApplyDoomToGridItem(item, damage);
            }
        }
        else
        {
            var seen = new HashSet<Component>();
            foreach (var hit in Physics2D.OverlapCircleAll(center, 5f))
            {
                if (hit.TryGetComponent<Zombie>(out var zombie))
                {
                    if (zombie.board != owner || zombie.isMindControlled || zombie.theStatus == 1 || !seen.Add(zombie))
                        continue;
                    zombie.TakeSourcedDamage(DamageType.Carred, damage, (PlantType)fromType);
                    if (zombie != null) action?.Invoke(zombie);
                }
                else if (hit.TryGetComponent<GridItem>(out var item) && item.board == owner && seen.Add(item))
                    ApplyDoomToGridItem(item, damage);
                else if (hit.TryGetComponent<DoomTorch>(out var torch) && torch.board == owner && seen.Add(torch))
                    torch.Charge(30f);
            }
        }

        ScreenShake.TriggerShake(0.15f);
        GameAPP.PlaySound(41, 0.5f, 1f);
        if (!setPit || Lawnf.TravelAdvanced(AdvBuff.可控核聚变) || owner.boardTag.pvpScaryPot) return null;

        foreach (var plant in Lawnf.Get1x1Plants(theColumn, theRow))
        {
            if (plant.thePlantType != (int)PlantType.DoomPot) continue;
            plant.thePlantMaxHealth -= 75;
            plant.thePlantHealth -= 75 + (int)(plant.thePlantMaxHealth * 0.2f);
            plant.FlashOnce();
            return null;
        }
        return SetPit(theColumn, theRow);
    }

    private static void ApplyDoomToGridItem(GridItem item, int damage)
    {
        if (item is FreezedPlant frozen) frozen.TakeDamage(damage, null);
        else if (item.theItemType == GridItemType.Ladder) item.Die();
    }

    public void SetSmallDoom(Vector2 position, int theRow, Team team = Team.Player, int damage = 1800)
    {
        GameAPP.PlaySound((int)SoundType.SmallDoom, 0.5f, 1.0f);
        ScreenShake.TriggerShake(0.25f);
        if (ParticleManager.Instance != null)
        {
            ParticleManager.Instance.SetParticle(ParticleType.Doom, position, Mathf.Clamp(theRow, 0, 7));
        }
        else if (GameAPP.particlePrefab[25] != null && Board.Instance != null)
        {
            UnityEngine.Object.Instantiate(GameAPP.particlePrefab[25], position, Quaternion.identity, Board.Instance.transform);
        }

        int finalDamage = Mathf.Max(100, damage);
        if (team == Team.Player && Lawnf.TravelUltimate(UltiBuff.黑曜护体))
            finalDamage = Mathf.RoundToInt(finalDamage * 1.35f);

        Collider2D[] hits = Physics2D.OverlapCircleAll(position, 2.25f);
        HashSet<int> hitIds = new HashSet<int>();
        foreach (var col in hits)
        {
            if (col == null) continue;
            if (team == Team.Player && col.TryGetComponent<Zombie>(out var z) && z.theStatus != 1 && !z.isMindControlled)
            {
                if (hitIds.Add(z.GetInstanceID())) z.TakeDamage(10, finalDamage);
            }
            else if (team == Team.AI && col.TryGetComponent<Plant>(out var p) && p.thePlantHealth > 0)
            {
                if (hitIds.Add(p.GetInstanceID())) { p.FlashOnce(); p.TakeDamage(finalDamage / 2, 1); }
            }
        }
    }

    private void CreateFireAnim(int row)
    {
        int clampedRow = Mathf.Clamp(row, 0, 7);
        float y = Mouse.Instance != null ? Mouse.Instance.GetBoxYFromRow(clampedRow) : (2.6f - clampedRow * 1.4f);
        GameObject prefab = Resources.Load<GameObject>("Bullets/FireLine/FireLine") ?? GameAPP.particlePrefab[33];
        if (prefab != null && Board.Instance != null)
        {
            GameObject go = UnityEngine.Object.Instantiate(prefab, new Vector3(0f, y, 0f), Quaternion.identity, Board.Instance.transform);
            if (go.TryGetComponent<FireLine>(out var fl)) { fl.theFireRow = clampedRow; fl.InitFireLine(); }
            if (go.TryGetComponent<UnityEngine.Rendering.SortingGroup>(out var sg))
            {
                sg.sortingLayerName = $"particle{clampedRow}";
                sg.sortingOrder = 50 + clampedRow * 10;
            }
            if (Board.Instance.fireLineArray != null && clampedRow < Board.Instance.fireLineArray.Length)
                Board.Instance.fireLineArray[clampedRow] = go;
        }
    }

    private IEnumerator FireLineDamage(Board owner, int row, int damage, Action<Zombie> action, PlantType fromType)
    {
        int ticks = Lawnf.TravelAdvanced(AdvBuff.烈焰扩散) ? 10 : 1;
        int tickDamage = ticks > 1 ? damage / 3 : damage;
        for (int tick = 0; tick < ticks; tick++)
        {
            if (owner == null || owner.zombieArray == null) yield break;
            for (int i = owner.zombieArray.Count - 1; i >= 0; i--)
            {
                var go = owner.zombieArray[i];
                if (go == null || !go.TryGetComponent<Zombie>(out var zombie) ||
                    zombie.theHealth <= 0f || zombie.theStatus == 21) continue;
                if ((zombie.theZombieRow != row || zombie.isMindControlled) &&
                    zombie.theZombieType != 44 && zombie.theZombieType != 46) continue;

                switch (zombie.theZombieType)
                {
                    case 13:
                    case 16:
                    case 201:
                        zombie.Die(2);
                        break;
                    case 111:
                    case 127:
                        long firstHealth = (long)zombie.theFirstArmorMaxHealth + zombie.theMaxHealth;
                        zombie.TakeSourcedDamage(DamageType.MaxDamage, (int)(firstHealth / 3), fromType);
                        break;
                    case 126:
                        break;
                    default:
                        zombie.Warm();
                        zombie.TakeSourcedDamage(DamageType.Carred, tickDamage, fromType);
                        break;
                }
                action?.Invoke(zombie);
            }
            yield return new WaitForSeconds(0.1f);
        }
    }

    public Crater SetPit(int column, int row)
    {
        var owner = ResolveBoard();
        if (owner == null || owner != Board.Instance) return null;
        var grid = owner.EnsureGridSystem().GetGrid(column, row);
        if (grid == null) return null;

        foreach (var entry in owner.griditemArray)
        {
            if (entry == null || !entry.TryGetComponent<Crater>(out var existing) ||
                existing.theItemColumn != column || existing.theItemRow != row)
                continue;
            existing.RefreshDoomPit();
            return existing;
        }

        bool water = owner.GetBoxType(column, row) == BoxType.Water;
        Crater crater = null;
        if (!water)
        {
            var type = owner.isNight ? GridItemType.CraterNight : GridItemType.CraterDay;
            var item = GridItem.SetGridItem(column, row, type);
            if (item == null) return null;
            item.TryGetComponent(out crater);
        }

        foreach (var plant in Lawnf.Get1x1Plants(column, row))
            if (plant != null) plant.Die();

        if (water && owner.createPlant != null)
        {
            var pad = owner.createPlant.SetPlant(column, row, (int)PlantType.LilyPad, isFreeSet: true);
            if (pad != null && pad.TryGetComponent<LilyPad>(out var lily)) lily.SetDoomGrowth();
        }
        return crater;
    }
}

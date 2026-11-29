using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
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

namespace GameLevel.RogueShooting
{
    public class ShootingManager : MonoBehaviour
    {
        public static ShootingManager Instance;
        public static RandomZombieType randomType;
        private ShootingAlmanacDirectory unlockCatalog;
        private ShootingAlmanacUnlocks plantUnlocks;
        private RogueShootingData unlockData;
        public Board board;
        public int refreshCount;
        public int maxPlantCount;
        public int currentPlantCount;
        public int stage;
        public int maxStage;
        public int difficulty;
        public int debuffPoint;
        public bool endless;
        public bool superUpgrade;
        public bool cheatHard;
        public bool hellMode;
        public bool continuousMove;
        private bool upgrading;
        public bool uncrashable;
        private bool canTab;
        public float shieldHealth;
        private bool luckyShow;
        public float reviveTimer;
        public SceneType scene1;
        public SceneType scene2;
        public SceneType scene3;
        public float BaseHealthMulitpier;
        public float healthMultiplier1;
        public float healthMultiplier2;
        public float healthMultiplier3;
        public float BaseDamageMultiplier;
        public float damageMultiplier1;
        public float damageMultiplier2;
        public float damageMultiplier3;
        public float BaseSpeedMultiplier;
        public float speedMultiplier1;
        public float speedMultiplier2;
        public float speedMultiplier3;
        private int noDiamondCount;
        public int pityThreshold;
        public bool pityEnabled;
        public int totalPityTriggered;
        public float maxLucky;
        public float minLucky;
        [SerializeField]
        private float _lucky;
        public readonly Dictionary<PlantType, Dictionary<string, int>> plantBuffRecords = new Dictionary<PlantType, Dictionary<string, int>>();
        private readonly Dictionary<PlantType, Action<Plant>> reinforceActions = new Dictionary<PlantType, Action<Plant>>();
        private readonly Dictionary<PlantType, PlantType> revivingPlants = new Dictionary<PlantType, PlantType>();
        private readonly ConditionalWeakTable<Plant, object> protectedPlants = new ConditionalWeakTable<Plant, object>();
        public List<ZombieType> zombieTypes1 = new List<ZombieType>();
        public List<ZombieType> zombieTypes2 = new List<ZombieType>();
        public List<ZombieType> zombieTypes3 = new List<ZombieType>();
        public List<ZombieType> leaders = new List<ZombieType>();
        public List<PlantType> YourPlants = new List<PlantType>();
        public List<PlantType> CurrentPlants = new List<PlantType>();
        public List<PlantType> RestPlants = new List<PlantType>();
        public List<PlantType> AllPlants = new List<PlantType>();
        public List<PlantType> ExpertPlants = new List<PlantType>();
        private long totalLike;
        private readonly Dictionary<string, ValueTuple<int, int>> Spawns = new Dictionary<string, ValueTuple<int, int>>();
        private ShootingGodCoinRewardLedger godCoinRewards;
        private RogueShootingData rewardData;
        private string rewardPlayerName;
        private string rewardSavePath;
        private AtomicJsonSaveStore rewardStore;
        private const string WalletFile = "god-shooting-wallet.json";

        [Serializable]
        private sealed class Wallet
        {
            public Wallet() { }
            public int godCoins;
            public bool hasUnlockData;
            public List<PlantType> unlockedPlants;
            public List<string> unlockedRoutes;
            public List<string> unlockedTacticMaxEntries;
            public int unlockVersion;
            public bool hasPurchasedAlmanacUnlock;
        }

        public static int ReadSavedGodCoins() =>
            EvolutionSaveProfiles.Current.LegacySaves().Load<Wallet>(WalletFile).godCoins;

        internal static void RestoreShootingWallet(AtomicJsonSaveStore store, RogueShootingData data)
        {
            if (store == null || data == null) return;
            var wallet = store.Load<Wallet>(WalletFile, out var source);
            if (source != JsonSaveSource.Primary && source != JsonSaveSource.Backup) return;
            data.godCoins = Mathf.Max(0, wallet.godCoins);
            if (!wallet.hasUnlockData) return;
            data.unlockedPlants = wallet.unlockedPlants ?? new List<PlantType>();
            data.unlockedRoutes = wallet.unlockedRoutes ?? new List<string>();
            data.unlockedTacticMaxEntries = wallet.unlockedTacticMaxEntries ?? new List<string>();
            data.unlockVersion = wallet.unlockVersion;
            data.hasPurchasedAlmanacUnlock = wallet.hasPurchasedAlmanacUnlock;
        }

        internal static bool TrySaveShootingWallet(AtomicJsonSaveStore store, RogueShootingData data)
        {
            return store != null && data != null && store.TrySave(WalletFile, new Wallet
            {
                godCoins = data.godCoins,
                hasUnlockData = true,
                unlockedPlants = data.unlockedPlants,
                unlockedRoutes = data.unlockedRoutes,
                unlockedTacticMaxEntries = data.unlockedTacticMaxEntries,
                unlockVersion = data.unlockVersion,
                hasPurchasedAlmanacUnlock = data.hasPurchasedAlmanacUnlock
            });
        }
        private bool godCoinSettlementReported;
        private readonly Queue<Action> pendingGodCoinRewards;
        private bool retryingGodCoinRewards;
        private RogueShootingTouch touchControls;
        private Player shootingPlayer;
        private PlayerShootingMenu choiceMenu;
        private GameObject spawnedHud;
        private readonly List<GameObject> hiddenMenus = new List<GameObject>();
        private Action onReturn;
        private Transform menuCanvas;
        private (int status, int boardType, int level) previousGame;
        private Camera previousCamera;
        private Vector3 previousCameraPosition;
        private float previousCameraSize;
        private bool closingTouchSession;
        private int spawnedBossStage;
        private GameObject stageBackground;
        private MultipleChoiceMenu activeBuffMenu;
        private float? buffMenuTimeScale;
        private bool selectionHintInitialized;
        private static readonly SceneType[] InitialScenes = { SceneType.NormalBeach, SceneType.Day, SceneType.Swamp };
        private static readonly RandomZombieType[] InitialRoutes = {
            RandomZombieType.Default, RandomZombieType.Machine, RandomZombieType.Animal,
            RandomZombieType.Pea, RandomZombieType.Snow, RandomZombieType.Air
        };

        private static readonly int ProjectileSortingLayer = SortingLayer.NameToID("up");
        private static readonly int AimSortingLayer = SortingLayer.NameToID("up1");

        public RogueShootingTouch TouchControls => touchControls;
        public Player ShootingPlayer => shootingPlayer;

        public static bool TryBeginTouchSession(Transform menuCanvas, Action onReturn,
            out ShootingManager session, out string error)
        {
            session = null;
            error = null;

            var prevGame = (GameAPP.theGameStatus, GameAPP.theBoardType, GameAPP.theBoardLevel);
            Camera cam = Camera.main;
            Vector3 prevCamPos = cam != null ? cam.transform.position : Vector3.zero;
            float prevCamSize = cam != null ? cam.orthographicSize : 5f;

            Board activeBoard = Board.Instance;
            if (activeBoard == null || activeBoard.SceneLayout == null)
            {
                if (!GameLevel.Scene.SceneManager.TryCreateBoard(SceneType.Day, out activeBoard, out string boardError) || activeBoard == null)
                {
                    (GameAPP.theGameStatus, GameAPP.theBoardType, GameAPP.theBoardLevel) = prevGame;
                    error = string.IsNullOrEmpty(boardError) ? "Failed to initialize Board for ShootingManager." : boardError;
                    return false;
                }
            }

            if (!activeBoard.TryGetComponent<ShootingManager>(out session) || session == null)
                session = activeBoard.gameObject.AddComponent<ShootingManager>();

            session.board = activeBoard;
            session.menuCanvas = menuCanvas;
            session.onReturn = onReturn;
            session.closingTouchSession = false;
            session.previousGame = prevGame;
            session.previousCamera = cam;
            session.previousCameraPosition = prevCamPos;
            session.previousCameraSize = prevCamSize;

            GameAPP.theGameStatus = (int)GameAPP.GameStatus.InGame;
            GameAPP.theBoardType = 16;
            session.HideActiveMenus(menuCanvas);
            if (InGameUIMgr.Instance == null)
            {
                var hudRoot = GameAPP.canvasUp != null ? GameAPP.canvasUp.transform : menuCanvas;
                if (hudRoot != null)
                {
                    session.spawnedHud = InitBoard.MountLevelHud(activeBoard, hudRoot);
                    InGameUIMgr.Instance?.ShowBattleHud();
                }
            }
            if (session.maxPlantCount <= 0) session.maxPlantCount = 6;
            if (session.maxStage <= 0) session.maxStage = 10;

            Player existingPlayer = activeBoard.GetComponentInChildren<Player>(true);
            if (existingPlayer == null)
            {
                existingPlayer = UnityEngine.Object.FindObjectOfType<Player>();
            }
            if (existingPlayer == null)
            {
                GameObject playerPrefab = Resources.Load<GameObject>("playerprefabs/Player")
                    ?? Resources.Load<GameObject>("playerprefabs/ShootingPlayer");
                if (playerPrefab != null)
                {
                    GameObject playerGo = UnityEngine.Object.Instantiate(playerPrefab, activeBoard.transform);
                    existingPlayer = playerGo.GetComponent<Player>();
                    if (existingPlayer == null)
                    {
                        existingPlayer = playerGo.AddComponent<Player>();
                    }
                }
                else
                {
                    GameObject playerGo = new GameObject("ShootingPlayer", typeof(Player));
                    playerGo.transform.SetParent(activeBoard.transform, false);
                    existingPlayer = playerGo.GetComponent<Player>();
                }
            }

            if (activeBoard.SceneLayout != null)
            {
                Vector2 spawn = activeBoard.SceneLayout.CellToWorld(1, activeBoard.SceneLayout.Rows / 2);
                existingPlayer.transform.position = new Vector3(spawn.x, spawn.y, existingPlayer.transform.position.z);
            }

            existingPlayer.gameObject.SetActive(true);
            if (existingPlayer.maxHealth <= 0) existingPlayer.maxHealth = 300;
            if (existingPlayer.currentHealth <= 0) existingPlayer.currentHealth = existingPlayer.maxHealth;
            if (existingPlayer.moveSpeed <= 0f) existingPlayer.moveSpeed = 4.5f;
            if (existingPlayer.basicDamage <= 0f) existingPlayer.basicDamage = 1f;
            session.shootingPlayer = existingPlayer;

            var localSession = session;
            session.touchControls = RogueShootingTouch.Create(
                activeBoard,
                existingPlayer,
                () => localSession.CloseTouchSession(true),
                () => localSession.OpenLoadout()
            );
            existingPlayer.BindTouchControls(session.touchControls);
            Instance = session;
            return true;
        }

        public void OpenLoadout()
        {
            if (touchControls == null || !touchControls.CanOperate || choiceMenu != null || menuCanvas == null) return;
            var prefab = Resources.Load<GameObject>("ui/prefabs/PlayerShootingMenu");
            if (prefab == null || !prefab.TryGetComponent<PlayerShootingMenu>(out _)) return;
            choiceMenu = Instantiate(prefab, menuCanvas, false).GetComponent<PlayerShootingMenu>();
            choiceMenu.gameObject.SetActive(true);
        }

        public void CloseTouchSession(bool returnToMenu = true)
        {
            if (closingTouchSession || board == null) return;
            closingTouchSession = true;
            DisposeTouchViews();
            if (Board.Instance == board)
            {
                (GameAPP.theGameStatus, GameAPP.theBoardType, GameAPP.theBoardLevel) = previousGame;
                if (previousCamera != null)
                {
                    previousCamera.transform.position = previousCameraPosition;
                    previousCamera.orthographicSize = previousCameraSize;
                }
                Board.Instance = null;
                if (board != null && GameAPP.board == board.gameObject) GameAPP.board = null;
            }
            if (Instance == this) Instance = null;
            gameObject.SetActive(false);
            Destroy(gameObject);
            if (returnToMenu)
            {
                for (int i = 0; i < hiddenMenus.Count; i++)
                    if (hiddenMenus[i] != null) hiddenMenus[i].SetActive(true);
            }
            hiddenMenus.Clear();
            if (returnToMenu) onReturn?.Invoke();
            onReturn = null;
        }

        private void HideActiveMenus(Transform primaryRoot)
        {
            hiddenMenus.Clear();
            var roots = new Transform[]
            {
                primaryRoot,
                GameAPP.canvas != null ? GameAPP.canvas.transform : null,
                GameAPP.canvasUp != null ? GameAPP.canvasUp.transform : null
            };
            foreach (var root in roots)
            {
                if (root == null) continue;
                foreach (var menu in root.GetComponentsInChildren<BaseMenu>(false))
                {
                    if (menu == null || menu is InGameUI || menu is InGameUI_IZ) continue;
                    var go = menu.gameObject;
                    if (!go.activeSelf || hiddenMenus.Contains(go)) continue;
                    go.SetActive(false);
                    hiddenMenus.Add(go);
                }
            }
        }

        private void DisposeTouchViews()
        {
            if (choiceMenu != null)
            {
                choiceMenu.gameObject.SetActive(false);
                Destroy(choiceMenu.gameObject);
            }
            if (touchControls != null)
            {
                touchControls.gameObject.SetActive(false);
                Destroy(touchControls.gameObject);
            }
            if (spawnedHud != null)
            {
                spawnedHud.SetActive(false);
                Destroy(spawnedHud);
            }
            choiceMenu = null;
            touchControls = null;
            spawnedHud = null;
        }

        private void OnDestroy()
        {
            DisposeTouchViews();
            if (activeBuffMenu != null) activeBuffMenu.PopMenu();
            RestoreBuffMenuTimeScale();
            if (Instance == this) Instance = null;
        }

        private void OnDisable()
        {
            if (touchControls != null) touchControls.CancelAll();
            if (activeBuffMenu != null) activeBuffMenu.PopMenu();
            RestoreBuffMenuTimeScale();
        }

        private float BasicDamage => Damage * BaseDamageMultiplier;
        private bool CanSpawn => board != null && !board.droppedAwardOrOver && GameAPP.theGameStatus == 0;
        public static float Damage
        {
            get
            {
                if (Instance == null || Instance.board == null) return 1f;
                var b = Instance.board;
                float t = b.time > 0f ? Mathf.Clamp01(b.time / Mathf.Max(1f, b.theMaxWave * 30f)) : 0f;
                return Mathf.Sqrt(Mathf.Max(1, b.theWave)) * (1f + 49f * t);
            }
        }
        public static RogueShootingData Data => GameAPP.config != null ? GameAPP.config.shootingData : null;
        public string GodCoinRewardDescription { get; private set; }
        public static BLiveConfig LiveConfig => GameAPP.config != null ? GameAPP.config.liveConfig : null;
        private ZombieType LiveSpawn => GetZombieType(board != null ? board.theWave : 1, 5);
        public float Lucky
        {
            get => _lucky;
            set => _lucky = luckyShow ? value : Mathf.Clamp(value, minLucky, maxLucky);
        }
        public float LuckyMultiplier => 1f + _lucky * 0.3f;
        public string LuckyString => $"{Mathf.RoundToInt(_lucky * 100f)}";
        private ShootingAlmanacUnlocks PlantUnlocks
        {
            get
            {
                var data = Data;
                if (data == null)
                {
                    if (GameAPP.config == null) GameAPP.config = new GameConfig();
                    if (GameAPP.config.shootingData == null) GameAPP.config.shootingData = new RogueShootingData();
                    data = GameAPP.config.shootingData;
                }
                if (plantUnlocks == null || unlockData != data)
                {
                    if (unlockCatalog == null) unlockCatalog = ShootingAlmanacCatalog.Build();
                    unlockData = data;
                    plantUnlocks = new ShootingAlmanacUnlocks(data, unlockCatalog, () => { });
                }
                return plantUnlocks;
            }
        }
        private int RandomRow => UnityEngine.Random.Range(0, board != null ? Mathf.Max(1, board.roadNum) : 5);
        public static int ShieldHealth => Instance != null ? Mathf.RoundToInt(Instance.shieldHealth) : 5000;
        private bool SuperQualitative => superUpgrade;

        public ShootingManager()
        {
            maxPlantCount = 5;
            stage = 1;
            maxStage = 1;
            reviveTimer = 3000f;
            scene2 = SceneType.Night;
            scene3 = SceneType.ShootingDay;
            BaseHealthMulitpier = 1f;
            healthMultiplier1 = 1f;
            healthMultiplier2 = 4f;
            healthMultiplier3 = 28f;
            BaseDamageMultiplier = 1f;
            damageMultiplier1 = 1f;
            damageMultiplier2 = 2f;
            damageMultiplier3 = 4f;
            BaseSpeedMultiplier = 1f;
            speedMultiplier1 = 1f;
            speedMultiplier2 = 1.2f;
            speedMultiplier3 = 1.5f;
            pityThreshold = 50;
            pityEnabled = true;
            maxLucky = 2.5f;
            minLucky = -2.5f;
            AllPlants = new List<PlantType>
            {
                (PlantType)0, (PlantType)3, (PlantType)4, (PlantType)5, (PlantType)6,
                (PlantType)7, (PlantType)9, (PlantType)13, (PlantType)8, (PlantType)16,
                (PlantType)14, (PlantType)17, (PlantType)21, (PlantType)23, (PlantType)26,
                (PlantType)32, (PlantType)28, (PlantType)30, (PlantType)39, (PlantType)36,
            };
            ExpertPlants = new List<PlantType>
            {
                (PlantType)301, (PlantType)920, (PlantType)916, (PlantType)948,
                (PlantType)309, (PlantType)999, (PlantType)313,
            };
            leaders = new List<ZombieType>
            {
                (ZombieType)218, (ZombieType)234, (ZombieType)223, (ZombieType)229, (ZombieType)222, (ZombieType)224,
            };
            Spawns = new Dictionary<string, (int, int)>
            {
                { "人气票", (1, 5) },
                { "粉丝团灯牌", (2, 5) },
                { "小花花", (3, 5) },
                { "牛哇牛哇", (4, 5) },
            };
            pendingGodCoinRewards = new Queue<Action>();
        }
        public void AsBoss(Zombie zombie)
        {
            if (zombie == null) return;
            zombie.theMaxHealth = Mathf.Max(zombie.theMaxHealth, 50000);
            zombie.theHealth = zombie.theMaxHealth;
        }
        private void Awake()
        {
            Instance = this;
            board = Board.Instance;
            if (maxPlantCount <= 0) maxPlantCount = 5;
            InitializeGodCoinRewards();
            RestPlants = new List<PlantType>(AllPlants);
            RandomSettings();
        }
        private void AwardEndlessRound(int completedRound, int wave)
        {
            BoardStatistics stats = board != null ? board.boardStatistics : null;
            QueueGodCoinReward(() =>
            {
                if (godCoinRewards == null) InitializeGodCoinRewards();
                int coins = godCoinRewards.CompleteEndlessRound(completedRound, wave);
                if (coins > 0)
                    GodCoinRewardDescription = $"无尽第{completedRound}轮奖励{coins}神币";
            }, stats);
        }
        public void BossSpawn(ZombieBoss boss)
        {
            if (!CanSpawn || CreateZombie.Instance == null) return;
            int row = RandomRow;
            var go = CreateZombie.Instance.SetZombie(9, row, 235, transform.position.x, false);
            if (go != null && go.TryGetComponent<Zombie>(out var z))
            {
                AsBoss(z);
                Lawnf.SetZombieHealth(z, Mathf.Max(1f, BaseHealthMulitpier));
            }
            GameAPP.PlaySound(30);
        }
        public bool CanSelectPlant(PlantType plantType)
        {
            if (AllPlants != null && !AllPlants.Contains(plantType)) return false;
            return PlantUnlocks == null || PlantUnlocks.IsRootUnlocked(plantType);
        }
        public void CheatHard()
        {
            cheatHard = true;
            hellMode = true;
            difficulty = Mathf.Max(difficulty, 3);
        }
        public void DanmakuSpawn(int level, string msg)
        {
            if (!CanSpawn || CreateZombie.Instance == null) return;
            int wave = board != null ? board.theWave : 1;
            int spawnCount = Mathf.Clamp(level, 1, 5);
            for (int i = 0; i < spawnCount; i++)
                CreateZombie.Instance.SetZombie(9, RandomRow, (int)GetZombieType(wave), 9.5f + i * 0.25f, false);
            if (!string.IsNullOrEmpty(msg))
                OnSc("弹幕", msg);
        }
        private void EnterNextRound(object obj)
        {
            UpdateRoundData();
            if (endless)
                InGameUI.Instance?.SetLevelName($"诸神进化：无尽，第{stage}轮");
        }
        public int GetBuffChoiceCount(PlantType plantType, string buffTitle)
        {
            if (plantBuffRecords.TryGetValue(plantType, out var map) && map.TryGetValue(buffTitle ?? "", out var cnt))
                return cnt;
            return 0;
        }
        public void GetNewPlant(PlantType thePlantType)
        {
            if (YourPlants != null && !YourPlants.Contains(thePlantType))
                YourPlants.Add(thePlantType);
            if (CurrentPlants != null && !CurrentPlants.Contains(thePlantType))
                CurrentPlants.Add(thePlantType);
            if (RestPlants != null)
                RestPlants.Remove(thePlantType);
            if (CreatePlant.Instance != null)
            {
                int col = Mathf.Clamp(CurrentPlants.Count - 1, 0, 8);
                int row = RandomRow;
                CreatePlant.Instance.SetPlant(col, row, (int)thePlantType, isFreeSet: true);
            }
            currentPlantCount = CurrentPlants != null ? CurrentPlants.Count : 0;
        }
        public int GetPlantBuffsCount(PlantType plantType)
        {
            if (!plantBuffRecords.TryGetValue(plantType, out var map)) return 0;
            return map.Values.Sum();
        }
        public float GetQualityValue(float baseValue, Quality quality)
        {
            if (superUpgrade && quality == Quality.diamond) return baseValue * 25f;
            float mult = quality switch
            {
                Quality.silver => 2f,
                Quality.gold => 3f,
                Quality.diamond => 5f,
                Quality.iridescent => 10f,
                _ => 1f,
            };
            float res = baseValue * mult;
            bool highQ = (int)quality > 1;
            if (Lawnf.TravelDebuff(TravelDebuff.Shooting_高贵审美))
                res *= highQ ? 1.1f : 0.7f;
            if (Lawnf.TravelDebuff(TravelDebuff.Shooting_廉价审美))
                res *= highQ ? 0.7f : 1.1f;
            return res;
        }
        public int GetQualityValue(int baseValue, Quality quality)
        {
            if (superUpgrade && quality == Quality.diamond) return baseValue * 25;
            int mult = quality switch
            {
                Quality.silver => 2,
                Quality.gold => 3,
                Quality.diamond => 5,
                Quality.Default => 1,
                _ => 0,
            };
            int res = baseValue * mult;
            bool highQ = (int)quality > 1;
            if (Lawnf.TravelDebuff(TravelDebuff.Shooting_高贵审美))
                res = Lawnf.Multiply(res, highQ ? 1.25f : 0.85f);
            if (Lawnf.TravelDebuff(TravelDebuff.Shooting_廉价审美))
                res = Lawnf.Multiply(res, highQ ? 0.75f : 1.05f);
            return res;
        }
        public Quality GetRandomQuality(bool checkInGuaranteedMinimum = true, bool canIridescent = false)
        {
            if (superUpgrade) return Quality.diamond;
            if (checkInGuaranteedMinimum && pityEnabled && noDiamondCount * LuckyMultiplier >= pityThreshold)
            {
                noDiamondCount = 0;
                totalPityTriggered++;
                if (InGameText.Instance != null)
                {
                    int curThres = (int)(pityThreshold / LuckyMultiplier);
                    InGameText.Instance.ShowText($"出保底了，当前保底阈值：{curThres}", 3f, -400f);
                }
                GameAPP.PlaySound(125, 0.5f, 1f);
                return Quality.diamond;
            }

            float normalWeight = 65f * Mathf.Pow(1.15f, Lucky);
            float silverWeight = 23f * Mathf.Pow(1.25f, Lucky);
            float goldWeight = 10f * Mathf.Pow(1.35f, Lucky);
            float diamondWeight = 2f * Mathf.Pow(1.75f, Lucky);
            float total = normalWeight + silverWeight + goldWeight + diamondWeight;
            float roll = UnityEngine.Random.value * total;
            Quality picked = Quality.Default;
            if (roll >= normalWeight && roll < total)
            {
                if (roll < normalWeight + silverWeight) picked = Quality.silver;
                else if (roll < normalWeight + silverWeight + goldWeight) picked = Quality.gold;
                else picked = Quality.diamond;
            }

            if (checkInGuaranteedMinimum)
            {
                if (picked != Quality.diamond) noDiamondCount++;
                else noDiamondCount = 0;
            }
            if (Lawnf.TravelDebuff(TravelDebuff.Shooting_点钻成金) && picked == Quality.diamond)
                picked = Quality.gold;
            if (Lawnf.TravelDebuff(TravelDebuff.Shooting_白银时代))
            {
                if (Lawnf.TravelDebuff(TravelDebuff.Shooting_点钻成金))
                    picked = (picked == Quality.diamond || picked == Quality.gold) ? Quality.Default : Quality.silver;
                else
                    picked = Quality.silver;
            }
            if (canIridescent && Lawnf.TravelAdvanced(AdvBuff.Shooting_两极分化))
            {
                if ((int)picked <= 2) return Quality.Default;
                if (picked == Quality.diamond) picked = Quality.iridescent;
            }
            return picked;
        }
        private static readonly (int stepLimit, int[] pool)[] WavePoolSchedule =
        {
            (1, new[] { 0 }),
            (2, new[] { 0, 2, 5 }),
            (3, new[] { 0, 2, 4, 5, 8, 3 }),
            (4, new[] { 2, 4, 5, 82, 6, 3 }),
            (5, new[] { 2, 4, 82, 81, 10, 6, 16, 9, 35 }),
            (6, new[] { 2, 4, 82, 81, 10, 6, 16, 9, 66, 35 }),
            (7, new[] { 4, 21, 81, 10, 16, 66, 35, 32 }),
            (8, new[] { 4, 21, 15, 10, 40, 109, 36, 34, 66 }),
            (9, new[] { 21, 15, 10, 40, 303, 36, 34, 256 }),
            (10, new[] { 21, 15, 10, 321, 303, 36, 34, 256 }),
            (11, new[] { 21, 15, 10, 321, 303, 36, 34, 30, 256 }),
            (12, new[] { 21, 15, 307, 321, 303, 36, 34, 30 }),
            (13, new[] { 21, 15, 307, 321, 303, 43, 34, 30 }),
            (14, new[] { 21, 15, 307, 321, 304, 43, 324 }),
            (15, new[] { 21, 307, 322, 304, 43, 324 }),
            (17, new[] { 127, 308, 322, 304, 233, 325 }),
            (18, new[] { 127, 308, 322, 305, 233, 326, 325 }),
            (19, new[] { 127, 308, 323, 305, 233, 326, 325 }),
        };

        private static readonly int[] TerminalWavePool = { 127, 309, 323, 305, 241, 325, 326 };

        private static readonly Dictionary<RandomZombieType, (int from, int to)[]> RouteReplacements =
            new Dictionary<RandomZombieType, (int from, int to)[]>
            {
                [RandomZombieType.Machine] = new[]
                {
                    (35, 38), (36, 39), (307, 69), (308, 251), (309, 255),
                    (16, 40), (321, 210), (3, 33), (6, 72), (303, 48),
                },
                [RandomZombieType.Animal] = new[]
                {
                    (35, 88), (36, 88), (43, 336), (233, 337), (241, 338),
                    (307, 77), (308, 251), (309, 226), (16, 83), (321, 86),
                    (3, 24), (6, 30), (325, 253), (326, 253),
                },
                [RandomZombieType.Pea] = new[]
                {
                    (16, 31), (2, 100), (4, 101), (5, 104), (8, 130),
                    (303, 118), (304, 225), (305, 306), (308, 301), (309, 302),
                    (321, 112), (322, 334), (323, 335), (325, 317), (324, 317), (326, 317),
                },
                [RandomZombieType.Snow] = new[]
                {
                    (3, 62), (16, 56), (2, 55), (4, 85), (8, 50),
                    (303, 226), (308, 49), (309, 57), (321, 238), (322, 334),
                    (323, 335), (325, 51), (324, 317), (326, 317),
                },
                [RandomZombieType.Air] = new[]
                {
                    (3, 25), (6, 29), (10, 119), (16, 26), (40, 26),
                    (321, 327), (322, 328), (323, 329), (9, 53), (233, 236),
                    (43, 245), (9, 45), (66, 63),
                },
            };

        private static void ReplacePoolType(List<ZombieType> pool, int from, int to)
        {
            var fromType = (ZombieType)from;
            var toType = (ZombieType)to;
            for (int i = 0; i < pool.Count; i++)
            {
                if (pool[i] == fromType) pool[i] = toType;
            }
        }

        public static List<ZombieType> GetZombiePool(int wave, RandomZombieType route, int waveToAdd = 5)
        {
            int step = Mathf.Max(1, waveToAdd);
            int[] raw = TerminalWavePool;
            foreach (var tier in WavePoolSchedule)
            {
                if (wave < tier.stepLimit * step)
                {
                    raw = tier.pool;
                    break;
                }
            }

            var list = new List<ZombieType>(raw.Length);
            foreach (int id in raw) list.Add((ZombieType)id);

            if (route == RandomZombieType.Random)
                route = InitialRoutes[UnityEngine.Random.Range(0, InitialRoutes.Length)];

            if (RouteReplacements.TryGetValue(route, out var replacements))
            {
                foreach (var (from, to) in replacements)
                    ReplacePoolType(list, from, to);
            }
            return list;
        }
        public static ZombieType GetZombieType(int wave, int waveToAdd = 5)
        {
            if (Instance != null && Instance.endless)
                waveToAdd = 4;
            if (Lawnf.TravelDebuff(TravelDebuff.Shooting_步步紧逼))
                waveToAdd -= 1;

            var pool = GetZombiePool(wave, randomType, waveToAdd);
            if (pool == null || pool.Count == 0) return (ZombieType)0;

            if (GameAPP.zombiePrefab != null)
            {
                var ready = new List<ZombieType>(pool.Count);
                foreach (var entry in pool)
                {
                    int id = (int)entry;
                    if (id >= 0 && GameAPP.zombiePrefab.TryGetValue(id, out var prefab) && prefab != null)
                        ready.Add(entry);
                }
                if (ready.Count > 0) return ready[UnityEngine.Random.Range(0, ready.Count)];
                if (GameAPP.zombiePrefab.TryGetValue(0, out var basicPrefab) && basicPrefab != null)
                    return (ZombieType)0;
            }
            return pool[UnityEngine.Random.Range(0, pool.Count)];
        }
        public void GiftSpawn(long count, string giftName)
        {
            if (!CanSpawn || CreateZombie.Instance == null) return;
            int wave = board != null ? board.theWave : 1;
            int spawnNum = (int)Mathf.Clamp(count, 1L, 10L);
            for (int i = 0; i < spawnNum; i++)
                CreateZombie.Instance.SetZombie(9, RandomRow, (int)GetZombieType(wave), 9.5f + i * 0.2f, false);
            if (!string.IsNullOrEmpty(giftName))
                InGameText.Instance?.ShowText($"收到礼物 {giftName} x{count}", 3f, -400f);
        }
        private void GoNewScene()
        {
            ApplyStageScene(stage == 2 ? scene2 : scene3);
            if (endless && stage >= 3)
            {
                randomType = RandomZombieType.Random;
                InitZombieList.InitZombie(GameAPP.theBoardType, GameAPP.theBoardLevel);
            }
        }

        private void ApplyStageScene(SceneType target)
        {
            board.sceneType = target;
            if (board.SceneLayout?.Type != target)
            {
                var background = MapData_cs.GetMap(target, board);
                var layout = GameLevel.Scene.SceneManager.CreateLayout(target,
                    background != null ? background : board.gameObject);
                int sun = board.theSun;
                board.ApplySceneLayout(layout);
                if (stage > 1) board.theSun = sun;
                if (stageBackground != null)
                {
                    stageBackground.SetActive(false);
                    Destroy(stageBackground);
                }
                stageBackground = background;
                if (background != null)
                {
                    if (!background.TryGetComponent<SortingGroup>(out var sortingGroup))
                        sortingGroup = background.AddComponent<SortingGroup>();
                    sortingGroup.sortingOrder = -200;
                    board.ChangeMap(background);
                }
                else
                {
                    board.EnsureGridSystem();
                }
                EvolutionModeDirector.SetSnowEnvironmentActive(layout.HasSnow);
                EvolutionModeDirector.SetFogEnabled(layout.HasFog);
                if (background != null && background.GetComponentInChildren<SnowMap>(true) is SnowMap snow)
                    snow.Bind(board);
            }
            GameAPP.ChangeMusic(target.GetMusicType());
        }
        private void InitializeGodCoinRewards()
        {
            if (GameAPP.config == null) GameAPP.config = new GameConfig();
            if (GameAPP.config.shootingData == null) GameAPP.config.shootingData = new RogueShootingData();
            rewardData = GameAPP.config.shootingData;
            rewardPlayerName = GameAPP.playerName ?? string.Empty;
            rewardStore = EvolutionSaveProfiles.Current.LegacySaves();
            rewardSavePath = rewardStore.DirectoryPath;
            var wallet = rewardStore.Load<Wallet>(WalletFile, out var source);
            if (source == JsonSaveSource.Primary || source == JsonSaveSource.Backup)
                rewardData.godCoins = Mathf.Max(0, wallet.godCoins);
            godCoinRewards = new ShootingGodCoinRewardLedger(rewardData, SaveGodCoinRewards, ResolveGodCoinRewardData);
        }
        public bool IsTacticMaxUnlocked(AdvBuff buff)
        {
            return PlantUnlocks != null && PlantUnlocks.IsTacticMaxUnlocked($"Tactics:{buff}");
        }
        private void JacksonDriverBoss()
        {
            if (CreateZombie.Instance != null) CreateZombie.Instance.SetZombie(9, 2, 234, 9.5f, false);
        }
        public void LikeSpawn(long msg)
        {
            if (!CanSpawn || CreateZombie.Instance == null) return;
            totalLike += Math.Max(0L, msg);
            if (totalLike >= 100 && LiveConfig != null)
            {
                totalLike -= 100;
                int wave = board != null ? board.theWave : 1;
                CreateZombie.Instance.SetZombie(9, RandomRow, (int)GetZombieType(wave), 9.5f, false);
            }
        }
        public void LosePlant(Plant plant)
        {
            if (plant == null) return;
            PlantType pt = (PlantType)plant.thePlantType;
            CurrentPlants?.Remove(pt);
            currentPlantCount = CurrentPlants != null ? CurrentPlants.Count : 0;
        }
        private bool LuckySc(string name, string msg)
        {
            if (string.IsNullOrEmpty(msg)) return false;
            var m = System.Text.RegularExpressions.Regex.Match(msg, @"(加|扣)(\d+\.?\d*)(幸运)");
            if (!m.Success) return false;
            if (!float.TryParse(m.Groups[2].Value, out float val)) return false;
            val = Mathf.Min(val, 1000f);
            bool add = m.Groups[1].Value == "加";
            if (InGameText.Instance != null)
                InGameText.Instance.ShowText(add ? $"{name}给你加了{val}幸运" : $"{name}给你扣了{val}幸运", 5f, -400f);
            float delta = val / 100f;
            maxLucky += add ? delta : -delta;
            Lucky += add ? delta : -delta;
            return true;
        }
        public void LuckyShow(float value)
        {
            if (!CanOpenBuffMenu) return;
            luckyShow = true;
            Lucky += value;
            try
            {
                ShowBuff(luckyDraw: true);
            }
            finally
            {
                // A draw can independently change lasting luck through 命运无常.
                Lucky -= value;
                luckyShow = false;
            }
        }
        public bool OnSc(string name, string msg) => LuckySc(name, msg) || SpawnSc(name, msg);
        public void PrintBuffRecords()
        {
            if (plantBuffRecords.Count == 0) { Debug.Log("[Shooting] No buff records"); return; }
            foreach (var kv in plantBuffRecords)
            {
                string summary = string.Join(", ", kv.Value.Select(p => p.Key + "=" + p.Value));
                Debug.Log($"[Shooting] {kv.Key}: {summary}");
            }
        }
        private void ProgressEnd()
        {
            upgrading = false;
            var lp = LevelProgress.Instance;
            if (lp == null) return;
            lp.useValue = false;
            lp.flagCount = 0;
            lp.value = () =>
            {
                if (board == null || board.maxSun <= 0) return 0f;
                return (float)board.theSun / board.maxSun;
            };
            if (lp.head != null) lp.head.gameObject.SetActive(true);
            if (lp.flags != null)
            {
                foreach (var entry in lp.flags)
                {
                    if (entry.Item1 != null) entry.Item1.SetActive(true);
                }
            }
        }
        private void ProgressStart(Zombie zombie)
        {
            var lp = LevelProgress.Instance;
            if (lp == null) return;
            lp.useValue = true;
            lp.value = () =>
            {
                if (zombie == null || zombie.TotalAllHealth <= 0) return 1f;
                return 1f - (float)zombie.CurrentAllHealth / zombie.TotalAllHealth;
            };
            if (lp.head != null) lp.head.gameObject.SetActive(false);
            if (lp.flags != null)
            {
                foreach (var entry in lp.flags)
                {
                    if (entry.Item1 != null) entry.Item1.SetActive(false);
                }
            }
        }
        private void QueueGodCoinReward(Action award, BoardStatistics statistics)
        {
            if (award == null)
            {
                UpdateGodCoinStatistics(statistics);
                return;
            }
            if (pendingGodCoinRewards.Count == 0)
            {
                try
                {
                    award();
                    UpdateGodCoinStatistics(statistics);
                    return;
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[ShootingManager] Deferring God Coin reward save: {ex.Message}");
                }
            }
            pendingGodCoinRewards.Enqueue(award);
            GodCoinRewardDescription = "诸神币暂未保存，正在等待重试。";
            UpdateGodCoinStatistics(statistics);
            EnsureGodCoinRewardRetry();
        }

        private void EnsureGodCoinRewardRetry()
        {
            var host = GameAPP.Instance;
            if (retryingGodCoinRewards || pendingGodCoinRewards.Count == 0 || host == null || !host.isActiveAndEnabled)
                return;
            retryingGodCoinRewards = true;
            host.StartCoroutine(RetryGodCoinRewards());
        }

        public void QuickShowBuff() => ShowBuff();
        public void RandomSettings()
        {
            randomType = InitialRoutes[UnityEngine.Random.Range(0, InitialRoutes.Length)];
            scene2 = randomType == RandomZombieType.Snow ? SceneType.NightWinter : SceneType.Night;
            scene3 = UnityEngine.Random.Range(0, 2) == 0 ? SceneType.Desert : SceneType.ShootingDay;
            scene1 = InitialScenes[UnityEngine.Random.Range(0, InitialScenes.Length)];
            if (maxPlantCount <= 0) maxPlantCount = 5;
            if (BaseHealthMulitpier <= 0f) BaseHealthMulitpier = 1f;
            if (BaseDamageMultiplier <= 0f) BaseDamageMultiplier = 1f;
            if (BaseSpeedMultiplier <= 0f) BaseSpeedMultiplier = 1f;
        }
        public void RecordBuffChoice(PlantType plantType, string buffTitle)
        {
            if (!plantBuffRecords.TryGetValue(plantType, out var map))
            {
                map = new Dictionary<string, int>();
                plantBuffRecords[plantType] = map;
            }
            map[buffTitle ?? ""] = map.TryGetValue(buffTitle ?? "", out var n) ? n + 1 : 1;
        }
        private void RefisterMissionBuff(MultipleChoiceMenu menu)
        {
            if (menu == null || TravelMgr.Instance == null || UnityEngine.Random.value >= 0.1f * LuckyMultiplier)
                return;
            var pool = TravelMgr.AdvBuffData.Values.OfType<BaseCurse>()
                .Where(curse => curse.CanAppear).ToList();
            if (pool.Count == 0) return;

            var choice = pool[UnityEngine.Random.Range(0, pool.Count)];
            string title = "试炼：" + (Lawnf.Before(choice.Description, "：") ?? choice.BuffType.ToString());
            string desc = Lawnf.After(choice.Description, "：") ?? choice.Description;
            menu.RegisterOption(title, desc, () =>
            {
                if (choice.CanAppear) TravelMgr.Instance?.GetNormalBuff(choice.BuffType);
            }, frameType: Quality.curse);
        }
        private void RegisterCoreBuff(MultipleChoiceMenu menu)
        {
            if (menu == null) return;
            var unlocks = PlantUnlocks;
            var report = board?.damageReporter;
            foreach (PlantType pt in CurrentPlants)
            {
                if (!Config.configs.TryGetValue(pt, out var config)) continue;
                int totalChoices = GetPlantBuffsCount(pt);
                float damageShare = report == null ? 0f : 100f * report.GetDamage(pt) / Math.Max(1L, report.totalDamage);
                bool hasTransformation = plantBuffRecords.TryGetValue(pt, out var choices)
                    && choices.Keys.Any(title => title.Contains("质变"));
                foreach (var buff in config.Buffs)
                {
                    if (buff == null || (buff is UpgradeBuff && !unlocks.IsUpgradeUnlocked(pt, buff.ShowType))) continue;
                    string title = buff.Title;
                    int count = GetBuffChoiceCount(pt, title);
                    if (count >= buff.MaxCount || !buff.CanAppear || (hasTransformation && title.Contains("质变"))) continue;
                    float appearance = buff.AppearWeight;
                    if (appearance < 1f && UnityEngine.Random.value > LuckyMultiplier * appearance) continue;

                    string description = buff.Description;
                    if (count > 0) description += $"\n已选了{count}次";
                    if (buff is UpgradeBuff && Config.configs.TryGetValue(buff.ShowType, out var targetConfig))
                        description += $"\n\n定位：{targetConfig.Role}";
                    else if (buff is GeneralBuff)
                        description += $"\n\n伤害占比：{damageShare:F2}%\n总词条数：{totalChoices}";
                    menu.RegisterOption(title, description, () =>
                    {
                        buff.OnGet();
                        RecordBuffChoice(pt, title);
                    }, buff.ShowType, frameType: buff.Rarity);
                }
            }
        }
        private void RegisterExpertBuff(MultipleChoiceMenu menu)
        {
            if (menu == null || !RollOffer(0.01f) || ExpertPlants == null || !ExpertPlants.Any(CanRecruitPlant)) return;
            menu.RegisterOption("专家邀请", "从多个选项中自选一株专家植物", () =>
            {
                menu.actionOnExit += ShowExpertBuffMenu;
            }, (PlantType)5002, frameType: Quality.diamond);
        }

        private void RegisterGetPlantBuff(MultipleChoiceMenu baseMenu)
        {
            if (baseMenu == null || currentPlantCount >= maxPlantCount || RestPlants == null) return;
            var eligible = RestPlants.Where(type => CanRecruitPlant(type) && CanSelectPlant(type)).ToList();
            if (eligible.Count == 0) return;
            baseMenu.RegisterOption("获得新植物", "从已购买的植物中选择一株", () =>
            {
                baseMenu.actionOnExit += () => ShowRecruitMenu(eligible, expert: false);
            }, (PlantType)1410, frameType: Quality.silver);
        }

        private bool CanRecruitPlant(PlantType type)
        {
            return (YourPlants == null || !YourPlants.Contains(type))
                && (CurrentPlants == null || !CurrentPlants.Contains(type));
        }

        private bool RollOffer(float chance) => UnityEngine.Random.value < chance * LuckyMultiplier;

        private void RegisterOtherBuff(MultipleChoiceMenu menu)
        {
            if (menu == null) return;
            if (RollOffer(0.15f) && Lucky < maxLucky)
            {
                Quality luckyQuality = GetRandomQuality();
                float luckyGain = GetQualityValue(0.25f, luckyQuality);
                menu.RegisterOption("幸运", $"幸运提高{luckyGain * 100f:F0}\n当前幸运值：{LuckyString}/{maxLucky * 100f:F0}",
                    () => Lucky += luckyGain, (PlantType)229, frameType: luckyQuality);
            }
            if (RollOffer(0.15f))
            {
                Quality quality = GetRandomQuality();
                float bonus = GetQualityValue(0.1f, quality);
                menu.RegisterOption("伤害增幅", $"全体植物获得{bonus * 100f:F0}%伤害增幅", () =>
                {
                    if (TravelMgr.Instance != null) TravelMgr.Instance.damageAmplification += bonus;
                }, frameType: quality);
            }
            if (RollOffer(0.15f))
            {
                Quality refreshQuality = GetRandomQuality();
                int refreshGain = Mathf.Max(1, GetQualityValue(1, refreshQuality));
                menu.RegisterOption("合理投资", $"获得{refreshGain}次词条刷新的机会", () => refreshCount += refreshGain,
                    frameType: refreshQuality);
            }
            if (RollOffer(0.15f))
            {
                Quality quality = GetRandomQuality();
                int amount = GetQualityValue(5000, quality);
                if (randomType == RandomZombieType.Pea || randomType == RandomZombieType.Random)
                    amount *= 10;
                menu.RegisterOption("保护", $"全体植物获得{amount}护盾，复活后依然生效",
                    () => GrantPersistentProtection(amount), frameType: quality);
            }
            if (RollOffer(0.15f))
            {
                Quality quality = superUpgrade ? Quality.diamond : GetRandomQuality();
                float reduction = superUpgrade ? 0.99f : GetQualityValue(0.1f, quality);
                menu.RegisterOption("复活", $"复活时间降低{reduction * 100f:F0}%", () =>
                {
                    reviveTimer = superUpgrade ? 1f : reviveTimer * (1f - reduction);
                }, frameType: quality);
            }
            if (RollOffer(0.1f) && !uncrashable)
            {
                menu.RegisterOption("碾压保护", "全体植物抵御碾压并立即获得3000护盾", () =>
                {
                    uncrashable = true;
                    GrantPersistentProtection(3000f);
                }, zombieType: (ZombieType)35, frameType: Quality.silver);
            }
            if (RollOffer(0.1f) && !Lawnf.TravelAdvanced(AdvBuff.Shooting_爆炸保护))
            {
                menu.RegisterOption("爆炸保护", "小丑爆炸伤害降低至1000，并立即获得3000护盾", () =>
                {
                    TravelMgr.Instance?.GetNormalBuff(AdvBuff.Shooting_爆炸保护);
                    GrantShield(3000f);
                }, zombieType: (ZombieType)24, frameType: Quality.silver);
            }
            if (RollOffer(0.1f) && !Lawnf.TravelAdvanced(AdvBuff.Shooting_护盾保护))
            {
                menu.RegisterOption("护盾保护", "全体植物获得6000护盾，持有护盾的植物每秒回复0.1%护盾量的生命值", () =>
                {
                    TravelMgr.Instance?.GetNormalBuff(AdvBuff.Shooting_护盾保护);
                    GrantShield(6000f);
                }, frameType: Quality.silver);
            }
            ShootingGroupBuff.RegisterGeneralBuff(menu, this);
            if (UnityEngine.Random.value < 0.0001f)
                RegisterSuperBuff(menu);
        }

        private void RegisterSuperBuff(MultipleChoiceMenu menu)
        {
            switch (UnityEngine.Random.Range(0, 4))
            {
                case 0:
                    menu.RegisterOption("超质变：腐化", "获得词条：腐化",
                        () => TravelMgr.Instance?.GetNormalBuff(AdvBuff.腐化), frameType: Quality.iridescent);
                    break;
                case 1:
                    menu.RegisterOption("超质变：步步高升", "所有词条一定是最高品质，且钻石词条的加成x5",
                        () => superUpgrade = true, frameType: Quality.iridescent);
                    break;
                case 2:
                    var first = (PlantType)969;
                    var second = (PlantType)953;
                    menu.RegisterOption("超质变：力量会给予希望",
                        $"获得词条：力量会给予希望\n{Lawnf.GetName(first)}与{Lawnf.GetName(second)}获得600%攻击力加成",
                        () =>
                        {
                            TravelMgr.Instance?.GetNormalBuff(AdvBuff.力量会给予希望);
                            GetNewPlant(first);
                            GetNewPlant(second);
                            var data = TravelMgr.Instance?.data;
                            data?.AddDamage(first, 6f);
                            data?.AddDamage(second, 6f);
                        }, first, frameType: Quality.iridescent);
                    break;
                case 3:
                    menu.RegisterOption("超质变：神秘大炮", "获得一个神秘大炮", () =>
                    {
                        var cannon = Resources.Load<GameObject>("items/boardgame/nutshooting/Cannon");
                        if (cannon != null) Instantiate(cannon, board.transform);
                    }, (PlantType)3, frameType: Quality.iridescent);
                    break;
            }
        }

        private void GrantShield(float amount)
        {
            foreach (var plant in Lawnf.GetAllPlants(board))
                if (plant != null) plant.GetShield(amount);
        }

        private void GrantPersistentProtection(float amount)
        {
            shieldHealth += amount;
            foreach (var plant in Lawnf.GetAllPlants(board))
            {
                if (plant == null) continue;
                protectedPlants.GetOrCreateValue(plant);
                if (uncrashable) plant.uncrashable = true;
                plant.GetShield(amount);
            }
        }

        private void ProtectNewPlant(object value)
        {
            if (!isActiveAndEnabled || Board.Instance != board || value is not Plant plant || plant == null
                || plant.board != board || (shieldHealth <= 0f && !uncrashable) || protectedPlants.TryGetValue(plant, out _))
                return;
            // The plant-create event also fires when the glove puts an existing plant down.
            protectedPlants.GetOrCreateValue(plant);
            if (uncrashable) plant.uncrashable = true;
            if (shieldHealth > 0f) plant.GetShield(shieldHealth);
        }
        public void ReinforcePlant(Plant plant)
        {
            if (plant == null) return;
            if (reinforceActions.TryGetValue((PlantType)plant.thePlantType, out var act) && act != null)
                act(plant);
        }
        private RogueShootingData ResolveGodCoinRewardData()
        {
            if (!string.Equals(GameAPP.playerName ?? string.Empty, rewardPlayerName ?? string.Empty, StringComparison.Ordinal)
                || !string.Equals(EvolutionSaveProfiles.Current.LegacySaves().DirectoryPath, rewardSavePath, StringComparison.Ordinal))
                throw new InvalidOperationException("Active player profile changed before persisting God Coins.");
            if (GameAPP.config == null)
                throw new InvalidOperationException("GameAPP.config is unavailable.");
            if (GameAPP.config.shootingData == null)
                GameAPP.config.shootingData = new RogueShootingData();
            rewardData = GameAPP.config.shootingData;
            return rewardData;
        }
        private IEnumerator RetryGodCoinRewards()
        {
            retryingGodCoinRewards = true;
            try
            {
                while (pendingGodCoinRewards.Count > 0)
                {
                    var act = pendingGodCoinRewards.Peek();
                    bool ok = false;
                    try
                    {
                        act?.Invoke();
                        pendingGodCoinRewards.Dequeue();
                        UpdateGodCoinStatistics(board != null ? board.boardStatistics : null);
                        ok = true;
                    }
                    catch
                    {
                        ok = false;
                    }
                    if (!ok)
                        yield return new WaitForSecondsRealtime(0.5f);
                }
            }
            finally
            {
                retryingGodCoinRewards = false;
            }
        }
        private void SaveGodCoinRewards()
        {
            var data = ResolveGodCoinRewardData();
            if (data == null)
                throw new InvalidOperationException("RogueShootingData is null.");
            if (!TrySaveShootingWallet(rewardStore, data))
                throw new IOException("Could not persist the shooting wallet.");
        }
        public int SettleGodCoins(GameResult result)
        {
            if (!godCoinSettlementReported && result != GameResult.None)
            {
                int capturedStage = stage;
                int capturedMaxStage = maxStage;
                int capturedWave = board != null ? board.theWave : 0;
                bool capturedHell = hellMode;
                bool capturedEndless = endless;
                BoardStatistics stats = board != null ? board.boardStatistics : null;
                godCoinSettlementReported = true;
                if (result == GameResult.Victory) Data?.OnBoardWin(this);
                QueueGodCoinReward(() =>
                {
                    if (godCoinRewards == null) InitializeGodCoinRewards();
                    int coins = godCoinRewards.Settle(result, capturedMaxStage, capturedHell, capturedEndless, capturedStage, capturedWave);
                    GodCoinRewardDescription = $"获得{coins}神币";
                }, stats);
            }
            return godCoinRewards != null ? godCoinRewards.TotalAwarded : 0;
        }
        private bool CanOpenBuffMenu => isActiveAndEnabled && activeBuffMenu == null
            && board != null && Board.Instance == board;

        internal bool IsActiveBuffMenu(MultipleChoiceMenu menu)
        {
            return isActiveAndEnabled && board != null && Board.Instance == board && activeBuffMenu == menu;
        }

        internal bool TryOpenBuffMenu(out MultipleChoiceMenu menu)
        {
            menu = null;
            if (!CanOpenBuffMenu || UIResourcesLoader.Push<MultipleChoiceMenu>(UIType.MultipleChoiceMenu, out menu) == null)
                return false;
            RestoreBuffMenuTimeScale();
            var opened = menu;
            activeBuffMenu = opened;
            buffMenuTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            opened.actionOnExit += () =>
            {
                if (activeBuffMenu != opened) return;
                activeBuffMenu = null;
                RestoreBuffMenuTimeScale();
            };
            return true;
        }

        private void RestoreBuffMenuTimeScale()
        {
            if (!buffMenuTimeScale.HasValue) return;
            if (Time.timeScale == 0f) Time.timeScale = buffMenuTimeScale.Value;
            buffMenuTimeScale = null;
        }

        private void ShowBuff(bool luckyDraw = false)
        {
            if (!TryOpenBuffMenu(out var menu)) return;
            if (Lawnf.TravelDebuff(TravelDebuff.Shooting_命运无常))
            {
                int adjustment = UnityEngine.Random.Range(-27, 24);
                Lucky += adjustment / 100f;
                InGameText.Instance?.DelayShow($"命运无常：获得了{adjustment}幸运");
            }

            bool maxTransaction = Lawnf.TravelAdvanced(AdvBuff.Shooting_交易Max);
            RegisterCoreBuff(menu);
            RegisterOtherBuff(menu);
            if (hellMode) RefisterMissionBuff(menu);
            RegisterExpertBuff(menu);
            RegisterGetPlantBuff(menu);

            if (maxTransaction)
            {
                refreshCount = Mathf.Max(0, Mathf.RoundToInt(Lucky * 2f) - 1);
                menu.optionDatas.RemoveAll(option => option.title == "幸运" || option.title == "合理投资");
            }
            menu.SetCancelable(false);
            menu.KeySelect = true;
            menu.SetRefreshable(true, luckyDraw ? 0 : refreshCount,
                interactable: !luckyDraw && refreshCount > 0, enableTurnPage: true);
            if (!luckyDraw)
            {
                bool unreasonableInvestment = Lawnf.TravelDebuff(TravelDebuff.Shooting_无理投资);
                menu.actionOnRefresh += () =>
                {
                    if (!IsActiveBuffMenu(menu) || refreshCount <= 0) return;
                    refreshCount--;
                    menu.PopMenu();
                    ShowBuff();
                    if (unreasonableInvestment) Lucky -= 0.25f;
                    if (maxTransaction) Lucky -= 0.5f;
                };
            }

            if (menu.OptionCount == 0)
                menu.RegisterOption("什么都没有", "当前没有可选词条，可继续战斗\n更多植物和路线可前往「图鉴 → 诸神图鉴」购买解锁", null);
            foreach (var option in menu.optionDatas)
            {
                UnityAction apply = option.call;
                option.call = () =>
                {
                    if (!IsActiveBuffMenu(menu)) return;
                    apply?.Invoke();
                    if (maxTransaction && apply != null)
                    {
                        float cost = option.quality switch
                        {
                            Quality.Default => 0.25f,
                            Quality.silver => 0.5f,
                            Quality.gold or Quality.random => 0.4f,
                            Quality.diamond or Quality.curse or Quality.iridescent => 1f,
                            _ => 0f,
                        };
                        if (cost > 0f) Lucky -= cost;
                    }
                    menu.PopMenu();
                };
            }
            menu.RegisterWindow(Mathf.Min(menu.OptionCount, 5));
        }

        private void ShowHellWaveBuff()
        {
            if (!hellMode || !CanSpawn || board != Board.Instance || !board.boardTag.rogueShooting
                || activeBuffMenu != null) return;
            int wave = board.theWave;
            if (wave <= 0 || wave >= board.theMaxWave) return;
            if (wave % 4 == 0)
            {
                if (Lawnf.TravelAdvanced(AdvBuff.Shooting_交易Max))
                {
                    Lucky += Mathf.Min(1f, Lucky * 0.2f);
                    Lucky += 0.25f;
                }
                ShowBuff();
            }
            else if (stage == 1 && (wave == 10 || wave == 50 || wave == 90))
            {
                LuckyShow(debuffPoint * 0.01f);
            }
        }
        private void ShowExpertBuffMenu()
        {
            if (ExpertPlants == null) return;
            var eligible = ExpertPlants.Where(CanRecruitPlant).Distinct().ToList();
            var choices = new List<PlantType>();
            while (eligible.Count > 0 && choices.Count < 3)
            {
                int index = UnityEngine.Random.Range(0, eligible.Count);
                choices.Add(eligible[index]);
                eligible.RemoveAt(index);
            }
            ShowRecruitMenu(choices, expert: true);
        }

        private void ShowRecruitMenu(List<PlantType> eligible, bool expert)
        {
            if (eligible.Count == 0 || !TryOpenBuffMenu(out var menu)) return;
            foreach (PlantType type in eligible)
            {
                string name = Lawnf.GetName(type);
                var data = Data;
                int wins = data != null ? data.GetValue(data.plant, type) : 0;
                string description = expert ? $"获得新植物：{name}"
                    : wins == 0 ? "获得新植物\n\n还没有使用该植物通关过" : $"获得新植物\n\n已使用该植物通关了{wins}次";
                if (!expert && Config.configs.TryGetValue(type, out var config))
                    description += $"\n\n定位：{config.Role}";
                menu.RegisterOption(expert ? "专家邀请" : name, description, () =>
                {
                    if (!IsActiveBuffMenu(menu)) return;
                    menu.PopMenu();
                    if (CanRecruitPlant(type)) GetNewPlant(type);
                }, type, frameType: Quality.Default);
            }
            menu.SetCancelable(false);
            menu.KeySelect = true;
            menu.RegisterWindow(Mathf.Min(eligible.Count, expert ? 3 : 5));
            menu.SetRefreshable(true, expert ? refreshCount : 0, interactable: expert && refreshCount > 0,
                enableTurnPage: !expert);
            if (expert)
            {
                menu.actionOnRefresh += () =>
                {
                    if (!IsActiveBuffMenu(menu) || refreshCount <= 0) return;
                    refreshCount--;
                    menu.PopMenu();
                    ShowExpertBuffMenu();
                };
            }
        }
        private void SnowBoss()
        {
            var spawn = CreateZombie.Instance;
            if (spawn == null) return;
            var unit = spawn.SetZombie(9, 2, (int)ZombieType.UltimateSnowZombie, 9.9f);
            if (unit == null || !unit.TryGetComponent<UltimateSnowZombie>(out var snowBoss)) return;

            snowBoss.boss = true;
            RegisterStageBoss(snowBoss, 70f, MusicType.Snow_boss);
        }

        private void RegisterStageBoss(Zombie boss, float health, MusicType music)
        {
            spawnedBossStage = stage;
            Lawnf.SetZombieHealth(boss, health);
            if (Lawnf.TravelDebuff(10033)) Lawnf.SetZombieHealth(boss, 1.3f);
            GameAPP.ChangeMusic(music);
            ProgressStart(boss);
            int completedStage = stage;
            boss.onDeath += defeated => OnStageBossDeath(defeated, completedStage);
        }

        private void OnStageBossDeath(Zombie defeated, int completedStage)
        {
            if (!CanSpawn || board != Board.Instance || stage != completedStage) return;
            if (completedStage != maxStage)
            {
                if (endless) AwardEndlessRound(completedStage, board.theWave);
                // Reset before clearing the remaining zombies, which can check board victory on death.
                board.theWave = 1;
                board.holdOnTime = 0f;
                board.newZombieWaveCountDown = 0.5f;
                stage++;
                foreach (Zombie zombie in Lawnf.GetAllZombies(board))
                {
                    if (zombie != defeated && zombie.theStatus != 1)
                        zombie.Die(1);
                }
                GoNewScene();
            }
            ProgressEnd();
        }
        public bool SpawnSc(string name, string msg)
        {
            if (!CanSpawn || string.IsNullOrEmpty(msg)) return false;
            SpawnZombie(1, RandomRow, 1);
            return true;
        }
        private void SpawnZombie(int level, int row, int count)
        {
            if (CreateZombie.Instance == null) return;
            for (int i = 0; i < count; i++)
                CreateZombie.Instance.SetZombie(9, row, (int)GetZombieType(board != null ? board.theWave : 1), 9.5f + i * 0.4f, false);
        }
        private void Start()
        {
            if (board == null) board = Board.Instance;
            UpdateRoundData();
            EventManager.AddListener(GameEvent.SpawnOver, SummonBoss, this);
            EventManager.AddListener_obj(GameEvent.ZombieDeath, EnterNextRound, this);
            if (board != null && board.boardTag.rogueShooting)
            {
                EventManager.AddListener(GameEvent.BoardWaveAdd, ShowHellWaveBuff, this);
                EventManager.AddListener_obj(GameEvent.OnPlantCreate, ProtectNewPlant, this);
                ApplyStageScene(scene1);
            }
        }
        private void SummonBoss()
        {
            if (!CanSpawn || board != Board.Instance || !board.boardTag.rogueShooting
                || maxStage == 0 || stage == spawnedBossStage
                || board.theWave != board.theMaxWave || CreateZombie.Instance == null)
                return;

            if (board.sceneType == SceneType.NightWinter)
            {
                SnowBoss();
                return;
            }

            (ZombieType type, int row, float health, MusicType music) = board.sceneType switch
            {
                SceneType.Day => (ZombieType.HorseBoss, 2, 100f, MusicType.HorseBoss),
                SceneType.NormalBeach => (ZombieType.FootballBoss, 2, 100f, MusicType.HorseBoss),
                SceneType.Swamp => (ZombieType.UltimateFootballDrownBoss, 2, 100f, MusicType.SeaBoss),
                SceneType.Night => (ZombieType.ZombieBoss, 0, 50f, MusicType.Boss),
                SceneType.ShootingDay => (ZombieType.ZombieBoss2, 0, 50f, MusicType.Boss2),
                SceneType.Desert => (ZombieType.JacksonDriverBoss, 2, 50f, MusicType.Boss2),
                _ => (default(ZombieType), -1, 0f, default(MusicType))
            };
            if (row < 0) return;

            var unit = CreateZombie.Instance.SetZombie(9, row, (int)type, 9.9f);
            if (unit == null || !unit.TryGetComponent<Zombie>(out var boss)) return;
            if (boss is HorseBoss horse) horse.spawnCountPerRow = 10;
            RegisterStageBoss(boss, health, music);
        }
        public bool TryGetPlant(PlantType thePlantType, out Plant plant)
        {
            foreach (var p in Lawnf.GetAllPlants(board))
            {
                if (p != null && (PlantType)p.thePlantType == thePlantType)
                {
                    plant = p;
                    return true;
                }
            }
            plant = null;
            return false;
        }
        private void Update()
        {
            if (activeBuffMenu == null) RestoreBuffMenuTimeScale();
            if (board == null) board = Board.Instance;
            // Host creation and failed writes can straddle a victory or pause.
            EnsureGodCoinRewardRetry();
            if (!selectionHintInitialized && board != null && Board.Instance == board && board.boardTag.rogueShooting
                && GameAPP.theGameStatus == (int)GameAPP.GameStatus.Selecting && InGameUI.Instance != null)
            {
                selectionHintInitialized = true;
                ShootingAlmanacSelectionHint.Create(InGameUI.Instance);
            }
            if (GameAPP.theGameStatus != 0) return;
            if (reviveTimer > 0f) reviveTimer -= Time.deltaTime;
        }
        private void LateUpdate()
        {
            SortProjectiles(board);
        }

        internal static void SortProjectiles(Board field)
        {
            if (field == null || field != Board.Instance || field.bulletArray == null) return;
            foreach (var bullet in field.bulletArray)
            {
                if (bullet != null) SortProjectile(bullet.gameObject);
            }
        }

        internal static void SortProjectile(GameObject projectile)
        {
            SetForegroundLayer(projectile, ProjectileSortingLayer);
        }

        internal static void SortWeaponEffect(Renderer effect)
        {
            SetForegroundLayer(effect.gameObject, AimSortingLayer);
            effect.sortingLayerID = AimSortingLayer;
        }

        private static void SetForegroundLayer(GameObject visual, int layer)
        {
            if (!visual.TryGetComponent<SortingGroup>(out var group))
                group = visual.AddComponent<SortingGroup>();
            // The lane factory can re-sort individual renderers when the projectile changes rows.
            // A root group keeps the whole visual above the units while retaining internal draw order.
            if (group.sortingLayerID != layer) group.sortingLayerID = layer;
            if (!group.sortAtRoot) group.sortAtRoot = true;
        }

        private void UpdateGodCoinStatistics(BoardStatistics statistics)
        {
            if (statistics == null || godCoinRewards == null) return;
            statistics.hasGodCoinReward = godCoinRewards.TotalAwarded > 0;
            statistics.godCoinsEarned = godCoinRewards.TotalAwarded;
            statistics.godCoinRewardDescription = GodCoinRewardDescription ?? string.Empty;
        }
        public void UpdateRoundData()
        {
            if (stage <= 1) BaseHealthMulitpier = healthMultiplier1;
            else if (stage == 2) BaseHealthMulitpier = healthMultiplier2;
            else BaseHealthMulitpier = healthMultiplier3;
        }
        public void UpgradePlant(PlantType from, PlantType to)
        {
            if (CurrentPlants != null)
            {
                CurrentPlants.Remove(from);
                if (!CurrentPlants.Contains(to)) CurrentPlants.Add(to);
            }
            if (revivingPlants != null) revivingPlants[from] = to;
            foreach (var p in Lawnf.GetAllPlants(board))
            {
                if (p != null && (PlantType)p.thePlantType == from)
                {
                    int col = p.thePlantColumn;
                    int row = p.thePlantRow;
                    p.Die();
                    if (CreatePlant.Instance != null)
                        CreatePlant.Instance.SetPlant(col, row, (int)to, isFreeSet: true);
                }
            }
        }
        private void ZombieBoss()
        {
            if (CreateZombie.Instance != null) CreateZombie.Instance.SetZombie(9, 2, 44, 9.5f, false);
        }
        private void ZombieBoss2()
        {
            if (CreateZombie.Instance != null) CreateZombie.Instance.SetZombie(9, 2, 46, 9.5f, false);
        }
    }
}

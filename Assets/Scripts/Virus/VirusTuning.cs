using System;
using UnityEngine;

// Every adjustable number of the virus systems. Starting values, meant to be changed after playtests.
[CreateAssetMenu(fileName = "VirusTuning.asset", menuName = "Game Datas/Virus Tuning")]
public sealed class VirusTuning : ScriptableObject
{
    // One letter per enemy, '|' starts the next wave.
    // p passive head, H hunter, T thrower, S spam window, E eye, G gate, M bin, L padlock, B boss
    [Serializable]
    public class LevelPlan
    {
        [Range(6, 14)] public int Rooms;
        public string Start;
        public string[] Fights;
        [Tooltip("The same enemies in other waves. One entry per fight, empty = none")] public string[] AltFights;
        public string Key, File, Risk, Boss;
    }

    [Serializable]
    public class KindStats
    {
        public EnemyKind Kind;
        [Tooltip("Multiplies the health of the level")] public float Health = 1f;
        [Tooltip("Seconds of rest, then seconds of warning")] public float Rest = 1.6f, Warning = .6f;
        public float Speed = 1.6f, Distance = 4f, Radius = .6f;
    }

    [Header("Rooms and waves, one entry per level")]
    public LevelPlan[] Levels =
    {
        new LevelPlan { Rooms = 7, Start = "p|H", Fights = new[] { "T|H", "HH|S" }, AltFights = new[] { "H|T", "HS|H" }, Key = "S|HT", File = "TT", Risk = "HH|S", Boss = "B" },
        new LevelPlan { Rooms = 9, Start = "HH", Fights = new[] { "E|HH", "HHS|E", "TT|G" }, AltFights = new[] { "HE|H", "HE|HS", "T|TG" }, Key = "GE|HH", File = "HT|E", Risk = "SS|HHH", Boss = "B" },
        new LevelPlan { Rooms = 11, Start = "TE", Fights = new[] { "HM|E", "SG|H", "HHH|ET", "MM|S", "GE|HH" }, AltFights = new[] { "ME|H", "HG|S", "HHE|HT", "MS|M", "HG|HE" }, Key = "LS|HH", File = "EE|M", Risk = "GS|HHE", Boss = "B" },
        new LevelPlan { Rooms = 12, Start = "HS", Fights = new[] { "HHE|M", "LG|H", "SSE|HH", "MMG|E", "HHHH|S", "LE|GH" }, AltFights = new[] { "HM|HE", "HL|G", "HSE|HS", "ME|MG", "HHS|HH", "LH|GE" }, Key = "LG|SEH", File = "HH|LM", Risk = "LS|GEHH", Boss = "B" }
    };

    // Seconds and units. One entry per level where there is a list.
    [Serializable]
    public class EventTuning
    {
        [Tooltip("Seconds between two short events")] public float[] Quiet = { 8f, 7f, 5.5f, 4.5f };
        public int[] BeatsPerRoom = { 1, 2, 3, 4 };
        [Tooltip("How many rooms of a level may carry a room-long event")] public int[] LongRooms = { 1, 2, 3, 4 };
        [Range(0, 1)] public float LongChance = .7f;
        [Header("Select and delete")] public Vector2 SelectSmall = new Vector2(4.5f, 3f);
        public Vector2 SelectLarge = new Vector2(6f, 3.6f);
        [Tooltip("Share of the level's enemy health")] public float SelectEnemyShare = .5f;
        [Header("Pointer swarm")] public int SwarmCount = 8;
        public float SwarmRadius = 3f, SwarmSpeed = 9f;
        [Header("Solitaire")] public float CardSpeed = 5.8f;
        public float CardCopyEvery = .14f, CardCopyLife = .8f;
        public int CardCoins = 15;
        [Header("Stuck at 99 percent")] public float InstallStart = 40f;
        public float InstallFill = 4.2f, InstallCut = 8f, InstallHold = 3f;
        public int InstallCoins = 40;
        [Header("Crop, half sizes")] public Vector2[] CropSizes = { new Vector2(7.2f, 3.7f), new Vector2(6.1f, 3.1f), new Vector2(5f, 2.6f), new Vector2(4.4f, 2.4f) };
        public float CropEvery = 7f;
        [Header("Blue room")] public float LaneEvery = 3f;
        public float LaneWarn = .9f, LaneOn = .5f;
    }

    [Tooltip("Fights come in another order every run")] public bool ShuffleFights = true;
    [Range(0, 1)] public float AltWaveChance = .5f;
    [Tooltip("The first fight of a level has at most this many enemies, and no gate or padlock")] public int FirstFightMax = 4;

    [Header("Desktop after a run")]
    [Tooltip("Error windows that close when an upgrade is bought")] public int RetreatCopies = 6;
    [Tooltip("Seconds: trails, head, kept cards, message")] public float[] DeskTimes = { 0f, .6f, 1f, 1.2f };
    public float DeskHeadEvery = 6f, DeskClockEvery = 12f, DeskClockTime = 3f;

    [Header("Between events, one entry per level")]
    [Tooltip("Seconds between two lies of the virus label. 0 = never")] public float[] LabelEvery = { 0f, 18f, 14f, 10f };
    public int[] LabelPerRoom = { 0, 1, 2, 3 };
    public float LabelTime = .8f;
    public float[] ShiverEvery = { 9f, 7.5f, 6f, 5f };
    public float ShiverRing = .05f, PresenceGap = 2f, ClearSilence = 3f;
    public float DoorHandAfter = 4f, DoorHandTime = 1.6f;
    [Tooltip("Seconds the pointer may rest before the floor breaks under it")] public float[] StillTime = { 3f, 2.5f, 2f, 1.5f };

    [Header("What the virus itself does")]
    public EventTuning Events = new EventTuning();
    [Tooltip("Her windows in a fight. A wall for everybody until three cuts open it")] public ArenaAds.Tuning Ads = new();
    [Tooltip("Her windows on the desktop")] public PopupStorm.Tuning Popups = new();
    [Tooltip("The windows with the cards")] public PermissionPanel.Tuning Cards = new();

    [Header("The fake desktop: first visit, windows, her pointer, rotting wallpaper")] public RecoveryDesktop.Tuning Desktop = new();

    [Header("Numbers, shots, waves and her pointer")] public FightNumbers.Tuning Fight = new();

    [Header("The bar at the bottom, the boss bar, pause and result windows")] public RunHud.Tuning Hud = new();

    [Header("Enemies")]
    public int[] LevelHealth = { 30, 40, 50, 75 };
    public int[] LevelDamage = { 10, 14, 16, 20 };
    public int[] BossHealth = { 480, 700, 950, 1400 };
    public int CoinPerEnemy = 25;
    public int CoinPerBoss = 250;
    public float RiskCoinMultiplier = 3f;
    public KindStats[] Kinds =
    {
        new KindStats { Kind = EnemyKind.Spammer, Health = 1.5f, Rest = 1.7f, Warning = .6f, Speed = 1.2f, Distance = 4f },
        new KindStats { Kind = EnemyKind.Eye, Health = 1.3f, Rest = 1.6f, Warning = .45f, Speed = 2.1f, Distance = 5f },
        new KindStats { Kind = EnemyKind.Gate, Health = 1.7f, Rest = 2.4f, Warning = .9f, Speed = 1.4f, Distance = 5.5f },
        new KindStats { Kind = EnemyKind.Miner, Health = 1.4f, Rest = 2.2f, Warning = .6f, Speed = 1.9f, Distance = 4.5f },
        new KindStats { Kind = EnemyKind.Lock, Health = 2f, Rest = 1.8f, Warning = .7f, Speed = .9f, Distance = 4f },
        new KindStats { Kind = EnemyKind.Boss, Rest = 1f, Warning = .7f, Speed = 1.8f, Distance = 3.5f, Radius = 1.15f }
    };
    [Tooltip("Seconds in which one enemy ignores a second cut")] public float HitCooldown = .1f;
    public float BossHitCooldown = .22f;
    public float WaveBreath = .7f, SpawnMarker = .55f, SpawnStagger = .06f, SpawnClearance = 3f;

    [Header("Bullets")]
    [Range(30, 200)] public int BulletCap = 110;
    public float BulletRadius = .11f, BigBulletRadius = .17f, CursorRadius = .12f;

    [Header("Cards")]
    public float FlickLength = 3f, FlickWindow = .15f, FlickMultiplier = 2f;
    public float DragBulletSpeed = 1.15f;
    public float ForkRange = 3f, ForkShare = .5f;
    public float QuarantineBonus = 1.5f, ZoneSize = 1.8f, ZoneSpeed = .9f;
    public float GrazeRange = .5f; public int ClipboardMax = 6, ClipboardDamage = 5;
    public float OrbitRadius = 1.2f, OrbitTick = .5f; public int OrbitDamage = 8;
    public float AutosaveEvery = 4f, AutosaveMultiplier = 3f, AutosaveVolley = 8f;
    public float TrackLife = .6f, TrackMineEvery = 6f; public int TrackDamage = 5;
    public int RecycleHeal = 2, RecyclePerRoom = 3; public float RecycleLife = 4f;
    public int ZipDamage = 15; public float ZipRadius = 1.8f;

    [Header("Living floor")]
    [Tooltip("Main look of a level: 1 purple, 2 checker, 3 not found. The look before it is the only other one")] public int[] WorstStage = { 1, 1, 2, 3 };
    [Tooltip("Part of the floor and of the hedges that wears the main look, 0-1")] public float[] FloorShare = { .05f, .65f, 1.1f, 1.1f };
    public float[] HedgeShare = { .08f, .82f, .86f, .88f };
    [Tooltip("Light, colour and fine grain of the broken floor and hedges, per level")] public float[] FloorLight = { .65f, .65f, .42f, .6f };
    public float[] FloorColour = { .6f, .6f, .7f, .22f }, FloorGrain = { .35f, .35f, .3f, .3f };
    public float[] HedgeLight = { .8f, .8f, .55f, .92f }, HedgeColour = { .75f, .75f, 1f, 1f };
    [Tooltip("Most that cards and time together may add")] public float[] RiseMax = { .08f, .08f, .06f, .06f };
    [Tooltip("Part of a cleared room that turns back to grass, and how fast a cleaned patch breaks again")] public float[] CleanShare = { 1f, .9f, .7f, .45f };
    public float[] HealFade = { 0f, .0005f, .001f, .0015f };
    public float CleanWaveSpeed = 14f, BossCleanScale = 2f;
    public float RotPerCard = .035f, CreepPerSecond = .006f, CreepMax = .16f;
    public float KillHealRadius = 1.4f, HurtRotRadius = 1.6f;
    public float RotStep = .125f;

    [Header("Shop")]
    [Tooltip("Health after the restore point is used")] public int RestoreHealth = 30;

    [Header("Rooms")]
    public float PulseOff = 1.5f, PulseWarn = .5f, PulseOn = 1f;

    [Header("Sword and walls")]
    [Tooltip("Units: the sword against a wall, and how far the hand may leave it before a plain arrow shows the hand")] public float SwordRadius = .2f;
    public float SwordApart = .22f;
    [Tooltip("Units per second of the way back to the hand. It neither cuts nor gets hurt on it")] public float SwordReturn = 60f;
    [Tooltip("Folders and her windows: speed of the hand, seconds between two cuts, how close the sword has to be")] public float CutSpeed = 8f;
    public float CutGap = .15f, CutReach = .45f;
    public int FolderHits = 3, FolderCoins = 5;
    [Tooltip("Missing patches on a folder per level, 0 to 3")] public float[] FolderPatches = { 0f, 0f, 1f, 2f };
    [Tooltip("Degrees the tip turns toward a fast swing, the speed for all of it, and the spring it settles with")] public float SwingTilt = 40f;
    public float SwingSpeed = 26f, SwingHertz = 3.5f, SwingDamping = .35f;
    [Tooltip("Degrees and share of the size while the hand presses the sword against a wall")] public float PressTilt = 14f;
    public float PressSquash = .12f;
    [Tooltip("Hit: height of the number, seconds of the red line and of the quiet music")] public float NumberHeight = .55f;
    public float HurtLine = .3f, HurtMute = .25f, HealRadius = 1.1f;

    [Header("Feel")]
    public float HitStop = .025f;
    [Tooltip("Units: hedge sway, bend behind the pointer, ring of a normal and of the last kill; ring speed per second")]
    public float Sway = .035f;
    public float Wake = .09f, RingPower = .07f, RingPowerLast = .14f, RingSpeed = 14f;
    [Tooltip("How far enemies lean toward the pointer, units and degrees of hand-drawn tremble")]
    public float Look = .07f;
    public float Boil = .9f;
    public float HopHeight = .09f, HopRate = 2.6f, Breath = .03f, BreathRate = .8f, Lean = 9f;

    [Header("Moving parts, in units from the middle of the drawing")]
    [Tooltip("How far the head on the scroll bar moves for one unit of gap")] public float GateSlide = .15f;

    private static VirusTuning _instance;
    public static VirusTuning I => _instance ? _instance :
        _instance = Resources.Load<VirusTuning>("VirusTuning") ?? CreateInstance<VirusTuning>();

    public static int LevelIndex => Mathf.Clamp(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex - 1, 0, 3);
    public LevelPlan Plan => Levels[Mathf.Min(LevelIndex, Levels.Length - 1)];
    public KindStats Of(EnemyKind kind) => Array.Find(Kinds, k => k.Kind == kind) ?? Kinds[0];
}

public enum EnemyKind { Passive, Hunter, Thrower, Spammer, Eye, Gate, Miner, Lock, Boss, Runt }

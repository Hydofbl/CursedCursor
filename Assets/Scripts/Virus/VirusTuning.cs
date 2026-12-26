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
        [Tooltip("Times these sizes. Two: there are two boxes at once")] public float SelectScale = 1.35f, SelectTwo = 1.1f;
        [Tooltip("Seconds the full box stands before it deletes")] public float SelectLock = .4f, SelectHole = 2f, SelectBetween = .45f;
        [Tooltip("Share of the level's enemy health")] public float SelectEnemyShare = .5f;
        [Header("Pointer swarm")] public int SwarmCount = 8;
        public float SwarmRadius = 3f, SwarmSpeed = 9f;
        [Header("Solitaire")] public float CardSpeed = 5.8f;
        public float CardCopyEvery = .14f, CardCopyLife = .8f;
        public int CardCoins = 15;
        [Header("Her setup")] public float InstallStart = 60f;
        [Tooltip("Percent per second, per enemy that falls, and off for a cut")] public float InstallSpeed = 3f, InstallPerEnemy = 6f;
        public float InstallCut = 8f;
        public int InstallCoins = 40;
        [Tooltip("The first setup cannot be stopped. It has at least so much in each room, and is through after the last of these")] public float[] FirstLeast = { 40f, 85f };
        [Tooltip("Seconds of nothing, then of the window over the whole screen")] public float ShowSilence = .4f, ShowTime = 2f;
        [Tooltip("Fights with a helper afterwards")] public int AdminRooms = 3;
        [Header("Crop, half sizes")] public Vector2[] CropSizes = { new Vector2(7.2f, 3.7f), new Vector2(6.1f, 3.1f), new Vector2(5f, 2.6f), new Vector2(4.4f, 2.4f) };
        public float CropEvery = 7f, CropWarn = 1.8f;
        [Header("Blue room")] public float LaneEvery = 3f;
        public float LaneWarn = .9f, LaneOn = .5f;
    }

    // Her pointer between the events.
    [Serializable]
    public class MeddleTuning
    {
        [Tooltip("How large her pointer is drawn")] public float Size = 1.45f;
        [Tooltip("Seconds between two things it does, per level")] public float[] Every = { 3.4f, 3f, 2.6f, 2.2f };
        [Tooltip("How often it gets in the way in one fight, per level")] public int[] PerRoom = { 1, 2, 3, 4 };
        [Range(0, 1)] public float JobChance = .45f, StealChance = .5f, DoorChance = .4f;
        [Tooltip("Shorter breaks while she is the administrator")] public float AdminHurry = .7f;
        [Tooltip("With so many shots, or so little health, it only watches")] public int QuietShots = 30, QuietHealth = 25;
        [Tooltip("How fast the pointer has to be to hit it while it works")] public float HitSpeed = 8f;
        public float MimicLate = .48f, MimicTime = 1.8f, SulkTime = 4f;
        [Header("Coin")] public float StealTime = 2.2f;
        public int StealCoins = 5;
        [Header("Pulls an enemy away")] public float AbductFar = 3f;
        [Header("Plaster")] public float HealTime = 1.2f, HealShare = .35f;
        [Header("Shuts a door")] public float DoorTime = 1.5f;
    }

    [Header("Her pointer between the events")] public MeddleTuning Meddle = new();

    // The three forms of a guardian.
    [Serializable]
    public class StageTuning
    {
        [Tooltip("Nothing gets through for so long when a new form starts")] public float Pause = 1.2f;
        [Header("Boxes that close")] public float BoxWarn = 1.3f;
        [Tooltip("Longest rest after a wall of shots, and how far around the middle her windows are hit")] public float WallRest = 1.5f, WindowReach = .75f;
        public float BoxOn = .35f;
        [Tooltip("Of six")] public int Closed = 3;
        [Header("The line that looks for the player")] public float ScanSpeed = 9f;
        [Header("The window that hangs")] public int HangCopies = 5;
        public float HangWait = .5f;
        [Header("The shadow on the player's way")] public float TraceBehind = 1.3f;
        public float TraceTime = 2.6f, TraceRest = 1.6f;
        [Header("Her windows around her, one more in the last form")] public int Windows = 3;
    }

    [Header("Guardians: what each new form adds")] public StageTuning Stages = new();

    [Serializable]
    public class SecondTuning
    {
        [Tooltip("First level: hunter and thrower; camera, scroll bar and bin; padlock. 5 is never")] public Vector3Int FromLevel = new(2, 5, 4);
        [Tooltip("First level of the shield of the advert. 5 is never")] public int AdvertFrom = 5;
        [Tooltip("Share of health below which it starts")] public float Below = .5f;
        [Tooltip("No rule starts with more shots than this, and the rest between two rules")] public int MostShots = 40;
        public float Every = 4f;
        [Header("Hunter")] public float Overshoot = 3f;
        public float Stun = 1.4f, OpenTimes = 2f;
        [Header("Thrower")] public float ComeWait = .4f;
        public float ComeSpeed = 5f;
        [Header("Advert")] public float ShieldArc = 120f;
        public float ShieldTurn = 120f, ShieldDown = .6f;
        [Header("Camera")] public float ConeAngle = 60f;
        public float ConeFar = 4f, ConeTime = 3f, ConeTurn = 50f, ConeHold = .8f;
        [Header("Scroll bar")] public float PageWarn = .65f;
        public float PageFar = 2f, PageTime = .42f, PageFree = 1.5f;
        [Header("Bin")] public float SuckWarn = .7f;
        public float SuckTime = 1.5f, SuckFar = 3f, Burst = .4f;
        public int Full = 3;
        [Header("Padlock")] public float ChainWarn = .7f;
        public float ChainTime = 5f;
        [Header("How each kind walks: swings a second, degrees, and how far it lags behind its body in steps")]
        public Vector3 ThrowerWalk = new(1.1f, 7f, 0f), HunterWalk = new(3f, 0f, .15f), AdWalk = new(2.2f, 0f, .3f), BinWalk = new(1.05f, 6f, 0f), LockWalk = new(.8f, 3f, 0f);
    }

    [Header("What an enemy learns at half of its health")] public SecondTuning Second = new();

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
    public int[] LevelHealth = { 46, 62, 80, 104 };
    [Tooltip("Share of that health in the first and in the last room of a level")] public Vector2 HealthRamp = new(.85f, 1.15f);
    [Tooltip("Rest between two attacks in the first and in the last room")] public Vector2 RestRamp = new(1.1f, .85f);
    [Tooltip("A thrower has a little less than a hunter")] public float ThrowerHealth = .8f;
    public int[] LevelDamage = { 10, 14, 16, 20 };
    public int[] BossHealth = { 700, 1050, 1500, 2100 };
    [Header("The ones that last longer")]
    [Tooltip("Most of them in one room, per level. In level 1 not before this room")] public int[] ToughPerRoom = { 1, 2, 2, 3 };
    public int ToughFrom = 3;
    [Tooltip("Peel on a head, per level. Each one takes a cut")] public int[] Peels = { 1, 1, 2, 2 };
    public int LockBolts = 3;
    [Tooltip("A minimized advert opens again after so many seconds, with this share of its health")] public float MinimizeTime = 2.5f, MinimizeBack = .45f, MinimizeSure = .35f;
    [Tooltip("Seconds until the bin gives back what it swallowed")] public float BinKeeps = 4f;
    public int CoinPerEnemy = 25;
    public int CoinPerBoss = 250;
    public float RiskCoinMultiplier = 3f;
    public KindStats[] Kinds =
    {
        new KindStats { Kind = EnemyKind.Spammer, Health = 1.3f, Rest = 1.7f, Warning = .6f, Speed = 1.2f, Distance = 4f },
        new KindStats { Kind = EnemyKind.Eye, Health = 1.2f, Rest = 1.6f, Warning = .45f, Speed = 2.1f, Distance = 5f },
        new KindStats { Kind = EnemyKind.Gate, Health = 1.4f, Rest = 2.4f, Warning = .9f, Speed = 1.4f, Distance = 5.5f },
        new KindStats { Kind = EnemyKind.Miner, Health = 1.3f, Rest = 2.2f, Warning = .6f, Speed = 1.9f, Distance = 4.5f },
        new KindStats { Kind = EnemyKind.Lock, Health = 1.8f, Rest = 1.8f, Warning = .7f, Speed = .9f, Distance = 4f },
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
    // 0 in the first room of a level, 1 in the last one.
    internal float Progress => Mathf.Clamp01((RunHud.RoomsEntered - 1f) / Mathf.Max(1f, Plan.Rooms - 1f));
    // Rest between two attacks: long in the first room, short in the last.
    internal float RestNow => Mathf.Lerp(RestRamp.x, RestRamp.y, Progress);
    internal int HealthOf(float share) => Mathf.RoundToInt(LevelHealth[LevelIndex] * share * Mathf.Lerp(HealthRamp.x, HealthRamp.y, Progress));
    public KindStats Of(EnemyKind kind) => Array.Find(Kinds, k => k.Kind == kind) ?? Kinds[0];
}

public enum EnemyKind { Passive, Hunter, Thrower, Spammer, Eye, Gate, Miner, Lock, Boss, Runt }

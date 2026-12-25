using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Powers live only for this run. Each level has one unique, persistent recoverable file.
public static class RunProgress
{
    internal enum Permission { Copy, Quarantine, Shield, Fork, Drag, Clipboard, Defrag, Autosave, Track, Recycle, Zip }
    internal const string FileKey = "CursedCursor.Recovered.v1";
    private static int _recovered;
    private static int _permissions;
    // Three decisions per level. Leaving and coming back does not add more.
    private const int OffersPerLevel = 3;
    private static readonly int[] _offers = new int[ScenesManager.LevelCount];
    private static bool _restored;
    internal static readonly List<Permission> Offer = new();
    internal static int Rerolls { get; private set; }
    internal static int CardMask => _permissions;
    // Shown on the desktop after a run.
    public static int LastEarned { get; private set; }
    public static int LastLevel { get; private set; }
    internal static int LostCards { get; private set; }
    // One lost run: where, and whose fault. Memory only, never saved.
    internal struct Loss { public int Level, Head; }
    internal static readonly List<Loss> Album = new();
    internal static readonly int[] Blame = new int[8];
    // Share of the computer in percent. Four levels and eleven cards end at 96.
    internal static int VirusShare(int extraCards = 0) => Mathf.Min(96, 4 + VirusTuning.LevelIndex * 16 + (Corruption + extraCards) * 4);
    // The head that deleted the player, and how often it happened in a row.
    internal static int KillerHead { get; private set; }
    internal static int Deaths { get; private set; }
    // Losses since the game was opened. Level 1 of the first run always comes in the same order.
    internal static int SessionLosses { get; private set; }
    // Set when a later run got past the level of the last loss.
    internal static bool PushedBack => LastLevel > 0 && !LastLoss && GameDataManager.Instance && GameDataManager.Instance.GetLevel() > 1;
    private static bool _shieldReady;
    private static bool _starterConsumed;
    private static Action _continue;

    public static int Files { get; private set; }
    public static int Corruption { get; private set; }
    public static bool StartShield { get; set; }
    public static bool LastLoss { get; private set; }
    public static bool Finished => GameDataManager.Instance && GameDataManager.Instance.GetLevel() > ScenesManager.LevelCount;
    public static bool Choosing => _continue != null;
    public static bool Copy => Has(Permission.Copy);
    public static bool Quarantine => Has(Permission.Quarantine);
    public static bool Shield => Has(Permission.Shield);
    public static bool Fork => Has(Permission.Fork);
    internal static bool ShieldReady => _shieldReady;
    internal static bool Has(Permission card) => (_permissions & (1 << (int)card)) != 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        _recovered = PlayerPrefs.GetInt(FileKey, 0);
        Files = 0;
        for (int i = 0; i < ScenesManager.LevelCount; ++i)
            if ((_recovered & (1 << i)) != 0) Files++;
        StartShield = Files > 0;
        ResetRun(false);
    }

    private static void ResetRun(bool lost)
    {
        _permissions = Corruption = 0;
        Array.Clear(_offers, 0, _offers.Length);
        _restored = false;
        _shieldReady = _starterConsumed = false;
        _continue = null;
        LastLoss = lost;
        GameDataManager.ResetProgress();
    }

    public static void NewRun()
    {
        ResetRun(false);
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }

    internal static void Lose(int earned)
    {
        LastEarned = earned;
        LostCards = _permissions;
        LastLevel = VirusTuning.LevelIndex + 1;
        Deaths++;
        SessionLosses++;
        // -1 when nobody is left to blame. A wrong face would be a lie.
        KillerHead = -1;
        var killer = BaseEnemyManager.Nearest(DungeonController.Instance.CurrentRoom, CursorManager.Instance.transform.position, 40f, null);
        if (killer) KillerHead = Array.IndexOf(VirusArt.I.Heads, killer.GetComponentInChildren<EnemyVisual>().Head);
        Album.Add(new Loss { Level = LastLevel, Head = KillerHead });
        if (KillerHead >= 0 && KillerHead < Blame.Length) Blame[KillerHead]++;
        ResetRun(true);
    }

    // One second chance per run, bought on the desktop.
    internal static bool TryRestore()
    {
        if (_restored || GameDataManager.Instance.GetUpgradeLevel(UpgradeType.Restore) == 0) return false;
        _restored = true;
        PermissionPanel.Notify("run.restored");
        return true;
    }

    internal static void BeginLevel()
    {
        LastLoss = false;
        if (VirusTuning.LevelIndex > 0) Deaths = 0;
        _continue = null;
        Rerolls = GameDataManager.Instance.GetUpgradeLevel(UpgradeType.Reroll);
        _shieldReady = Shield || (Files > 0 && StartShield && !_starterConsumed);
    }

    public static void EnterRoom()
    {
        _shieldReady = Shield || (!_starterConsumed && StartShield && Files > 0);
    }

    public static bool TryShield()
    {
        if (!_shieldReady) return false;
        _shieldReady = false;
        _starterConsumed = true;
        // Said where it happened. The box above keeps the next goal.
        GameFeel.Instance.Word(CursorManager.Instance.transform.position, Localization.Get("run.blocked"));
        return true;
    }

    public static void RecoverFile()
    {
        int index = SceneManager.GetActiveScene().buildIndex - 1;
        if (index < 0 || index >= ScenesManager.LevelCount) return;
        int bit = 1 << index;
        if ((_recovered & bit) != 0)
        {
            PermissionPanel.Notify("run.known");
            return;
        }
        _recovered |= bit;
        Files++;
        PlayerPrefs.SetInt(FileKey, _recovered);
        PlayerPrefs.Save();
        PermissionPanel.Notify(Files == 1 ? "run.tool" : Files == 2 ? "run.fork" : "run.saved");
    }

    public static void OfferCards(Action onClosed)
    {
        if (Choosing) return;
        int level = VirusTuning.LevelIndex;
        if (_offers[level] >= OffersPerLevel || !Deal())
        {
            onClosed();
            return;
        }
        _offers[level]++;
        _continue = onClosed;
        GameManager.Instance.ChoosePermission(true);
        PermissionPanel.Open();
    }

    // Different cards every time. Returns false when nothing is left to offer.
    private static bool Deal()
    {
        var previous = new List<Permission>(Offer);
        var pool = new List<Permission>();
        foreach (Permission card in Enum.GetValues(typeof(Permission)))
            if (!Has(card) && (card != Permission.Fork || Files >= 2)) pool.Add(card);
        Offer.Clear();
        int size = 3 + GameDataManager.Instance.GetUpgradeLevel(UpgradeType.Admin);
        while (Offer.Count < size && pool.Count > 0)
        {
            // Cards just seen come last, so a reroll really changes the table.
            var fresh = pool.FindAll(card => !previous.Contains(card));
            var from = fresh.Count > 0 ? fresh : pool;
            var pick = from[UnityEngine.Random.Range(0, from.Count)];
            pool.Remove(pick);
            Offer.Add(pick);
        }
        return Offer.Count > 0;
    }

    internal static void Reroll()
    {
        if (!Choosing || Rerolls <= 0) return;
        Rerolls--;
        Deal();
        PermissionPanel.Close();
        PermissionPanel.Open();
    }

    internal static void Choose(Permission? card)
    {
        if (!Choosing || GameManager.Instance.CurrentState != GameState.Gameplay) return;
        if (card.HasValue)
        {
            if (Has(card.Value) || !Offer.Contains(card.Value)) return;
            _permissions |= 1 << (int)card.Value;
            Corruption++;
            if (Corruption == 1) PermissionPanel.Notify("run.firstCard");
            if (card == Permission.Shield) _shieldReady = true;
        }
        Action resume = _continue;
        _continue = null;
        PermissionPanel.Close();
        GameManager.Instance.ChoosePermission(false);
        var room = DungeonController.Instance.CurrentRoom;
        if (card.HasValue)
        {
            room.Decay.Pulse(.35f);
            Glitch.Kick(.8f, .4f);
        }
        RunHud.Say(card.HasValue ? "yes" : "no");
        resume();
    }
}

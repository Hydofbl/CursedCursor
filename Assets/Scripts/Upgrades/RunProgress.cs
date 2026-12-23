using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Powers live only for this run. Each level has one unique, persistent recoverable file.
public static class RunProgress
{
    internal enum Permission { Copy, Quarantine, Shield, Fork }
    internal const string FileKey = "CursedCursor.Recovered.v1";
    private static int _recovered;
    private static int _permissions;
    private static int _decidedLevels;
    private static int LevelBit => 1 << (SceneManager.GetActiveScene().buildIndex - 1);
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
        _permissions = _decidedLevels = Corruption = 0;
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

    internal static void Lose() => ResetRun(true);

    internal static void BeginLevel()
    {
        LastLoss = false;
        _continue = null;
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
        PermissionPanel.Notify("run.blocked");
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
        if ((_decidedLevels & LevelBit) != 0 || (Copy && Quarantine && Shield && (Fork || Files < 2)))
        {
            onClosed();
            return;
        }
        _continue = onClosed;
        GameManager.Instance.ChoosePermission(true);
        PermissionPanel.Open();
    }

    internal static void Choose(Permission? card)
    {
        if (!Choosing || GameManager.Instance.CurrentState != GameState.Gameplay) return;
        if (card.HasValue)
        {
            if (Has(card.Value) || (card == Permission.Fork && Files < 2)) return;
            _permissions |= 1 << (int)card.Value;
            Corruption++;
            if (card == Permission.Shield) _shieldReady = true;
        }
        // Declining is also a decision. Returning to the desktop cannot reroll this level.
        _decidedLevels |= LevelBit;
        Action resume = _continue;
        _continue = null;
        PermissionPanel.Close();
        GameManager.Instance.ChoosePermission(false);
        resume();
    }
}

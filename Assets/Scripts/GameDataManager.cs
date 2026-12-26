using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    private int _level = 1;
    private int _coin;
    // Coins and upgrades outlive a run. The level and the cards do not.
    private const string BankKey = "CursedCursor.Bank.v1";

    [System.Serializable]
    private class Bank
    {
        public int saveVersion = 1;
        public int coins;
        public int[] upgrades;
        // Missing in older saves, which reads as 0.
        public int deepest;
    }

    private readonly Dictionary<UpgradeType, int> _upgrades = new Dictionary<UpgradeType, int>();

    public static GameDataManager Instance;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }
    }

    private void Load()
    {
        string json = PlayerPrefs.GetString(BankKey, "");
        if (json.Length == 0) return;
        try
        {
            var bank = JsonUtility.FromJson<Bank>(json);
            _coin = Mathf.Max(0, bank.coins);
            Deepest = Mathf.Clamp(bank.deepest, 0, ScenesManager.LevelCount - 1);
            for (int i = 0; bank.upgrades != null && i < bank.upgrades.Length; i++) _upgrades[(UpgradeType)i] = bank.upgrades[i];
        }
        catch (System.ArgumentException)
        {
            Debug.LogWarning("The saved coins could not be read. Starting with an empty bank.");
        }
    }

    public void Save()
    {
        // A boss test never touches the real bank.
        if (BossTest.On) return;
        var bank = new Bank { coins = _coin, deepest = Deepest, upgrades = new int[System.Enum.GetValues(typeof(UpgradeType)).Length] };
        for (int i = 0; i < bank.upgrades.Length; i++) bank.upgrades[i] = GetUpgradeLevel((UpgradeType)i);
        PlayerPrefs.SetString(BankKey, JsonUtility.ToJson(bank));
        PlayerPrefs.Save();
    }

    private void OnApplicationQuit() => Save();

    internal int Deepest { get; private set; }

    internal void Reach(int level)
    {
        if (level <= Deepest) return;
        Deepest = level;
        Save();
    }

    public int GetLevel()
    {
        return _level;
    }

    public void SetLevel(int level)
    {
        _level = level;
    }

    public int GetCoin()
    {
        return _coin;
    }

    public void SetCoin(int coin)
    {
        _coin = coin;
    }

    public void AddCoin(int coin)
    {
        _coin += coin;
    }

    public bool TrySpendCoin(int amount)
    {
        if (_coin < amount)
        {
            return false;
        }

        _coin -= amount;
        Save();
        return true;
    }

    public int GetUpgradeLevel(UpgradeType type)
    {
        return _upgrades.TryGetValue(type, out int value) ? value : 0;
    }

    public void SaveUpgradeLevel(UpgradeType type, int level)
    {
        _upgrades[type] = level;
        Save();
    }

    public void SaveNextLevel(int level)
    {
        _level = level;
        Save();
    }
    
    public void LoadDatas()
    {
        // This object survives desktop visits. Coins, upgrades and recovered files outlive a run.
        _level = Mathf.Max(1, _level);
    }

    public static void ResetProgress()
    {
        if (!Instance) return;
        Instance.SetLevel(1);
        Instance.Save();
    }
}

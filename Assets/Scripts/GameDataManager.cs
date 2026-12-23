using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    private int _level = 1;
    private int _coin;
    // Legacy shop values are scoped to this session, never imported as permanent unlocks.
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
        }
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
        return true;
    }

    public int GetUpgradeLevel(UpgradeType type)
    {
        return _upgrades.TryGetValue(type, out int value) ? value : 0;
    }

    public void SaveUpgradeLevel(UpgradeType type, int level)
    {
        _upgrades[type] = level;
    }

    public void SaveNextLevel(int level)
    {
        _level = level;
    }
    
    public void LoadDatas()
    {
        // This object survives desktop visits. Only recovered files outlive a run.
        _level = Mathf.Max(1, _level);
    }

    public static void ResetProgress()
    {
        if (!Instance) return;
        Instance.SetLevel(1);
        Instance.SetCoin(0);
        Instance._upgrades.Clear();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    private int _level;
    private int _coin;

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
        SaveCoinAmount();
        return true;
    }

    public int GetUpgradeLevel(UpgradeType type)
    {
        return PlayerPrefs.GetInt("Upgrade" + type, 0);
    }

    public void SaveUpgradeLevel(UpgradeType type, int level)
    {
        PlayerPrefs.SetInt("Upgrade" + type, level);
    }

    public void SaveNextLevel(int level)
    {
        PlayerPrefs.SetInt("Level", level);
    }
    
    public void SaveCoinAmount()
    {
        PlayerPrefs.SetInt("Coin", _coin);
    }

    public void LoadDatas()
    {
        if(PlayerPrefs.HasKey("Level"))
        {
            _level = PlayerPrefs.GetInt("Level");
        }
        else
        {
            SetLevel(1);
        }

        if(PlayerPrefs.HasKey("Coin"))
        {
            _coin = PlayerPrefs.GetInt("Coin");
        }
        else
        {
            SetCoin(0);
        }
    }

    // The curse deletes the progress when the computer is turned off. Done at the start of the next run,
    // because a browser tab can be closed without any quit event.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey("Level");
        PlayerPrefs.DeleteKey("Coin");
        PlayerPrefs.DeleteKey("isIntroPlayed");

        foreach (UpgradeType type in System.Enum.GetValues(typeof(UpgradeType)))
        {
            PlayerPrefs.DeleteKey("Upgrade" + type);
        }
    }
}

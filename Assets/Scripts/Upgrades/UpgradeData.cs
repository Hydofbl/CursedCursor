using System;
using UnityEngine;

public enum UpgradeType
{
    Damage,
    Health,
    CoinGain,
    Reroll,
    Restore,
    Admin
}

[Serializable]
public class Upgrade
{
    public UpgradeType Type;
    [Tooltip("Key in Resources/TextTable")]
    public string TitleKey;
    [Tooltip("Added with every level. Percent for coin gain.")]
    public int AmountPerLevel;
    [Tooltip("One price for each level")]
    public int[] Prices;

    public int MaxLevel => Prices.Length;
    public int CurrentLevel => GameDataManager.Instance.GetUpgradeLevel(Type);
    public int CurrentBonus => AmountPerLevel * CurrentLevel;
}

[CreateAssetMenu(fileName = "UpgradeData.asset", menuName = "Game Datas/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    public Upgrade[] Upgrades;

    public int GetBonus(UpgradeType type)
    {
        return Array.Find(Upgrades, upgrade => upgrade.Type == type)?.CurrentBonus ?? 0;
    }
}

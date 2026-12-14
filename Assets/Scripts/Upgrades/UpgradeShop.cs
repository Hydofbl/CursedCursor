using TMPro;
using UnityEngine;

// Content of the Upgrade.exe window
public class UpgradeShop : MonoBehaviour
{
    [SerializeField] private UpgradeData upgradeData;
    [SerializeField] private CursorData cursorData;
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private UpgradeShopRow[] rows;
    [SerializeField] private AudioClip buySound;

    // Start runs after the saved coins are loaded, OnEnable might not
    private void Start()
    {
        for (int i = 0; i < rows.Length; i++)
        {
            Upgrade upgrade = upgradeData.Upgrades[i];
            rows[i].BuyButton.onClick.AddListener(() => Buy(upgrade));
        }

        Localization.LanguageChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        Localization.LanguageChanged -= Refresh;
    }

    private void Buy(Upgrade upgrade)
    {
        if (!IsUseful(upgrade) || !GameDataManager.Instance.TrySpendCoin(upgrade.Prices[upgrade.CurrentLevel]))
        {
            return;
        }

        GameDataManager.Instance.SaveUpgradeLevel(upgrade.Type, upgrade.CurrentLevel + 1);
        AudioManager.instance.PlaySound(buySound);
        Refresh();
    }

    private void Refresh()
    {
        int coin = GameDataManager.Instance.GetCoin();
        coinText.text = coin.ToString();

        for (int i = 0; i < rows.Length; i++)
        {
            Upgrade upgrade = upgradeData.Upgrades[i];
            rows[i].Show(upgrade, GetBaseValue(upgrade.Type), IsUseful(upgrade), coin);
        }
    }

    private int GetBaseValue(UpgradeType type)
    {
        switch (type)
        {
            case UpgradeType.Damage:
                return cursorData.Damage;
            case UpgradeType.Health:
                return cursorData.Health;
            default:
                return 100;
        }
    }

    // Coins collected in the last level can not be spent
    private static bool IsUseful(Upgrade upgrade)
    {
        bool isLastLevel = GameDataManager.Instance.GetLevel() >= ScenesManager.LevelCount;
        return upgrade.CurrentLevel < upgrade.MaxLevel && !(upgrade.Type == UpgradeType.CoinGain && isLastLevel);
    }
}

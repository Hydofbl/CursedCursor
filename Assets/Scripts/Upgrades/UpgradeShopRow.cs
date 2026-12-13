using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeShopRow : MonoBehaviour
{
    public Button BuyButton;

    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text valueText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private Image[] levelBoxes;
    [SerializeField] private Color ownedColor;
    [SerializeField] private Color emptyColor;

    public void Show(Upgrade upgrade, int baseValue, bool isUseful, int coin)
    {
        int level = upgrade.CurrentLevel;
        bool isMaxLevel = level >= upgrade.MaxLevel;
        int value = baseValue + upgrade.CurrentBonus;

        titleText.text = Localization.Get(upgrade.TitleKey);
        valueText.text = isUseful ? $"{GetValueText(upgrade, value)} > {GetValueText(upgrade, value + upgrade.AmountPerLevel)}" : GetValueText(upgrade, value);

        if (isMaxLevel)
        {
            priceText.text = Localization.Get("shop.max_level");
        }
        else
        {
            priceText.text = isUseful ? Localization.Format("shop.price", upgrade.Prices[level]) : Localization.Get("shop.too_late");
        }

        BuyButton.interactable = isUseful && coin >= upgrade.Prices[level];

        for (int i = 0; i < levelBoxes.Length; i++)
        {
            levelBoxes[i].color = i < level ? ownedColor : emptyColor;
        }
    }

    private static string GetValueText(Upgrade upgrade, int value)
    {
        return upgrade.Type == UpgradeType.CoinGain ? Localization.Format("shop.percent", value) : value.ToString();
    }
}

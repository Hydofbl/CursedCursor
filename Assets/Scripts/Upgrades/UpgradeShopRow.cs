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
        string unit = upgrade.Type == UpgradeType.CoinGain ? "%" : "";
        int value = baseValue + upgrade.CurrentBonus;

        titleText.text = upgrade.Title;
        valueText.text = isUseful ? $"{unit}{value} > {unit}{value + upgrade.AmountPerLevel}" : $"{unit}{value}";

        // Texts move to the localization table together with the rest of the desktop
        priceText.text = isMaxLevel ? "Tamam" : isUseful ? $"{upgrade.Prices[level]} coin" : "Artık çok geç";
        BuyButton.interactable = isUseful && coin >= upgrade.Prices[level];

        for (int i = 0; i < levelBoxes.Length; i++)
        {
            levelBoxes[i].color = i < level ? ownedColor : emptyColor;
        }
    }
}

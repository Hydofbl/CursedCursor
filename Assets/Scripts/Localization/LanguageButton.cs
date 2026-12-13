using TMPro;
using UnityEngine;

// TR / EN box on the taskbar
public class LanguageButton : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private void OnEnable()
    {
        Localization.LanguageChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        Localization.LanguageChanged -= Refresh;
    }

    public void SwitchLanguage()
    {
        Localization.Language = Localization.Language == Language.Turkish ? Language.English : Language.Turkish;
    }

    private void Refresh()
    {
        label.text = Localization.Language == Language.Turkish ? "TR" : "EN";
    }
}

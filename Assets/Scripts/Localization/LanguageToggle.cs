using UnityEngine;
using UnityEngine.UI;

// One language option of the settings window
[RequireComponent(typeof(Toggle))]
public class LanguageToggle : MonoBehaviour
{
    [SerializeField] private Language language;

    private Toggle _toggle;

    private void Awake()
    {
        _toggle = GetComponent<Toggle>();
        _toggle.onValueChanged.AddListener(OnValueChanged);
    }

    private void OnEnable()
    {
        Localization.LanguageChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        Localization.LanguageChanged -= Refresh;
    }

    private void OnValueChanged(bool isOn)
    {
        if (isOn && Localization.Language != language)
        {
            Localization.Language = language;
        }

        Refresh();
    }

    private void Refresh()
    {
        _toggle.SetIsOnWithoutNotify(Localization.Language == language);
    }
}

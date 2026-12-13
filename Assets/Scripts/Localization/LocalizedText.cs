using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [Tooltip("Key in Resources/TextTable")]
    [SerializeField] private string key;

    private void OnEnable()
    {
        Localization.LanguageChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        Localization.LanguageChanged -= Refresh;
    }

    private void Refresh()
    {
        GetComponent<TMP_Text>().text = Localization.Get(key);
    }
}

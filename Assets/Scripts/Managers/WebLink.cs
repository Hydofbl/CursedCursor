using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Opens a <link="address"> of its text when it is clicked. Only https addresses.
[RequireComponent(typeof(TMP_Text))]
public sealed class WebLink : MonoBehaviour, IPointerClickHandler
{
    private TMP_Text _text;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
        _text.raycastTarget = true;
    }

    public void OnPointerClick(PointerEventData data)
    {
        int found = TMP_TextUtilities.FindIntersectingLink(_text, data.position, data.pressEventCamera);
        if (found < 0) return;
        string address = _text.textInfo.linkInfo[found].GetLinkID();
        if (address.StartsWith("https://", System.StringComparison.Ordinal)) Application.OpenURL(address);
    }
}

using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class ScreenShakeToggle : MonoBehaviour
{
    private Toggle _toggle;

    private void Awake()
    {
        _toggle = GetComponent<Toggle>();
        _toggle.onValueChanged.AddListener(isOn => GameFeel.IsScreenShakeOn = isOn);
    }

    private void OnEnable()
    {
        _toggle.SetIsOnWithoutNotify(GameFeel.IsScreenShakeOn);
    }
}

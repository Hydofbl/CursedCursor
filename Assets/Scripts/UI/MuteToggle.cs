using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class MuteToggle : MonoBehaviour
{
    private Toggle _toggle;

    private void Awake()
    {
        _toggle = GetComponent<Toggle>();
        _toggle.onValueChanged.AddListener(isOn => AudioManager.IsMuted = isOn);
    }

    private void OnEnable()
    {
        _toggle.SetIsOnWithoutNotify(AudioManager.IsMuted);
    }
}

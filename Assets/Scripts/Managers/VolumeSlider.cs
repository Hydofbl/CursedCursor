using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    private Slider _slider;

    private void Awake()
    {
        _slider = GetComponent<Slider>();
        _slider.onValueChanged.AddListener(volume => AudioManager.Volume = volume);
    }

    private void OnEnable()
    {
        _slider.SetValueWithoutNotify(AudioManager.Volume);
    }
}

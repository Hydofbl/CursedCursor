using UnityEngine;

// Sounds of the desktop and the volume of the whole game
public class AudioManager : MonoBehaviour
{
    private const string VolumeKey = "Volume";
    private const string MuteKey = "Mute";
    private const float DefaultVolume = 0.3f;

    public static AudioManager instance;

    [SerializeField] private AudioSource effectsSource;

    public static float Volume
    {
        get => PlayerPrefs.GetFloat(VolumeKey, DefaultVolume);
        set
        {
            PlayerPrefs.SetFloat(VolumeKey, value);
            ApplyVolume();
        }
    }

    public static bool IsMuted
    {
        get => PlayerPrefs.GetInt(MuteKey, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(MuteKey, value ? 1 : 0);
            ApplyVolume();
        }
    }

    public static void ApplyVolume()
    {
        AudioListener.volume = IsMuted ? 0f : Volume;
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        ApplyVolume();
    }

    public void PlaySound(AudioClip clip)
    {
        effectsSource.PlayOneShot(clip);
    }
}

using UnityEngine;

public enum Sound { Tick, Pop, Cut, Bought, Swoosh, Door, Thud, Death }

// Small sounds of the interface and of moving things, on every screen. Clips come from SoundBank.
public sealed class Sfx : MonoBehaviour
{
    private static Sfx _instance;
    private static SoundBank _bank;
    private readonly AudioSource[] _voices = new AudioSource[8];
    private readonly float[] _lastAt = new float[8], _decorAt = new float[3];
    private int _decor;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() { _instance = null; _bank = null; }

    // decor: nice to have. At most three in a quarter second, and never the same twice at once.
    public static void Play(Sound sound, float volume, float pitch = 1f, float delay = 0f, bool decor = false)
    {
        _bank = _bank ? _bank : Resources.Load<SoundBank>("SoundBank");
        var clip = _bank ? _bank.Clip(sound) : null;
        if (!clip) return;
        if (!_instance)
        {
            _instance = new GameObject("Sfx").AddComponent<Sfx>();
            DontDestroyOnLoad(_instance.gameObject);
            for (int i = 0; i < _instance._voices.Length; i++)
            {
                _instance._voices[i] = _instance.gameObject.AddComponent<AudioSource>();
                _instance._voices[i].playOnAwake = false;
                _instance._lastAt[i] = -9f;
            }
        }
        _instance.Begin(sound, clip, volume, pitch, delay, decor);
    }

    private void Begin(Sound sound, AudioClip clip, float volume, float pitch, float delay, bool decor)
    {
        float now = Time.unscaledTime;
        if (now - _lastAt[(int)sound] < .05f && delay <= 0f) return;
        if (decor)
        {
            if (now - _decorAt[_decor] < .25f && _decorAt[_decor] > 0f) return;
            _decorAt[_decor] = now;
            _decor = (_decor + 1) % _decorAt.Length;
        }
        foreach (var voice in _voices)
        {
            if (voice.isPlaying) continue;
            _lastAt[(int)sound] = now;
            voice.clip = clip;
            voice.pitch = Mathf.Clamp(pitch * Random.Range(.97f, 1.03f), .5f, 3f);
            voice.volume = volume;
            if (delay > 0f) voice.PlayDelayed(delay); else voice.Play();
            return;
        }
    }
}

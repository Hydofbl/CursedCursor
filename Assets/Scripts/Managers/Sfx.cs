using UnityEngine;

public enum Sound { Tick, Pop, Cut, Bought, Swoosh, Door, Thud, Death, Message, Curse, Hurt }

// Small sounds of the interface and of moving things, on every screen. Clips come from SoundBank.
public sealed class Sfx : MonoBehaviour
{
    private static Sfx _instance;
    private static SoundBank _bank;
    private readonly AudioSource[] _voices = new AudioSource[8];
    private readonly float[] _stopAt = new float[8], _decorAt = new float[3];
    private readonly float[] _lastAt = new float[System.Enum.GetValues(typeof(Sound)).Length];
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
            }
            for (int i = 0; i < _instance._lastAt.Length; i++) _instance._lastAt[i] = -9f;
        }
        _instance.Begin(sound, clip, volume, pitch, delay, decor);
    }

    // Every caller speaks in the loudness of the first clips. These three recordings are quieter, deeper or longer.
    private static float Gain(Sound sound) => sound == Sound.Tick ? 2f : 1f;
    private static float Tone(Sound sound) => sound == Sound.Thud ? 1.5f : 1f;
    // Silence at the head of the clip, and where to stop. Zero plays it all.
    private static float Skip(Sound sound) => sound == Sound.Message ? .13f : 0f;
    private static float Length(Sound sound) => sound == Sound.Curse ? 1.2f : 0f;

    private void Update()
    {
        // Lets go softly, so a clip that is cut short does not click.
        for (int i = 0; i < _voices.Length; i++)
        {
            if (_stopAt[i] <= 0f || Time.unscaledTime < _stopAt[i]) continue;
            _voices[i].volume -= Time.unscaledDeltaTime * 4f;
            if (_voices[i].volume > 0f) continue;
            _voices[i].Stop();
            _stopAt[i] = 0f;
        }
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
        for (int i = 0; i < _voices.Length; i++)
        {
            var voice = _voices[i];
            if (voice.isPlaying) continue;
            _lastAt[(int)sound] = now;
            voice.clip = clip;
            voice.pitch = Mathf.Clamp(pitch * Tone(sound) * Random.Range(.97f, 1.03f), .5f, 3f);
            voice.volume = Mathf.Clamp01(volume * Gain(sound));
            voice.time = Mathf.Min(Skip(sound), clip.length * .5f);
            _stopAt[i] = Length(sound) > 0f ? now + delay + Length(sound) : 0f;
            if (delay > 0f) voice.PlayDelayed(delay); else voice.Play();
            return;
        }
    }
}

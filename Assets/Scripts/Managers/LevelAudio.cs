using System.Collections;
using UnityEngine;

// Music and sounds of a level. Every level scene sets its own music, which is more corrupted each time.
public class LevelAudio : MonoBehaviour
{
    [SerializeField] private AudioSource effectsSource;
    [SerializeField] private AudioSource musicSource;

    [Header("Music")]
    [SerializeField] [Range(0f, 1f)] private float musicVolume = 0.36f;
    [SerializeField] [Range(0f, 1f)] private float pausedMusicVolume = 0.12f;
    [Tooltip("Volume change per second")]
    [SerializeField] private float musicFadeSpeed = 1f;

    [Header("Fight")]
    [SerializeField] private AudioClip[] cursorAttacks;
    [SerializeField] private AudioClip enemyDeath;
    [SerializeField] private AudioClip cursorHit;
    [SerializeField] private AudioClip enemyDash;
    [SerializeField] private AudioClip projectileThrow;
    [SerializeField] private AudioClip doorOpen;
    [Tooltip("Seconds between the death of the last enemy in a room and the door sound")]
    [SerializeField] private float doorOpenDelay = 0.2f;

    [Header("Windows")]
    [SerializeField] private AudioClip levelEnd;
    [SerializeField] private AudioClip gameOver;

    public static LevelAudio Instance;

    private int _lastAttack;
    // Position in the music, or 0 while it does not play
    internal float MusicTime => musicSource && musicSource.isPlaying ? musicSource.time : 0f;

    private void Awake()
    {
        Instance = this;
        musicSource.volume = 0f;

        // The main menu did not set it when a level is played directly in the editor
        AudioManager.ApplyVolume();
    }

    private void Update()
    {
        bool ducked = Time.unscaledTime < _duckUntil;
        float goal = ducked ? Mathf.Min(_duck, GetMusicVolume()) : GetMusicVolume();
        musicSource.volume = Mathf.MoveTowards(musicSource.volume, goal, (ducked ? 8f : musicFadeSpeed) * Time.unscaledDeltaTime);
    }

    private float _duck, _duckUntil;

    internal void Duck(float volume, float seconds)
    {
        // A short one never ends a longer one.
        bool ducked = Time.unscaledTime < _duckUntil;
        _duck = ducked ? Mathf.Min(_duck, volume) : volume;
        _duckUntil = Mathf.Max(ducked ? _duckUntil : 0f, Time.unscaledTime + seconds);
    }

    // The music makes room for the result and game over sounds
    private float GetMusicVolume()
    {
        if (RunProgress.Choosing) return pausedMusicVolume;
        switch (GameManager.Instance.CurrentState)
        {
            case GameState.Gameplay:
                return musicVolume;
            case GameState.Paused:
                return pausedMusicVolume;
            default:
                return 0f;
        }
    }

    private readonly AudioSource[] _voices = new AudioSource[8];
    private int _voice, _streak, _deaths;
    private float _lastCut, _deathWindow, _lastThrow;

    private void Varied(AudioClip clip, float volume, float pitch)
    {
        _voice = (_voice + 1) % _voices.Length;
        var source = _voices[_voice];
        if (!source)
        {
            source = _voices[_voice] = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
        }
        source.pitch = pitch * Random.Range(.94f, 1.06f);
        source.volume = effectsSource.volume;
        source.PlayOneShot(clip, volume);
    }

    // Never plays the same recording twice in a row
    public void PlayCursorAttack()
    {
        _lastAttack = (_lastAttack + Random.Range(1, cursorAttacks.Length)) % cursorAttacks.Length;
        // Quick cuts climb in pitch, so a good streak is audible.
        _streak = Time.unscaledTime - _lastCut < .9f ? Mathf.Min(_streak + 1, 5) : 0;
        _lastCut = Time.unscaledTime;
        Varied(cursorAttacks[_lastAttack], 1f, 1f + _streak * .04f);
    }

    // Reuse the swipe without changing the main attack sequence or other effects' volume.
    public void PlayCopyAttack()
    {
        effectsSource.PlayOneShot(cursorAttacks[_lastAttack], .3f);
    }

    public void PlayEnemyDeath()
    {
        if (Time.unscaledTime - _deathWindow > .08f)
        {
            _deathWindow = Time.unscaledTime;
            _deaths = 0;
        }
        if (_deaths++ < 3) Varied(enemyDeath, 1f, 1f);
    }

    public void PlayCursorHit()
    {
        effectsSource.PlayOneShot(cursorHit);
    }

    public void PlayEnemyDash()
    {
        Varied(enemyDash, 1f, 1f);
    }

    public void PlayProjectileThrow()
    {
        if (Time.unscaledTime - _lastThrow < .07f) return;
        _lastThrow = Time.unscaledTime;
        Varied(projectileThrow, .8f, 1f);
    }

    public void PlayDoorOpen()
    {
        StartCoroutine(PlayDelayed(doorOpen, doorOpenDelay));
    }

    public void PlayResult(bool isLevelEnd)
    {
        effectsSource.PlayOneShot(isLevelEnd ? levelEnd : gameOver);
    }

    private IEnumerator PlayDelayed(AudioClip clip, float delay)
    {
        yield return new WaitForSeconds(delay);
        effectsSource.PlayOneShot(clip);
    }
}

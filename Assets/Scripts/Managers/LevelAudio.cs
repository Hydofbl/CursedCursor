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

    private void Awake()
    {
        Instance = this;
        musicSource.volume = 0f;

        // The main menu did not set it when a level is played directly in the editor
        AudioManager.ApplyVolume();
    }

    private void Update()
    {
        musicSource.volume = Mathf.MoveTowards(musicSource.volume, GetMusicVolume(), musicFadeSpeed * Time.unscaledDeltaTime);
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

    // Never plays the same recording twice in a row
    public void PlayCursorAttack()
    {
        _lastAttack = (_lastAttack + Random.Range(1, cursorAttacks.Length)) % cursorAttacks.Length;
        effectsSource.PlayOneShot(cursorAttacks[_lastAttack]);
    }

    // Reuse the swipe without changing the main attack sequence or other effects' volume.
    public void PlayCopyAttack()
    {
        effectsSource.PlayOneShot(cursorAttacks[_lastAttack], .3f);
    }

    public void PlayEnemyDeath()
    {
        effectsSource.PlayOneShot(enemyDeath);
    }

    public void PlayCursorHit()
    {
        effectsSource.PlayOneShot(cursorHit);
    }

    public void PlayEnemyDash()
    {
        effectsSource.PlayOneShot(enemyDash);
    }

    public void PlayProjectileThrow()
    {
        effectsSource.PlayOneShot(projectileThrow);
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
        yield return new WaitForSecondsRealtime(delay);
        effectsSource.PlayOneShot(clip);
    }
}

using System.Collections;
using UnityEngine;

// Hit stop, screen shake and effects of the fight. All amounts are set on the GameFeel prefab.
// Runs after Cinemachine, so the shake is added to the final camera position.
[DefaultExecutionOrder(1000)]
public class GameFeel : MonoBehaviour
{
    [System.Serializable]
    private struct Impact
    {
        public float HitStop;
        public float ShakeAmount;
        public float ShakeTime;
    }

    private const string ScreenShakeKey = "ScreenShake";
    private const float ShakeSpeed = 28f;

    [Header("Effects")]
    [SerializeField] private SpriteEffect slashPrefab;
    [SerializeField] private SpriteEffect puffPrefab;
    [Tooltip("Direction of the slash sprite in degrees")]
    [SerializeField] private float slashAngle = 135f;
    [Tooltip("Seconds to leave the slash visible before enemy death smoke appears")]
    [SerializeField, Min(0f)] private float enemyPuffDelay = 0.04f;

    [Header("Impacts, from small to big")]
    [SerializeField] private Impact enemyDeath;
    [SerializeField] private Impact cursorHit;
    [SerializeField] private Impact lastEnemyDeath;
    [SerializeField] private Impact cursorDeath;

    public static GameFeel Instance;

    public static bool IsScreenShakeOn
    {
        get => PlayerPrefs.GetInt(ScreenShakeKey, 1) == 1;
        set => PlayerPrefs.SetInt(ScreenShakeKey, value ? 1 : 0);
    }

    // The cursor removes this from its position, so a shake never moves it into an enemy
    public Vector2 ShakeOffset { get; private set; }

    private Camera _camera;
    private int _viewWidth, _viewHeight;
    private Coroutine _hitStop;
    private float _shakeAmount;
    private float _shakeTime;
    private float _shakeTimer;

    private void Awake()
    {
        Instance = this;
        _camera = Camera.main;
        FitRoom();
    }

    private void FitRoom()
    {
        if (Screen.width == _viewWidth && Screen.height == _viewHeight) return;
        _viewWidth = Screen.width;
        _viewHeight = Screen.height;
        if (_viewWidth == 0 || _viewHeight == 0) return;

        // Keep side doors reachable on narrow displays and adjacent rooms off widescreens.
        const float roomAspect = 16f / 9f;
        float ratio = (float)_viewWidth / _viewHeight / roomAspect;
        float width = Mathf.Min(1f, 1f / ratio);
        float height = Mathf.Min(1f, ratio);
        _camera.rect = new Rect((1f - width) * .5f, (1f - height) * .5f, width, height);
    }

    public void PlayEnemyHit(Vector2 position, Vector2 direction)
    {
        Slash(position, direction);
        LevelAudio.Instance.PlayCursorAttack();
    }

    public void PlayCopyHit(Vector2 position, Vector2 direction)
    {
        Slash(position, direction).AsEcho();
        LevelAudio.Instance.PlayCopyAttack();
    }

    private SpriteEffect Slash(Vector2 position, Vector2 direction)
    {
        float angle = Vector2.SignedAngle(Vector2.right, direction) - slashAngle;
        return Instantiate(slashPrefab, position, Quaternion.Euler(0f, 0f, angle));
    }

    public void PlayEnemyDeath(Vector2 position, bool isLast)
    {
        Instantiate(puffPrefab, position, Quaternion.identity).Delay(enemyPuffDelay);
        Play(isLast ? lastEnemyDeath : enemyDeath);
        LevelAudio.Instance.PlayEnemyDeath();
    }

    public void PlayCursorHit()
    {
        Play(cursorHit);
        LevelAudio.Instance.PlayCursorHit();
    }

    public void PlayCursorDeath(Vector2 position)
    {
        Instantiate(puffPrefab, position, Quaternion.identity);
        Play(cursorDeath);
        LevelAudio.Instance.PlayCursorHit();
    }

    private void Play(Impact impact)
    {
        // A small impact does not cut a bigger one
        if (impact.ShakeAmount >= CurrentShake())
        {
            _shakeAmount = impact.ShakeAmount;
            _shakeTime = impact.ShakeTime;
            _shakeTimer = 0f;
        }

        if (impact.HitStop > 0f)
        {
            if (_hitStop != null)
            {
                StopCoroutine(_hitStop);
            }

            _hitStop = StartCoroutine(HitStop(impact.HitStop));
        }
    }

    private IEnumerator HitStop(float time)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(time);

        // Paused and finished games stay frozen
        if (!GameManager.Instance.IsFrozen)
        {
            Time.timeScale = 1f;
        }

        _hitStop = null;
    }

    private float CurrentShake()
    {
        if (_shakeTimer >= _shakeTime)
        {
            return 0f;
        }

        float left = 1f - _shakeTimer / _shakeTime;
        return _shakeAmount * left * left;
    }

    private void LateUpdate()
    {
        FitRoom();
        float amount = IsScreenShakeOn ? CurrentShake() : 0f;
        _shakeTimer += Time.unscaledDeltaTime;

        float time = Time.unscaledTime * ShakeSpeed;
        ShakeOffset = new Vector2(Mathf.PerlinNoise(time, 0f) - 0.5f, Mathf.PerlinNoise(0f, time) - 0.5f) * (2f * amount);
        _camera.transform.position += (Vector3)ShakeOffset;
    }
}

using UnityEngine;

// Plays its frames once, then disappears. Runs during hit stop and on the game over screen too.
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteEffect : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float duration = 0.3f;
    [Tooltip("Scale multiplier at the start and at the end")]
    [SerializeField] private Vector2 scaleRange = Vector2.one;
    [Tooltip("Part of the duration after which the effect starts to fade")]
    [SerializeField] [Range(0f, 1f)] private float fadeStart = 0.5f;

    private SpriteRenderer _spriteRenderer;
    private Vector3 _scale;
    private double _startTime;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _scale = transform.localScale;
        _startTime = Time.unscaledTimeAsDouble;
        Show(0f);
    }

    internal void Delay(float seconds)
    {
        if (seconds <= 0f) return;
        _startTime += seconds;
        _spriteRenderer.enabled = false;
    }

    internal void AsEcho()
    {
        duration = .11f;
        _scale *= .76f;
        _spriteRenderer.color = new Color32(96, 245, 255, 255);
        Show(0f);
    }

    private void Update()
    {
        float elapsed = (float)(Time.unscaledTimeAsDouble - _startTime);
        if (elapsed < 0f) return;

        if (elapsed >= duration)
        {
            Destroy(gameObject);
            return;
        }

        if (!_spriteRenderer.enabled) _spriteRenderer.enabled = true;
        Show(elapsed / duration);
    }

    private void Show(float progress)
    {
        // Fast at the start, slow at the end
        float eased = 1f - (1f - progress) * (1f - progress);

        _spriteRenderer.sprite = frames[Mathf.Min((int)(progress * frames.Length), frames.Length - 1)];
        transform.localScale = _scale * Mathf.Lerp(scaleRange.x, scaleRange.y, eased);

        Color color = _spriteRenderer.color;
        color.a = 1f - Mathf.InverseLerp(fadeStart, 1f, progress);
        _spriteRenderer.color = color;
    }
}

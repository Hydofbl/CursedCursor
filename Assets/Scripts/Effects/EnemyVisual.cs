using UnityEngine;

// The sprite of an enemy. Separate from the collider, so squashing it never changes the hitbox.
[RequireComponent(typeof(SpriteRenderer))]
public class EnemyVisual : MonoBehaviour
{
    [Header("Hit")]
    [SerializeField] private Material flashMaterial;
    [SerializeField] private float flashTime = 0.07f;
    [SerializeField] private float squashTime = 0.2f;
    [SerializeField] private float squashAmount = 0.3f;
    [Tooltip("Seconds after contact and displacement in world units along the swipe")]
    [SerializeField] private AnimationCurve hitRecoil = new AnimationCurve(
        new Keyframe(0f, 0f), new Keyframe(0.03f, 0.1f),
        new Keyframe(0.09f, -0.02f), new Keyframe(0.16f, 0f));

    [Header("Attack Warning")]
    [SerializeField] private float warningSquash = 0.18f;
    [SerializeField] private float warningShake = 0.05f;

    [Header("Spawn")]
    [SerializeField] private float spawnTime = 0.2f;

    [HideInInspector] public Color Tint = Color.white;
    // 0 = calm, 1 = about to attack
    [HideInInspector] public float Warning;

    private SpriteRenderer _spriteRenderer;
    private Material _material;
    private Vector3 _scale;
    private Vector3 _position;
    private float _spawnTimer;
    private float _hitTimer = float.MaxValue;
    private Vector3 _localSwipe;
    private float _recoilDuration;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _material = _spriteRenderer.sharedMaterial;
        _scale = transform.localScale;
        _position = transform.localPosition;
    }

    private void Start()
    {
        Show();
    }

    public void PlayHit()
    {
        PlayHit(Vector2.zero);
    }

    internal void PlayHit(Vector2 direction)
    {
        // The visual's parent can be scaled. Keep the travel distance consistent across enemies.
        _localSwipe = transform.parent ? transform.parent.InverseTransformVector(direction.normalized) : (Vector3)direction.normalized;
        _recoilDuration = hitRecoil.length > 0 ? hitRecoil[hitRecoil.length - 1].time : 0f;
        _hitTimer = 0f;
        Show();
    }

    private void LateUpdate()
    {
        _spawnTimer += Time.deltaTime;

        // The flash is also visible during hit stop
        if (_hitTimer < Mathf.Max(squashTime, Mathf.Max(flashTime, _recoilDuration)))
        {
            _hitTimer += Time.unscaledDeltaTime;
        }

        Show();
    }

    private void Show()
    {
        bool isFlashing = _hitTimer < flashTime;
        _spriteRenderer.sharedMaterial = isFlashing ? flashMaterial : _material;
        _spriteRenderer.color = isFlashing ? Color.white : Tint;

        float squash = Warning * warningSquash;

        if (_hitTimer < squashTime)
        {
            float left = 1f - _hitTimer / squashTime;
            squash += squashAmount * left * left * Mathf.Cos(_hitTimer / squashTime * Mathf.PI * 3f);
        }

        float spawn = Mathf.Clamp01(_spawnTimer / spawnTime);
        // Grows slightly over its size, then settles
        float size = spawn + Mathf.Sin(spawn * Mathf.PI) * 0.25f;

        // Wider and shorter with the same volume
        transform.localScale = new Vector3(_scale.x * size * (1f + squash), _scale.y * size / (1f + squash), _scale.z);

        float shake = Mathf.Sin(Time.time * 70f) * warningShake * Warning * Warning;
        float recoil = _hitTimer < _recoilDuration ? hitRecoil.Evaluate(_hitTimer) : 0f;
        transform.localPosition = _position + Vector3.right * shake + _localSwipe * recoil;
    }
}

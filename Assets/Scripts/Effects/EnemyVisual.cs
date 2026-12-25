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
    private VirusArt.Stages _head;
    internal VirusArt.Stages Head => _head ??= VirusArt.Head(_spriteRenderer.sprite);
    private float _kick = 1f, _phase, _lean, _beat;
    private Spring _lookX, _lookY;
    private Vector3 _lastRoot;
    private Transform _shade;
    private CircleCollider2D _body;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _material = _spriteRenderer.sharedMaterial;
        if (!_torn)
        {
            var shader = Resources.Load<Shader>("Torn");
            if (shader) _torn = new Material(shader) { hideFlags = HideFlags.DontSave };
        }
        if (_torn && Juice.Motion > 0f) flashMaterial = _torn;
        _scale = transform.localScale;
        _position = transform.localPosition;
        // On the beat or between two beats, never in between
        _phase = Random.Range(0, 2) * .5f;
        _lastRoot = transform.position;
        var shade = new GameObject("Shade").AddComponent<SpriteRenderer>();
        shade.sprite = VirusArt.Get("ground_shadow");
        shade.sortingLayerID = _spriteRenderer.sortingLayerID;
        shade.sortingOrder = -3;
        _shade = shade.transform;
        _shade.SetParent(transform.parent, false);
        _body = GetComponentInParent<CircleCollider2D>(true);
    }

    // Swaps the drawing. A size sets its longest side in world units.
    internal void Swap(Sprite sprite, float size = 0f)
    {
        _spriteRenderer.sprite = sprite;
        _spriteRenderer.enabled = true;
        if (_wear) _wear.Show(null, 1f);
        _head = null;
        if (size > 0f) _scale = Vector3.one * (size / Mathf.Max(sprite.bounds.size.x, sprite.bounds.size.y) / transform.parent.lossyScale.x);
        _kick = 0f;
    }

    // A head puts on its object, or a boss shows its parts.
    internal EnemyWear Dress(string set)
    {
        if (!_wear)
        {
            _wear = EnemyWear.Attach(_spriteRenderer);
            _shade.GetComponent<SpriteRenderer>().sortingOrder = -30;
        }
        bool head = EnemyWear.HeadOf(set, out int index, out float size);
        if (head) { _head = VirusArt.I.Heads[index]; ShowHealth(1f); }
        else { _head = null; _spriteRenderer.sprite = VirusArt.Actor(set); }
        // The heads are drawn on a canvas two units wide. The parts of a boss replace its whole picture.
        float scale = head ? size * 2f / _spriteRenderer.sprite.bounds.size.x : 1f;
        _spriteRenderer.enabled = head;
        _scale = Vector3.one * (scale / transform.parent.lossyScale.x);
        _wear.Show(set, scale);
        _kick = 0f;
        return _wear;
    }

    private EnemyWear _wear;
    private SpriteRenderer _rim;
    private Sprite _rimmed;

    // A white line behind the head on the dark floors, like the one around the objects.
    private void Rim()
    {
        if (VirusTuning.LevelIndex == 0) return;
        if (_rimmed != _spriteRenderer.sprite)
        {
            _rimmed = _spriteRenderer.sprite;
            var line = _rimmed ? VirusArt.Get(_rimmed.name + "_rim") : null;
            if (!_rim)
            {
                if (!line) return;
                _rim = new GameObject("Rim").AddComponent<SpriteRenderer>();
                _rim.transform.SetParent(transform, false);
                _rim.sortingLayerID = _spriteRenderer.sortingLayerID;
            }
            _rim.sprite = line;
            if (line) _rim.transform.localScale = Vector3.one * (_rimmed.bounds.size.x / line.bounds.size.x);
        }
        if (!_rim) return;
        _rim.enabled = _rim.sprite && _spriteRenderer.enabled;
        // With an object on, it lies behind that as well.
        _rim.sortingOrder = _spriteRenderer.sortingOrder - (_wear ? 10 : 1);
        _rim.color = new Color(1f, 1f, 1f, _spriteRenderer.color.a);
    }

    private bool _white;
    private float _whiteAt;
    private static Material _torn;

    private Spring _face;
    // A boss weighs more: no hops, slow sway, small kicks.
    internal bool Heavy;
    // How much of it already stands, from the ground up. 1 = all.
    internal void Build(float share) { if (_wear) _wear.Build(share); }
    // Full size from the first picture.
    internal void Stand()
    {
        _spawnTimer = spawnTime;
        // At once, or one frame would be empty.
        Show();
    }
    internal void Calm(float seconds) => _whiteAt = Time.unscaledTime + seconds;
    // The picture draws back or reaches forward before a dash. Units. The body stays where it is.
    internal Vector2 Reach;
    // Longer along a dash: 1 = at full speed. Along the height of the picture when it is turned to its way.
    internal Vector2 Dash;
    private Spring _reachX, _reachY, _long, _mass;
    internal void Blow(float speed) => _mass.Speed += speed * Juice.Motion;

    // Turns the whole picture, for a dash. Degrees.
    internal float Face;

    // The heads lose pieces of their face as they lose health.
    internal void ShowHealth(float left)
    {
        _head ??= VirusArt.Head(_spriteRenderer.sprite);
        if (_head == null) return;
        int level = VirusTuning.LevelIndex + (left < .34f ? 2 : left < .67f ? 1 : 0);
        // The last stage of this head is only shards, which no longer read as a face under the camera.
        if (_wear && _head == VirusArt.I.Heads[3]) level = Mathf.Min(level, 1);
        _spriteRenderer.sprite = level <= 0 ? _head.Clean : level == 1 ? _head.Two : _head.Three;
    }

    // A short outward pop: firing, or a cut that bounced off.
    internal void Kick(float swing = 14f)
    {
        _kick = 0f;
        if (_wear) _wear.Kick(swing);
    }

    internal void LeaveBody(Vector2 direction)
    {
        Fx.Body(_spriteRenderer, direction);
        if (_wear && _head != null) _wear.LeaveBodies(direction);
        Fx.Shards(transform.position, new Color32(163, 73, 245, 255), 7, direction.normalized);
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
        if (_wear) _wear.Kick(direction.x >= 0f ? 16f : -16f);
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
        // A guardian under a fast hand would stay white. It flashes at most three times a second.
        if (_hitTimer < flashTime && !_white) { _white = !Heavy || Time.unscaledTime > _whiteAt; if (_white) _whiteAt = Time.unscaledTime + .34f; else _hitTimer = Mathf.Max(_hitTimer, flashTime); }
        if (_hitTimer >= flashTime) _white = false;
        bool isFlashing = _white;
        _spriteRenderer.sharedMaterial = isFlashing ? flashMaterial : _material;
        _spriteRenderer.color = isFlashing ? Color.white : Tint;
        Rim();

        float squash = Warning * warningSquash;

        if (_hitTimer < squashTime)
        {
            float left = 1f - _hitTimer / squashTime;
            squash += squashAmount * left * left * Mathf.Cos(_hitTimer / squashTime * Mathf.PI * 3f);
        }

        var feel = VirusTuning.I;
        float dt = Time.deltaTime;
        _kick = Mathf.Min(1f, _kick + dt / (Heavy ? .5f : .28f));
        squash -= Mathf.Sin(_kick * Mathf.PI * 2.5f) * (1f - _kick) * (1f - _kick) * (Heavy ? .18f : .35f) * (Juice.Motion > 0f ? 1f : .33f);
        squash += _mass.Step(0f, 3f, .35f, dt);
        float along = Dash == Vector2.zero ? 0f : Face != 0f || Mathf.Abs(Dash.y) > Mathf.Abs(Dash.x) ? -.2f : .25f;
        squash += _long.Step(along * Juice.Motion, 5f, .35f, dt);
        squash = Mathf.Clamp(squash, -.3f, .45f);

        // Walks in hops and leans into its direction. Stands still during a warning.
        Vector3 root = transform.parent.position;
        Vector3 velocity = dt > 0f ? (root - _lastRoot) / dt : Vector3.zero;
        _lastRoot = root;
        _lean = Mathf.Lerp(_lean, Mathf.Clamp(-velocity.x / 3f, -1f, 1f) * (Heavy ? feel.Lean / 3f : feel.Lean), 1f - Mathf.Exp((Heavy ? -4f : -9f) * dt));
        float walk = Heavy ? 0f : Mathf.Clamp01(velocity.magnitude / 1.2f) * (1f - Warning);
        // Hit stop still freezes the pose
        if (dt > 0f) _beat = Juice.Beat + _phase;
        float hop = Mathf.Abs(Mathf.Sin(_beat * Mathf.PI)) * walk;
        float calm = (1f - Warning) * Juice.Motion;
        Vector2 look = CursorManager.Instance
            ? Vector2.ClampMagnitude((Vector2)(CursorManager.Instance.transform.position - root) * .03f, feel.Look) * calm : Vector2.zero;
        _lookX.Step(look.x, 4f, .5f, dt);
        _lookY.Step(look.y, 4f, .5f, dt);
        float boil = (((int)(_beat * 4f) & 1) == 0 ? feel.Boil : -feel.Boil) * calm;
        // Two degrees of sway over eight beats
        if (Heavy) boil = boil * .4f + Mathf.Sin(_beat * Mathf.PI * .25f) * 2f * calm;
        squash += Mathf.Sin(_beat * Mathf.PI) * feel.Breath + (hop < .2f ? walk * .07f : 0f);

        float spawn = Mathf.Clamp01(_spawnTimer / spawnTime);
        // Grows slightly over its size, then settles
        float size = spawn + Mathf.Sin(spawn * Mathf.PI) * 0.25f;

        // Wider and shorter with the same volume
        transform.localScale = new Vector3(_scale.x * size * (1f + squash), _scale.y * size / (1f + squash), _scale.z);

        float shake = Mathf.Sin(Time.time * 70f) * warningShake * Warning * Warning;
        float recoil = _hitTimer < _recoilDuration ? hitRecoil.Evaluate(_hitTimer) : 0f;
        float parent = transform.parent.lossyScale.x;
        var reach = new Vector3(_reachX.Step(Reach.x / parent, 5f, .5f, dt), _reachY.Step(Reach.y / parent, 5f, .5f, dt));
        transform.localPosition = _position + reach + Vector3.right * shake + _localSwipe * recoil + Vector3.up * (hop * feel.HopHeight) + new Vector3(_lookX.Value, _lookY.Value + (_wear ? _wear.Slide : 0f));
        float turn = _hitTimer < squashTime ? (1f - _hitTimer / squashTime) * -10f * Mathf.Sign(_localSwipe.x) : 0f;
        transform.localRotation = Quaternion.Euler(0f, 0f, _lean + turn + (Face != 0f ? 0f : boil) + _face.Step(Face, 5f, .5f, dt));
        // The drawings have wide empty margins, so the body circle gives the size.
        _shade.localScale = Vector3.one * (_body.radius * 1.25f * size * (1f - hop * .2f));
        _shade.localPosition = new Vector3(0f, -_body.radius * 1.05f);
    }
}

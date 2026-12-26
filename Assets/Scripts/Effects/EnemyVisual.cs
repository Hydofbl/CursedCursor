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
    private AnimationCurve _recoil;
    private VirusArt.Stages _head;
    internal VirusArt.Stages Head => _head ??= VirusArt.Head(_spriteRenderer.sprite);
    private float _kick = 1f, _phase, _lean, _beat;
    private Spring _lookX, _lookY;
    private Vector3 _lastRoot;
    private Transform _shade;
    // How far the object it wears hangs below the head.
    private float _hangs;
    private CircleCollider2D _body;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _material = _spriteRenderer.sharedMaterial;
        if (!Solid) Solid = flashMaterial;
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
        _edgeOld = true;
        if (_wear) _wear.Show(null, 1f);
        _head = null;
        _fit = 1f;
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
        _hangs = set is "gate" or "enemy_gate" ? .45f : set is "lock" or "enemy_lock" ? .35f : 0f;
        bool head = EnemyWear.HeadOf(set, out int index, out float size);
        if (head) { _head = VirusArt.I.Heads[index]; ShowHealth(1f); }
        else { _head = null; _fit = 1f; _wear.Break(VirusTuning.LevelIndex, 0); _spriteRenderer.sprite = VirusArt.Actor(set); }
        // The heads are drawn on a canvas two units wide. The parts of a boss replace its whole picture.
        float scale = head ? size * 2f / _head.Clean.bounds.size.x : 1f;
        _spriteRenderer.enabled = head;
        _scale = Vector3.one * (scale / transform.parent.lossyScale.x);
        _wear.Show(set, scale * _fit);
        _edgeOld = true;
        _kick = 0f;
        return _wear;
    }

    // The heads of the last level are small and cut close. This makes them as tall as the others.
    private float _fit = 1f;

    private static float Tall(Sprite sprite)
    {
        float low = float.MaxValue, high = float.MinValue;
        foreach (var point in sprite.vertices) { low = Mathf.Min(low, point.y); high = Mathf.Max(high, point.y); }
        return Mathf.Max(.01f, high - low);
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
    // Fills a drawing with one colour.
    internal static Material Solid { get; private set; }
    // What it looks like now, and how large that picture is drawn when it stands still.
    internal Sprite Portrait => _spriteRenderer.sprite;
    internal float Size => _scale.x * _fit * transform.parent.lossyScale.x;

    // ------------------------------------------------ the edge of a boss

    // Copies in one colour behind its parts: a thin line that can stay, and a wide white one for a moment after a cut.
    // A guardian is so large that eight copies would show their corners.
    private int Round => Heavy ? 16 : 8;
    private readonly System.Collections.Generic.List<SpriteRenderer> _edge = new(), _parts = new();
    private bool _edgeOld = true;
    private int _edgeUsed;
    private Color _edgeTone, _lineTone = Color.white;
    private float _edgeWide, _lineWide;

    internal void Line(Color tone, float wide)
    {
        _lineTone = tone;
        _lineWide = wide;
    }

    // Seconds since the last wound. The white border is there at once and closes inwards. A warning, which grows outwards, stays on top.
    private float _burst = 9f, _again = 9f, _grown = 9f;
    private Spring _swell;

    private float Burst()
    {
        var t = VirusTuning.I.Fight;
        _burst += Time.unscaledDeltaTime;
        _again += Time.unscaledDeltaTime;
        if (_burst > t.BurstTime) return 0f;
        float shut = Mathf.Clamp01((_burst - t.BurstHold) / Mathf.Max(.01f, t.BurstTime - t.BurstHold));
        return (Heavy ? t.BurstBoss : t.BurstWide) * (1f - shut * shut) * (Warning > 0f ? .5f : 1f)
            // A cut while it is still open pushes it out once more. The white itself never blinks.
            * (_again < .08f ? 1f + .35f * Juice.Motion : 1f);
    }

    private void Edge(float burst)
    {
        if (!Solid) return;
        bool hit = burst > 0f;
        if (!hit && _lineWide <= 0f && _edgeWide <= 0f) return;
        if (_edgeOld) Wrap();
        float wide = Mathf.Max(burst, _lineWide);
        Color tone = hit ? Color.white : _lineTone;
        if (wide == _edgeWide && tone == _edgeTone) return;
        _edgeWide = wide;
        _edgeTone = tone;
        for (int i = 0; i < _edge.Count; i++)
        {
            var copy = _edge[i];
            copy.enabled = wide > 0f && i < _edgeUsed;
            if (!copy.enabled) continue;
            copy.color = tone;
            var part = copy.transform.parent;
            // Units, whatever size the part is drawn in. What it wears hangs on a holder that is free of its size already.
            float reach = wide / Mathf.Max(.01f, part == transform ? Size : part.localScale.x), angle = i % Round * Mathf.PI * 2f / Round;
            copy.transform.localPosition = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;
        }
    }

    // Hangs the copies on the parts of the drawing it shows now.
    private void Wrap()
    {
        _edgeOld = false;
        _edgeWide = -1f;
        _edgeUsed = 0;
        GetComponentsInChildren(false, _parts);
        foreach (var part in _parts)
        {
            // White rims have the shape of their part.
            if (!part.enabled || !part.sprite || part.sharedMaterial == Solid || part == _rim || part.name.EndsWith("_r", System.StringComparison.Ordinal)) continue;
            for (int i = 0; i < Round; i++)
            {
                if (_edgeUsed == _edge.Count) _edge.Add(new GameObject("Edge").AddComponent<SpriteRenderer>());
                var copy = _edge[_edgeUsed++];
                copy.transform.SetParent(part.transform, false);
                copy.sprite = part.sprite;
                copy.sharedMaterial = Solid;
                copy.sortingLayerID = _spriteRenderer.sortingLayerID;
                // Behind all parts, their rims and halos.
                copy.sortingOrder = _spriteRenderer.sortingOrder - (_wear ? 20 : 2);
            }
        }
    }

    private Spring _face;
    // A boss weighs more: no hops, slow sway, small kicks.
    internal bool Heavy;
    // How much of it already stands, from the ground up. 1 = all.
    internal void Build(float share)
    {
        if (_wear) _wear.Build(share);
        _edgeOld |= share >= 1f;
    }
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

    // Drawn running to the left: turned over when it runs to the right.
    internal bool Mirrored;
    private Spring _mirror;

    // Turns the whole picture, for a dash. Degrees.
    internal float Face;
    // The walk of its kind. Degrees.
    internal float Sway;
    private Spring _sway;

    // The heads lose pieces of their face as they lose health.
    internal void ShowHealth(float left)
    {
        int lost = left < .34f ? 2 : left < .67f ? 1 : 0, level = VirusTuning.LevelIndex + lost;
        _head ??= VirusArt.Head(_spriteRenderer.sprite);
        // A boss has its own broken drawings, so it only gets the grain and never the holes.
        if (_wear) _wear.Break(_head == null ? VirusTuning.LevelIndex : Mathf.Min(level, 3), _head == null ? 0 : lost);
        if (_head == null) return;
        if (VirusTuning.LevelIndex == 3 && _head.Four)
        {
            if (_spriteRenderer.sprite == _head.Four) return;
            _spriteRenderer.sprite = _head.Four;
            _fit = Tall(_head.Clean) / Tall(_head.Four);
            return;
        }
        // The last stage of this head is only shards, which no longer read as a face under the camera.
        if (_head == VirusArt.I.Heads[3]) level = Mathf.Min(level, 1);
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
        if (Heavy) GameFeel.Instance.StartCoroutine(BossActs.Cards(Portrait, _material, transform.parent.position, Size));
        else Fx.Deaths.Begin(_spriteRenderer, _material, _wear ? _wear.Set : null, _wear, direction);
    }

    private void Start()
    {
        // The hunters and throwers carry the head of level 3 in their prefab.
        if (VirusTuning.LevelIndex == 3) ShowHealth(1f);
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
        _recoil = VirusTuning.I.Fight.HitRecoil;
        _recoilDuration = _recoil.length > 0 ? _recoil[_recoil.length - 1].time : 0f;
        _hitTimer = 0f;
        var t = VirusTuning.I.Fight;
        // Never more than three times a second. The growth answers every cut.
        if (_burst >= t.BurstTime) _burst = 0f; else _again = 0f;
        _grown = 0f;
        _swell.Speed = 0f;
        _swell.Value = Mathf.Max(_swell.Value, (Heavy ? t.SwellBoss : t.Swell) * (Juice.Motion > 0f ? 1f : .3f));
        if (!_white) _edgeOld = true;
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
        // A guardian is too large to turn white: only its edge does, at most three times a second, and it is pressed.
        float flash = Heavy ? VirusTuning.I.Fight.EdgeTime : flashTime;
        if (_hitTimer < flash && !_white)
        {
            _white = !Heavy || Time.unscaledTime > _whiteAt;
            if (!_white) _hitTimer = flash;
            else
            {
                _whiteAt = Time.unscaledTime + .34f;
                if (Heavy) Blow(VirusTuning.I.Fight.EdgeSquash);
            }
        }
        if (_hitTimer >= flash) _white = false;
        Edge(Burst());
        bool isFlashing = _white && !Heavy;
        _spriteRenderer.sharedMaterial = isFlashing ? flashMaterial : _material;
        _spriteRenderer.color = isFlashing ? Color.white : Tint;
        if (_wear) _wear.White = isFlashing;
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
        // A face stays a face, however hard it was hit.
        squash = Heavy ? Mathf.Clamp(squash, -.3f, .45f) : Mathf.Clamp(squash, -.15f, .15f);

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
        float size = (spawn + Mathf.Sin(spawn * Mathf.PI) * 0.25f) * (1f + ((_grown += Time.unscaledDeltaTime) < .07f ? _swell.Value : _swell.Step(0f, 3f, .4f, Time.unscaledDeltaTime)));

        // Wider and shorter with the same volume
        float over = 1f - _mirror.Step(Mirrored ? 2f : 0f, 4f, .8f, dt);
        if (Mathf.Abs(over) < .12f) over = over < 0f ? -.12f : .12f;
        transform.localScale = new Vector3(_scale.x * over * _fit * size * (1f + squash), _scale.y * _fit * size / (1f + squash), _scale.z);

        float shake = Mathf.Sin(Time.time * 70f) * warningShake * Warning * Warning;
        float recoil = _hitTimer < _recoilDuration ? _recoil.Evaluate(_hitTimer) * (Heavy ? VirusTuning.I.Fight.HeavyRecoil : 1f) * Juice.Motion : 0f;
        float parent = transform.parent.lossyScale.x;
        var reach = new Vector3(_reachX.Step(Reach.x / parent, 5f, .5f, dt), _reachY.Step(Reach.y / parent, 5f, .5f, dt));
        transform.localPosition = _position + reach + Vector3.right * shake + _localSwipe * recoil + Vector3.up * (hop * feel.HopHeight) + new Vector3(_lookX.Value, _lookY.Value + (_wear ? _wear.Slide : 0f));
        float turn = _hitTimer < squashTime ? (1f - _hitTimer / squashTime) * -10f * Mathf.Sign(_localSwipe.x) : 0f;
        transform.localRotation = Quaternion.Euler(0f, 0f, _lean + turn + (Face != 0f ? 0f : boil) + _face.Step(Face, 5f, .5f, dt) + _sway.Step(Sway * Juice.Motion, 4f, .6f, dt));
        // The drawings have wide empty margins, so the body circle gives the size.
        _shade.localScale = Vector3.one * (_body.radius * 1.25f * size * (1f - hop * .2f));
        _shade.localPosition = new Vector3(0f, -_body.radius * 1.05f - _hangs);
    }
}

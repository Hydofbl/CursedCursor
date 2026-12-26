using UnityEngine;

// Moves before the enemies, so they aim at the current cursor position
[DefaultExecutionOrder(-10)]
public class CursorManager : MonoBehaviour
{
    [SerializeField] private CursorData cursorData;
    [SerializeField] private UpgradeData upgradeData;

    [Tooltip("Seconds without damage after getting hit")]
    [SerializeField] private float invulnerableTime = 1f;

    public int CursorHealth;
    public int CursorDamage;

    public static CursorManager Instance;

    // Direction of the last movement
    public Vector2 MoveDirection { get; private set; } = Vector2.up;

    // This frame's movement. Bullets and hazards test against all of it.
    public Vector2 StrokeStart { get; private set; }
    public Vector2 StrokeEnd { get; private set; }
    public float StrokeSpeed { get; private set; }
    // The last movement without a stop, for enemies that copy it.
    public Vector2 LastStroke { get; private set; }
    private float _movedAt;
    private Spring _tilt, _stretch;
    private Vector2 _strokeFrom;
    private Transform _picture;
    private Vector2 _shown;
    // From the hand to the sword. Not zero while something holds the sword back.
    private Vector2 _lag;
    private bool _held, _returning, _ghost, _red;
    private float _heldFor;

    private SpriteRenderer _spriteRenderer;
    private float _invulnerableTimer;
    private int _maxHealth;
    private Camera _camera;
    private Vector2 _previousMouse;
    private bool _hasSample;
    internal Collider2D Body { get; private set; }
    private Room _sampleRoom;
    private int _screenWidth, _screenHeight;
    private float _swipeRadius;

    internal static bool CombatActive => GameManager.Instance &&
        GameManager.Instance.CurrentState == GameState.Gameplay && !GameManager.Instance.IsFrozen &&
        !RunProgress.Choosing && DungeonController.Instance && !DungeonController.Instance.InTransition;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _camera = Camera.main;
        Body = GetComponent<CapsuleCollider2D>();
        _swipeRadius = Body.bounds.extents.x;
        // The picture tilts and stretches on its own object. The hit point never moves.
        var picture = new GameObject("Picture").AddComponent<SpriteRenderer>();
        picture.transform.SetParent(transform, false);
        picture.sprite = _spriteRenderer.sprite;
        picture.sharedMaterial = _spriteRenderer.sharedMaterial;
        // Nothing is ever drawn over the player.
        picture.sortingLayerName = "Foreground";
        picture.sortingOrder = 40;
        _spriteRenderer.enabled = false;
        _spriteRenderer = picture;
        _picture = picture.transform;
        Dress(picture);
        gameObject.AddComponent<RunPowers>();
    }

    // A white rim behind the sword that turns red after a hit, a hard shadow, and the plain arrow of the hand.
    private SpriteRenderer _rim, _shadow, _hand;
    // The tip of the drawn arrow lies this far from its middle.
    private static readonly Vector2 ShadowOffset = new(.055f, -.055f), HandTip = new(-.18f, .3f);
    private const float HandSize = .6f;

    private void Dress(SpriteRenderer picture)
    {
        var drawn = VirusArt.Get("cursor_rim");
        if (drawn) _rim = Behind(picture, "Rim", drawn, 39);
        _shadow = Behind(picture, "Shadow", drawn ? drawn : picture.sprite, 38);
        _shadow.color = new Color(.04f, 0f, .08f, .6f);

        _hand = new GameObject("Hand").AddComponent<SpriteRenderer>();
        _hand.sprite = VirusArt.Get("cursor_plain");
        _hand.sharedMaterial = picture.sharedMaterial;
        _hand.sortingLayerID = picture.sortingLayerID;
        _hand.sortingOrder = 41;
        _hand.enabled = false;
        _hand.transform.localScale = Vector3.one * HandSize;
    }

    private static SpriteRenderer Behind(SpriteRenderer picture, string name, Sprite sprite, int order)
    {
        var view = new GameObject(name).AddComponent<SpriteRenderer>();
        view.transform.SetParent(picture.transform, false);
        // Pixel on pixel with the sword, whatever the import scale is.
        view.transform.localScale = Vector3.one * (sprite.pixelsPerUnit / picture.sprite.pixelsPerUnit);
        view.sprite = sprite;
        view.sharedMaterial = picture.sharedMaterial;
        view.sortingLayerID = picture.sortingLayerID;
        view.sortingOrder = order;
        return view;
    }

    private void LateUpdate()
    {
        bool seen = _spriteRenderer.enabled;
        if (_rim) _rim.enabled = seen;
        _shadow.enabled = seen;
        _hand.enabled = seen && _hasSample && _lag.magnitude > VirusTuning.I.SwordApart;
    }

    private void OnDestroy() { if (_hand) Destroy(_hand.gameObject); }

    private void Start()
    {
        Cursor.visible = false;

        CursorDamage = cursorData.Damage + upgradeData.GetBonus(UpgradeType.Damage);
        _maxHealth = cursorData.Health + upgradeData.GetBonus(UpgradeType.Health);
        CursorHealth = _maxHealth;
        IngameUIManager.Instance.SetHealth(CursorHealth, _maxHealth);
    }

    private void OnApplicationFocus(bool focused) => _hasSample = false;

    private void Update()
    {
        SampleMouse(QuickTest.Driven ? QuickTest.Pointer() : (Vector2)Input.mousePosition);
        MovePicture();

        if (_invulnerableTimer > 0f)
        {
            _invulnerableTimer -= Time.deltaTime;
            if (_invulnerableTimer <= 0f) _red = false;
        }
        // One steady colour for as long as nothing can hurt. It never blinks.
        if (_rim) _rim.color = _red ? (Color)Fx.Danger : Color.white;
        else _spriteRenderer.color = _red ? new Color(1f, .55f, .55f) : Color.white;
    }

    private void SampleMouse(Vector2 pixel)
    {
        // The picture always follows the hand. Only strokes and hits wait during a pan.
        _shown = _camera.ScreenToWorldPoint(pixel);
        _pixel = pixel;
        if ((!Application.isFocused && !QuickTest.Driven) || !_camera.pixelRect.Contains(pixel) || !CombatActive || !DungeonController.Instance.CurrentRoom)
        {
            _hasSample = _held = _returning = _ghost = false;
            _lag = Vector2.zero;
            StrokeStart = StrokeEnd = transform.position;
            return;
        }

        var t = VirusTuning.I;
        var room = DungeonController.Instance.CurrentRoom;
        Vector2 hand = _shown - GameFeel.Instance.ShakeOffset;
        // Project both endpoints through this frame's camera. A pan or shake isn't a swipe.
        bool known = _hasSample && room == _sampleRoom && Screen.width == _screenWidth && Screen.height == _screenHeight;
        bool moved = known && pixel != _previousMouse;
        Vector2 before = known ? (Vector2)_camera.ScreenToWorldPoint(_previousMouse) - GameFeel.Instance.ShakeOffset : hand;
        Vector2 start = before + _lag, end;
        _returning = false;
        if (known) end = Follow(start, before, hand);
        else
        {
            start = end = RoomLayout.FreeSpot(hand, t.SwordRadius);
            _held = _ghost = false;
        }
        _lag = end - hand;
        transform.position = end;
        StrokeStart = StrokeEnd = end;
        if ((end - Trail[_trail % Trail.Length]).sqrMagnitude > .45f * .45f) Trail[++_trail % Trail.Length] = end;

        _sampleRoom = room;
        _previousMouse = pixel;
        _screenWidth = Screen.width;
        _screenHeight = Screen.height;
        _hasSample = true;
        if (!moved || _returning) return;

        float dt = Mathf.Max(.001f, Time.unscaledDeltaTime);
        if ((end - start).sqrMagnitude > 1e-6f)
        {
            MoveDirection = (end - start).normalized;
            StrokeStart = start;
            StrokeSpeed = Vector2.Distance(start, end) / dt;
            if (Time.time - _movedAt > .12f) _strokeFrom = start;
            _movedAt = Time.time;
            LastStroke = end - _strokeFrom;
            RunPowers.I.Stroke(start, end);
            if (room.Layout) room.Layout.Burn(start, end, t.LevelDamage[VirusTuning.LevelIndex]);
            BaseEnemyManager.Sweep(room, start, end, _swipeRadius, CursorDamage);
        }
        // What stops the sword is opened by the hand.
        float speed = Vector2.Distance(before, hand) / dt;
        if (room.Layout) room.Layout.Cut(before, hand, end, speed);
        ArenaAds.Cut(before, hand, end, speed);
    }

    // Where the sword gets to while the hand goes from before to hand.
    private Vector2 Follow(Vector2 from, Vector2 before, Vector2 hand)
    {
        var t = VirusTuning.I;
        float dt = Mathf.Min(Time.unscaledDeltaTime, .05f), step = t.SwordReturn * dt;
        if (_ghost)
        {
            _returning = true;
            Vector2 way = Vector2.MoveTowards(from, hand, step);
            if ((way - hand).sqrMagnitude < .0025f && (RoomLayout.FreeSpot(hand, t.SwordRadius) - hand).sqrMagnitude < .0025f) _ghost = false;
            return way;
        }
        Vector2 end = RoomLayout.SwordPath(from, hand, t.SwordRadius, out _held);
        // Around the corner, or the wall is gone: a fast walk back to the hand.
        if (_lag.magnitude > t.SwordApart && Vector2.Distance(from, end) > Vector2.Distance(before, hand) * 1.5f + .05f)
        {
            _returning = true;
            end = RoomLayout.SwordPath(from, Vector2.MoveTowards(from, hand, step), t.SwordRadius, out _held);
        }
        // Auto Play aims straight through walls. It would stand there for ever.
        _heldFor = _held && (end - hand).magnitude > t.SwordApart ? _heldFor + dt : 0f;
        if (QuickTest.Driven && _heldFor > 1.5f) { _ghost = true; _heldFor = 0f; }
        return end;
    }

    // The last places of the pointer, half a unit apart. A hung computer prints them all.
    private readonly Vector2[] Trail = new Vector2[10];
    private int _trail;

    private float _spared;
    internal void Spare(float seconds) => _spared = Time.time + seconds;

    // The shadow of the pointer lets go of it and walks to the place where the guardian will stand.
    internal System.Collections.IEnumerator Shed(Vector2 goal, float step)
    {
        Vector2 from = transform.position;
        for (int i = 1; i <= 6; i++)
        {
            float k = i / 6f;
            var print = new GameObject("Shed").AddComponent<SpriteRenderer>();
            print.sprite = _spriteRenderer.sprite;
            print.sharedMaterial = _spriteRenderer.sharedMaterial;
            print.color = UiKit.Virus;
            print.sortingLayerID = _spriteRenderer.sortingLayerID;
            print.sortingOrder = _spriteRenderer.sortingOrder - 2;
            print.transform.position = Vector2.Lerp(from, goal, k) + Vector2.up * (Mathf.Sin(k * Mathf.PI) * .5f);
            print.transform.localScale = _picture.lossyScale * (1f + k);
            Destroy(print.gameObject, step * (7 - i) + .12f);
            Sfx.Play(Sound.Tick, .3f, 1.2f - .1f * i);
            yield return new WaitForSeconds(step);
        }
    }

    internal System.Collections.IEnumerator Hang()
    {
        for (int i = 1; i <= Trail.Length; i++)
        {
            Vector2 at = Trail[(_trail + i) % Trail.Length];
            if (_trail + i < Trail.Length || (at - (Vector2)transform.position).sqrMagnitude > 36f) continue;
            var print = new GameObject("Print").AddComponent<SpriteRenderer>();
            print.sprite = _spriteRenderer.sprite;
            print.sharedMaterial = _spriteRenderer.sharedMaterial;
            print.sortingLayerID = _spriteRenderer.sortingLayerID;
            print.sortingOrder = _spriteRenderer.sortingOrder - 1;
            print.transform.position = at;
            print.transform.localScale = _picture.lossyScale;
            Sfx.Play(Sound.Tick, .3f, .8f);
            yield return new WaitForSecondsRealtime(.045f);
        }
    }

    private Vector2 _pixel;

    // Same place on the screen, whatever the camera did after Update.
    internal void Settle()
    {
        _shown = _camera.ScreenToWorldPoint(_pixel);
        Place();
    }

    private void Place()
    {
        Vector2 hand = _shown - GameFeel.Instance.ShakeOffset;
        _picture.position = hand + _lag;
        _shadow.transform.position = hand + _lag + ShadowOffset;
        _hand.transform.position = hand - HandTip * HandSize;
    }

    // The room slides past below the pointer, which leans against it.
    internal Vector2 Drift;

    private void MovePicture()
    {
        var t = VirusTuning.I;
        Vector2 velocity = (StrokeEnd - StrokeStart) / Mathf.Max(.001f, Time.unscaledDeltaTime);
        float dt = Time.unscaledDeltaTime, press = _held ? Mathf.Clamp01(_lag.magnitude * 2f) : 0f;
        // The tip turns into the swing and swings past once when the hand stops.
        float swing = Side(velocity) * Mathf.Clamp01(velocity.magnitude / t.SwingSpeed) * t.SwingTilt;
        float target = swing + Side(-_lag) * press * t.PressTilt + Mathf.Clamp(Drift.x * -.385f, -18f, 18f);
        float tilt = _tilt.Step(target * Juice.Motion, t.SwingHertz, t.SwingDamping, dt);
        float stretch = _stretch.Step((Mathf.Clamp01(velocity.magnitude / 34f) * .18f - press * t.PressSquash) * Juice.Motion, 5f, .55f, dt);
        float idle = Mathf.Sin(Mathf.Floor(Juice.Beat * 4f) * .25f * Mathf.PI * .5f) * 1.5f * Juice.Motion * (1f - Mathf.Clamp01(velocity.magnitude * .2f));
        _picture.localRotation = Quaternion.Euler(0f, 0f, tilt + idle);
        _picture.localScale = new Vector3(1f - stretch * .8f, 1f + stretch, 1f);
        Place();
    }

    // -1 to 1: how far to the left of the resting sword a direction points.
    private float Side(Vector2 way) => way.sqrMagnitude < 1e-6f ? 0f : Mathf.Sin(Vector2.SignedAngle(transform.up, way) * Mathf.Deg2Rad);

    // Only the health. Whoever gives it shows where it came from.
    internal void Heal(int amount)
    {
        CursorHealth = Mathf.Min(_maxHealth, CursorHealth + amount);
        IngameUIManager.Instance.SetHealth(CursorHealth, _maxHealth);
        Fx.Shards(transform.position, Fx.Mint, 6, Vector2.zero, 3f);
    }

    // For the boss test scenes.
    internal void SetPower(int health, int damage)
    {
        CursorHealth = _maxHealth = health;
        CursorDamage = damage;
        IngameUIManager.Instance.SetHealth(CursorHealth, _maxHealth);
    }

    public int ApplyCoinGain(int coin)
    {
        coin = coin * (100 + upgradeData.GetBonus(UpgradeType.CoinGain)) / 100;
        return QuickTest.Enabled ? coin * QuickTest.CoinMultiplier : coin;
    }

    // by: text key of what did it. source: where the red line starts.
    public void TakeDamage(int damage, string by = null, Transform source = null)
    {
        if (_invulnerableTimer > 0f || _returning || Time.time < _spared || !CombatActive || damage <= 0)
        {
            return;
        }

        _invulnerableTimer = invulnerableTime;
        if (RunProgress.TryShield())
        {
            GameFeel.Instance.PlayBlocked(transform.position, Vector2.zero);
            RunPowers.I.Blocked();
            return;
        }
        var t = VirusTuning.I;
        Vector2 at = transform.position;
        int lost = Mathf.Min(CursorHealth, damage);
        _red = true;
        CursorHealth -= lost;
        GameFeel.Instance.Number(at + Vector2.up * t.NumberHeight, "-" + damage, NumberKind.Hurt);
        IngameUIManager.Instance.Spill(lost);
        Sfx.Play(Sound.Hurt, .8f);
        LevelAudio.Instance.Duck(.25f, t.HurtMute);
        if (source) Fx.Line(source.position, at, .06f, t.HurtLine, Fx.Danger);
        DungeonController.Instance.CurrentRoom.Decay.Break(transform.position, VirusTuning.I.HurtRotRadius);
        if (CursorHealth == 0 && RunProgress.TryRestore())
        {
            CursorHealth = VirusTuning.I.RestoreHealth;
            _invulnerableTimer = 2f;
            Bullets.I.Clear();
            IngameUIManager.Instance.Zero();
        }
        IngameUIManager.Instance.SetHealth(CursorHealth, _maxHealth);
        IngameUIManager.Instance.ShowDamage();

        if (CursorHealth > 0)
        {
            GameFeel.Instance.PlayCursorHit();
        }
        else
        {
            _invulnerableTimer = 0f;
            RunProgress.KilledBy = by;
            RunProgress.Killer = BaseEnemyManager.Striker;
            _spriteRenderer.enabled = false;
            GameFeel.Instance.PlayCursorDeath(transform.position);
            GameManager.Instance.ChangeState(GameState.GameOver);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Door"))
        {
            if (other.TryGetComponent<Door>(out Door door))
            {
                if (door.IsOpen && door.HasNextRoom && door.Armed)
                {
                    DungeonController.Instance.CurrentRoom = door.ConnectedRoom;
                    if (DungeonController.Instance.CurrentRoom == door.ConnectedRoom) door.Pass();
                }
            }
        }
    }
}

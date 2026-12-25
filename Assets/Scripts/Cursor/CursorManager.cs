using UnityEngine;

// Moves before the enemies, so they aim at the current cursor position
[DefaultExecutionOrder(-10)]
public class CursorManager : MonoBehaviour
{
    [SerializeField] private CursorData cursorData;
    [SerializeField] private UpgradeData upgradeData;

    [Tooltip("Seconds without damage after getting hit")]
    [SerializeField] private float invulnerableTime = 1f;
    [SerializeField] private float blinkInterval = 0.1f;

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
    public bool IsBlunt => Time.time < _bluntUntil;
    private float _bluntUntil, _movedAt, _tilt, _tiltSpeed, _stretch, _stretchSpeed;
    private Vector2 _strokeFrom;
    private Transform _picture;
    private Vector2 _shown;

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
        Outline(picture);
        gameObject.AddComponent<RunPowers>();
    }

    // A thick white rim: the sword is the smallest thing on the screen and has to be found at once.
    private readonly SpriteRenderer[] _rim = new SpriteRenderer[8];

    private void Outline(SpriteRenderer picture)
    {
        var shader = Resources.Load<Shader>("Torn");
        if (!shader) return;
        var white = new Material(shader) { hideFlags = HideFlags.DontSave };
        white.SetFloat("_Tear", 0f);
        // Five pixels on a full HD screen, whatever size the drawing has.
        float wide = .045f / Mathf.Max(.01f, picture.transform.lossyScale.x);
        for (int i = 0; i < _rim.Length; i++)
        {
            var edge = _rim[i] = new GameObject("Rim").AddComponent<SpriteRenderer>();
            edge.transform.SetParent(picture.transform, false);
            edge.transform.localPosition = Quaternion.Euler(0f, 0f, i * 45f) * Vector3.right * wide;
            edge.sprite = picture.sprite;
            edge.sharedMaterial = white;
            edge.sortingLayerID = picture.sortingLayerID;
            edge.sortingOrder = 39;
        }
    }

    private void LateUpdate()
    {
        foreach (var edge in _rim) if (edge && edge.enabled != _spriteRenderer.enabled) edge.enabled = _spriteRenderer.enabled;
    }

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
            // Half faded, never gone: the player must find the pointer most of all right after a hit.
            var tint = _spriteRenderer.color;
            tint.a = _invulnerableTimer <= 0f || Mathf.Repeat(_invulnerableTimer, blinkInterval * 2f) < blinkInterval ? 1f : .45f;
            _spriteRenderer.color = tint;
        }
    }

    private void SampleMouse(Vector2 pixel)
    {
        // The picture always follows the hand. Only strokes and hits wait during a pan.
        _shown = _camera.ScreenToWorldPoint(pixel);
        _pixel = pixel;
        if ((!Application.isFocused && !QuickTest.Driven) || !_camera.pixelRect.Contains(pixel) || !CombatActive)
        {
            _hasSample = false;
            StrokeStart = StrokeEnd = transform.position;
            return;
        }

        var room = DungeonController.Instance.CurrentRoom;
        Vector2 end = (Vector2)_camera.ScreenToWorldPoint(pixel) - GameFeel.Instance.ShakeOffset;
        transform.position = end;
        StrokeStart = StrokeEnd = end;
        if ((end - Trail[_trail % Trail.Length]).sqrMagnitude > .45f * .45f) Trail[++_trail % Trail.Length] = end;
        // Project both endpoints through this frame's camera. A pan or shake isn't a swipe.
        if (_hasSample && room && room == _sampleRoom && pixel != _previousMouse &&
            Screen.width == _screenWidth && Screen.height == _screenHeight)
        {
            Vector2 start = (Vector2)_camera.ScreenToWorldPoint(_previousMouse) - GameFeel.Instance.ShakeOffset;
            MoveDirection = (end - start).normalized;
            StrokeStart = start;
            StrokeSpeed = Vector2.Distance(start, end) / Mathf.Max(.001f, Time.unscaledDeltaTime);
            if (Time.time - _movedAt > .12f) _strokeFrom = start;
            _movedAt = Time.time;
            LastStroke = end - _strokeFrom;
            RunPowers.I.Stroke(start, end);
            if (room.Layout && room.Layout.Cross(start, end, VirusTuning.I.LevelDamage[VirusTuning.LevelIndex]))
                _bluntUntil = Time.time + VirusTuning.I.BluntTime;
            if (!IsBlunt) BaseEnemyManager.Sweep(room, start, end, _swipeRadius, CursorDamage);
            // More than a second of swinging at nothing.
            if (Time.time - BaseEnemyManager.LastHit < 1f || room.EnemiesLeft == 0) _air = 0f;
            else if (StrokeSpeed > 14f && (_air += Time.deltaTime) > 1.2f) { _air = 0f; RunHud.Say("miss"); }
        }
        _sampleRoom = room;
        _previousMouse = pixel;
        _screenWidth = Screen.width;
        _screenHeight = Screen.height;
        _hasSample = true;
    }

    // The last places of the pointer, half a unit apart. A hung computer prints them all.
    private readonly Vector2[] Trail = new Vector2[10];
    private int _trail;
    private float _air;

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
        _picture.position = _shown - GameFeel.Instance.ShakeOffset;
    }

    // The room slides past below the pointer, which leans against it.
    internal Vector2 Drift;

    private void MovePicture()
    {
        Vector2 velocity = (StrokeEnd - StrokeStart) / Mathf.Max(.001f, Time.unscaledDeltaTime);
        float dt = Mathf.Min(Time.unscaledDeltaTime, .025f);
        Spring(ref _tilt, ref _tiltSpeed, Mathf.Clamp(-(velocity.x + Drift.x * .35f) * 1.1f, -18f, 18f), dt);
        Spring(ref _stretch, ref _stretchSpeed, Mathf.Clamp01(velocity.magnitude / 34f) * .18f, dt);
        _picture.position = _shown - GameFeel.Instance.ShakeOffset;
        float idle = Mathf.Sin(Mathf.Floor(Juice.Beat * 4f) * .25f * Mathf.PI * .5f) * 1.5f * Juice.Motion * (1f - Mathf.Clamp01(velocity.magnitude * .2f));
        _picture.localRotation = Quaternion.Euler(0f, 0f, _tilt + idle);
        _picture.localScale = new Vector3(1f - _stretch * .8f, 1f + _stretch, 1f);
        _spriteRenderer.color = IsBlunt ? new Color(.55f, .55f, .62f) : Color.white;
    }

    private static void Spring(ref float value, ref float speed, float target, float dt)
    {
        const float frequency = 31f, damping = .55f;
        speed += (frequency * frequency * (target - value) - 2f * damping * frequency * speed) * dt;
        value += speed * dt;
    }

    internal void Heal(int amount)
    {
        CursorHealth = Mathf.Min(_maxHealth, CursorHealth + amount);
        IngameUIManager.Instance.SetHealth(CursorHealth, _maxHealth);
        Fx.Shards(transform.position, Fx.Mint, 6, Vector2.zero, 3f);
    }

    public int ApplyCoinGain(int coin)
    {
        coin = coin * (100 + upgradeData.GetBonus(UpgradeType.CoinGain)) / 100;
        return QuickTest.Enabled ? coin * QuickTest.CoinMultiplier : coin;
    }

    public void TakeDamage(int damage)
    {
        if (_invulnerableTimer > 0f || Time.time < _spared || !CombatActive || damage <= 0)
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
        CursorHealth = Mathf.Max(0, CursorHealth - damage);
        DungeonController.Instance.CurrentRoom.Decay.Break(transform.position, VirusTuning.I.HurtRotRadius);
        if (CursorHealth == 0 && RunProgress.TryRestore())
        {
            CursorHealth = VirusTuning.I.RestoreHealth;
            _invulnerableTimer = 2f;
            Bullets.I.Clear();
        }
        if (CursorHealth > 0 && CursorHealth <= VirusTuning.I.RestoreHealth) RunHud.Say("low");
        else if (CursorHealth > 0) RunHud.Say("hurt");
        IngameUIManager.Instance.SetHealth(CursorHealth, _maxHealth);
        IngameUIManager.Instance.ShowDamage();

        if (CursorHealth > 0)
        {
            GameFeel.Instance.PlayCursorHit();
        }
        else
        {
            _invulnerableTimer = 0f;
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
                }
            }
        }
    }
}

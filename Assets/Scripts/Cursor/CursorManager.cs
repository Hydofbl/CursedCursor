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

    private SpriteRenderer _spriteRenderer;
    private float _invulnerableTimer;
    private int _maxHealth;
    private Camera _camera;
    private Vector2 _previousMouse;
    private bool _hasSample;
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
        _swipeRadius = GetComponent<CapsuleCollider2D>().bounds.extents.x;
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
        SampleMouse(Input.mousePosition);

        if (_invulnerableTimer > 0f)
        {
            _invulnerableTimer -= Time.deltaTime;
            _spriteRenderer.enabled = _invulnerableTimer <= 0f || Mathf.Repeat(_invulnerableTimer, blinkInterval * 2f) < blinkInterval;
        }
    }

    private void SampleMouse(Vector2 pixel)
    {
        if (!Application.isFocused || !_camera.pixelRect.Contains(pixel) || !CombatActive)
        {
            _hasSample = false;
            return;
        }

        var room = DungeonController.Instance.CurrentRoom;
        Vector2 end = (Vector2)_camera.ScreenToWorldPoint(pixel) - GameFeel.Instance.ShakeOffset;
        transform.position = end;
        // Project both endpoints through this frame's camera. A pan or shake isn't a swipe.
        if (_hasSample && room && room == _sampleRoom && pixel != _previousMouse &&
            Screen.width == _screenWidth && Screen.height == _screenHeight)
        {
            Vector2 start = (Vector2)_camera.ScreenToWorldPoint(_previousMouse) - GameFeel.Instance.ShakeOffset;
            MoveDirection = (end - start).normalized;
            BaseEnemyManager.Sweep(room, start, end, _swipeRadius, CursorDamage + (RunProgress.Fork ? 5 : 0));
        }
        _sampleRoom = room;
        _previousMouse = pixel;
        _screenWidth = Screen.width;
        _screenHeight = Screen.height;
        _hasSample = true;
    }

    public int ApplyCoinGain(int coin)
    {
        coin = coin * (100 + upgradeData.GetBonus(UpgradeType.CoinGain)) / 100;
        return QuickTest.Enabled ? coin * QuickTest.CoinMultiplier : coin;
    }

    public void TakeDamage(int damage)
    {
        if (_invulnerableTimer > 0f || !CombatActive || damage <= 0)
        {
            return;
        }

        _invulnerableTimer = invulnerableTime;
        if (RunProgress.TryShield())
        {
            GameFeel.Instance.PlayCursorHit();
            return;
        }
        CursorHealth = Mathf.Max(0, CursorHealth - damage);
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
                if (door.IsOpen && door.HasNextRoom)
                {
                    DungeonController.Instance.CurrentRoom = door.ConnectedRoom;
                }
            }
        }
    }
}

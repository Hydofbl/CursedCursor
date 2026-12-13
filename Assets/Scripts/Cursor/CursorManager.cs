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

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        _spriteRenderer = GetComponent<SpriteRenderer>();

    }

    private void Start()
    {
        Cursor.visible = false;

        CursorDamage = cursorData.Damage + upgradeData.GetBonus(UpgradeType.Damage);
        _maxHealth = cursorData.Health + upgradeData.GetBonus(UpgradeType.Health);
        CursorHealth = _maxHealth;
        IngameUIManager.Instance.SetHealth(CursorHealth, _maxHealth);
    }

    private void Update()
    {
        Vector2 cursorPos = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition) - GameFeel.Instance.ShakeOffset;
        Vector2 movement = cursorPos - (Vector2)transform.position;
        transform.position = cursorPos;

        if (movement.sqrMagnitude > 0.0001f)
        {
            MoveDirection = movement.normalized;
        }

        if (_invulnerableTimer > 0f)
        {
            _invulnerableTimer -= Time.deltaTime;
            _spriteRenderer.enabled = _invulnerableTimer <= 0f || Mathf.Repeat(_invulnerableTimer, blinkInterval * 2f) < blinkInterval;
        }
    }

    public int ApplyCoinGain(int coin)
    {
        coin = coin * (100 + upgradeData.GetBonus(UpgradeType.CoinGain)) / 100;
        return QuickTest.Enabled ? coin * QuickTest.CoinMultiplier : coin;
    }

    public void TakeDamage(int damage)
    {
        if (_invulnerableTimer > 0f || GameManager.Instance.CurrentState != GameState.Gameplay)
        {
            return;
        }

        _invulnerableTimer = invulnerableTime;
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

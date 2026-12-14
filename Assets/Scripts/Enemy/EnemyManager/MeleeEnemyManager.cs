using UnityEngine;

// Turns red, then dashes to where the cursor was. Hurts the cursor only while dashing.
public class MeleeEnemyManager : BaseEnemyManager
{
    [Header("Dash")]
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashOvershoot = 1.5f;
    [SerializeField] private Color warningColor = new Color(1f, 0.25f, 0.25f);

    // Keeps the enemy inside the walls of its room
    private static readonly Vector2 RoomHalfSize = new Vector2(6f, 2.4f);

    private Rigidbody2D _body;
    private Vector2 _dashTarget;

    protected override bool IsDangerous => CurrentState == EnemyState.Attack;

    protected override void Awake()
    {
        base.Awake();
        _body = GetComponent<Rigidbody2D>();
    }

    protected override void StartPreAttack()
    {
    }

    protected override void UpdatePreAttack(float progress)
    {
        Visual.Tint = Color.Lerp(Color.white, warningColor, progress);
        Visual.Warning = progress;
    }

    protected override void StartAttack()
    {
        Visual.Tint = warningColor;
        Visual.Warning = 0f;
        LevelAudio.Instance.PlayEnemyDash();

        Vector2 cursorPosition = CursorManager.Instance.transform.position;
        Vector2 direction = (cursorPosition - _body.position).normalized;
        Vector2 roomCenter = Room.transform.position;
        Vector2 target = cursorPosition + direction * dashOvershoot - roomCenter;

        target.x = Mathf.Clamp(target.x, -RoomHalfSize.x, RoomHalfSize.x);
        target.y = Mathf.Clamp(target.y, -RoomHalfSize.y, RoomHalfSize.y);
        _dashTarget = roomCenter + target;
    }

    private void FixedUpdate()
    {
        if (CurrentState != EnemyState.Attack)
        {
            return;
        }

        if (_body.position == _dashTarget)
        {
            EndAttack();
            return;
        }

        _body.MovePosition(Vector2.MoveTowards(_body.position, _dashTarget, dashSpeed * Time.fixedDeltaTime));
    }

    protected override void EndAttack()
    {
        Visual.Tint = Color.white;
        base.EndAttack();
    }
}

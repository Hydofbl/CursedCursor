using UnityEngine;

// Turns red, then dashes to where the cursor was. Hurts the cursor only while dashing.
public class MeleeEnemyManager : BaseEnemyManager
{
    [Header("Hunt")]
    [SerializeField] private float chaseSpeed = 3.4f;
    [SerializeField] private float windup = .45f;
    [SerializeField] private float recovery = .6f;
    [SerializeField] private float strikeRange = 2.7f;
    [Header("Dash")]
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashOvershoot = 1.5f;
    [Tooltip("How red the head itself gets. The line and the shaking carry the warning")]
    [SerializeField, Range(0f, 1f)] private float blush = .35f;
    private Color Blush => Color.Lerp(Color.white, Fx.Danger, blush);

    private Vector2 _dashTarget;
    private Vector2 _dashOrigin;
    // Runs further than it can stop, and the end of its way is a wall.
    private bool _far, _edge;
    private enum ShadowPhase { None, Outbound, Returning }
    private ShadowPhase _phase;
    private ShadowEffects _shadow;
    private LineRenderer _telegraph;
    private Vector2 ToCursor => (Vector2)CursorManager.Instance.transform.position - Body.position;

    protected override float ChaseTime => Mathf.Max(.5f, recovery * VirusTuning.I.RestNow);
    protected override float WarningTime => Mathf.Max(.1f, windup);
    protected override bool IsChasing => base.IsChasing && _phase != ShadowPhase.Returning;
    protected override bool InRange => _phase == ShadowPhase.Returning ||
        (InBounds(CursorManager.Instance.transform.position) - Body.position).sqrMagnitude <= strikeRange * strikeRange;
    protected override string By => "by.hunter";
    protected override bool IsDangerous => CurrentState == EnemyState.Attack;

    protected override void Awake()
    {
        base.Awake();
        var sprite = Visual.GetComponent<SpriteRenderer>();
        _telegraph = gameObject.AddComponent<LineRenderer>();
        _telegraph.enabled = false;
        _telegraph.sharedMaterial = sprite.sharedMaterial;
        _telegraph.sortingLayerID = sprite.sortingLayerID;
        _telegraph.sortingOrder = sprite.sortingOrder - 1;
        _telegraph.useWorldSpace = true;
        _telegraph.positionCount = 2;
        _telegraph.endWidth = .025f;
        _telegraph.startColor = Fx.Danger;
        _telegraph.endColor = Color.white;
    }

    protected override void StartPreAttack()
    {
        Visual.Warning = .25f;
        if (_phase == ShadowPhase.Returning)
        {
            _shadow.Telegraph(Body.position, _dashTarget);
            return;
        }

        _far = Second && Second.Claim();
        // Commit before the warning so dodging the telegraph is reliable.
        Vector2 aim = ToCursor;
        // Chase inside the flower border, but allow a committed attack to reach the edge.
        Vector2 center = Room.transform.position;
        Vector2 offset = Body.position + aim + aim.normalized * (_far ? Second.Overshoot : dashOvershoot) - center;
        _dashTarget = center + new Vector2(Mathf.Clamp(offset.x, -8.55f, 8.55f), Mathf.Clamp(offset.y, -4.65f, 4.65f));
        _edge = Mathf.Abs(offset.x) > 8.55f || Mathf.Abs(offset.y) > 4.65f;
        _telegraph.SetPosition(0, Body.position);
        _telegraph.SetPosition(1, _dashTarget);
        _telegraph.startWidth = .07f;
        _telegraph.enabled = true;
    }

    protected override void UpdatePreAttack(float progress)
    {
        Visual.Tint = Color.Lerp(Color.white, Blush, progress);
        Visual.Warning = .25f + .75f * progress;
        if (_phase == ShadowPhase.Returning) _shadow.Charge(progress);
        else _telegraph.startWidth = .07f + .14f * progress;
    }

    private float _pace;
    private void LateUpdate() => Walk(VirusTuning.I.Second.HunterWalk);

    protected override void StartAttack()
    {
        _pace = dashSpeed * .5f;
        Visual.Warning = 0f;
        Visual.Kick();
        _telegraph.enabled = false;
        if (_phase == ShadowPhase.Returning)
        {
            Visual.Tint = Color.white;
            _shadow.Return();
            GameFeel.Instance.Curse(RunProgress.Permission.Copy, transform.position);
        }
        else
        {
            Visual.Tint = Blush;
            if (Body.position != _dashTarget && Room.TryClaimShadowDash())
            {
                _dashOrigin = Body.position;
                _phase = ShadowPhase.Outbound;
                _shadow = ShadowEffects.Attach(Visual);
            }
        }
        LevelAudio.Instance.PlayEnemyDash();
    }

    private void FixedUpdate()
    {
        if (IsPassive || !Room || !CursorManager.CombatActive) return;
        if (IsChasing)
        {
            Vector2 gap = ToCursor;
            Steer(gap.normalized * Mathf.Clamp(gap.magnitude - 1.35f, -1f, 1f), chaseSpeed);
            return;
        }
        if (CurrentState != EnemyState.Attack || Resting) return;
        if (Body.position == _dashTarget)
        {
            bool hit = _far && _edge && _phase != ShadowPhase.Returning;
            Vector2 way = Visual.Dash;
            EndAttack();
            if (hit) Second.Crash(way);
            return;
        }

        // Starts slow and snaps forward. A window in the way ends the dash.
        _pace = Mathf.MoveTowards(_pace, dashSpeed * 1.3f, dashSpeed * 7f * Time.fixedDeltaTime);
        Vector2 next = Vector2.MoveTowards(Body.position, _dashTarget, _pace * Time.fixedDeltaTime);
        if (Room.Layout && Room.Layout.Solid(next, .35f) && !Room.Layout.Solid(Body.position, .35f))
        {
            Visual.Kick();
            _dashTarget = Body.position;
            _edge = true;
            return;
        }
        Body.MovePosition(next);
    }

    // It bounces off the player and stands still, so one corner is never two hits.
    protected override void Struck()
    {
        if (CurrentState != EnemyState.Attack) return;
        Vector2 away = -ToCursor;
        if (away.sqrMagnitude < .0001f) away = Body.position - _dashTarget;
        if (away.sqrMagnitude < .0001f) away = Vector2.up;
        EndAttack();
        var t = VirusTuning.I.Fight;
        Visual.Kick(20f);
        Shove(Body.position + away.normalized * t.BounceBack, t.BounceTime, t.BounceRest);
    }

    protected override void Interrupt()
    {
        if (CurrentState == EnemyState.Attack) { EndAttack(); return; }
        if (CurrentState != EnemyState.PreAttack) return;
        Visual.Warning = 0f;
        Visual.Tint = Color.white;
        _telegraph.enabled = false;
        if (Second) Second.Release();
        // The hunter with a shadow keeps its way back and warns once more.
        base.EndAttack();
    }

    protected override void EndAttack()
    {
        // However the run ends, the next one in the room may use its rule.
        if (Second) Second.Release();
        Visual.Tint = Color.white;
        base.EndAttack();
        if (_phase == ShadowPhase.Outbound)
        {
            // Hold the actual landing point through recovery. Never sample the cursor on the return.
            _phase = ShadowPhase.Returning;
            _dashTarget = _dashOrigin;
            _shadow.Recover();
        }
        else if (_phase == ShadowPhase.Returning)
        {
            _phase = ShadowPhase.None;
            _shadow.Clear();
            _shadow = null;
        }
    }
}

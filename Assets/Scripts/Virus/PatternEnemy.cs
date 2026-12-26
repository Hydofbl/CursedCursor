using System.Collections;
using UnityEngine;

// The shooting windows of the virus. Each kind has one readable pattern.
public class PatternEnemy : BaseEnemyManager
{
    public EnemyKind Kind;
    private float _side = 1f, _gap;
    private Vector2 _aim;
    private float _key;
    private Spring _thumb;

    private EnemyWear _wear;
    internal static string Drawing(EnemyKind kind) => kind switch
    {
        EnemyKind.Spammer => "enemy_popup", EnemyKind.Eye => "enemy_eye", EnemyKind.Gate => "enemy_gate", EnemyKind.Miner => "enemy_bin", _ => "enemy_lock"
    };

    internal virtual void Dress() => _wear = Visual.Dress(Drawing(Kind));

    // Calm, warning and firing pose of the worn object.
    private void Pose(string pose = "normal")
    {
        _wear.State = pose;
        Visual.Kick();
    }

    // The moving parts tell where the attack goes: the lens looks at the pointer, the head on the bar shows the gap.
    private void LateUpdate()
    {
        if (!_wear || CurrentState == EnemyState.Die) return;
        switch (Kind)
        {
            case EnemyKind.Eye:
                _wear.Look = (Pointer - Me).normalized * (CurrentState == EnemyState.Idle ? .6f : 1f);
                break;
            case EnemyKind.Gate:
                float goal = CurrentState == EnemyState.Idle ? Mathf.Sin(Time.time * 1.7f) * .6f : _gap;
                _wear.Slide = _thumb.Step(goal, 2.6f, .5f, Time.deltaTime) * VirusTuning.I.GateSlide;
                _wear.Side = _side;
                break;
            case EnemyKind.Lock:
                _wear.Spin = _key;
                break;
        }
    }

    // What this one throws.
    protected virtual Shooter Arm(bool wall = false) =>
        new(Kind == EnemyKind.Lock ? ShotShape.Star : wall ? ShotShape.Arrow : ShotShape.Cross, transform, wall ? "by.wall" : "by.bullet");
    protected override string By => "by.enemy";

    protected VirusTuning.KindStats Tuning => VirusTuning.I.Of(Kind);
    protected override float ChaseTime => Tuning.Rest;
    protected override float WarningTime => Tuning.Warning;
    protected Vector2 Me => Body.position;
    protected static Vector2 Pointer => CursorManager.Instance.transform.position;

    // The padlock can only be cut while it is open, which is while it shoots.
    protected override bool Vulnerable => Kind != EnemyKind.Lock || CurrentState != EnemyState.Idle;

    protected virtual void FixedUpdate()
    {
        if (IsPassive || !Room || CurrentState != EnemyState.Idle || !CursorManager.CombatActive) return;
        Vector2 gap = Pointer - Me, toward = gap.normalized, tangent = Vector2.Perpendicular(toward);
        Vector2 probe = Me + tangent * (_side * .4f);
        if ((probe - InBounds(probe)).sqrMagnitude > .01f || (Room.Layout && Room.Layout.Solid(probe, .5f))) _side = -_side;
        Steer(toward * Mathf.Clamp(gap.magnitude - Tuning.Distance, -1f, 1f) + tangent * (_side * .7f), Tuning.Speed);
    }

    protected override void StartPreAttack()
    {
        _aim = InBounds(Pointer);
        switch (Kind)
        {
            case EnemyKind.Spammer:
                Pose("warn");
                break;
            case EnemyKind.Eye:
                Pose("warn");
                Fx.Line(Me, Me + (Pointer - Me).normalized * 12f, .07f, WarningTime);
                break;
            case EnemyKind.Lock:
                Pose("warn");
                _key = 0f;
                break;
            case EnemyKind.Miner:
                Pose("warn");
                Fx.Marker(_aim, .8f, WarningTime);
                break;
            case EnemyKind.Gate:
                _side = Random.value < .5f ? -1 : 1;
                _gap = Random.Range(-2f, 2f);
                Pose("warn");
                WarnWall(Room, _side, _gap, 2.1f, WarningTime);
                break;
        }
    }

    // Shows the wall where it will start, with its gap left open.
    protected static void WarnWall(Room room, float side, float gapY, float gap, float time)
    {
        Vector2 foot = (Vector2)room.transform.position + new Vector2(side * 7.1f, 0f);
        Fx.Line(foot + Vector2.down * 3.7f, foot + Vector2.up * (gapY - gap * .5f), .22f, time);
        Fx.Line(foot + Vector2.up * (gapY + gap * .5f), foot + Vector2.up * 3.7f, .22f, time);
    }

    protected override void UpdatePreAttack(float progress) => Visual.Warning = progress;

    protected override void StartAttack()
    {
        Visual.Warning = 0f;
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        yield return Attack();
        EndAttack();
    }

    protected virtual IEnumerator Attack()
    {
        int damage = Stats.CurrentDamage;
        switch (Kind)
        {
            case EnemyKind.Spammer:
                Shoot();
                Bullets.I.Ring(Me, 12, 3f, damage, Random.value, false, Arm());
                Pose();
                break;
            case EnemyKind.Eye:
                for (int i = 0; i < 3; i++)
                {
                    Shoot();
                    Bullets.I.Fan(Me, Pointer - Me, 3, 15f, 6f, damage, Arm());
                    yield return new WaitForSeconds(.25f);
                }
                Pose();
                break;
            case EnemyKind.Gate:
                Shoot();
                Bullets.I.Wall(Room, (int)_side, _gap, 2.1f, 3f, damage, Arm(true));
                yield return new WaitForSeconds(.35f);
                Pose();
                break;
            case EnemyKind.Miner:
                Shoot();
                Bullets.I.Mine(_aim, damage, transform);
                Bullets.I.Mine(InBounds(Me + Random.insideUnitCircle * 2.5f), damage, transform);
                Bullets.I.Mine((Vector2)Room.transform.position + new Vector2(Random.Range(-5f, 5f), Random.Range(-2f, 2f)), damage, transform);
                Pose("empty");
                yield return new WaitForSeconds(.8f);
                Pose();
                break;
            case EnemyKind.Lock:
                float start = Random.value * 360f;
                for (int i = 0; i < 18; i++)
                {
                    if (i % 4 == 0) Shoot();
                    _key = start + i * 17f;
                    Bullets.I.Ring(Me, 2, 2.8f, damage, (start + i * 17f) / 180f, false, Arm());
                    yield return new WaitForSeconds(.11f);
                }
                Pose("open");
                yield return new WaitForSeconds(.9f);
                Pose();
                break;
        }
    }

    protected void Shoot()
    {
        Visual.Kick();
        LevelAudio.Instance.PlayProjectileThrow();
    }
}

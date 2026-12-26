using System.Collections;
using UnityEngine;

// The shooting windows of the virus. Each kind has one readable pattern.
public class PatternEnemy : BaseEnemyManager
{
    public EnemyKind Kind;
    private float _side = 1f, _gap;
    private Vector2 _aim;
    private float _key, _frameAt;
    private Spring _thumb;

    // ------------------------------------------------ the three that do not go at once

    // Padlock: one bolt for each time it opens. Advert: shrinks into the taskbar once. Bin: keeps the first one that dies beside it.
    internal int Bolts;
    internal bool ComesBack, Eats;
    private int _bolts;
    private bool _shut, _minimized;
    private float _backAt, _sureUntil;
    internal override bool Minimized => _minimized;
    internal override EnemyKind Kin => Kind;
    private Transform _button;
    private readonly System.Collections.Generic.List<GameObject> _bars = new();

    internal void Bolt(int count)
    {
        Bolts = _bolts = count;
        for (int i = 0; i < count; i++)
        {
            var bar = new GameObject("Bolt").transform;
            bar.SetParent(transform, false);
            bar.localPosition = new Vector3((i - (count - 1) * .5f) * .42f, -1.02f);
            VirusDirector.Quad(bar, UiKit.Ink, "MidgroundUp", 24, Vector2.zero, new Vector2(.38f, .3f));
            VirusDirector.Quad(bar, new Color32(255, 214, 64, 255), "MidgroundUp", 25, Vector2.zero, new Vector2(.28f, .2f));
            _bars.Add(bar.gameObject);
        }
    }

    protected override int Bound(int damage)
    {
        if (Bolts <= 1) return damage;
        // One opening costs one bolt at most.
        return Mathf.Max(1, Mathf.Min(damage, Stats.CurrentHealth - Stats.MaxHealth * (_bolts - 1) / Bolts));
    }

    protected override void OnHurt()
    {
        if (Bolts <= 1 || _bolts <= 1 || Stats.CurrentHealth > Stats.MaxHealth * (_bolts - 1) / Bolts) return;
        _bolts--;
        _shut = true;
        var bar = _bars[_bolts];
        Fx.Chips(bar.transform.position, CursorManager.Instance.MoveDirection, 5, 70f, 6f, new Vector2(.3f, .5f), new Vector2(.6f, 1f));
        bar.SetActive(false);
        Sfx.Play(Sound.Thud, .4f, 1.4f);
        Visual.Kick(26f);
    }

    protected override bool Falls()
    {
        if (!ComesBack || _minimized) { Restore(); return true; }
        ComesBack = false;
        _minimized = true;
        _backAt = Time.time + VirusTuning.I.MinimizeTime;
        // The stroke that closed the window does not also hit the button.
        _sureUntil = Time.time + VirusTuning.I.MinimizeSure;
        StopAllCoroutines();
        base.EndAttack();
        Visual.Warning = 0f;
        Stats.CurrentHealth = 1;
        Visual.gameObject.SetActive(false);
        _button = new GameObject("Task button").transform;
        _button.SetParent(transform, false);
        VirusDirector.Quad(_button, UiKit.Ink, "MidgroundUp", 22, Vector2.zero, new Vector2(1.86f, .56f));
        VirusDirector.Plate(_button, "taskbar button", new Vector4(30, 30, 30, 30), .4f, "MidgroundUp", 23, Vector2.zero, new Vector2(1.76f, .46f));
        VirusDirector.Text(_button, Localization.Get("ad.back"), Color.white, "MidgroundUp", 24, Vector2.zero, new Vector2(1.6f, .4f), 2.2f, TMPro.TextAlignmentOptions.Center);
        Fx.Puffs(transform.position, 0f, .8f);
        Sfx.Play(Sound.Swoosh, .4f, 1.5f);
        return false;
    }

    private void Restore()
    {
        if (_button) Destroy(_button.gameObject);
        Visual.gameObject.SetActive(true);
    }

    private void Update2()
    {
        if (!_minimized || !_button) return;
        float left = _backAt - Time.time, near = 1f - Mathf.Clamp01(left / VirusTuning.I.MinimizeTime);
        // Shakes harder the closer it is to opening again.
        _button.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * (10f + 22f * near)) * (2f + 9f * near) * Juice.Motion);
        _button.localScale = Vector3.one * (1f + .25f * near);
        if (left > 0f) return;
        _minimized = false;
        Restore();
        Stats.CurrentHealth = Mathf.RoundToInt(Stats.MaxHealth * VirusTuning.I.MinimizeBack);
        Visual.ShowHealth(Left);
        Visual.Kick(26f);
        Fx.Puffs(transform.position, 0f, .8f);
        Sfx.Play(Sound.Pop, .5f, .8f);
    }

    private static readonly System.Collections.Generic.List<PatternEnemy> _eaters = new();

    internal static PatternEnemy Bin(Room room, BaseEnemyManager dead)
    {
        if (dead.Small || dead is BossEnemy) return null;
        foreach (var bin in _eaters)
            if (bin && bin != dead && bin.Eats && bin.Room == room && bin.CurrentState != EnemyState.Die) return bin;
        return null;
    }

    // On its way into the bin. Falls off with the bin when that is cut first.
    private Fx.Bit _meal;

    private void OnDestroy()
    {
        _eaters.Remove(this);
        if (_meal != null) Fx.Release(ref _meal);
    }

    internal void Eat() { Eats = true; _eaters.Add(this); }

    // Whole, with its face untouched. Cut the bin first and nothing comes back.
    internal void Swallow(BaseEnemyManager dead, Sprite face, float size)
    {
        Eats = false;
        var kind = dead is PatternEnemy other ? other.Kind : dead is RangedEnemyManager ? EnemyKind.Thrower : EnemyKind.Hunter;
        StartCoroutine(Digest(dead.transform.position, kind, face, size));
    }

    private IEnumerator Digest(Vector2 from, EnemyKind kind, Sprite face, float size)
    {
        _meal = Fx.Hold(face, from, 12);
        for (float t = 0f; t < 1f && _meal != null; t += Time.deltaTime / .42f)
        {
            Vector2 mouth = Me + Vector2.up * .7f;
            _meal.View.transform.position = Vector2.Lerp(from, mouth, t * t) + Vector2.up * (Mathf.Sin(t * Mathf.PI) * 1.1f);
            _meal.View.transform.localScale = Vector3.one * (size * Mathf.Lerp(1f, .3f, t * t));
            yield return null;
        }
        if (_meal != null) Fx.Release(ref _meal);
        Sfx.Play(Sound.Thud, .4f, .8f);
        Visual.Blow(9f);
        Visual.Kick(28f);
        GameFeel.Instance.Number(Me + Vector2.up * 1.2f, Localization.Get("bin.kept"), NumberKind.Hit);
        float wait = VirusTuning.I.BinKeeps;
        for (float t = 0f, next = 0f; t < wait; t += Time.deltaTime)
        {
            if (t > next) { next = t + Mathf.Lerp(.9f, .25f, t / wait); Visual.Kick(12f + 10f * t / wait); }
            yield return null;
        }
        if (CurrentState == EnemyState.Die || Room.Status == RoomStatus.cleared) yield break;
        Vector2 out_ = InBounds(Me + (Me - Pointer).normalized * 1.6f);
        Visual.Blow(-7f);
        Fx.Puffs(out_, 0f, .9f);
        Sfx.Play(Sound.Pop, .5f, .7f);
        var back = Room.Reinforce(kind, out_, true);
        back.Small = true;
        back.Halve();
    }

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
        Update2();
        if (!_wear || CurrentState == EnemyState.Die) return;
        var walk = VirusTuning.I.Second;
        if (Kind == EnemyKind.Spammer) Walk(walk.AdWalk);
        else if (Kind == EnemyKind.Miner) Walk(walk.BinWalk);
        else if (Kind == EnemyKind.Lock) Walk(walk.LockWalk);
        switch (Kind)
        {
            case EnemyKind.Eye:
                // Eight pictures a second, like the cameras of that time.
                if (Time.time < _frameAt) break;
                _frameAt = Time.time + .125f;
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
    protected override float ChaseTime => Tuning.Rest * VirusTuning.I.RestNow;
    protected override float WarningTime => Tuning.Warning;
    protected Vector2 Me => Body.position;
    protected static Vector2 Pointer => CursorManager.Instance.transform.position;

    // The padlock can only be cut while it is open, which is while it shoots.
    protected override bool Vulnerable => Time.time >= _sureUntil && (Kind != EnemyKind.Lock || CurrentState != EnemyState.Idle && !_shut);
    // Bolts count its health themselves.
    protected override bool ShowsHealth => Bolts <= 1 && !_minimized;
    protected override bool InRange => !_minimized;
    protected override bool Pushable => !_minimized && base.Pushable;

    protected virtual void FixedUpdate()
    {
        if (IsPassive || !Room || _minimized || CurrentState != EnemyState.Idle || !CursorManager.CombatActive) return;
        Vector2 gap = Pointer - Me, toward = gap.normalized, tangent = Vector2.Perpendicular(toward);
        Vector2 probe = Me + tangent * (_side * .4f);
        if ((probe - InBounds(probe)).sqrMagnitude > .01f || (Room.Layout && Room.Layout.Solid(probe, .5f))) _side = -_side;
        Steer(toward * Mathf.Clamp(gap.magnitude - Tuning.Distance, -1f, 1f) + tangent * (_side * .7f), Tuning.Speed);
    }

    protected override void StartPreAttack()
    {
        _aim = InBounds(Pointer);
        _shut = false;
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

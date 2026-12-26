using System.Collections;
using UnityEngine;

// The last lock of each level. Three stages, each adds a pattern and tears the picture.
public sealed class BossEnemy : PatternEnemy
{
    private int _stage, _turn;
    private bool _dashing;
    private Vector2 _anchor;
    private static int Level => VirusTuning.LevelIndex;

    internal static BossEnemy Current { get; private set; }
    internal float Health01 => Mathf.Clamp01((float)Stats.CurrentHealth / Stats.MaxHealth);
    internal string NameKey => "boss." + (Level + 1);
    private static readonly string[] Names = { "by.boss1", "by.boss2", "by.boss3", "by.boss4" };
    protected override string By => Names[Level];
    // The error throws warning signs, the wall its arrows. Hansette and the Shadow throw crosses.
    protected override Shooter Arm(bool wall = false) =>
        new(wall ? ShotShape.Arrow : Level == 0 ? ShotShape.Warn : ShotShape.Cross, transform, By);

    protected override bool Vulnerable => true;
    protected override bool IsDangerous => _dashing;
    protected override float HitCooldown => VirusTuning.I.BossHitCooldown;
    // The first warning waits until everybody has seen who it is.
    protected override float ChaseTime => Mathf.Max(Tuning.Rest * (1f - .2f * _stage), _turn == 0 ? VirusTuning.I.Fight.BossAlone : 0f);

    protected override bool Pushable => CurrentState == EnemyState.Idle;

    private void Start()
    {
        Current = this;
        if (Level == 3 && Juice.Motion > 0f) Visual.Tint = BossActs.Dark;
        _anchor = Me;
        Visual.Heavy = true;
        // First who it is, then the noise. Nobody is hurt or dazzled while they look.
        GameFeel.Instance.LeaveAlone(VirusTuning.I.Fight.BossAlone);
        Visual.Calm(VirusTuning.I.Fight.BossAlone);
        CursorManager.Instance.Spare(.5f);
        StartCoroutine(Arrive());
        Sfx.Play(Sound.Thud, .6f, .5f);
        BossActs.Clear();
        // The others were set down by somebody. Only the Shadow grows out of the last copy.
        if (Level != 1 && Juice.Motion > 0f) Visual.Stand();
        Visual.Blow(9f);
        Juice.Ring(Me, .16f);
    }

    private IEnumerator Arrive()
    {
        if (Level == 2 && Juice.Motion > 0f)
        {
            // The wall is laid: six courses from the bottom, the flames come last and shake it.
            for (int i = 1; i <= 6; i++)
            {
                Visual.Build(i / 6f);
                Sfx.Play(Sound.Thud, .2f, .8f + .08f * i, 0f, true);
                yield return new WaitForSeconds(.06f);
            }
            Visual.Blow(9f);
        }
        else if (Level == 3 && Juice.Motion > 0f)
        {
            // The rest of the change that began before it stood here: the colours come in three hard steps.
            var t = VirusTuning.I;
            float left = Mathf.Max(.09f, t.Fight.ShadowBirth - t.SpawnMarker - t.SpawnStagger);
            for (int i = 1; i <= 3; i++)
            {
                yield return new WaitForSeconds(left / 3f);
                Visual.Tint = Color.Lerp(BossActs.Dark, Color.white, i / 3f);
            }
            Visual.Blow(6f);
            yield return new WaitForSeconds(.12f);
        }
        while (GameFeel.BossAlone) yield return null;
        if (CurrentState == EnemyState.Die) yield break;
        Glitch.Kick(.7f, .2f);
        if (_stage == 0) RunHud.Say("boss");
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (Current == this) Current = null;
    }

    protected override void FixedUpdate()
    {
        if (!Room || CurrentState != EnemyState.Idle || !CursorManager.CombatActive) return;
        if (Level == 1) Mimic();
        if (Vector2.Distance(Me, _anchor) < .4f)
            _anchor = (Vector2)Room.transform.position + new Vector2(Random.Range(-2.6f, 2.6f), Random.Range(-1.3f, 1.3f));
        Steer((_anchor - Me).normalized, Tuning.Speed);
    }

    private Vector2 _seen;
    private float _seenAt = float.MaxValue, _looseAt;
    private readonly System.Collections.Generic.List<Transform> _bricks = new();
    private int _lost;

    // The Shadow stands the way the player last cut: a quarter second late, in three steps to each side.
    private void Mimic()
    {
        Vector2 stroke = CursorManager.Instance.LastStroke;
        // Counts from the first new cut. Counting again on every cut would never end while the player keeps moving.
        if (stroke != _seen && _seenAt == float.MaxValue) _seenAt = Time.time + .238f;
        _seen = stroke;
        if (Time.time < _seenAt || stroke.sqrMagnitude < 1f || Juice.Motion <= 0f) return;
        _seenAt = float.MaxValue;
        if (stroke.x < 0f) stroke = -stroke;
        Visual.Face = Mathf.Round(Mathf.Atan2(stroke.y, stroke.x) * Mathf.Rad2Deg / 30f) * 9f;
    }

    // A tenth of its health is a brick. They lie in a row at the gate until the wall takes them back.
    private void Crumble()
    {
        int lost = Mathf.FloorToInt((1f - Health01) * 10f);
        if (lost <= _lost) return;
        _lost = lost;
        if (_bricks.Count >= 5 || Juice.Motion <= 0f) return;
        var brick = BossActs.Brick(Visual.transform.parent, 20 + _bricks.Count * 2);
        _bricks.Add(brick);
        StartCoroutine(Fall(brick, new Vector2(-.76f + .38f * (_bricks.Count - 1), -1.36f)));
    }

    private static IEnumerator Fall(Transform brick, Vector2 to)
    {
        float scale = brick.localScale.x;
        for (float t = 0f; t < 1f && brick; t += Time.deltaTime / .24f)
        {
            brick.localPosition = new Vector3(Mathf.Lerp(0f, to.x, t), Mathf.Lerp(-.7f, to.y, t * t) + .5f * Mathf.Sin(t * Mathf.PI)) * scale;
            brick.localRotation = Quaternion.Euler(0f, 0f, -120f * (1f - t));
            yield return null;
        }
        if (!brick) yield break;
        brick.localPosition = to * scale;
        brick.localRotation = Quaternion.Euler(0f, 0f, to.x * 9f);
        Sfx.Play(Sound.Thud, .2f, 1.6f, 0f, true);
    }

    private IEnumerator Rebuild()
    {
        var bricks = _bricks.ToArray();
        _bricks.Clear();
        foreach (var brick in bricks)
        {
            Vector3 from = brick.localPosition;
            for (int i = 1; i <= 3 && brick; i++)
            {
                brick.localPosition = Vector3.Lerp(from, Vector3.zero, i / 3f);
                yield return new WaitForSeconds(.02f);
            }
            if (brick) Destroy(brick.gameObject);
            Sfx.Play(Sound.Tick, .3f, .7f, 0f, true);
        }
    }

    // Only for the boss test: straight to a stage, forwards or back.
    internal void Jump(int stage)
    {
        if (CurrentState == EnemyState.Die) return;
        Stats.CurrentHealth = Mathf.CeilToInt(Stats.MaxHealth * (stage == 0 ? 1f : stage == 1 ? .66f : .33f));
        Visual.ShowHealth(Health01);
        _stage = Mathf.Max(0, stage - 1);
        if (stage == 0) Draw();
        else OnHurt();
    }

    protected override void OnHurt()
    {
        int stage = Health01 < .34f ? 2 : Health01 < .67f ? 1 : 0;
        if (CurrentState != EnemyState.Die && !GameFeel.BossAlone)
        {
            if (Level == 2) Crumble();
            if (Level == 0 && Juice.Motion > 0f && Time.time > _looseAt)
            {
                _looseAt = Time.time + .5f;
                GameFeel.Instance.StartCoroutine(BossActs.Loose(Me, CursorManager.Instance.MoveDirection.normalized));
            }
        }
        if (stage <= _stage || CurrentState == EnemyState.Die) return;
        _stage = stage;
        Bullets.I.Clear();
        Glitch.Kick(1f, .55f);
        Room.Decay.Pulse(.3f);
        GameFeel.Instance.PlayPhase();
        // Pressed flat by the blow, then it rises again.
        Visual.Blow(8f);
        if (Level == 2) StartCoroutine(Rebuild());
        Draw();
        RunHud.Say(stage == 1 ? "bossHalf" : "bossLast");
    }

    // ------------------------------------------------ how far each drawing reaches, measured on it

    // Units from the middle in sixteen directions: right first, then against the clock. Hers for a height of one.
    private static readonly float[]
        Error1 = { 1.61f, 1.29f, 1.07f, 1.42f, 1.57f, 1.76f, 1.78f, 1.82f, 1.59f, 1.65f, 1.47f, 1.63f, 1.64f, 2.07f, 2.22f, 2.07f },
        Error2 = { 1.57f, 1.51f, 1.3f, 1.12f, 1.31f, 1.86f, 2.3f, 2.4f, 2.15f, 2.01f, 1.78f, 1.76f, 2.37f, 2.69f, 2.63f, 2.19f },
        Error3 = { 1.81f, 1.68f, 1.63f, 1.37f, 1.55f, 1.65f, 1.77f, 1.63f, 1.59f, 1.69f, 1.74f, 1.91f, 1.86f, 2.24f, 2.46f, 2.31f },
        Shadow = { 1.15f, 1.22f, 1.41f, 1.53f, 1.6f, 1.49f, 1.41f, 1.23f, 1.12f, 1.05f, 1.13f, 1.47f, 1.59f, 1.47f, 1.17f, 1.06f },
        Wall = { 1.72f, 1.91f, 1.95f, 1.95f, 1.87f, 1.95f, 1.91f, 1.87f, 1.71f, 2.05f, 2.28f, 2.17f, 1.77f, 2.15f, 2.27f, 2.06f },
        Hers = { .21f, .28f, .33f, .37f, .41f, .4f, .38f, .3f, .2f, .19f, .33f, .43f, .47f, .44f, .34f, .21f };

    // The outer edge of the body in this direction. Degrees.
    internal float EdgeAt(float angle)
    {
        var edge = Level == 0 ? _stage == 0 ? Error1 : _stage == 1 ? Error2 : Error3 : Level == 1 ? Shadow : Level == 2 ? Wall : Hers;
        float at = Mathf.Repeat(angle - Visual.Face, 360f) / 22.5f;
        int from = (int)at % 16;
        return Mathf.Lerp(edge[from], edge[(from + 1) % 16], at - (int)at) * (Level == 3 ? Tall : 1f);
    }

    private float Tall => VirusTuning.I.Fight.HansetteTall[_stage];

    // Each stage has its own broken drawing. Hansette turns into her other self at the second one: white hair, purple skin.
    private void Draw()
    {
        string name = Level == 0 ? "boss_error" + (_stage > 0 ? "_" + (_stage + 1) : "") :
            Level == 1 ? _dashing ? "boss_shadow_hot" : "boss_shadow" : Level == 2 ? _stage > 0 ? "boss_firewall_2" : "boss_firewall" : null;
        if (name != null) Visual.Dress(name);
        else
        {
            bool other = _stage > 0 && VirusArt.I.HansetteBroken;
            Visual.Swap(other ? VirusArt.I.HansetteBroken : VirusArt.Get("uwu hans anime"), Tall);
            // Her other dress is black on a dark floor. The last form has a purple line instead of a white one, and a wider one.
            Visual.Line(_stage == 2 ? (Color)UiKit.Virus : Color.white, !other ? 0f : VirusTuning.I.Fight.HansetteLine * _stage);
        }
    }

    internal override void Dress() => Draw();

    protected override void StartPreAttack()
    {
        GameFeel.Instance.StartCoroutine(BossActs.Square(Me, 3.2f, WarningTime));
        // Breathes in. The attack breathes out.
        Sfx.Play(Sound.Swoosh, .4f, .55f);
    }

    protected override IEnumerator Attack()
    {
        int pattern = _turn++ % (2 + _stage);
        switch (Level)
        {
            case 0: // Error window
                if (pattern == 0) yield return Rings(1 + _stage, 16, 2.8f);
                else if (pattern == 1) yield return Fans(3, 3 + _stage * 2, 14f, 5f);
                else if (pattern == 2) yield return Walls(1, 2.4f);
                else yield return Spiral(2, 2.4f, 2.6f);
                break;
            case 1: // The Shadow repeats the player's own strokes
                if (pattern % 2 == 0) yield return CopyStroke(1 + Mathf.Min(1, _stage));
                else if (pattern == 1) yield return Rings(2, 16, 3f);
                else yield return Fans(3, 5, 13f, 5.5f);
                break;
            case 2: // Firewall
                if (pattern == 0) yield return Walls(2 + _stage, 2.1f);
                else if (pattern == 1) yield return Fans(4, 3, 16f, 6f);
                else if (pattern == 2) yield return Spiral(2, 2.6f, 2.7f);
                else yield return Mines(5);
                break;
            default: // Hansette
                if (_stage == 2 && _turn % 3 == 0) yield return Spiral(3, 3.4f, 2.5f);
                else if (pattern == 0) { yield return Rings(2, 22, 2.6f); yield return Fans(2, 3, 14f, 6f); }
                else if (pattern == 1) yield return Walls(3, 2.1f);
                else if (pattern == 2) yield return CopyStroke(2);
                else { yield return Mines(4); yield return Rings(1, 24, 2.6f); }
                break;
        }
        // Always an opening after a pattern.
        yield return new WaitForSeconds(.5f);
    }

    private IEnumerator Rings(int times, int count, float speed)
    {
        for (int i = 0; i < times; i++)
        {
            Visual.Kick();
            Bullets.I.Circle(this, Me, count, speed, Stats.CurrentDamage, i * .5f, i % 2 == 1, i % 2 == 1 ? new Shooter(ShotShape.Error, transform, By) : Arm());
            float grow = VirusTuning.I.Fight.RingGrow;
            yield return new WaitForSeconds(grow);
            // The sound belongs to the moment they fly.
            Shoot();
            yield return new WaitForSeconds(Mathf.Max(.05f, .55f - grow));
        }
    }

    private IEnumerator Fans(int times, int count, float spacing, float speed)
    {
        for (int i = 0; i < times; i++)
        {
            Fx.Line(Me, Me + (Pointer - Me).normalized * 11f, .06f, .22f);
            yield return new WaitForSeconds(.22f);
            Shoot();
            Bullets.I.Fan(Me, Pointer - Me, count, spacing, speed, Stats.CurrentDamage, Arm());
            yield return new WaitForSeconds(.16f);
        }
    }

    private IEnumerator Spiral(int arms, float time, float speed)
    {
        float angle = Random.value * 360f, spin = Random.value < .5f ? -13f : 13f;
        int steps = Mathf.RoundToInt(time / .12f);
        for (int i = 0; i < steps; i++)
        {
            if (i % 4 == 0) Shoot();
            Bullets.I.Circle(this, Me, arms, speed, Stats.CurrentDamage, angle * arms / 360f, false, Arm());
            angle += spin;
            yield return new WaitForSeconds(.12f);
        }
        yield return new WaitForSeconds(.9f);
    }

    private IEnumerator Walls(int times, float gap)
    {
        int side = Random.value < .5f ? -1 : 1;
        float y = Random.Range(-1.6f, 1.6f);
        for (int i = 0; i < times; i++)
        {
            WarnWall(Room, side, y, gap, .8f);
            yield return new WaitForSeconds(.8f);
            Shoot();
            Bullets.I.Wall(Room, side, y, gap, 3f, Stats.CurrentDamage, Arm(true));
            // The next gap is always reachable from this one.
            y = Mathf.Clamp(y + Random.Range(-1.9f, 1.9f), -2.2f, 2.2f);
            side = -side;
        }
    }

    private IEnumerator Mines(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Shoot();
            Vector2 at = i % 2 == 0 ? InBounds(Pointer) :
                (Vector2)Room.transform.position + new Vector2(Random.Range(-5f, 5f), Random.Range(-2.2f, 2.2f));
            Bullets.I.Mine(at, Stats.CurrentDamage, transform);
            yield return new WaitForSeconds(.28f);
        }
        yield return new WaitForSeconds(.8f);
    }

    // Your last stroke comes back at you.
    private IEnumerator CopyStroke(int times)
    {
        for (int n = 0; n < times; n++)
        {
            Vector2 stroke = CursorManager.Instance.LastStroke;
            if (stroke.magnitude < 2f) stroke = (Pointer - Me).normalized * 5f;
            Vector2 centre = Room.transform.position;
            Vector2 target = Me + Vector2.ClampMagnitude(stroke, 7f) - centre;
            target = centre + new Vector2(Mathf.Clamp(target.x, -6.4f, 6.4f), Mathf.Clamp(target.y, -2.8f, 2.8f));
            // It turns to its way at once and draws back in the last quarter second.
            Vector2 way = (target - Me).normalized;
            float warn = Mathf.Max(.5f, VirusTuning.I.Fight.DashWarn);
            float face = Level == 1 ? Mathf.DeltaAngle(-90f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg) : 0f;
            Visual.Face = face;
            GameFeel.Instance.StartCoroutine(BossActs.Road(Me, target, HitRadius * 2f, warn, Visual.Portrait, Visual.Size, face));
            yield return new WaitForSeconds(warn - .25f);
            Visual.Reach = way * -.25f;
            yield return new WaitForSeconds(.25f);
            Visual.Reach = Vector2.zero;
            Visual.Dash = way;
            _dashing = true;
            if (Level == 1) Draw();
            LevelAudio.Instance.PlayEnemyDash();
            Vector2 side = Vector2.Perpendicular((target - Me).normalized);
            float shed = 0f, step = 11f * Time.fixedDeltaTime;
            int limit = Mathf.CeilToInt(Vector2.Distance(Me, target) / step) + 4;
            for (int i = 0; i < limit && Vector2.Distance(Me, target) > .05f; i++)
            {
                yield return new WaitForFixedUpdate();
                Body.MovePosition(Vector2.MoveTowards(Me, target, step));
                shed += step;
                if (shed < 1.3f) continue;
                shed = 0f;
                Bullets.I.Fire(Me, side * 2.5f, Stats.CurrentDamage, false, 0f, Arm());
                Bullets.I.Fire(Me, side * -2.5f, Stats.CurrentDamage, false, 0f, Arm());
            }
            _dashing = false;
            Visual.Dash = Vector2.zero;
            Visual.Blow(5f);
            Juice.Ring(Me, .05f);
            if (Level == 1) Draw();
            Visual.Face = 0f;
            yield return new WaitForSeconds(.35f);
        }
    }
}

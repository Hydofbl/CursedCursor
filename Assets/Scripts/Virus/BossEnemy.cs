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

    protected override bool Vulnerable => true;
    protected override bool IsDangerous => _dashing;
    protected override float HitCooldown => VirusTuning.I.BossHitCooldown;
    protected override float ChaseTime => Tuning.Rest * (1f - .2f * _stage);

    private void Start()
    {
        Current = this;
        _anchor = Me;
        Visual.Heavy = true;
        // First who it is, then the noise. Nobody is hurt or dazzled while they look.
        Visual.Calm(.5f);
        CursorManager.Instance.Spare(.5f);
        StartCoroutine(Arrive());
        Sfx.Play(Sound.Thud, .6f, .5f);
        BossActs.Clear();
        // The others were set down by somebody. Only the Shadow grows out of the last copy.
        if (Level != 1 && Juice.Motion > 0f) Visual.Stand();
        Visual.Blow(9f);
        Juice.Ring(Me, .16f);
        RunHud.Say("boss");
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
        else yield return new WaitForSeconds(.33f);
        Glitch.Kick(.7f, .2f);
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

    protected override void OnHurt()
    {
        int stage = Health01 < .34f ? 2 : Health01 < .67f ? 1 : 0;
        if (CurrentState != EnemyState.Die)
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

    // Each stage has its own broken drawing. Hansette is the artist's and only changes at the end.
    private void Draw()
    {
        string name = Level == 0 ? "boss_error" + (_stage > 0 ? "_" + (_stage + 1) : "") :
            Level == 1 ? _dashing ? "boss_shadow_hot" : "boss_shadow" : Level == 2 ? _stage > 0 ? "boss_firewall_2" : "boss_firewall" : null;
        if (name != null) Visual.Dress(name);
        else if (_stage < 2 || !VirusArt.I.HansetteBroken) Visual.Swap(VirusArt.Get("uwu hans anime"), 3.1f);
        else Visual.Swap(VirusArt.I.HansetteBroken, 3.1f);
    }

    internal override void Dress() => Draw();

    protected override void StartPreAttack()
    {
        Fx.Marker(Me, 3.2f, WarningTime);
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
            Shoot();
            Bullets.I.Ring(Me, count, speed, Stats.CurrentDamage, i * .5f, i % 2 == 1);
            yield return new WaitForSeconds(.55f);
        }
    }

    private IEnumerator Fans(int times, int count, float spacing, float speed)
    {
        for (int i = 0; i < times; i++)
        {
            Fx.Line(Me, Me + (Pointer - Me).normalized * 11f, .06f, .22f);
            yield return new WaitForSeconds(.22f);
            Shoot();
            Bullets.I.Fan(Me, Pointer - Me, count, spacing, speed, Stats.CurrentDamage);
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
            Bullets.I.Ring(Me, arms, speed, Stats.CurrentDamage, angle * arms / 360f);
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
            Bullets.I.Wall(Room, side, y, gap, 3f, Stats.CurrentDamage);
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
            Bullets.I.Mine(at, Stats.CurrentDamage);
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
            Fx.Line(Me, target, .5f, .6f);
            // It turns to its way at once and draws back in the last quarter second.
            Vector2 way = (target - Me).normalized;
            if (Level == 1) Visual.Face = Mathf.DeltaAngle(-90f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
            yield return new WaitForSeconds(.35f);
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
                Bullets.I.Fire(Me, side * 2.5f, Stats.CurrentDamage);
                Bullets.I.Fire(Me, side * -2.5f, Stats.CurrentDamage);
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

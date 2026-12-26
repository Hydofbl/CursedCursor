using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// What an enemy learns when half of its health is gone. One rule for each kind, and only one of them at a time in a room.
public sealed class SecondState : MonoBehaviour
{
    private static VirusTuning.SecondTuning T => VirusTuning.I.Second;
    private static SecondState _turn;
    private static readonly HashSet<EnemyKind> _told = new();
    private BaseEnemyManager _me;
    private EnemyKind _kind;
    private EnemyState _last;
    private float _openUntil, _nextAt;
    private bool _busy, _full;
    private readonly List<GameObject> _things = new();
    private Vector2 Me => _me.transform.position;
    private static Vector2 Pointer => CursorManager.Instance.transform.position;
    private static bool Cutting => CursorManager.Instance.StrokeStart != CursorManager.Instance.StrokeEnd && CursorManager.Instance.StrokeSpeed > 5f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() { _turn = null; _told.Clear(); }

    internal static void NewRun() => _told.Clear();

    private static int From(EnemyKind kind) => kind switch
        { EnemyKind.Spammer => T.AdvertFrom, EnemyKind.Hunter or EnemyKind.Thrower => T.FromLevel.x, EnemyKind.Eye or EnemyKind.Gate or EnemyKind.Miner => T.FromLevel.y, _ => T.FromLevel.z };

    private static string Name(EnemyKind kind) => kind switch
        { EnemyKind.Hunter => "hunter", EnemyKind.Thrower => "thrower", EnemyKind.Spammer => "ad", EnemyKind.Eye => "eye", EnemyKind.Gate => "scroll", EnemyKind.Miner => "bin", _ => "lock" };

    // Called when it was hurt.
    internal static void Try(BaseEnemyManager enemy)
    {
        if (enemy.Second || enemy.Small || enemy is BossEnemy || enemy.Left >= T.Below || enemy.CurrentState == EnemyState.Die) return;
        var kind = enemy.Kin;
        if (VirusTuning.LevelIndex + 1 < From(kind)) return;
        var made = enemy.Second = enemy.gameObject.AddComponent<SecondState>();
        made._me = enemy;
        made._kind = kind;
        made._nextAt = Time.time + .6f;
        string text = kind == EnemyKind.Spammer ? "ad.back" : "enemy." + Name(kind) + ".two";
        GameFeel.Instance.Number(made.Me + Vector2.up * (enemy.HitRadius + .7f), Localization.Get(text), NumberKind.Curse);
        if (kind == EnemyKind.Spammer) made.Shield();
    }

    // The joke waits until the fight is over.
    private void Joke()
    {
        if (_told.Add(_kind)) RunHud.After("enemy." + Name(_kind) + ".joke");
    }

    // One rule in a room, and none in a full one.
    internal bool Claim()
    {
        if (_turn && _turn != this || Bullets.I.Count > T.MostShots) return false;
        _turn = this;
        return true;
    }

    internal void Release() { if (_turn == this) _turn = null; }
    internal void ReleaseIn(float seconds) => StartCoroutine(Later(seconds));
    private IEnumerator Later(float seconds) { yield return new WaitForSeconds(seconds); Release(); }

    private Transform Thing(string name)
    {
        var thing = new GameObject(name);
        _things.Add(thing);
        return thing.transform;
    }

    private void Tidy(Transform thing)
    {
        if (!thing) return;
        _things.Remove(thing.gameObject);
        Destroy(thing.gameObject);
    }

    private void OnDestroy()
    {
        Release();
        foreach (var thing in _things) if (thing) Destroy(thing);
        if (_chained) _chained.Chained = null;
    }

    private void Update()
    {
        if (!CursorManager.CombatActive || _me.CurrentState == EnemyState.Die || _me.Minimized) return;
        var state = _me.CurrentState;
        bool ended = _last == EnemyState.Attack && state == EnemyState.Idle;
        _last = state;
        if (_kind == EnemyKind.Spammer) Turn();
        if (_busy || !ended && Time.time < _nextAt || state != EnemyState.Idle) return;
        IEnumerator act = _kind switch
        {
            EnemyKind.Eye when Time.time >= _nextAt => Watch(), EnemyKind.Gate when ended => Page(),
            EnemyKind.Miner when ended => Suck(), EnemyKind.Lock when Time.time >= _nextAt => Chain(), _ => null
        };
        if (act != null && Claim()) StartCoroutine(Do(act));
    }

    private IEnumerator Do(IEnumerator act)
    {
        _busy = true;
        yield return act;
        _busy = false;
        _nextAt = Time.time + T.Every;
        Release();
    }

    // ------------------------------------------------ what the cuts ask

    internal int Scale(int damage)
    {
        if (Time.time < _openUntil) return Mathf.RoundToInt(damage * T.OpenTimes);
        if (!_full) return damage;
        // A full bin bursts in its own hands.
        _full = false;
        StopAllCoroutines();
        _busy = false;
        _nextAt = Time.time + T.Every;
        Release();
        Tidy(_funnel);
        Fx.Puffs(Me, 0f, 1.6f);
        Fx.Chips(Me, Vector2.up, 12, 180f, 8f, new Vector2(.4f, .7f), new Vector2(.8f, 1.3f));
        Sfx.Play(Sound.Thud, .6f, .7f);
        Joke();
        return damage + Mathf.RoundToInt(_me.MostHealth * T.Burst);
    }

    // Does something stand between the sword and this body?
    internal static bool Blocks(BaseEnemyManager enemy, Vector2 touch, Vector2 from)
    {
        if (enemy.Chained) return true;
        var it = enemy.Second;
        if (!it || !it._shield || !it._shield.gameObject.activeSelf) return false;
        Vector2 way = from - it.Me;
        if (way.sqrMagnitude < .01f) way = touch - it.Me;
        if (Mathf.Abs(Mathf.DeltaAngle(it._facing, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg)) > T.ShieldArc * .5f) return false;
        it._shieldKick.Speed += 9f;
        return true;
    }

    // ------------------------------------------------ hunter: runs too far

    internal float Overshoot => T.Overshoot;

    internal void Crash(Vector2 way)
    {
        _openUntil = Time.time + T.Stun;
        _me.Daze(T.Stun);
        Fx.Chips(Me, -way, 8, 70f, 7f, new Vector2(.3f, .5f), new Vector2(.6f, 1f));
        Fx.Puffs(Me, 0f, .9f);
        Juice.Ring(Me, .04f);
        Sfx.Play(Sound.Thud, .6f, .8f);
        Joke();
        Release();
    }

    // ------------------------------------------------ advert: one window between itself and the sword

    private Transform _shield;
    private float _facing;
    private Spring _shieldKick;

    private void Shield()
    {
        _shield = Thing("Shield window");
        Vector2 size = new(1.7f, .62f);
        VirusDirector.Paper(_shield, UiKit.Paper, "MidgroundUp", 26, size, .3f);
        VirusDirector.Plate(_shield, "literally bos frame", new Vector4(40f, 40f, 40f, 122f), .3f, "MidgroundUp", 27, Vector2.zero, size);
        _facing = Angle(Pointer - Me);
        Sfx.Play(Sound.Pop, .5f, .9f);
    }

    private static float Angle(Vector2 way) => Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg;

    private void Turn()
    {
        // Down while it shoots: that is the moment.
        bool up = _me.CurrentState != EnemyState.Attack && Time.time > _downUntil;
        if (_me.CurrentState == EnemyState.Attack) _downUntil = Time.time + T.ShieldDown;
        if (_shield.gameObject.activeSelf != up)
        {
            _shield.gameObject.SetActive(up);
            Sfx.Play(up ? Sound.Pop : Sound.Swoosh, .4f, up ? 1f : 1.4f);
            _shieldKick.Speed += up ? 8f : 0f;
        }
        if (!up) return;
        float goal = Angle(Pointer - Me), off = Mathf.DeltaAngle(_facing, goal);
        _facing = Mathf.MoveTowardsAngle(_facing, goal, T.ShieldTurn * Time.deltaTime);
        float kick = _shieldKick.Step(0f, 5f, .35f, Time.deltaTime);
        Vector2 way = Quaternion.Euler(0f, 0f, _facing) * Vector2.right;
        // Leans ahead to where it is going to turn.
        _shield.SetPositionAndRotation(Me + way * (_me.HitRadius + .45f - .12f * kick), Quaternion.Euler(0f, 0f, _facing - 90f + Mathf.Clamp(off, -14f, 14f)));
        _shield.localScale = new Vector3(1f + .08f * kick, 1f - .08f * kick, 1f);
    }
    private float _downUntil;

    // ------------------------------------------------ camera: a cone that records

    private LineRenderer Stroke(Transform parent, int points, float width, Color color, int order)
    {
        var line = new GameObject("Line").AddComponent<LineRenderer>();
        line.transform.SetParent(parent, false);
        line.useWorldSpace = false;
        line.positionCount = points;
        line.startWidth = line.endWidth = width;
        line.sharedMaterial = _me.GetComponentInChildren<SpriteRenderer>().sharedMaterial;
        line.startColor = line.endColor = color;
        line.sortingLayerName = "MidgroundUp";
        line.sortingOrder = order;
        line.numCornerVertices = 2;
        return line;
    }

    private IEnumerator Watch()
    {
        const int arc = 12;
        var root = Thing("Camera cone");
        var lines = new[] { Stroke(root, arc + 3, .14f, UiKit.Ink, -4), Stroke(root, arc + 3, .07f, Color.white, -3) };
        var hatch = new LineRenderer[5];
        for (int i = 0; i < hatch.Length; i++) hatch[i] = Stroke(root, 7, .04f, new Color(1f, 1f, 1f, .45f), -5);
        float half = T.ConeAngle * .5f, facing = Angle(Pointer - Me), inside = 0f;
        for (float t = 0f; t < T.ConeTime && _me.CurrentState != EnemyState.Die; t += Time.deltaTime)
        {
            float open = Mathf.Clamp01(t / .25f), far = T.ConeFar * (open + Mathf.Sin(open * Mathf.PI) * .08f);
            facing = Mathf.MoveTowardsAngle(facing, Angle(Pointer - Me), T.ConeTurn * Time.deltaTime);
            root.position = Me;
            Vector2 way(float angle, float r) => (Vector2)(Quaternion.Euler(0f, 0f, facing + angle) * Vector2.right) * r;
            foreach (var line in lines)
            {
                line.SetPosition(0, Vector3.zero);
                for (int i = 0; i <= arc; i++) line.SetPosition(i + 1, way(Mathf.Lerp(-half, half, i / (float)arc), far));
                line.SetPosition(arc + 2, Vector3.zero);
            }
            for (int i = 0; i < hatch.Length; i++)
            {
                // The lines run outwards like a picture being read.
                float r = far * Mathf.Repeat((i + t * 1.6f) / hatch.Length, 1f);
                for (int p = 0; p < 7; p++) hatch[i].SetPosition(p, way(Mathf.Lerp(-half, half, p / 6f), r));
            }
            Vector2 to = Pointer - Me;
            bool seen = open >= 1f && to.magnitude < T.ConeFar && Mathf.Abs(Mathf.DeltaAngle(facing, Angle(to))) < half && Clear(to);
            inside = seen ? inside + Time.deltaTime : Mathf.Max(0f, inside - Time.deltaTime * 2f);
            lines[1].startWidth = lines[1].endWidth = .07f + .09f * Mathf.Clamp01(inside / T.ConeHold);
            if (inside >= T.ConeHold)
            {
                Sfx.Play(Sound.Message, .5f, 1.3f);
                GameFeel.Instance.Number(Pointer + Vector2.up * .9f, Localization.Get("enemy.eye.caught"), NumberKind.Curse);
                var friend = BaseEnemyManager.Nearest(_me.Room, Me, 20f, _me);
                if (!friend || friend is BossEnemy || friend.Minimized) friend = _me;
                if (friend != _me) Fx.Line(Me, friend.transform.position, .08f, .4f, Color.white);
                friend.Hurry();
                Joke();
                break;
            }
            yield return null;
        }
        Tidy(root);
    }

    private bool Clear(Vector2 to)
    {
        if (!_me.Room.Layout) return true;
        for (int i = 1; i < 8; i++) if (_me.Room.Layout.Solid(Me + to * (i / 8f), .05f)) return false;
        return true;
    }

    // ------------------------------------------------ scroll bar: turns the page under everybody

    private IEnumerator Page()
    {
        float way = Pointer.y > _me.Room.transform.position.y ? 1f : -1f;
        var root = Thing("Page");
        root.position = _me.Room.transform.position;
        // Two arrows at the sides, white: it is coming.
        for (int side = -1; side <= 1; side += 2)
            for (int i = 0; i < 3; i++)
            {
                var at = new Vector2(side * 6.4f, (i - 1) * 1.3f);
                for (int arm = -1; arm <= 1; arm += 2)
                    foreach (bool ink in new[] { true, false })
                    {
                        var bar = VirusDirector.Quad(root, ink ? UiKit.Ink : Color.white, "Foreground", ink ? 4 : 5, at + Vector2.right * (arm * .28f), ink ? new Vector2(.92f, .3f) : new Vector2(.8f, .18f));
                        bar.transform.localRotation = Quaternion.Euler(0f, 0f, -arm * way * 40f);
                    }
            }
        Sfx.Play(Sound.Swoosh, .4f, .6f);
        for (float t = 0f; t < T.PageWarn; t += Time.deltaTime)
        {
            root.position = _me.Room.transform.position + Vector3.up * (way * .3f * Mathf.Sin(Mathf.Repeat(t * 2f, 1f) * Mathf.PI));
            yield return null;
        }
        foreach (var other in BaseEnemyManager.In(_me.Room))
            if (other.Calm && Vector2.Distance((Vector2)other.transform.position + Vector2.up * (way * T.PageFar), Pointer) > T.PageFree)
                other.Taken((Vector2)other.transform.position + Vector2.up * (way * T.PageFar), T.PageTime);
        Sfx.Play(Sound.Swoosh, .6f, 1f);
        Fx.Stir(_me.Room.transform.position, Vector2.up * way, 6f);
        float gone = 0f;
        for (float t = 0f; t < T.PageTime; t += Time.deltaTime)
        {
            float k = Mathf.Clamp01((t + Time.deltaTime) / T.PageTime), to = T.PageFar * (1f - (1f - k) * (1f - k) * (1f - k));
            Bullets.I.Shift(Vector2.up * (way * (to - gone)), Pointer, T.PageFree);
            gone = to;
            root.position += Vector3.up * (way * 9f * Time.deltaTime);
            yield return null;
        }
        Tidy(root);
        Joke();
    }

    // ------------------------------------------------ bin: breathes in

    private Transform _funnel;

    private IEnumerator Suck()
    {
        _me.Rest(T.SuckWarn + T.SuckTime + .4f);
        _funnel = Thing("Pull");
        var rings = new LineRenderer[3];
        for (int i = 0; i < rings.Length; i++) { rings[i] = Stroke(_funnel, 25, .06f, Color.white, -4); }
        Sfx.Play(Sound.Swoosh, .5f, .5f);
        int eaten = 0;
        for (float t = 0f; t < T.SuckWarn + T.SuckTime; t += Time.deltaTime)
        {
            _funnel.position = Me;
            for (int i = 0; i < rings.Length; i++)
            {
                float r = T.SuckFar * (1f - Mathf.Repeat(t * .9f + i / 3f, 1f));
                for (int p = 0; p < 25; p++) rings[i].SetPosition(p, Quaternion.Euler(0f, 0f, p * 15f) * Vector2.right * r);
            }
            if (t > T.SuckWarn)
            {
                int now = Bullets.I.Pull(Me, T.SuckFar, 7f * Time.deltaTime);
                eaten += now;
                if (now > 0) { _me.Swell(-5f); Sfx.Play(Sound.Tick, .4f, .8f + .1f * eaten, 0f, true); }
                _full = eaten >= T.Full;
            }
            yield return null;
        }
        Tidy(_funnel);
        if (eaten == 0) yield break;
        // Everything it swallowed comes back as one.
        yield return new WaitForSeconds(.35f);
        _full = false;
        _me.Swell(8f);
        Bullets.I.Fire(Me, (Pointer - Me).normalized * 3f, _me.Damage, true, 0f, new Shooter(ShotShape.Error, _me.transform, "by.bullet"));
        Sfx.Play(Sound.Thud, .5f, .6f);
    }

    // ------------------------------------------------ padlock: chains a friend to itself

    private BaseEnemyManager _chained;

    private IEnumerator Chain()
    {
        BaseEnemyManager friend = null;
        float near = float.MaxValue;
        foreach (var other in BaseEnemyManager.In(_me.Room))
        {
            if (other == _me || other is BossEnemy || other.Kin == EnemyKind.Lock || other.Minimized || other.Chained) continue;
            float far = Vector2.Distance(other.transform.position, Me);
            if (far < near) { near = far; friend = other; }
        }
        if (!friend) yield break;
        for (float t = 0f; t < T.ChainWarn && friend; t += .1f)
        {
            Fx.Line(Me, friend.transform.position, .08f, .12f, Color.white);
            yield return new WaitForSeconds(.1f);
        }
        if (!friend || friend.CurrentState == EnemyState.Die) yield break;
        _chained = friend;
        friend.Chained = _me;
        Sfx.Play(Sound.Thud, .5f, 1.3f);
        var root = Thing("Chain");
        const int most = 40;
        var links = new SpriteRenderer[most];
        for (int i = 0; i < most; i++)
        {
            // The bow of the padlock itself, one this way, one the other, behind the heads.
            var link = links[i] = Grain.On(new GameObject("Link").AddComponent<SpriteRenderer>());
            link.transform.SetParent(root, false);
            link.sprite = VirusArt.Get("enemy_lock_back_r");
            link.sortingLayerName = "MidgroundUp";
            link.sortingOrder = -40 + i % 2;
            link.transform.localScale = Vector3.one * (.34f / Mathf.Max(link.sprite.bounds.size.x, link.sprite.bounds.size.y));
        }
        for (float t = 0f; t < T.ChainTime && friend && friend.CurrentState != EnemyState.Die; t += Time.deltaTime)
        {
            Vector2 a = Me, b = friend.transform.position;
            int count = Mathf.Clamp(Mathf.CeilToInt(Vector2.Distance(a, b) / .26f), 2, most);
            float sag = .35f + .08f * Mathf.Sin(t * 9f);
            for (int i = 0; i < most; i++)
            {
                bool on = i < count;
                float k = i / (float)(count - 1);
                Vector2 at = Vector2.Lerp(a, b, k) + Vector2.down * (sag * Mathf.Sin(k * Mathf.PI));
                var link = links[i];
                if (link.enabled != on) link.enabled = on;
                link.transform.position = at;
                link.transform.rotation = Quaternion.Euler(0f, 0f, Angle(b - a) + (i % 2 == 0 ? 90f : -90f));
            }
            Vector2 low = Vector2.down * (sag * .6f);
            if (Cutting && Crosses(CursorManager.Instance.StrokeStart, CursorManager.Instance.StrokeEnd, a + low, b + low))
            {
                for (int i = 1; i < 5; i++) Fx.Chips(Vector2.Lerp(a, b, i / 5f) + low, CursorManager.Instance.MoveDirection, 3, 60f, 6f, new Vector2(.3f, .5f), new Vector2(.5f, .9f));
                Sfx.Play(Sound.Cut, .6f, 1.2f);
                friend.Daze(.8f);
                Joke();
                break;
            }
            yield return null;
        }
        if (friend) friend.Chained = null;
        _chained = null;
        Tidy(root);
    }

    internal static bool Crosses(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        static float Side(Vector2 p, Vector2 q, Vector2 r) => (q.x - p.x) * (r.y - p.y) - (q.y - p.y) * (r.x - p.x);
        return Side(a, b, c) * Side(a, b, d) < 0f && Side(c, d, a) * Side(c, d, b) < 0f;
    }
}

using System.Collections.Generic;
using UnityEngine;

// Pooled one-shot sprites: broken pieces, clouds, attack lines and coins. Also moves the deaths and what they leave.
public sealed class Fx : MonoBehaviour
{
    internal sealed class Bit
    {
        public SpriteRenderer View;
        public Vector2 From, Velocity;
        // Only for what floats in the stream: where it is, how fast the stream carries it, how much of it is left.
        public Vector2 At, Drift;
        public float Left = 1f, Lane;
        public Vector3 Scale;
        public float Age, Life, Spin, Angle, Drag;
        public Color Color;
        public Mode Mode;
        public int Coins;
        public bool Own, Waits;
    }
    // Chip: flies, bounces once and lies still. Held: moved by whoever asked for it.
    internal enum Mode { Shard, Chip, Puff, Line, Fly, Marker, Missing, Held, Slit, River }

    internal static readonly Color32 Mint = new(159, 220, 195, 255), Danger = new(238, 34, 43, 255), Paper = new(244, 233, 216, 255);
    private static Fx _instance;
    private readonly List<Bit> _live = new(96);
    private readonly Stack<Bit> _pool = new(96);
    private readonly Deaths _deaths = new();
    private readonly Remains _remains = new();
    private Material _plain;
    private int _front;
    private static FightNumbers.Tuning T => VirusTuning.I.Fight;
    internal static Deaths Deaths => I._deaths;
    internal static Remains Remains => I._remains;

    private static Fx I => _instance ? _instance : _instance = new GameObject("Fx").AddComponent<Fx>();

    private void Awake() => _front = SortingLayer.NameToID("Foreground");

    private Bit Spawn(string sprite, Vector2 at, Color color, float life, Mode mode, int order) => Spawn(VirusArt.Get(sprite), at, color, life, mode, order);

    // Nice to have pieces stop at one number, everything at a higher one. A warning or a coin is never refused.
    private Bit Spawn(Sprite sprite, Vector2 at, Color color, float life, Mode mode, int order)
    {
        if (Floats(mode)) { if (_decor >= Cap) return null; _decor++; }
        if (_live.Count >= T.MostPieces) DropOldest();
        var bit = _pool.Count > 0 ? _pool.Pop() : new Bit();
        if (!bit.View)
        {
            bit.View = new GameObject("Bit").AddComponent<SpriteRenderer>();
            bit.View.transform.SetParent(transform, false);
            if (!_plain) _plain = Grain.On(bit.View).sharedMaterial;
        }
        var view = bit.View;
        view.gameObject.SetActive(true);
        view.enabled = true;
        view.sharedMaterial = _plain;
        view.SetPropertyBlock(null);
        view.sprite = sprite;
        view.drawMode = SpriteDrawMode.Simple;
        view.flipX = false;
        view.color = color;
        view.sortingLayerID = _front;
        view.sortingOrder = order;
        view.transform.SetPositionAndRotation(at, Quaternion.identity);
        view.transform.localScale = Vector3.one;
        bit.From = bit.At = at;
        bit.Drift = Vector2.zero;
        bit.Left = 1f;
        bit.Velocity = Vector2.zero;
        bit.Scale = Vector3.one;
        bit.Age = bit.Spin = bit.Angle = bit.Drag = 0f;
        bit.Life = life;
        bit.Color = color;
        bit.Mode = mode;
        bit.Coins = 0;
        bit.Own = bit.Waits = false;
        _live.Add(bit);
        return bit;
    }

    private void DropOldest()
    {
        for (int i = 0; i < _live.Count; i++)
        {
            if (_live[i].Mode is not (Mode.Shard or Mode.Chip)) continue;
            Free(i);
            return;
        }
    }

    private void Free(int i)
    {
        var bit = _live[i];
        _live.RemoveAt(i);
        if (Floats(bit.Mode)) _decor--;
        if (bit.View) bit.View.gameObject.SetActive(false);
        _pool.Push(bit);
    }

    private static void Later(Bit bit, float seconds)
    {
        if (seconds <= 0f) return;
        bit.Age = -seconds;
        bit.Waits = true;
        bit.View.enabled = false;
    }

    // A picture that somebody else moves. Null when the drawing is missing.
    internal static Bit Hold(Sprite sprite, Vector2 at, int order, string layer = null)
    {
        if (!sprite) return null;
        var bit = I.Spawn(sprite, at, Color.white, 1f, Mode.Held, order);
        if (layer != null) bit.View.sortingLayerName = layer;
        return bit;
    }

    // Whoever held it forgets it.
    internal static void Release(ref Bit bit)
    {
        if (bit == null) return;
        // Freed in the next turn, so this may be called at any time.
        bit.Age = 2f;
        if (bit.View) bit.View.enabled = false;
        bit = null;
    }

    // Pieces of a cut: three purple, two of ink, all along the way of the sword.
    internal static void Chips(Vector2 at, Vector2 way, int count, float spread, float speed, Vector2 life, Vector2 size, float delay = 0f)
    {
        if (Juice.Motion <= 0f) return;
        float middle = Mathf.Atan2(way.y, way.x);
        for (int i = 0; i < count; i++)
        {
            var bit = I.Spawn("shard", at, i % 5 < 3 ? new Color32(163, 73, 245, 255) : new Color32(10, 0, 20, 255), Random.Range(life.x, life.y), Mode.Chip, 8);
            if (bit == null) return;
            float angle = middle + ((i + Random.value) / count * 2f - 1f) * spread * Mathf.Deg2Rad;
            bit.Velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (speed * Random.Range(.7f, 1.1f));
            bit.Scale = Vector3.one * Random.Range(size.x, size.y);
            bit.Spin = Random.Range(-500f, 500f);
            Later(bit, delay);
        }
    }

    // A white slit in a guardian, right where it was cut: opens, stays, closes.
    internal static void Slit(Vector2 at, Vector2 way)
    {
        for (int i = 0; i < 2; i++)
        {
            var bit = I.Spawn("solid", at, i == 0 ? new Color32(17, 17, 17, 255) : Color.white, .2f, Mode.Slit, 28 + i);
            bit.Angle = Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg;
            bit.Scale = i == 0 ? new Vector3(1.9f, .26f, 1f) : new Vector3(1.8f, .16f, 1f);
        }
    }

    // Any drawing thrown like a piece.
    internal static void Toss(string sprite, Vector2 at, Vector2 speed, float life, float size, int order = 9)
    {
        var picture = VirusArt.Get(sprite);
        if (!picture || Juice.Motion <= 0f) return;
        var bit = I.Spawn(picture, at, Color.white, life, Mode.Chip, order);
        if (bit == null) return;
        bit.Velocity = speed;
        bit.Scale = Vector3.one * size;
        bit.Spin = Random.Range(-420f, 420f);
    }

    internal static void Leaves(Vector2 at, int count, float speed, float life)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (i + Random.value) / count * Mathf.PI * 2f;
            Toss(i % 2 == 0 ? "leaf_1" : "leaf_2", at + Random.insideUnitCircle * .3f, new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (speed * Random.Range(.6f, 1.1f)),
                life * Random.Range(.8f, 1.2f), Random.Range(.6f, .9f));
        }
    }

    // Drawn clouds, never see-through.
    internal static void Puffs(Vector2 at, float delay = 0f, float size = 1f)
    {
        var picture = VirusArt.Get("fx_puff");
        if (!picture) return;
        float turn = Random.value * 360f;
        for (int i = 0; i < 3; i++)
        {
            // Pale purple: pure white only ever means that something is coming.
            var bit = I.Spawn(picture, at, new Color32(214, 196, 240, 255), .24f + .05f * i, Mode.Puff, 7);
            if (bit == null) return;
            float angle = (turn + i * 120f) * Mathf.Deg2Rad;
            bit.Velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (.6f * size);
            bit.Scale = Vector3.one * (size * (1.5f - .25f * i));
            bit.View.flipX = i == 1;
            Later(bit, delay + .02f * i);
        }
    }

    public static void Shards(Vector2 at, Color color, int count, Vector2 push, float speed = 5.5f)
    {
        for (int i = 0; i < count; i++)
        {
            var bit = I.Spawn("shard", at, i % 3 == 0 ? new Color32(10, 0, 20, 255) : (Color32)color, Random.Range(.22f, .42f), Mode.Shard, 8);
            if (bit == null) return;
            float angle = (i + Random.value) / count * Mathf.PI * 2f;
            bit.Velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(speed * .7f, speed * 1.25f) + push * 3f;
            bit.Scale = Vector3.one * Random.Range(.6f, 1.25f);
            bit.Spin = Random.Range(-500f, 500f);
        }
    }

    // Danger on the floor always wears the same edge: red inside, white outside. A warning is white only.
    internal static void Edge(SpriteRenderer tile, bool danger)
    {
        for (int i = 0; i < 2; i++)
        {
            string name = i == 0 ? "White edge" : "Red edge";
            var found = tile.transform.Find(name);
            var edge = found ? found.GetComponent<SpriteRenderer>() : new GameObject(name).AddComponent<SpriteRenderer>();
            if (!found)
            {
                edge.transform.SetParent(tile.transform, false);
                edge.sprite = VirusArt.Get("solid");
                edge.drawMode = SpriteDrawMode.Sliced;
                edge.size = tile.size + Vector2.one * (i == 0 ? .16f : .1f);
                edge.color = i == 0 ? new Color32(246, 246, 246, 255) : Danger;
                edge.sortingLayerID = tile.sortingLayerID;
                edge.sortingOrder = tile.sortingOrder - 2 + i;
            }
            edge.enabled = danger;
        }
    }

    // Over the shots and every window, under the sword.
    private const int WarningOrder = 32;

    // White, then red just before it hurts. The player's own lines pass their mint instead.
    public static void Line(Vector2 a, Vector2 b, float width, float life, Color? own = null)
    {
        Vector2 delta = b - a;
        var bit = I.Spawn("solid", (a + b) * .5f, own ?? Color.white, life, Mode.Line, own.HasValue ? 5 : WarningOrder);
        bit.Own = own.HasValue;
        bit.Angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        bit.Scale = new Vector3(delta.magnitude, width, 1f);
        // Right from its first frame, otherwise it is a white square until the next one.
        bit.View.transform.localRotation = Quaternion.Euler(0f, 0f, bit.Angle);
        bit.View.transform.localScale = bit.Scale;
    }

    // attack: red before it hurts. Without it only an enemy comes, and that is the virus: purple.
    public static void Marker(Vector2 at, float size, float life, bool attack = true)
    {
        var bit = I.Spawn("hazard_warn", at, Color.white, life, Mode.Marker, WarningOrder);
        // One frame for one enemy. The drawing holds two, because it is also a floor tile.
        if (!_frame)
        {
            var tile = bit.View.sprite;
            float w = tile.rect.width * .51f, h = tile.rect.height * .51f;
            _frame = Sprite.Create(tile.texture, new Rect(tile.rect.xMax - w, tile.rect.yMax - h, w, h), Vector2.one * .5f, tile.pixelsPerUnit * .7f);
        }
        bit.View.sprite = _frame;
        bit.Scale = Vector3.one * size;
        bit.Own = !attack;
        if (attack || VirusTuning.LevelIndex != 2 || size > 2f || size < 1f || Juice.Motion <= 0f) return;
        // Level 3: the floor under the call loses its texture until the enemy stands on it.
        for (int i = 0; i < 16; i++)
        {
            var cell = I.Spawn("solid", at + new Vector2(-.75f + .5f * (i % 4), -.75f + .5f * (i / 4)), (i + i / 4) % 2 == 0 ? new Color32(163, 73, 245, 140) : new Color32(10, 0, 20, 140), life, Mode.Missing, 4);
            cell.Scale = Vector3.one * (.5f / cell.View.sprite.bounds.size.x);
            // Four patches, one after the other.
            cell.Drag = .06f * (i % 4 / 2 + i / 8 * 2);
            cell.View.sortingLayerName = "Background";
            cell.View.enabled = false;
        }
    }

    // What is left of the last enemy jumps to where the next one comes: three patches, one after the other.
    internal const float Leap = 3f * .119f;
    internal static void Hop(Vector2 from, Vector2 to)
    {
        if (Juice.Motion <= 0f) return;
        for (int i = 0; i < 12; i++)
        {
            float start = .119f * (i / 4);
            var at = Vector2.Lerp(from, to, (i / 4) / 3f) + new Vector2(-.2f + .4f * (i % 2), -.2f + .4f * (i % 4 / 2));
            var cell = I.Spawn("solid", at, i % 4 is 0 or 3 ? new Color32(163, 73, 245, 255) : new Color32(10, 0, 20, 255), start + .119f, Mode.Missing, 4);
            cell.Scale = Vector3.one * (.4f / cell.View.sprite.bounds.size.x);
            cell.Drag = start;
            cell.View.sortingLayerName = "Background";
            cell.View.enabled = false;
        }
    }

    // ------------------------------------------------ one stream for everything that decorates

    private static bool Floats(Mode mode) => mode is Mode.Shard or Mode.Chip or Mode.Puff or Mode.River;
    private struct Current { public Vector2 At, Way; public float Age, Speed; }
    private readonly Current[] _currents = new Current[8];
    private int _nextCurrent, _decor, _run;
    private float _lastKill = -9f, _nextRiver, _riverAt = -1f, _calmUntil;
    private bool _pours;
    // The way of the sword during the last second, newest first.
    private readonly Vector2[] _path = new Vector2[24];
    private float _pathAge;

    // Quiet, running, overflowing. Fewer again as soon as there is much to dodge.
    private float Cap
    {
        get
        {
            var most = T.Flow.Most;
            float cap = Time.unscaledTime < _calmUntil || Time.unscaledTime > _lastKill + T.Flow.Run ? most.x : _run >= 4 ? most.z : _run >= 2 ? most.y : most.x;
            return Bullets.I.Count > 12 ? Mathf.Min(cap, most.w) : cap;
        }
    }

    // A cut or a death leaves a current behind. Everything floating nearby goes along with it.
    internal static void Stir(Vector2 at, Vector2 way, float speed)
    {
        if (Juice.Motion <= 0f || way.sqrMagnitude < .0001f) return;
        I._currents[I._nextCurrent] = new Current { At = at, Way = way.normalized, Speed = speed, Age = .0001f };
        I._nextCurrent = (I._nextCurrent + 1) % I._currents.Length;
    }

    internal static void Killed()
    {
        var fx = I;
        float now = Time.unscaledTime;
        fx._run = now > fx._lastKill + T.Flow.Run ? 1 : fx._run + 1;
        fx._lastKill = now;
        if (fx._run >= 4) fx.Pour(.35f);
    }

    // The player was hurt: the screen calms down at once.
    internal static void Calm()
    {
        I._run = 0;
        I._calmUntil = Time.unscaledTime + 1.5f;
        I._riverAt = -1f;
    }

    // The last enemy of a room ends the sentence.
    internal static void RoomDone() => I.Pour(1.15f);

    private void Pour(float wait)
    {
        if (Juice.Motion <= 0f || Time.unscaledTime < _nextRiver) return;
        _nextRiver = Time.unscaledTime + T.Flow.RiverEvery;
        _riverAt = Time.unscaledTime + wait;
    }

    // All the crumbs of the fight rise, follow the way the sword took, and pour into the coins.
    private void River()
    {
        _riverAt = -1f;
        int lane = 0;
        foreach (var bit in _live)
            if (bit.Mode is Mode.Shard or Mode.Chip) Join(bit, lane++);
        Vector2 middle = _path[_path.Length / 2];
        for (int i = 0; i < T.Flow.RiverPieces; i++)
        {
            string art = (i % 4) switch { 0 => "folder_sheet", 1 => "leaf_1", 2 => "shard", _ => "leaf_2" };
            var bit = Spawn(art, _path[Mathf.Min(_path.Length - 1, i * _path.Length / T.Flow.RiverPieces)] + Random.insideUnitCircle * .7f,
                art == "shard" ? new Color32(163, 73, 245, 255) : Color.white, 1f, Mode.Shard, 9);
            if (bit == null) break;
            bit.Scale = Vector3.one * Random.Range(.6f, .95f);
            bit.Spin = Random.Range(-260f, 260f);
            Join(bit, lane++);
        }
        _pours = true;
        Sfx.Play(Sound.Swoosh, .35f, .8f);
    }

    private void Join(Bit bit, int lane)
    {
        // The same kind of piece as before, so the count stays right.
        bit.Mode = Mode.River;
        bit.From = bit.At;
        bit.Lane = lane % 3 - 1;
        bit.Life = T.Flow.RiverTime;
        bit.Age = 0f;
        bit.Waits = false;
        bit.View.enabled = true;
        bit.Left = 1f;
        // The front leaves first. Three lanes, one thread each.
        Later(bit, .02f * lane);
        bit.View.enabled = true;
    }

    private void Flow(float dt)
    {
        for (int i = 0; i < _currents.Length; i++)
            if (_currents[i].Age > 0f && (_currents[i].Age += dt) > T.Flow.Fade) _currents[i].Age = 0f;
        var cursor = CursorManager.Instance;
        if (cursor && (_pathAge += dt) > .05f)
        {
            _pathAge = 0f;
            System.Array.Copy(_path, 0, _path, 1, _path.Length - 1);
            _path[0] = cursor.transform.position;
        }
        if (_riverAt > 0f && Time.unscaledTime >= _riverAt) River();
        if (!_pours) return;
        foreach (var bit in _live) if (bit.Mode == Mode.River) return;
        // The last drop: a short silence, then one weight.
        _pours = false;
        if (IngameUIManager.Instance) IngameUIManager.Instance.Poured();
    }

    // Speed of the stream at a place.
    private Vector2 Stream(Vector2 at)
    {
        var t = T.Flow;
        Vector2 sum = Juice.Flow * t.Speed;
        foreach (var current in _currents)
        {
            if (current.Age <= 0f) continue;
            float near = 1f - (at - current.At).sqrMagnitude / (t.Reach * t.Reach), left = 1f - current.Age / t.Fade;
            if (near > 0f) sum += current.Way * (current.Speed * near * left * left);
        }
        // A guardian is a rock in it.
        if (BossEnemy.Current is { } rock)
        {
            Vector2 off = at - (Vector2)rock.transform.position;
            float far = off.magnitude, edge = rock.HitRadius + .7f;
            if (far < edge && far > .01f)
            {
                Vector2 out_ = off / far, side = Vector2.Perpendicular(out_);
                float against = Vector2.Dot(sum, out_);
                if (against < 0f) sum += -against * out_ + side * (Mathf.Sign(Vector2.Dot(sum, side)) * -against);
                sum += out_ * ((edge - far) * 3f);
            }
        }
        return sum;
    }

    // burst: the speed it was thrown with, as it is by now.
    private Vector2 Float(Bit bit, Vector2 burst, float dt)
    {
        if (dt <= 0f || Juice.Motion <= 0f) return bit.At;
        var t = T.Flow;
        float over = Mathf.SmoothStep(0f, 1f, (bit.Age - .05f) / .16f);
        bit.Drift = Vector2.Lerp(bit.Drift, Stream(bit.At), 1f - Mathf.Exp(-t.Follow * dt));
        Vector2 speed = burst * Mathf.Lerp(1f, t.Own, over) + bit.Drift * over;
        // The sword and every shot keep an empty place around them.
        if (CursorManager.Instance)
        {
            Vector2 off = bit.At - (Vector2)CursorManager.Instance.transform.position;
            float far = off.magnitude;
            if (far < t.FromSword && bit.Age > .08f) speed += off / Mathf.Max(.05f, far) * ((t.FromSword - far) / t.FromSword * 7f);
        }
        Vector2 clear = Bullets.I.Count > 0 ? Bullets.I.Clear(bit.At, t.FromShot) : Vector2.zero;
        if (clear != Vector2.zero) speed += clear * 9f;
        // Whoever cannot get out of the way in time gets out of sight.
        float hide = clear.sqrMagnitude > t.FromShot * t.FromShot * .3f ? -1f : 1f;
        bit.Left = Mathf.Clamp01(bit.Left + hide * dt / .08f);
        return bit.At += speed * dt;
    }

    private static Sprite _frame;

    // Loose sheets from a burst folder.
    public static void Sheets(Vector2 at, int count)
    {
        for (int i = 0; i < count; i++)
        {
            var bit = I.Spawn("folder_sheet", at, Color.white, Random.Range(.45f, .7f), Mode.Shard, 8);
            if (bit == null) return;
            bit.Velocity = Random.insideUnitCircle.normalized * Random.Range(3f, 6f);
            bit.Spin = Random.Range(-400f, 400f);
        }
    }

    // The number in the taskbar grows when the coin lands, not before.
    public static void Coin(Vector2 at, int amount = 0, float delay = 0f, Vector2 way = default)
    {
        var bit = I.Spawn("coin_kb", at, Color.white, CoinFlies + CoinPull, Mode.Fly, 9);
        // Out of the body the way everything else goes.
        bit.Velocity = Random.insideUnitCircle * .3f + (way == default ? Vector2.up * .5f : way * .8f);
        bit.Scale = Vector3.one * T.CoinPiece;
        bit.Coins = amount;
        Later(bit, delay);
    }

    // The coins of one enemy come out one after the other, so the counter jumps with each of them.
    internal static void Coins(Vector2 at, int amount, float delay, Vector2 way = default)
    {
        // They leave on the next quarter of a beat, if it is close.
        float quarter = .119f, wait = (1f - Mathf.Repeat(Juice.Beat * 4f + delay / quarter, 1f)) * quarter;
        if (wait < .09f) delay += wait;
        int pieces = Mathf.Clamp(amount, 1, 3), share = amount / pieces;
        for (int i = 0; i < pieces; i++) Coin(at, i < pieces - 1 ? share : amount - share * (pieces - 1), delay + .045f * i, way);
    }

    // Out of the body, a short look at it, then into the taskbar.
    private const float CoinJumps = .12f, CoinFlies = .22f, CoinPull = .33f;

    // Whoever called these is dead: no attack may land in an empty place.
    internal static void DropAttacks()
    {
        if (!I) return;
        foreach (var bit in I._live)
            if (bit.Mode == Mode.Marker || bit.Mode == Mode.Line && !bit.Own) bit.Age = bit.Life;
    }

    private void Update()
    {
        // The pieces keep moving during hit stop, which is what makes the stop readable.
        // So do those of the player, whose death stops the clock at once.
        var game = GameManager.Instance;
        float dt = game && game.IsFrozen && !game.IsGameOver ? 0f : Time.unscaledDeltaTime;
        _deaths.Step(dt);
        _remains.Step(dt);
        Flow(dt);
        var camera = Camera.main;
        for (int i = _live.Count - 1; i >= 0; i--)
        {
            var bit = _live[i];
            // A call for an enemy runs on the clock of the enemy, or the two come apart when the game slows down.
            if (bit.Mode == Mode.Held)
            {
                if (bit.Age > 1f || !bit.View) Free(i);
                continue;
            }
            bit.Age += bit.Mode is Mode.Marker or Mode.Missing || bit.Mode == Mode.Line && !bit.Own ? Time.deltaTime : dt;
            if (bit.Waits && bit.View)
            {
                if (bit.Age < 0f) continue;
                bit.Waits = false;
                bit.View.enabled = true;
            }
            float t = Mathf.Clamp01(bit.Age / bit.Life);
            if (t >= 1f || !bit.View)
            {
                if (bit.Mode == Mode.Fly && IngameUIManager.Instance) IngameUIManager.Instance.CoinLanded(bit.Coins);
                Free(i);
                continue;
            }
            Transform body = bit.View.transform;
            switch (bit.Mode)
            {
                case Mode.Shard:
                    body.position = Float(bit, bit.Velocity * (1f - t), dt);
                    body.rotation = Quaternion.Euler(0, 0, Mathf.Round(bit.Spin * bit.Age / 45f) * 45f);
                    body.localScale = bit.Scale * ((1f - t * t) * bit.Left);
                    break;
                case Mode.Chip:
                    float air = t < .55f ? Mathf.Sin(t / .55f * Mathf.PI) * .35f : t < .8f ? Mathf.Sin((t - .55f) / .25f * Mathf.PI) * .12f : 0f;
                    body.position = Float(bit, bit.Velocity * (1f - t), dt) + Vector2.up * air;
                    body.rotation = Quaternion.Euler(0, 0, Mathf.Round(bit.Spin * bit.Life * Mathf.Min(t, .8f) / 45f) * 45f);
                    body.localScale = bit.Scale * ((t < .85f ? 1f : t < .93f ? .66f : .33f) * bit.Left);
                    break;
                case Mode.Puff:
                    body.position = Float(bit, bit.Velocity * (2f * (1f - t) / bit.Life), dt);
                    float cloud = t < .35f ? 1.15f * Mathf.Sin(t / .35f * Mathf.PI * .5f) : t < .6f ? 1f : t < .8f ? .66f : .33f;
                    cloud *= bit.Left;
                    // Long along the stream, like smoke.
                    float pull_ = Mathf.Min(.35f, bit.Drift.magnitude * .06f);
                    if (pull_ > .05f) body.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(bit.Drift.y, bit.Drift.x) * Mathf.Rad2Deg);
                    body.localScale = new Vector3(bit.Scale.x * cloud * (1f + pull_), bit.Scale.y * cloud * (t < .2f ? .8f : 1f) / (1f + pull_), 1f);
                    break;
                case Mode.Line:
                    body.rotation = Quaternion.Euler(0, 0, bit.Angle);
                    body.localScale = new Vector3(bit.Scale.x, bit.Scale.y * (.35f + .65f * t), 1f);
                    if (!bit.Own) bit.View.color = t > .66f ? Danger : new Color(1f, 1f, 1f, .5f + .5f * t);
                    break;
                case Mode.River:
                    // Up, along the way of the sword in three lanes, then down into the corner.
                    Vector2 mouth = camera.ViewportToWorldPoint(new Vector3(.95f, .03f, 10f)), near = _path[4], far_ = _path[^1];
                    Vector2 across = Vector2.Perpendicular((mouth - near).normalized) * (bit.Lane * .45f + .8f * Mathf.Sin(t * Mathf.PI * 2f) * (1f - t));
                    float s = t * t * (3f - 2f * t), r = 1f - s;
                    Vector2 one = Vector2.Lerp(far_, near, .5f) + Vector2.up * .8f;
                    Vector2 to = r * r * r * bit.From + 3f * r * r * s * one + 3f * r * s * s * near + s * s * s * mouth + across * Mathf.Sin(t * Mathf.PI);
                    bit.At = to;
                    bit.Left = Mathf.Clamp01(bit.Left + (Bullets.I.Count > 0 && Bullets.I.Clear(to, .35f) != Vector2.zero ? -1f : 1f) * dt / .08f);
                    body.position = to;
                    body.rotation = Quaternion.Euler(0f, 0f, bit.Spin * bit.Age);
                    body.localScale = bit.Scale * ((1f - .55f * s) * bit.Left);
                    break;
                case Mode.Slit:
                    body.rotation = Quaternion.Euler(0, 0, bit.Angle);
                    float shut = Mathf.Clamp01((bit.Age - .12f) / .08f);
                    body.localScale = new Vector3(bit.Scale.x, bit.Scale.y * Mathf.Clamp01(.3f + bit.Age / .04f) * (1f - shut * shut), 1f);
                    break;
                case Mode.Missing:
                    bit.View.enabled = bit.Age >= bit.Drag;
                    body.localScale = bit.Scale;
                    break;
                case Mode.Marker:
                    float grow = Mathf.Ceil(t * 5f) / 5f;
                    body.localScale = bit.Scale * (1.5f - .5f * grow);
                    body.rotation = Quaternion.Euler(0, 0, grow * 90f);
                    bit.View.color = Mathf.FloorToInt(bit.Age * 5f) % 2 == 0 || bit.Own ? Color.white : Danger;
                    break;
                case Mode.Fly:
                    Vector2 corner = camera.ViewportToWorldPoint(new Vector3(.95f, .03f, 10f));
                    float jump = Mathf.Clamp01(bit.Age / CoinJumps), pull = Mathf.Clamp01((bit.Age - CoinFlies) / CoinPull);
                    Vector2 burst = bit.From + bit.Velocity * (1f - (1f - jump) * (1f - jump));
                    body.position = Vector2.Lerp(burst, corner, pull * pull * pull);
                    body.localScale = bit.Scale * ((.4f + .6f * jump + .2f * Mathf.Sin(jump * Mathf.PI)) * (1f - .3f * pull));
                    break;
            }
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

// Pooled one-shot sprites: broken pieces, clouds, attack lines and coins. Also moves the deaths and what they leave.
public sealed class Fx : MonoBehaviour
{
    internal sealed class Bit
    {
        public SpriteRenderer View;
        public Vector2 From, Velocity;
        public Vector3 Scale;
        public float Age, Life, Spin, Angle, Drag;
        public Color Color;
        public Mode Mode;
        public int Coins;
        public bool Own, Waits;
    }
    // Chip: flies, bounces once and lies still. Held: moved by whoever asked for it.
    internal enum Mode { Shard, Chip, Puff, Line, Fly, Marker, Missing, Held }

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
        if (mode is Mode.Shard or Mode.Chip or Mode.Puff && _live.Count >= T.DecorPieces) return null;
        if (_live.Count >= T.MostPieces) DropOldest();
        var bit = _pool.Count > 0 ? _pool.Pop() : new Bit();
        if (!bit.View)
        {
            bit.View = new GameObject("Bit").AddComponent<SpriteRenderer>();
            bit.View.transform.SetParent(transform, false);
            if (!_plain) _plain = bit.View.sharedMaterial;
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
        bit.From = at;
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
            var bit = I.Spawn(picture, at, Color.white, .24f + .05f * i, Mode.Puff, 7);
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
    public static void Coin(Vector2 at, int amount = 0, float delay = 0f)
    {
        var bit = I.Spawn("coin_kb", at, Color.white, CoinFlies + CoinPull, Mode.Fly, 9);
        bit.Velocity = Random.insideUnitCircle * .35f + Vector2.up * .5f;
        bit.Scale = Vector3.one * T.CoinPiece;
        bit.Coins = amount;
        Later(bit, delay);
    }

    // The coins of one enemy come out one after the other, so the counter jumps with each of them.
    internal static void Coins(Vector2 at, int amount, float delay)
    {
        int pieces = Mathf.Clamp(amount, 1, 3), share = amount / pieces;
        for (int i = 0; i < pieces; i++) Coin(at, i < pieces - 1 ? share : amount - share * (pieces - 1), delay + .045f * i);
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
                    body.position = bit.From + bit.Velocity * (bit.Life * (1f - (1f - t) * (1f - t)) * .5f);
                    body.rotation = Quaternion.Euler(0, 0, Mathf.Round(bit.Spin * bit.Age / 45f) * 45f);
                    body.localScale = bit.Scale * (1f - t * t);
                    break;
                case Mode.Chip:
                    float gone = 1f - (1f - t) * (1f - t), air = t < .55f ? Mathf.Sin(t / .55f * Mathf.PI) * .35f : t < .8f ? Mathf.Sin((t - .55f) / .25f * Mathf.PI) * .12f : 0f;
                    body.position = bit.From + bit.Velocity * (bit.Life * gone * .5f) + Vector2.up * air;
                    body.rotation = Quaternion.Euler(0, 0, Mathf.Round(bit.Spin * bit.Life * Mathf.Min(t, .8f) / 45f) * 45f);
                    body.localScale = bit.Scale * (t < .85f ? 1f : t < .93f ? .66f : .33f);
                    break;
                case Mode.Puff:
                    body.position = bit.From + bit.Velocity * (1f - (1f - t) * (1f - t)) * Juice.Motion;
                    float cloud = t < .35f ? 1.15f * Mathf.Sin(t / .35f * Mathf.PI * .5f) : t < .6f ? 1f : t < .8f ? .66f : .33f;
                    body.localScale = new Vector3(bit.Scale.x * cloud, bit.Scale.y * cloud * (t < .2f ? .8f : 1f), 1f);
                    break;
                case Mode.Line:
                    body.rotation = Quaternion.Euler(0, 0, bit.Angle);
                    body.localScale = new Vector3(bit.Scale.x, bit.Scale.y * (.35f + .65f * t), 1f);
                    if (!bit.Own) bit.View.color = t > .66f ? Danger : new Color(1f, 1f, 1f, .5f + .5f * t);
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

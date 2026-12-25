using System.Collections.Generic;
using UnityEngine;

// Pooled one-shot sprites: broken pieces, the body of a deleted enemy, attack lines and coins.
public sealed class Fx : MonoBehaviour
{
    private sealed class Bit
    {
        public SpriteRenderer View;
        public Vector2 From, Velocity;
        public Vector3 Scale;
        public float Age, Life, Spin, Angle, Drag;
        public Color Color;
        public Mode Mode;
        public int Coins;
        public bool Own;
    }
    private enum Mode { Shard, Body, Line, Fly, Marker, Missing }

    internal static readonly Color32 Mint = new(159, 220, 195, 255), Danger = new(238, 34, 43, 255), Paper = new(244, 233, 216, 255);
    private static Fx _instance;
    private readonly List<Bit> _live = new(96);
    private readonly Stack<SpriteRenderer> _pool = new(96);

    private static Fx I => _instance ? _instance : _instance = new GameObject("Fx").AddComponent<Fx>();

    private Bit Spawn(string sprite, Vector2 at, Color color, float life, Mode mode, int order)
    {
        SpriteRenderer view = null;
        while (_pool.Count > 0 && !view) view = _pool.Pop();
        if (!view)
        {
            view = new GameObject("Bit").AddComponent<SpriteRenderer>();
            view.transform.SetParent(transform, false);
        }
        view.gameObject.SetActive(true);
        view.enabled = true;
        view.sprite = VirusArt.Get(sprite);
        view.drawMode = SpriteDrawMode.Simple;
        view.flipX = false;
        view.color = color;
        view.sortingLayerName = "Foreground";
        view.sortingOrder = order;
        view.transform.SetPositionAndRotation(at, Quaternion.identity);
        view.transform.localScale = Vector3.one;
        var bit = new Bit { View = view, From = at, Life = life, Color = color, Mode = mode, Scale = Vector3.one };
        _live.Add(bit);
        return bit;
    }

    public static void Shards(Vector2 at, Color color, int count, Vector2 push, float speed = 5.5f)
    {
        for (int i = 0; i < count; i++)
        {
            var bit = I.Spawn("shard", at, i % 3 == 0 ? new Color32(10, 0, 20, 255) : (Color32)color, Random.Range(.22f, .42f), Mode.Shard, 8);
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

    // The deleted enemy leaves its picture behind for a moment, thrown along the cut.
    public static void Body(SpriteRenderer source, Vector2 direction)
    {
        var bit = I.Spawn("shard", source.transform.position, Color.white, VirusTuning.I.DeathTime, Mode.Body, 6);
        bit.View.sprite = source.sprite;
        bit.View.flipX = source.flipX;
        bit.Scale = source.transform.lossyScale;
        bit.Velocity = direction.normalized * VirusTuning.I.DeathFly;
        bit.Spin = Random.value < .5f ? -25f : 25f;
    }

    // White, then red just before it hurts. The player's own lines pass their mint instead.
    public static void Line(Vector2 a, Vector2 b, float width, float life, Color? own = null)
    {
        Vector2 delta = b - a;
        var bit = I.Spawn("solid", (a + b) * .5f, own ?? Color.white, life, Mode.Line, 5);
        bit.Own = own.HasValue;
        bit.Angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        bit.Scale = new Vector3(delta.magnitude, width, 1f);
    }

    // attack: red before it hurts. Without it only an enemy comes, and that is the virus: purple.
    public static void Marker(Vector2 at, float size, float life, bool attack = true)
    {
        var bit = I.Spawn("hazard_warn", at, Color.white, life, Mode.Marker, 5);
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
            bit.Velocity = Random.insideUnitCircle.normalized * Random.Range(3f, 6f);
            bit.Spin = Random.Range(-400f, 400f);
        }
    }

    // The number in the taskbar grows when the coin lands, not before.
    public static void Coin(Vector2 at, int amount = 0)
    {
        var bit = I.Spawn("coin_kb", at, Color.white, .55f, Mode.Fly, 9);
        bit.Velocity = Random.insideUnitCircle * 1.4f + Vector2.up * 1.2f;
        bit.Scale = Vector3.one * .8f;
        bit.Coins = amount;
    }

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
        float dt = GameManager.Instance && GameManager.Instance.IsFrozen ? 0f : Time.unscaledDeltaTime;
        var camera = Camera.main;
        for (int i = _live.Count - 1; i >= 0; i--)
        {
            var bit = _live[i];
            // A call for an enemy runs on the clock of the enemy, or the two come apart when the game slows down.
            bit.Age += bit.Mode is Mode.Marker or Mode.Missing || bit.Mode == Mode.Line && !bit.Own ? Time.deltaTime : dt;
            float t = Mathf.Clamp01(bit.Age / bit.Life);
            if (t >= 1f || !bit.View)
            {
                if (bit.View) { bit.View.gameObject.SetActive(false); _pool.Push(bit.View); }
                if (bit.Mode == Mode.Fly && IngameUIManager.Instance) IngameUIManager.Instance.CoinLanded(bit.Coins);
                _live.RemoveAt(i);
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
                case Mode.Body:
                    float slide = 1f - (1f - t) * (1f - t);
                    body.position = bit.From + bit.Velocity * slide;
                    body.rotation = Quaternion.Euler(0, 0, bit.Spin * slide);
                    float shrink = 1f - Mathf.InverseLerp(.5f, 1f, t);
                    body.localScale = Vector3.Scale(bit.Scale, new Vector3(1.15f - .15f * shrink, shrink, 1f));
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
                    Vector2 burst = bit.From + bit.Velocity * Mathf.Min(1f, t * 3f);
                    float pull = Mathf.InverseLerp(.25f, 1f, t);
                    body.position = Vector2.Lerp(burst, corner, pull * pull * pull);
                    body.localScale = bit.Scale * (1f - .4f * pull);
                    break;
            }
        }
    }
}

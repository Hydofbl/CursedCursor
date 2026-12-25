using System.Collections.Generic;
using UnityEngine;

// The Windows object a head wears, or the parts of a boss. Every part hangs on its own spring,
// so it arrives a little later than the body. Positions come from the drawings (art/heads/layout.json).
public sealed class EnemyWear : MonoBehaviour
{
    private sealed class Part
    {
        public string File, When;
        public int Order;
        public Vector2 At, Pivot;
        // Degrees of swing, seconds of lag, share of stretch, how far a lens slides
        public float Swing, Lag, Stretch, Reach;
        // Moves with the swinging front part. Spins: turned by the owner.
        public bool Carried, Spins, Sided;
    }

    private sealed class Layer
    {
        public Part Part;
        public SpriteRenderer View, Rim;
        public Spring Turn, X, Y;
    }

    private static Part P(string file, string when, int order, float x, float y, float px, float py, float swing) =>
        new() { File = file, When = when, Order = order, At = new Vector2(x, y), Pivot = new Vector2(px, py), Swing = swing };
    private static Part Boss(string file, int order, float px, float py, float swing, float lag, float stretch = 0f) =>
        new() { File = file, When = "all", Order = order, Pivot = new Vector2(px, py), Swing = swing, Lag = lag, Stretch = stretch };

    private static Part[] Error(string name) => new[]
    {
        Boss(name + "_L1_trail", 1, 0f, 0f, 2f, .09f), Boss(name + "_L2_head", 2, -.4f, .5f, 5f, .05f),
        Boss(name + "_L3_window", 3, 0f, 0f, 0f, 0f), Boss(name + "_L4_sign", 4, .5f, -1.4f, 3f, -.02f)
    };
    private static Part[] Shadow(string name) => new[] { Boss(name + "_L1_splinters", 1, 0f, 0f, 9f, .12f), Boss(name + "_L2_body", 2, 0f, 1f, 4f, 0f) };
    private static Part[] Wall(string name) => new[]
    {
        Boss(name + "_L1_flames", 1, 0f, -.2f, 3f, .03f, .1f), Boss(name + "_L2_wall", 2, 0f, 0f, 0f, 0f), Boss(name + "_L3_hedge", 3, 0f, .2f, 3f, .02f)
    };

    private static readonly Dictionary<string, Part[]> Sets = new(System.StringComparer.Ordinal)
    {
        ["enemy_popup"] = new[]
        {
            P("enemy_popup_back_L", "normal", -1, -.603f, .099f, -.22f, .04f, 14f), P("enemy_popup_back_L_warn", "warn", -1, -.591f, .232f, -.22f, .04f, 14f),
            P("enemy_popup_back_R", "normal", -1, .569f, .105f, .24f, .04f, -14f), P("enemy_popup_back_R_warn", "warn", -1, .561f, .214f, .24f, .04f, -14f)
        },
        ["enemy_eye"] = new[]
        {
            P("enemy_eye_back", "all", -1, -.452f, .181f, -.12f, 1.2f, 6f), P("enemy_eye_front", "all", 1, .081f, .8f, .03f, .7f, 8f),
            new Part { File = "enemy_eye_lens", When = "normal", Order = 2, At = new Vector2(.184f, 1.037f), Carried = true, Reach = .05f },
            new Part { File = "enemy_eye_lens_warn", When = "warn", Order = 2, At = new Vector2(.205f, 1.027f), Carried = true, Reach = .04f },
            P("enemy_eye_lights_warn", "warn", 2, .208f, .165f, 0f, 0f, 0f)
        },
        ["enemy_gate"] = new[]
        {
            P("enemy_gate_back", "all", -2, -.005f, -.013f, 0f, 0f, 0f),
            new Part { File = "enemy_gate_thorns_warn", When = "warn", Order = -3, At = new Vector2(-.339f, .001f), Sided = true }
        },
        ["enemy_bin"] = new[]
        {
            P("enemy_bin_back", "normal+empty", -1, .02f, .837f, -.16f, .54f, 10f), P("enemy_bin_back_warn", "warn", -1, .02f, .837f, -.16f, .54f, 10f),
            P("enemy_bin_front", "normal", 1, -.708f, -.618f, -.38f, -.23f, 12f), P("enemy_bin_front_warn", "warn", 1, -.708f, -.618f, -.38f, -.23f, 12f),
            P("enemy_bin_empty_front", "empty", 1, -.618f, -.622f, -.38f, -.23f, 16f)
        },
        ["enemy_lock"] = new[]
        {
            P("enemy_lock_back", "normal", -1, -.267f, -.536f, -.44f, -.52f, 8f), P("enemy_lock_front", "normal", 2, -.261f, -.85f, -.44f, -.52f, 8f),
            P("enemy_lock_open_back", "open+warn", -1, -.263f, -.598f, -.44f, -.52f, 8f), P("enemy_lock_open_front", "open+warn", 1, -.155f, -1.007f, -.44f, -.52f, 8f),
            new Part { File = "enemy_lock_key", When = "open", Order = 3, At = new Vector2(-.189f, -1.194f), Carried = true, Spins = true },
            new Part { File = "enemy_lock_key_warn", When = "warn", Order = 3, At = new Vector2(-.189f, -1.194f), Carried = true, Spins = true }
        },
        ["boss_error"] = Error("boss_error"), ["boss_error_2"] = Error("boss_error_2"), ["boss_error_3"] = Error("boss_error_3"),
        ["boss_shadow"] = Shadow("boss_shadow"), ["boss_shadow_hot"] = Shadow("boss_shadow_hot"),
        ["boss_firewall"] = Wall("boss_firewall"), ["boss_firewall_2"] = Wall("boss_firewall_2")
    };

    // Which friend wears which object, and how large the head is.
    internal static bool HeadOf(string set, out int head, out float size)
    {
        size = set == "enemy_gate" ? .75f : 1f;
        head = set switch { "enemy_bin" => 0, "enemy_popup" => 2, "enemy_eye" => 3, "enemy_gate" => 1, "enemy_lock" => 1, _ => -1 };
        return head >= 0;
    }

    private readonly Dictionary<string, List<Layer>> _made = new(System.StringComparer.Ordinal);
    private List<Layer> _layers;
    private Transform _holder;
    private SpriteRenderer _head;
    private Vector3 _last;
    private string _state = "normal";

    internal Vector2 Look;
    private string _set;
    private float _blinkAt, _rattleAt;
    private int _rattle;
    private Spring _lookX, _lookY;

    // The camera blinks and the padlock rattles, never during a warning.
    private float Habits(float dt)
    {
        if (_set == "enemy_lock" && Juice.Motion > 0f && _state == "normal" && Time.time > _rattleAt)
        {
            Kick(_rattle == 0 ? 12f : _rattle == 1 ? -20f : 14f);
            _rattle = (_rattle + 1) % 3;
            _rattleAt = Time.time + (_rattle == 0 ? 1.9f : .119f);
        }
        if (_set != "enemy_eye") return 1f;
        Look = new Vector2(_lookX.Step(Look.x, 6f, .55f, dt), _lookY.Step(Look.y, 6f, .55f, dt));
        if (_state == "warn") { _blinkAt = Time.time + 1f; return 1f; }
        float t = Time.time - _blinkAt;
        if (t < 0f) return 1f;
        if (t > .22f) { _blinkAt = Time.time + Random.Range(2.4f, 4.3f); return 1f; }
        return t < .04f ? Mathf.Lerp(1f, .12f, t / .04f) : t < .12f ? .12f : 1.08f - .08f * Mathf.InverseLerp(.16f, .22f, t) - .96f * (1f - Mathf.InverseLerp(.12f, .16f, t));
    }

    internal float Spin, Side = -1f;
    // The head slides, the object stays. World units.
    internal float Slide;

    internal static EnemyWear Attach(SpriteRenderer head)
    {
        var wear = head.gameObject.AddComponent<EnemyWear>();
        wear._head = head;
        wear._holder = new GameObject("Worn").transform;
        wear._holder.SetParent(head.transform, false);
        wear._last = head.transform.parent.position;
        // One enemy is one picture: its parts never mix with those of a neighbour.
        var group = head.transform.parent.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
        group.sortingLayerID = head.sortingLayerID;
        group.sortingOrder = head.sortingOrder;
        return wear;
    }

    // Null takes everything off. size is the scale of the head, so the parts keep their own.
    internal void Show(string set, float size)
    {
        if (_layers != null) foreach (var layer in _layers) SetVisible(layer, false);
        _layers = null;
        _set = set;
        _blinkAt = Time.time + Random.Range(1f, 4f);
        _rattleAt = Time.time + Random.Range(1f, 3f);
        if (set == null) return;
        _holder.localScale = Vector3.one / size;
        if (!_made.TryGetValue(set, out _layers))
        {
            _made[set] = _layers = new List<Layer>();
            foreach (var part in Sets[set])
            {
                var layer = new Layer { Part = part, View = Make(part.File, part.Order) };
                // All white rims lie behind all parts, so no line shows between two of them.
                if (VirusTuning.LevelIndex > 0 && VirusArt.Get(part.File + "_r")) layer.Rim = Make(part.File + "_r", part.Order - 10);
                _layers.Add(layer);
            }
        }
        foreach (var layer in _layers) SetVisible(layer, Worn(layer.Part));
    }

    private readonly List<Sprite> _cut = new();

    // Shows only the lower share of the whole picture. Nothing is squeezed.
    internal void Build(float share)
    {
        if (_layers == null) return;
        float low = float.MaxValue, high = float.MinValue;
        foreach (var layer in _layers)
            foreach (var point in VirusArt.Get(layer.Part.File).vertices)
            {
                low = Mathf.Min(low, point.y + layer.Part.At.y);
                high = Mathf.Max(high, point.y + layer.Part.At.y);
            }
        float edge = Mathf.Lerp(low, high, share);
        foreach (var layer in _layers)
        {
            Slice(layer.View, layer.Part, layer.Part.File, share, edge);
            if (layer.Rim) Slice(layer.Rim, layer.Part, layer.Part.File + "_r", share, edge);
        }
    }

    private void Slice(SpriteRenderer view, Part part, string file, float share, float edge)
    {
        var whole = VirusArt.Get(file);
        if (view.sprite != whole && _cut.Remove(view.sprite)) Destroy(view.sprite);
        view.sprite = whole;
        float tall = share >= 1f ? 1f : Mathf.Clamp01((edge - part.At.y - whole.bounds.min.y) / whole.bounds.size.y);
        view.enabled = tall > .01f && Worn(part);
        if (!view.enabled || tall >= 1f) return;
        var area = whole.rect;
        view.sprite = Sprite.Create(whole.texture, new Rect(area.x, area.y, area.width, area.height * tall),
            new Vector2(whole.pivot.x / area.width, whole.pivot.y / (area.height * tall)), whole.pixelsPerUnit, 0, SpriteMeshType.FullRect);
        _cut.Add(view.sprite);
    }

    private void OnDestroy()
    {
        foreach (var piece in _cut) Destroy(piece);
    }

    private SpriteRenderer Make(string file, int order)
    {
        var view = new GameObject(file).AddComponent<SpriteRenderer>();
        view.transform.SetParent(_holder, false);
        view.sprite = VirusArt.Get(file);
        view.sortingLayerID = _head.sortingLayerID;
        view.sortingOrder = _head.sortingOrder + order;
        return view;
    }

    private bool Worn(Part part) => part.When == "all" || System.Array.IndexOf(part.When.Split('+'), _state) >= 0;

    private static void SetVisible(Layer layer, bool on)
    {
        layer.View.enabled = on;
        if (layer.Rim) layer.Rim.enabled = on;
    }

    internal string State
    {
        set
        {
            if (_state == value || _layers == null) return;
            _state = value;
            foreach (var layer in _layers) SetVisible(layer, Worn(layer.Part));
            Kick(9f);
        }
    }

    internal void Kick(float speed)
    {
        if (_layers == null) return;
        foreach (var layer in _layers) layer.Turn.Speed += speed;
    }

    internal void LeaveBodies(Vector2 direction)
    {
        if (_layers == null) return;
        foreach (var layer in _layers)
            if (layer.View.enabled && layer.Part.Swing != 0f) Fx.Body(layer.View, direction + Random.insideUnitCircle * .4f);
    }

    private void LateUpdate()
    {
        Vector3 root = transform.parent.position;
        float dt = Time.deltaTime;
        Vector2 speed = dt > 0f ? (Vector2)(root - _last) / dt : Vector2.zero;
        _last = root;
        if (_layers == null) return;
        _holder.localPosition = Vector3.down * (Slide / Mathf.Max(.01f, transform.localScale.y));
        float lean = Mathf.Clamp(speed.x / 3f, -1f, 1f), shake = _state == "warn" ? Mathf.Sin(Time.time * 45f) * .18f : 0f, front = 0f;
        Vector2 hinge = Vector2.zero;
        float lid = Habits(dt);
        for (int i = 0; i < _layers.Count; i++)
        {
            var layer = _layers[i];
            var part = layer.Part;
            // Off the beat from its neighbours, in steps like the heads
            float idle = Mathf.Sin((Mathf.Floor(Juice.Beat * 4f) * .25f + part.Order * .6f) * Mathf.PI * .5f) * .45f * Juice.Motion;
            float turn = layer.Turn.Step(lean + idle + shake * Juice.Motion, 2.6f, .28f, dt);
            float x = layer.X.Step(-speed.x * part.Lag, 3f, .4f, dt), y = layer.Y.Step(-speed.y * part.Lag, 3f, .4f, dt);
            float angle = part.Swing * Mathf.Clamp(turn, -2.2f, 2.2f);
            Vector2 at = part.At, pivot = part.Pivot;
            if (part.Carried) { angle = front; pivot = hinge; at += Look * part.Reach; }
            else if (part.Order > 0 && part.Swing != 0f && layer.View.enabled) { front = angle; hinge = pivot; }
            if (part.Sided) at.x *= -Side;
            float tall = 1f + part.Stretch * (Mathf.Sin(Mathf.Floor(Time.time * 9f) * 2.1f) * .7f + turn * .3f);
            if (part.Reach > 0f) tall *= lid;
            Vector2 arm = Quaternion.Euler(0f, 0f, angle) * new Vector2(at.x - pivot.x, (at.y - pivot.y) * tall);
            Place(layer.View, layer, pivot + arm + new Vector2(x, y), angle + (part.Spins ? Spin : 0f), tall);
            if (layer.Rim) Place(layer.Rim, layer, pivot + arm + new Vector2(x, y), angle + (part.Spins ? Spin : 0f), tall);
        }
    }

    private void Place(SpriteRenderer view, Layer layer, Vector2 at, float angle, float tall)
    {
        view.transform.localPosition = at;
        view.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        view.transform.localScale = new Vector3(1f, tall, 1f);
        if (layer.Part.Sided) view.flipX = Side > 0f;
        view.sharedMaterial = _head.sharedMaterial;
        view.color = _head.color;
    }
}

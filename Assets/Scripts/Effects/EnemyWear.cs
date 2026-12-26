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
        // Drawn larger and turned, around its own middle. Halo: width of a thicker white line, in units.
        public float Size = 1f, Tilt, Halo;
        public Color Tone = Color.white;
    }

    private sealed class Layer
    {
        public Part Part;
        public SpriteRenderer View, Rim;
        public SpriteRenderer[] Halo;
        public string File;
        public bool Clean;
        public Spring Turn, X, Y;
        public int Seed;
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
    // The second form has come apart: the windows further from each other, the sign larger and falling, the head sunk between them.
    private static Part[] Torn(string name)
    {
        var parts = Error(name);
        // The two piles stand .74 and .53 apart in the drawing.
        parts[0].At = new Vector2(-.74f, .53f) * .6f;
        parts[1].At = new Vector2(.05f, -.6f);
        // His face lies on top of everything, the sign falls away to the lower right.
        parts[1].Order = 5;
        var middle = new Vector2(.51f, -.62f);
        parts[3].Size = 1.35f;
        parts[3].Tilt = -18f;
        parts[3].At = middle - (Vector2)(Quaternion.Euler(0f, 0f, parts[3].Tilt) * middle) * parts[3].Size + new Vector2(.4f, -.2f);
        return parts;
    }
    // Darker than any floor, with a line of eight pixels around it.
    private static Part[] Shadow(string name)
    {
        var parts = new[] { Boss(name + "_L1_splinters", 1, 0f, 0f, 9f, .12f), Boss(name + "_L2_body", 2, 0f, 1f, 4f, 0f) };
        foreach (var part in parts) { part.Halo = .035f; part.Tone = new Color(.5f, .45f, .55f); }
        return parts;
    }
    // Cut in two along its spine, and the halves pull at each other.
    private static Part[] Split(string name)
    {
        var parts = new[] { Boss(name + "_L1_splinters", 1, 0f, 0f, 12f, .14f), Boss(name + "_L2_left", 2, -.25f, 1f, 6f, .03f), Boss(name + "_L3_right", 3, .25f, 1f, -6f, .07f) };
        // The splinters are thin: their own line is enough.
        foreach (var part in parts) { part.Halo = part.Order == 1 ? 0f : .03f; part.Tone = new Color(.5f, .45f, .55f); }
        return parts;
    }
    // The wings are gone. Only the long blade is left.
    private static Part[] Blade(string name)
    {
        var parts = new[] { Boss(name + "_L1_blade", 1, 0f, 1.6f, 7f, 0f, .05f) };
        parts[0].Halo = .035f;
        parts[0].Tone = new Color(.5f, .45f, .55f);
        return parts;
    }
    // The guard: arms hang from their screws and swing late, the hat latest. Its armour never moves against its body.
    private static Part[] Guard(string name, Vector2 hip, Vector2 hat, Vector2 left, Vector2 right) => new[]
    {
        Boss(name + "_L1_legs", 1, hip.x, hip.y, 1f, 0f), Boss(name + "_L2_body", 2, hip.x, hip.y, 2f, .02f, .02f), Boss(name + "_L3_armor", 3, hip.x, hip.y, 2f, .02f, .02f),
        Boss(name + "_L4_hat", 4, hat.x, hat.y, 6f, .08f), Boss(name + "_L5_fistL", 5, left.x, left.y, 8f, .05f), Boss(name + "_L6_fistR", 6, right.x, right.y, -8f, .07f)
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
        ["boss_error"] = Error("boss_error"), ["boss_error_2"] = Torn("boss_error_2"), ["boss_error_3"] = Error("boss_error_3"),
        ["boss_shadow"] = Shadow("boss_shadow"), ["boss_shadow_hot"] = Shadow("boss_shadow_hot"),
        ["boss_shadow_2"] = Split("boss_shadow_2"), ["boss_shadow_2_hot"] = Split("boss_shadow_2_hot"), ["boss_shadow_3"] = Blade("boss_shadow_3"), ["boss_shadow_3_hot"] = Blade("boss_shadow_3_hot"),
        ["boss_guard_1"] = Guard("boss_guard_1", new(0f, -.7f), new(0f, .94f), new(-1f, .29f), new(.96f, .35f)),
        ["boss_guard_2"] = Guard("boss_guard_2", new(.05f, -.71f), new(.21f, .77f), new(-.89f, .21f), new(.85f, .39f)),
        ["boss_guard_3"] = Guard("boss_guard_3", new(.19f, -.62f), new(.13f, .83f), new(-.65f, -.15f), new(.94f, .35f))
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

    // ------------------------------------------------ the same wear as on the heads

    private static readonly int LevelId = Shader.PropertyToID("_Level"), GrainId = Shader.PropertyToID("_Grain"), PatchId = Shader.PropertyToID("_Patch"),
        SeedId = Shader.PropertyToID("_Seed"), MaskId = Shader.PropertyToID("_WearMask");
    private static Material _worn;
    private static MaterialPropertyBlock _block;
    private int _level, _patch;
    // The head flashes, and everything on it.
    internal bool White;

    // level: the drawing the head shows now. patch: how many pieces of its face are gone.
    internal void Break(int level, int patch)
    {
        if (_level == level && _patch == patch) return;
        _level = level;
        _patch = patch;
        if (_layers != null) foreach (var layer in _layers) Wear(layer);
    }

    private void Wear(Layer layer)
    {
        if (!_worn)
        {
            var shader = Resources.Load<Shader>("Wear");
            if (!shader) return;
            _worn = new Material(shader) { hideFlags = HideFlags.DontSave };
        }
        _block ??= new MaterialPropertyBlock();
        _block.Clear();
        _block.SetFloat(LevelId, _level);
        _block.SetFloat(GrainId, layer.Clean ? 0f : Grain.Levels[VirusTuning.LevelIndex]);
        _block.SetFloat(PatchId, _patch);
        _block.SetFloat(SeedId, layer.Seed);
        var mask = VirusArt.Get(Masks[layer.Seed % Masks.Length]);
        if (mask) _block.SetTexture(MaskId, mask.texture);
        layer.View.SetPropertyBlock(_block);
    }

    private static readonly string[] Masks = { "wear_mask_1", "wear_mask_2", "wear_mask_3", "wear_mask_4" };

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
                // The last level has its own drawings in large pixels. They are clean already.
                bool pixels = VirusTuning.LevelIndex == 3 && VirusArt.Get(part.File + "_px");
                string file = pixels ? part.File + "_px" : part.File;
                var layer = new Layer { Part = part, File = file, Clean = pixels, View = Make(file, part.Order), Seed = Random.Range(0, 64) };
                // All white rims lie behind all parts, so no line shows between two of them.
                if (VirusTuning.LevelIndex > 0 && VirusArt.Get(file + "_r")) layer.Rim = Make(file + "_r", part.Order - 10);
                if (part.Halo > 0f && EnemyVisual.Solid) layer.Halo = Around(layer);
                _layers.Add(layer);
            }
        }
        foreach (var layer in _layers)
        {
            Wear(layer);
            SetVisible(layer, Worn(layer.Part));
        }
    }

    private readonly List<Sprite> _cut = new();

    // Shows only the lower share of the whole picture. Nothing is squeezed.
    internal void Build(float share)
    {
        if (_layers == null) return;
        float low = float.MaxValue, high = float.MinValue;
        foreach (var layer in _layers)
            foreach (var point in VirusArt.Get(layer.File).vertices)
            {
                low = Mathf.Min(low, point.y + layer.Part.At.y);
                high = Mathf.Max(high, point.y + layer.Part.At.y);
            }
        float edge = Mathf.Lerp(low, high, share);
        foreach (var layer in _layers)
        {
            Slice(layer.View, layer.Part, layer.File, share, edge);
            if (layer.Rim) Slice(layer.Rim, layer.Part, layer.File + "_r", share, edge);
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

    // White copies around the drawing. They hang on it, so they turn and stretch with it.
    private SpriteRenderer[] Around(Layer layer)
    {
        var copies = new SpriteRenderer[8];
        for (int i = 0; i < copies.Length; i++)
        {
            var copy = copies[i] = Make(layer.File, layer.Part.Order - 14);
            float angle = i * Mathf.PI * .25f;
            copy.transform.SetParent(layer.View.transform, false);
            copy.transform.localPosition = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * layer.Part.Halo;
            copy.sharedMaterial = EnemyVisual.Solid;
        }
        return copies;
    }

    private bool Worn(Part part) => part.When == "all" || System.Array.IndexOf(part.When.Split('+'), _state) >= 0;

    private static void SetVisible(Layer layer, bool on)
    {
        layer.View.enabled = on;
        if (layer.Rim) layer.Rim.enabled = on;
        if (layer.Halo != null) foreach (var copy in layer.Halo) copy.enabled = on;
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

    internal string Set => _set;

    // Hands over what it wears. The key stays with its owner, and lights go out.
    internal void LeaveParts(Deaths deaths)
    {
        if (_layers == null) return;
        // The padlock opens, whatever it did before.
        if (string.Equals(_set, "enemy_lock", System.StringComparison.Ordinal)) State = "open";
        foreach (var layer in _layers)
        {
            string file = layer.Part.File;
            if (!layer.View.enabled || file.Contains("_key", System.StringComparison.Ordinal) || file.Contains("_lights", System.StringComparison.Ordinal) ||
                file.Contains("_thorns", System.StringComparison.Ordinal)) continue;
            deaths.Part(layer.File, layer.View, _worn ? _worn : null, layer.Part.Order);
        }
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
        view.transform.localRotation = Quaternion.Euler(0f, 0f, angle + layer.Part.Tilt);
        view.transform.localScale = new Vector3(layer.Part.Size, tall * layer.Part.Size, 1f);
        if (layer.Part.Sided) view.flipX = Side > 0f;
        // The white rim stays clean, only the drawing on top of it wears.
        view.sharedMaterial = _worn && !White && view == layer.View ? _worn : _head.sharedMaterial;
        view.color = White || view != layer.View ? _head.color : _head.color * layer.Part.Tone;
    }
}

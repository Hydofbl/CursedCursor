using System.Collections.Generic;
using UnityEngine;

// On a screen wider than the room, dark hedges frame it up to the edge of the screen.
// The hedges hang on the main camera. It draws the leaves that reach into the room, a second full-screen camera behind it draws the rest,
// both from the same pieces, so no line shows between them. A walk to the next room passes under the frame.
[DefaultExecutionOrder(1100)]
public sealed class RoomSides : MonoBehaviour
{
    // TransparentFX: the main camera sees it, the minimap does not. Only the slash and the puff are on it too.
    private const int Layer = 1, W = RoomDecay.W * 2, H = RoomDecay.H, Beside = RoomDecay.W / 2;
    private const float Half = 5f;
    private static readonly int Grid = Shader.PropertyToID("_Grid"), RoomId = Shader.PropertyToID("_Room"), Tint = Shader.PropertyToID("_Color");
    private static readonly string[] Floats = { "_Dim", "_Sat", "_Fine", "_Sway" };
    // Behind a gap between two leaves, per level.
    private static readonly Color32[] Shade = { new(38, 52, 10, 255), new(52, 44, 92, 255), new(20, 8, 34, 255), new(122, 122, 122, 255) };

    private readonly List<Object> _made = new();
    private readonly List<Material> _skins = new();
    private readonly Color32[] _pixels = new Color32[W * H];
    private Texture2D _grid;
    private Transform _frame;
    private Camera _main, _camera;
    private float _built, _next;

    internal static void Attach()
    {
        var sides = new GameObject("Room sides").AddComponent<RoomSides>();
        sides._main = Camera.main;
        sides._camera = sides.gameObject.AddComponent<Camera>();
        sides._camera.orthographic = true;
        sides._camera.cullingMask = 1 << Layer;
        sides._camera.clearFlags = CameraClearFlags.SolidColor;
        sides._camera.backgroundColor = Shade[Mathf.Clamp(VirusTuning.LevelIndex, 0, Shade.Length - 1)];
        sides._camera.depth = sides._main.depth - 5f;
        sides._camera.enabled = false;
    }

    private void LateUpdate()
    {
        if (!_main) return;
        bool wide = _main.rect.width < .999f;
        if (wide)
        {
            float half = Half * Screen.width / Mathf.Max(1, Screen.height);
            if (half > _built) wide = Build(half);
        }
        if (_frame && _frame.gameObject.activeSelf != wide) _frame.gameObject.SetActive(wide);
        _camera.enabled = wide && _main.isActiveAndEnabled;
        if (!wide) return;
        // The frame keeps its place on the screen when the camera zooms or shakes.
        float zoom = _main.orthographicSize / Half;
        var at = _main.transform.position;
        _frame.localScale = new Vector3(zoom, zoom, 1f);
        _camera.orthographicSize = _main.orthographicSize;
        transform.SetPositionAndRotation(at, _main.transform.rotation);
        foreach (var skin in _skins) skin.SetVector(RoomId, new Vector4(at.x, at.y, 36f * zoom, 10f * zoom));
        if (Time.unscaledTime < _next) return;
        _next = Time.unscaledTime + VirusTuning.I.RotStep;
        Spill();
    }

    // Rot at the edge of the room runs on into the frame and is gone after one unit.
    private void Spill()
    {
        var room = DungeonController.Instance.CurrentRoom;
        if (!room || !room.Decay || !_grid) return;
        int level = VirusTuning.LevelIndex, rest = level == 0 ? 0 : VirusTuning.I.WorstStage[level];
        bool changed = false;
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
        {
            int cell = x - Beside, inside = Mathf.Clamp(cell, 0, RoomDecay.W - 1), away = Mathf.Abs(cell - inside);
            int stage = rest;
            if (away < 3)
            {
                stage = room.Decay.StageAt(inside, y);
                if (away == 2) stage = (stage + rest + 1) / 2;
            }
            byte shade = (byte)Mathf.RoundToInt(stage * .3f * 255f);
            if (_pixels[y * W + x].a != 0 && _pixels[y * W + x].r == shade) continue;
            _pixels[y * W + x] = new Color32(shade, shade, shade, 255);
            changed = true;
        }
        if (!changed) return;
        _grid.SetPixels32(_pixels);
        _grid.Apply(false);
    }

    private bool Build(float half)
    {
        var room = DungeonController.Instance ? DungeonController.Instance.CurrentRoom : null;
        if (!room || !room.Decay) return false;
        var walls = room.GetComponentsInChildren<SpriteRenderer>(true);
        SpriteRenderer upLeft = Long(walls, room, "left_up_wall", 1f), upRight = Long(walls, room, "right_up_wall", 1f);
        SpriteRenderer downLeft = Long(walls, room, "left_down_wall", -1f), downRight = Long(walls, room, "right_down_wall", -1f);
        if (!upLeft || !upRight || !downLeft || !downRight) return false;
        Clear();
        _built = half;
        _next = 0f;
        _grid = new Texture2D(W, H, TextureFormat.RGBA32, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
        _made.Add(_grid);
        _frame = new GameObject("Side frame") { layer = Layer }.transform;
        _made.Add(_frame.gameObject);
        _frame.SetParent(_main.transform, false);
        _frame.localPosition = new Vector3(0f, 0f, -_main.transform.position.z);
        // Over the hedges and doors of the room (orders 0 to 5), under everything that fights.
        var group = _frame.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
        group.sortingLayerName = "Foreground";
        group.sortingOrder = 6;

        // The words of the last level are never mirrored.
        bool words = VirusTuning.LevelIndex == 3;
        float step = words ? .9f : .7f, edge = Half * _main.aspect;
        // Always the same hedge, and the dice of the game stay untouched.
        var dice = new System.Random(7 + VirusTuning.LevelIndex);
        float Roll(float from, float to) => from + (to - from) * (float)dice.NextDouble();
        int rows = Mathf.CeilToInt(6.3f / step);
        for (int side = -1; side <= 1; side += 2)
        {
            // Drawing, mirrored, upside down. The leafy end looks at the room, the cut end is off the screen or under another piece.
            var cuts = words
                ? new[] { (from: side > 0 ? upRight : upLeft, x: false, y: false) }
                : new[] { (from: upRight, x: side < 0, y: false), (from: downRight, x: side < 0, y: true), (from: upLeft, x: side > 0, y: false), (from: downLeft, x: side > 0, y: true) };
            var skins = new Material[cuts.Length];
            for (int i = 0; i < cuts.Length; i++) skins[i] = Skin(cuts[i].from, cuts[i].x, cuts[i].y);
            int last = -1;
            for (int row = -rows; row <= rows; row++)
            {
                float y = row * step + (words ? 0f : Roll(-.12f, .12f));
                // Less of the frame in front of the side doors.
                float start = edge - Roll(.34f, Mathf.Abs(y) < 1.6f ? .45f : .62f);
                for (int n = 0; start < half + .5f; n++)
                {
                    int pick = dice.Next(cuts.Length);
                    if (pick == last) pick = (pick + 1) % cuts.Length;
                    last = pick;
                    var (from, flipX, flipY) = cuts[pick];
                    Vector2 size = from.sprite.bounds.size, middle = from.sprite.bounds.center;
                    var piece = new GameObject("Side") { layer = Layer }.AddComponent<SpriteRenderer>();
                    piece.transform.SetParent(_frame, false);
                    Vector2 flip = new Vector2(flipX ? -1f : 1f, flipY ? -1f : 1f);
                    piece.transform.localScale = new Vector3(flip.x, flip.y, 1f);
                    piece.transform.localPosition = new Vector3(side * (start + size.x * .5f), y, 0f) - (Vector3)(middle * flip);
                    piece.sprite = from.sprite;
                    piece.sharedMaterial = skins[pick];
                    // The leaves of a row hang over the row below it.
                    piece.sortingOrder = (row + rows) * 8 + n;
                    // The next piece lies over this one, anywhere before its cut end.
                    start = n == 0 ? Roll(edge + .6f, edge + 2.4f) : start + size.x - Roll(.8f, 2f);
                }
            }
        }
        return true;
    }

    // One of the four long hedges above and below the room.
    private static SpriteRenderer Long(SpriteRenderer[] walls, Room room, string name, float up)
    {
        foreach (var view in walls)
        {
            if (view.name != name) continue;
            Vector2 at = view.transform.position - room.transform.position;
            if (at.y * up >= 3f && Mathf.Abs(at.x) >= 3f && Mathf.Abs(at.x) <= 6.5f) return view;
        }
        return null;
    }

    // The look of a hedge of this level, darker.
    private Material Skin(SpriteRenderer from, bool flipX, bool flipY)
    {
        var skin = new Material(from.sharedMaterial) { hideFlags = HideFlags.DontSave };
        _made.Add(skin);
        float light = VirusTuning.I.Ads.SideLight;
        // The rot shader takes its tint from the material, not from the renderer.
        if (skin.HasProperty(Tint)) skin.SetColor(Tint, new Color(light, light, light, 1f));
        if (!skin.HasProperty(Grid)) return skin;
        _skins.Add(skin);
        var block = new MaterialPropertyBlock();
        from.GetPropertyBlock(block);
        foreach (string name in Floats) if (block.HasFloat(name)) skin.SetFloat(name, block.GetFloat(name));
        // One unit to the right and up is this much of the drawing.
        Vector2 size = from.sprite.bounds.size;
        skin.SetVector("_ToUv", new Vector4((flipX ? -1f : 1f) / size.x, 0f, 0f, (flipY ? -1f : 1f) / size.y));
        skin.SetTexture(Grid, _grid);
        return skin;
    }

    private void Clear()
    {
        foreach (var thing in _made) if (thing) Destroy(thing);
        _made.Clear();
        _skins.Clear();
        System.Array.Clear(_pixels, 0, _pixels.Length);
    }

    private void OnDestroy() => Clear();
}

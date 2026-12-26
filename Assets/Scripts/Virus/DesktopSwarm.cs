using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// The rotting wallpaper. The desktop is cut into squares of 108 pixels, like the floor of the levels, and square by
// square the artist's own broken pictures take over, from the lower left to the upper right.
// Lies directly above the wallpaper: windows, icons and their names stay clean.
public sealed class DesktopSwarm : MonoBehaviour
{
    [Serializable]
    public class Tuning
    {
        [Tooltip("Size of one square in pixels of the 1920 x 1080 desktop")] public float Cell = 108f;
        [Tooltip("Seconds the old state is shown before the new squares turn, and how long all of them need")] public float Before = .6f, Spread = 1.4f;
        [Tooltip("Seconds one square needs to turn over")] public float Turn = .22f;
        [Tooltip("Every so many seconds a few neighbours turn over and show the wrong piece, for so long")] public float WrongEvery = 2.5f, WrongFor = .9f;
        [Tooltip("How many of them, and the seconds between two")] public int WrongFrom = 4, WrongTo = 6;
        public float WrongGap = .05f;
        [Tooltip("Share of the sky that is broken when level 3 was reached")] public float Sky = .5f;
        [Tooltip("Level 4: the square with the message opens this long after all the others")] public float NoteLate = .3f;
        [Tooltip("Level 4: brightness of the broken wallpaper. The names of the icons lie on it")] public float Light = .86f;
    }

    // What lies on a square. Clean is the wallpaper itself, nothing is drawn there.
    internal const int Clean = 0, Broken = 1;
    // The square with the message: the gap between her first window and her message, below the program windows.
    // Clear of the friend's window, which ends at 810.
    private static readonly Rect NoteAt = new(895 - 960, 540 - 1012, 455, 190);

    // Piece: the square whose picture lies here for a moment. Wrong: when it turns over.
    private struct Cell { public int From, To, Piece; public float At, Wrong; }

    private static int _shown = -1;
    private DecayLayer _layer;
    private readonly List<int> _broken = new();
    private RectTransform _note;
    private Cell[] _cells;
    private Tuning _t;
    private RectTransform _rect;
    private Vector2 _size, _picture;
    private int _columns, _rows, _stage;
    private float _age, _wrongAt, _busyUntil;
    private bool _changing;
    private TMPro.TMP_FontAsset _font;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() => _shown = -1;

    // True once, while the picture still has to change from what the player saw last time.
    internal int Old => _changing && _age < _t.Before ? _shownBefore : _stage;
    private int _shownBefore;

    // stage: 1 clean to 4. hill: the artist's broken wallpaper.
    internal void Set(int stage, Sprite hill, TMPro.TMP_FontAsset font, Tuning tuning)
    {
        _t = tuning;
        _font = font;
        _rect = (RectTransform)transform;
        _stage = Mathf.Clamp(stage, 1, 4);
        _shownBefore = _shown < 0 || Juice.Motion <= 0f ? _stage : _shown;
        _changing = _shownBefore != _stage;
        _shown = _stage;
        _age = 0f;
        if (!GetComponent<Canvas>()) gameObject.AddComponent<Canvas>();
        foreach (Transform child in transform) Destroy(child.gameObject);
        _note = null;
        // One picture for all levels, as large as the clean one, so hill and clouds stay where they were.
        var node = new GameObject("Squares", typeof(RectTransform)) { layer = gameObject.layer };
        node.transform.SetParent(transform, false);
        _layer = node.AddComponent<DecayLayer>();
        _layer.raycastTarget = false;
        _layer.Art = hill;
        _layer.color = new Color(_t.Light, _t.Light, _t.Light);
        if (_stage == 4) Note();
        _size = Vector2.zero;
    }

    // size: the whole desktop. picture: how large the wallpaper is drawn, so the broken one lies exactly on it.
    internal void Fit(Vector2 size, Vector2 picture)
    {
        if (_t == null || (size == _size && picture == _picture)) return;
        _size = size;
        _picture = picture;
        _columns = Mathf.CeilToInt(size.x / _t.Cell);
        _rows = Mathf.CeilToInt(size.y / _t.Cell);
        _cells = new Cell[_columns * _rows];
        for (int i = 0; i < _cells.Length; i++)
        {
            int to = At(i, _stage);
            float rank = Mathf.Clamp01((i % _columns / (float)_columns * .6f + i / _columns / (float)_rows * .4f) * .9f + Noise(i) * .1f);
            _cells[i] = new Cell { From = _changing ? At(i, _shownBefore) : to, To = to, Wrong = float.MaxValue, At = _changing ? _t.Before + rank * (_t.Spread - _t.Turn) : -9f };
        }
        _broken.Clear();
        for (int i = 0; i < _cells.Length; i++) if (_cells[i].To != Clean) _broken.Add(i);
        _busyUntil = _changing ? _t.Before + _t.Spread : 0f;
        Draw();
    }

    private static float Noise(int i) => Mathf.Repeat(Mathf.Sin(i * 12.9898f + 4.1f) * 43758.547f, 1f);

    // Upper edge of the hill in the wallpaper, both from 0 to 1.
    private static float Horizon(float x) => x < .23f ? Mathf.Lerp(.415f, .465f, x / .23f) : Mathf.Lerp(.465f, .28f, (x - .23f) / .77f);

    private Vector2 Middle(int i) => new((i % _columns + .5f) * _t.Cell / _size.x, (i / _columns + .5f) * _t.Cell / _size.y);

    private int At(int i, int stage)
    {
        if (stage <= 1) return Clean;
        Vector2 p = Middle(i);
        // Place inside the wallpaper, which may be cut off on other screen shapes.
        float x = (p.x - .5f) * _size.x / _picture.x + .5f, half = _t.Cell * .5f / _picture.y, y = (p.y - .5f) * _size.y / _picture.y + .5f;
        float line = Horizon(Mathf.Clamp01(x));
        // Only whole squares of the hill turn, or the broken sky would show too early.
        if (stage == 2) return y + half < line + .012f ? Broken : Clean;
        if (stage >= 4) return Broken;
        if (y < line + half) return Broken;
        float way = (p.x + (y - line) / Mathf.Max(.1f, 1f - line)) * .5f + (Noise(i) - .5f) * .14f;
        return way < _t.Sky ? Broken : Clean;
    }

    // The big serif belongs to missing things only.
    private void Note()
    {
        if (!Localization.Has("desk.wallMissing")) return;
        _note = UiKit.Box(transform, "Missing", NoteAt.center.x, NoteAt.center.y, NoteAt.width, NoteAt.height, Color.white);
        var serif = VirusArt.I && VirusArt.I.Serif ? VirusArt.I.Serif : _font;
        // The thin sunken frame of a picture that did not load, and its little crossed-out picture.
        var dark = new Color32(128, 128, 128, 255);
        var pale = new Color32(212, 208, 200, 255);
        float w = NoteAt.width - 16f, h = NoteAt.height - 16f;
        UiKit.Box(_note, "Frame", 0, h * .5f, w, 2, dark);
        UiKit.Box(_note, "Frame", -w * .5f, 0, 2, h, dark);
        UiKit.Box(_note, "Frame", 0, -h * .5f, w, 2, pale);
        UiKit.Box(_note, "Frame", w * .5f, 0, 2, h, pale);
        var broken = UiKit.Box(_note, "Broken picture", 52 - w * .5f, 0, 72, 72, dark);
        UiKit.Box(broken, "Paper", 0, 0, 68, 68, Color.white);
        UiKit.Box(broken, "Sky", 0, 9, 56, 38, new Color32(168, 204, 244, 255));
        UiKit.Box(broken, "Hill", 0, -19, 56, 18, new Color32(142, 188, 110, 255));
        // The cross: first both bars in ink, then both in purple, so the middle stays open.
        for (int i = 0; i < 4; i++)
            UiKit.Box(broken, "Cross", 0, 0, i < 2 ? 62 : 54, i < 2 ? 18 : 10, i < 2 ? UiKit.Ink : new Color32(124, 58, 196, 255)).localRotation = Quaternion.Euler(0f, 0f, i % 2 == 0 ? 45f : -45f);
        // The file name keeps a line of its own, also with a space in it.
        string text = Localization.Get("desk.wallMissing");
        int dot = text.IndexOf('.'), gap = dot < 0 ? -1 : text.IndexOf(' ', dot);
        if (gap > 0) text = text.Substring(0, gap) + "\n" + text.Substring(gap + 1);
        var label = UiKit.Label(_note, serif, text, 46, 0, w - 116f, h - 20f, 48, Color.black, TMPro.TextAlignmentOptions.Left);
        label.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
        // The font given here has no regular cut to look for.
        label.font = serif;
        UiKit.Fit(label, 26);
        _note.gameObject.SetActive(!_changing);
    }

    // Reserved even before it opens: her windows look for another place.
    internal RectTransform Reserved => _note;

    private void Update()
    {
        if (_cells == null || Portal.Open) return;
        float before = _age;
        _age += Mathf.Min(Time.unscaledDeltaTime, .034f);
        if (_changing)
        {
            Draw();
            if (before < _t.Before && _age >= _t.Before) Sfx.Play(Sound.Swoosh, .25f, .6f);
            float open = _note ? (_age - _busyUntil - _t.NoteLate) / _t.Turn : 1f;
            if (_note && open > 0f)
            {
                if (!_note.gameObject.activeSelf) Sfx.Play(Sound.Pop, .3f, .7f);
                _note.gameObject.SetActive(true);
                _note.localScale = new Vector3(Mathf.Sin(Mathf.Clamp01(open) * Mathf.PI * .5f), 1f, 1f);
            }
            if (_age < _busyUntil + .05f || open < 1f) return;
            _changing = false;
            _wrongAt = _age + 1f;
            return;
        }
        if (Juice.Motion <= 0f || _broken.Count == 0) return;
        if (_age >= _wrongAt)
        {
            _wrongAt = _age + _t.WrongEvery;
            Mistake();
        }
        // One more picture after the last turn, so every square ends flat.
        if (before <= _busyUntil) Draw();
    }

    // A few neighbours in a block, one after the other.
    private void Mistake()
    {
        int start = _broken[UnityEngine.Random.Range(0, _broken.Count)], x = start % _columns, y = start / _columns;
        int left = UnityEngine.Random.Range(_t.WrongFrom, _t.WrongTo + 1), turned = 0;
        int right = x + 2 < _columns ? 1 : -1, up = y + 1 < _rows ? 1 : -1;
        for (int k = 0; k < 6 && turned < left; k++)
        {
            int cx = x + right * (k % 3), cy = y + up * (k / 3);
            if (cx < 0 || cx >= _columns || cy < 0 || cy >= _rows) continue;
            int cell = cy * _columns + cx, piece = cy * _columns + (cx + 1 < _columns ? cx + 1 : cx - 1);
            if (_cells[cell].To == Clean) continue;
            _cells[cell].Piece = piece;
            _cells[cell].Wrong = _age + turned++ * _t.WrongGap;
        }
        _busyUntil = _age + turned * _t.WrongGap + _t.WrongFor + _t.Turn * 2f;
    }

    private Vector2 Centre(int i) => new((i % _columns + .5f) * _t.Cell - _size.x * .5f, (i / _columns + .5f) * _t.Cell - _size.y * .5f);

    // What lies below is always drawn whole. A square that turns is one card on top of it, so no gap can open.
    private void Draw()
    {
        if (!_layer) return;
        _layer.Begin();
        Vector2 full = Vector2.one * _t.Cell;
        for (int i = 0; i < _cells.Length; i++)
        {
            var cell = _cells[i];
            float t = Mathf.Clamp01((_age - cell.At) / _t.Turn);
            var at = Centre(i);
            if (cell.From != Clean || t >= 1f && cell.To != Clean) _layer.Add(at, full, at, 1f);
            // The broken piece opens over the clean wallpaper.
            else if (cell.To != Clean && t > 0f) _layer.Add(at, new Vector2(_t.Cell * Mathf.Sin(t * Mathf.PI * .5f), _t.Cell), at, .7f + .3f * t);
        }
        for (int i = 0; i < _cells.Length; i++)
        {
            float age = _age - _cells[i].Wrong;
            if (age < 0f) continue;
            float back = age - _t.Turn - _t.WrongFor, turn = Mathf.Clamp01((back > 0f ? back : age) / _t.Turn);
            if (back >= _t.Turn) { _cells[i].Wrong = float.MaxValue; continue; }
            // First half: the side that goes away. Second half: the other one.
            bool wrong = back > 0f ? turn < .5f : turn >= .5f;
            float wide = Mathf.Abs(Mathf.Cos(turn * Mathf.PI));
            var at = Centre(i);
            _layer.Add(at, new Vector2(_t.Cell * wide, _t.Cell), wrong ? Centre(_cells[i].Piece) : at, .65f + .35f * wide);
        }
        _layer.End(_picture, _t.Cell);
    }
}

// Squares out of one picture, in one mesh.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class DecayLayer : MaskableGraphic
{
    private readonly List<(Vector2 At, Vector2 Size, Vector2 Piece, float Light)> _squares = new(512);
    private Vector2 _picture = Vector2.one;
    private float _cell;
    internal Sprite Art;

    public override Texture mainTexture => Art ? Art.texture : Texture2D.whiteTexture;

    internal void Begin() => _squares.Clear();
    // piece: the middle of the square whose picture is shown. It is squeezed, not cut, when size is narrow.
    internal void Add(Vector2 at, Vector2 size, Vector2 piece, float light) => _squares.Add((at, size, piece, light));
    internal void End(Vector2 picture, float cell) { _picture = picture; _cell = cell; SetVerticesDirty(); }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        var uv = Art ? UnityEngine.Sprites.DataUtility.GetOuterUV(Art) : new Vector4(0f, 0f, 1f, 1f);
        foreach (var (at, size, piece, light) in _squares)
        {
            var tint = new Color(color.r * light, color.g * light, color.b * light, color.a);
            int first = mesh.currentVertCount;
            for (int i = 0; i < 4; i++)
            {
                Vector2 side = new(i is 0 or 1 ? -.5f : .5f, i is 0 or 3 ? -.5f : .5f);
                Vector2 p = piece + side * _cell;
                float u = Mathf.Clamp01(p.x / _picture.x + .5f), v = Mathf.Clamp01(p.y / _picture.y + .5f);
                mesh.AddVert(at + Vector2.Scale(size, side), tint, new Vector2(Mathf.Lerp(uv.x, uv.z, u), Mathf.Lerp(uv.y, uv.w, v)));
            }
            mesh.AddTriangle(first, first + 1, first + 2);
            mesh.AddTriangle(first + 2, first + 3, first);
        }
    }
}

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// The end of the window war, played like a won game of Solitaire: the closed windows hop over the desktop and leave
// copies. Then everything hangs, the desktop is "not found", comes back as it was, and the trails go, oldest copy first.
// All copies are one mesh with one picture, so hundreds of them cost one draw call.
public sealed class WindowCascade : MaskableGraphic, IPointerDownHandler, ICanvasRaycastFilter
{
    // Starting values until somebody plays.
    [Serializable]
    public class Tuning
    {
        [Tooltip("Width of one window, of 1920. The height follows the drawing")] public float Width = 400f;
        [Tooltip("Pixels from one copy to the next")] public float Spacing = 78f;
        [Tooltip("How many windows hop, and seconds between two of them")] public int Count = 7;
        public float Every = .22f;
        [Tooltip("Pixels per second squared, what is left after a bounce, and the slowest and fastest way to the side")] public float Gravity = 2100f, Bounce = .78f;
        public float Slow = 360f, Fast = 630f;
        [Tooltip("Seconds: the hopping, the hanging, the blue screen")] public float Rain = 3.2f, Freeze = 2.3f, Blue = 5f;
        [Tooltip("Seconds until the picture is drawn again from top to bottom, in how many strips, and the rest after it")] public float Redraw = .6f;
        public int Strips = 8;
        public float Rest = .5f;
        [Tooltip("Seconds until the last copy is gone, and seconds one copy needs to fold into its X")] public float Leave = 2.4f, Fold = .12f;
        [Tooltip("The first window of a trail is the last one to go. It hesitates for so many seconds")] public float LastWaits = .25f;
        [Tooltip("Seconds of silence until the first windows say that they do not answer")] public float Hung = .4f;
        [Tooltip("Seconds between the tails of two trails")] public float TailGap = .12f;
        [Tooltip("The blue screen keeps the first keys and clicks for so many seconds")] public float DeafTime = .8f;
    }

    private enum Phase { Rain, Freeze, Blue, Redraw, Rest, Leave }

    private struct Print { public int Chain; public Vector2 At; public float Born, Gone; public bool Last; }

    private const int Columns = 1, Rows = 2, Wide = 680, High = 352;
    private static readonly Color32 CrashBlue = new(0, 0, 130, 255);

    private Tuning _t;
    private TMP_FontAsset _font;
    private RenderTexture _sheet;
    private readonly List<Print> _prints = new();
    private RectTransform _crash, _screen;
    private Phase _phase;
    private float _time;
    private int _shown, _gone;
    private bool _swallow, _dead, _hung;
    // The first time it plays to its end. After that a click is enough.
    private static bool _seen;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() => _seen = false;

    public override Texture mainTexture => _sheet ? _sheet : s_WhiteTexture;
    // Nothing on the desktop moves meanwhile, only the pointer of the player.
    internal bool Hangs => !_dead && _phase is Phase.Freeze or Phase.Blue or Phase.Redraw or Phase.Rest;

    // screen: what the blue screen covers. bare: the drawing has no sign and no button of its own.
    internal static WindowCascade Come(RectTransform parent, RectTransform screen, TMP_FontAsset font, Tuning tuning, Sprite frame, bool bare)
    {
        var go = new GameObject("Cascade", typeof(RectTransform), typeof(CanvasRenderer)) { layer = parent.gameObject.layer };
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        var show = go.AddComponent<WindowCascade>();
        show._t = tuning;
        show._font = font;
        show._screen = screen;
        show.Bake(frame, bare);
        show.Lay(parent.rect.size);
        return show;
    }

    // ------------------------------------------------ the windows, drawn once into one sheet

    private void Bake(Sprite frame, bool bare)
    {
        int layer = LayerMask.NameToLayer("UI");
        var stage = new GameObject("Cascade sheet", typeof(RectTransform), typeof(Canvas)) { layer = layer };
        stage.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        var paper = (RectTransform)stage.transform;
        paper.position = new Vector3(0f, 50000f, 0f);
        paper.sizeDelta = new Vector2(Columns * Wide, Rows * High);
        for (int i = 0; i < Rows; i++)
        {
            var body = UiKit.Picture(paper, "Window", 0, ((Rows - 1) * .5f - i) * High, Wide, High, frame).transform;
            if (bare)
            {
                UiKit.Picture(body, "Sign", -240, 1, 110, 110, VirusArt.Get("uyari icon"));
                var plate = UiKit.Box(body, "Plate", 0, -122, 240, 70, Color.white).GetComponent<Image>();
                plate.sprite = UiKit.Sliced("xp button", new Vector4(10, 10, 10, 10), 1.7f);
                plate.type = Image.Type.Sliced;
            }
            // Places are measured in the drawing: title bar, the paper beside the sign, the plate.
            var title = UiKit.Title(body, _font, Localization.Get("hans.name") + (i == 1 ? " " + Localization.Get("boss.1.hung") : ""), -33, 138, 556, 64, 42, UiKit.LevelTitle, TextAlignmentOptions.Left);
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.overflowMode = TextOverflowModes.Ellipsis;
            UiKit.Fit(title, 34f);
            UiKit.Fit(UiKit.Label(body, _font, Localization.Get("crash.closed"), 70, 4, 460, 138, 40, UiKit.Ink, TextAlignmentOptions.Left), 32f);
            UiKit.Fit(UiKit.Label(body, _font, Localization.Get("crash.ok"), 0, -122, 220, 58, 34, UiKit.Ink, TextAlignmentOptions.Center), 26f);
        }
        _sheet = new RenderTexture(Columns * Wide, Rows * High, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { name = "Cascade sheet", useMipMap = true, autoGenerateMips = true, filterMode = FilterMode.Trilinear };
        var eye = new GameObject("Cascade eye") { layer = layer }.AddComponent<Camera>();
        eye.transform.position = paper.position + Vector3.back * 10f;
        eye.orthographic = true;
        eye.orthographicSize = Rows * High * .5f;
        eye.aspect = (float)(Columns * Wide) / (Rows * High);
        eye.cullingMask = 1 << layer;
        eye.clearFlags = CameraClearFlags.SolidColor;
        eye.backgroundColor = Color.clear;
        eye.targetTexture = _sheet;
        eye.enabled = false;
        Canvas.ForceUpdateCanvases();
        eye.Render();
        eye.targetTexture = null;
        DestroyImmediate(eye.gameObject);
        DestroyImmediate(stage);
    }

    // ------------------------------------------------ all ways are known before the first window falls

    private void Lay(Vector2 room)
    {
        Vector2 half = room * .5f;
        float tall = _t.Width * High / Wide;
        for (int i = 0; i < _t.Count; i++)
        {
            float share = _t.Count > 1 ? i / (_t.Count - 1f) : 0f, time = .3f + i * _t.Every;
            var at = new Vector2(Mathf.Lerp(-half.x * .5f, half.x * .6f, share), half.y - tall);
            var speed = new Vector2((i % 2 == 0 ? -1f : 1f) * Mathf.Lerp(_t.Slow, _t.Fast, share), 60f);
            Vector2 last = Vector2.positiveInfinity;
            // The lower edge stands on the taskbar.
            float floor = 62f - half.y + tall * .5f;
            const float step = 1f / 120f;
            for (; time < _t.Rain && Mathf.Abs(at.x) < half.x + _t.Width * .5f; time += step)
            {
                if ((at - last).sqrMagnitude > _t.Spacing * _t.Spacing) _prints.Add(new Print { Chain = i, At = last = at, Born = time });
                speed.y -= _t.Gravity * step;
                at += speed * step;
                if (at.y < floor) { at.y = floor; speed.y = Mathf.Abs(speed.y) * _t.Bounce; }
            }
        }
        _prints.Sort((a, b) => a.Born.CompareTo(b.Born));
        // From the tail to the head of every trail, faster and faster.
        var count = new int[_t.Count];
        foreach (var print in _prints) count[print.Chain]++;
        var order = new int[_t.Count];
        float time0 = _t.Leave - _t.Fold - _t.LastWaits - _t.TailGap * (_t.Count - 1);
        for (int i = 0; i < _prints.Count; i++)
        {
            var print = _prints[i];
            print.Last = order[print.Chain] == count[print.Chain] - 1;
            float share = order[print.Chain]++ / Mathf.Max(1f, count[print.Chain] - 1f);
            print.Gone = print.Chain * _t.TailGap + time0 * (1f - (1f - share) * (1f - share)) * .5f + time0 * share * .5f + (print.Last ? _t.LastWaits : 0f);
            _prints[i] = print;
        }
    }

    // ------------------------------------------------ every frame

    private void Update()
    {
        if (_dead) return;
        if (Portal.Open) { Kill(); return; }
        if (_swallow && !Input.GetMouseButton(0) && !Input.GetMouseButton(1) && !Input.GetMouseButton(2)) _swallow = false;
        _time += Mathf.Min(Time.unscaledDeltaTime, .034f);
        switch (_phase)
        {
            case Phase.Rain:
                int before = _shown;
                while (_shown < _prints.Count && _prints[_shown].Born <= _time) _shown++;
                if (_shown == before && _time < _t.Rain) break;
                if (_shown / 4 != before / 4) Sfx.Play(Sound.Pop, .2f, .85f + .5f * _shown / _prints.Count, 0f, true);
                SetVerticesDirty();
                if (_time >= _t.Rain) Next(Phase.Freeze);
                break;
            case Phase.Freeze when !_hung && _time >= _t.Hung: _hung = true; SetVerticesDirty(); break;
            case Phase.Freeze when _time >= _t.Freeze: Crash(); Next(Phase.Blue); break;
            case Phase.Blue when _time >= _t.Blue || _time >= _t.DeafTime && Input.anyKeyDown: _seen = _swallow = true; Next(Phase.Redraw); break;
            case Phase.Redraw:
            {
                float left = 1f - Mathf.Floor(Mathf.Clamp01(_time / _t.Redraw) * _t.Strips) / _t.Strips;
                _crash.anchorMax = new Vector2(1f, left);
                if (_time < _t.Redraw) break;
                Destroy(_crash.gameObject);
                _crash = null;
                Next(Phase.Rest);
                break;
            }
            case Phase.Rest when _time >= _t.Rest: Next(Phase.Leave); break;
            case Phase.Leave:
                int gone = 0;
                foreach (var print in _prints) if (print.Gone <= _time) gone++;
                if (gone / 4 != _gone / 4) Sfx.Play(Sound.Tick, .3f, .8f + .7f * gone / _prints.Count, 0f, true);
                _gone = gone;
                SetVerticesDirty();
                if (_time >= _t.Leave + _t.Fold && !_swallow) Kill();
                break;
        }
    }

    private void Next(Phase phase) { _phase = phase; _time = 0f; }

    // Whoever has just closed forty windows is still clicking: nothing is skipped the first time.
    public void OnPointerDown(PointerEventData data)
    {
        _swallow = true;
        if (_seen && _phase < Phase.Blue) Next(Phase.Leave);
    }

    // Only where a window really lies. The taskbar is higher and stays free.
    public bool IsRaycastLocationValid(Vector2 screen, Camera eye)
    {
        if (_dead) return false;
        if (_swallow) return true;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screen, eye, out var at)) return false;
        Vector2 half = new Vector2(_t.Width, _t.Width * High / Wide) * .5f;
        for (int i = 0; i < _shown; i++)
        {
            if (_phase == Phase.Leave && _prints[i].Gone <= _time) continue;
            Vector2 far = at - _prints[i].At;
            if (Mathf.Abs(far.x) < half.x && Mathf.Abs(far.y) < half.y) return true;
        }
        return false;
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if (_t == null) return;
        Vector2 half = new Vector2(_t.Width, _t.Width * High / Wide) * .5f;
        for (int i = 0; i < _shown; i++)
        {
            var print = _prints[i];
            float fold = _phase == Phase.Leave ? Mathf.Clamp01((_time - print.Gone) / _t.Fold) : 0f;
            if (fold >= 1f) continue;
            fold *= fold;
            // Squeezed into its own X, like every window here.
            Vector2 at = print.At + new Vector2(half.x * .9f, half.y * .8f) * fold, size = new(half.x * (1f - .9f * fold), half.y * (1f - fold));
            int row = _hung && print.Last ? 0 : 1, first = mesh.currentVertCount;
            float u0 = 0f, u1 = 1f, v0 = row / (float)Rows, v1 = (row + 1f) / Rows;
            mesh.AddVert(new Vector3(at.x - size.x, at.y - size.y), color, new Vector2(u0, v0));
            mesh.AddVert(new Vector3(at.x - size.x, at.y + size.y), color, new Vector2(u0, v1));
            mesh.AddVert(new Vector3(at.x + size.x, at.y + size.y), color, new Vector2(u1, v1));
            mesh.AddVert(new Vector3(at.x + size.x, at.y - size.y), color, new Vector2(u1, v0));
            mesh.AddTriangle(first, first + 1, first + 2);
            mesh.AddTriangle(first, first + 2, first + 3);
        }
    }

    // ------------------------------------------------ 404

    private void Crash()
    {
        // It lies on everything, also on the taskbar and the messages. Only the pointer of the player stays above it: the game still runs.
        var root = _screen;
        _crash = UiKit.Box(root, "Crash", 0, 0, 0, 0, CrashBlue);
        _crash.gameObject.AddComponent<RectMask2D>();
        _crash.GetComponent<Image>().raycastTarget = true;
        _crash.anchorMin = Vector2.zero;
        _crash.anchorMax = Vector2.one;
        _crash.sizeDelta = Vector2.zero;
        var text = UiKit.Label(_crash, _font, string.Join("\n\n", Localization.Get("crash.404.a"), Localization.Get("crash.404.b"), Localization.Get("crash.404.c"), "*** STOP: 0x00000404 (hansette.sys)", Localization.Get("crash.404.d")), 0, 0, 1664, 888, 32, Color.white, TextAlignmentOptions.TopLeft);
        // Hangs from the lower edge: it is wiped away, not pushed.
        text.rectTransform.anchorMin = text.rectTransform.anchorMax = Vector2.zero;
        text.rectTransform.anchoredPosition = root.rect.size * .5f - new Vector2(32f, 0f);
        text.lineSpacing = 18f;
        Sfx.Play(Sound.Thud, .5f, .6f);
    }

    // ------------------------------------------------ the end

    internal void Kill()
    {
        if (_dead) return;
        _dead = true;
        Destroy(gameObject);
    }

    protected override void OnDestroy()
    {
        _dead = true;
        if (_crash) Destroy(_crash.gameObject);
        if (_sheet) { _sheet.Release(); Destroy(_sheet); }
        base.OnDestroy();
    }
}

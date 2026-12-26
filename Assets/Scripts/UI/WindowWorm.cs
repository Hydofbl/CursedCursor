using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// One window that leaves a copy of itself wherever it is dragged. Hansette takes it by the corner, runs with it in an S
// over the whole desktop, lets everybody look at it, and pulls it out behind the taskbar.
// The copies are pictures: this one object takes their clicks, and they never count as closed windows.
public sealed class WindowWorm : MonoBehaviour, IPointerDownHandler, ICanvasRaycastFilter
{
    // Starting values until somebody plays.
    [Serializable]
    public class Tuning
    {
        [Tooltip("Times on one desktop, and seconds between two of them")] public int Most = 2;
        public float Every = 40f;
        [Tooltip("Width of one window. The height follows the advert")] public float Width = 620f;
        [Tooltip("Size of the last row. The first one is 1")] public float Grow = 1.2f;
        [Tooltip("Pixels from one copy to the next, and the fewest and most copies")] public float Spacing = 170f;
        public int Least = 26, Copies = 34;
        [Tooltip("Seconds: her way to the corner, the shaking")] public float Come = .3f, Shake = .3f;
        [Tooltip("Seconds until the screen is full, and the pace at the start and at the end of it")] public float Fill = 1.4f;
        public float PaceFrom = .07f, PaceTo = .04f;
        [Tooltip("Seconds it stays, how much of that is silence, and how long the wave needs")] public float Hold = 1.6f, Silence = .15f, Wave = 1f;
        [Tooltip("How high the wave lifts a window")] public float WaveHeight = 26f;
        [Tooltip("The head: degrees it turns and pixels it leans to the pointer")] public float LookTurn = 9f, LookLean = 20f;
        [Tooltip("Seconds it needs to leave. This share of it is for rolling up, the rest for squeezing past the taskbar")] public float Leave = .9f, RollUp = .68f;
        [Tooltip("Degrees the taskbar gives way")] public float Sag = .55f;
        [Tooltip("Seconds until it is gone after a click")] public float Dissolve = .2f;
        [Tooltip("Real windows it leaves behind")] public int RealLeast = 4, RealMost = 6;
    }

    private enum Phase { Come, Shake, Run, Fill, Hold, Leave, Dissolve, Settle }

    private sealed class Part
    {
        public RectTransform Body;
        public float Way, Wobble, Tilt;
        public Spring In;
    }

    private PopupStorm _storm;
    private Tuning _t;
    private RectTransform _rect, _canvas, _head, _bar, _clock;
    private readonly List<Part> _parts = new();
    private readonly List<Vector2> _points = new();
    private readonly List<float> _lengths = new(), _corners = new();
    private float[] _slots;
    private Phase _phase;
    private float _time, _run, _body, _all, _top, _low, _height, _homeSize, _side = 1f;
    private int _count;
    private bool _calm, _swallow, _left, _dead, _hasScrew, _waved, _hit;
    private Vector2 _home, _clickAt, _headWas, _barHome, _barSet, _size;
    private Vector3 _clockSet;
    private float _clockDrop, _frontWas, _sizeWas;
    private Quaternion _barTurn;
    private Spring _headIn, _headTurn, _leanX, _leanY, _sag;

    // For her pointer.
    internal bool Working => !_dead && _phase < Phase.Dissolve;
    internal bool Coming => Working && _phase == Phase.Come;
    internal bool Dragging => Working && _phase < Phase.Hold;
    internal bool Leaving => Working && _phase == Phase.Leave;
    internal float ComeTime => _t.Come;
    internal Vector3 Grip => _head.TransformPoint(new Vector2(_side * (_t.Width * .5f - 52f), _height * .5f - 24f));

    // Starts it at once, for tests and pictures.
    public static void Now()
    {
        var storm = FindFirstObjectByType<PopupStorm>();
        if (storm) storm.CrawlNow();
    }

    // from: a window of the same advert that is already open, or nothing. size: how large that one is, 1 = as large as a copy.
    internal static WindowWorm Come(PopupStorm storm, TMP_FontAsset font, Tuning tuning, int ad, Vector2? from, float size)
    {
        var rect = UiKit.Box(storm.transform, "Worm", 0, 0, 0, 0, Color.clear);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.GetComponent<Image>().raycastTarget = true;
        var worm = rect.gameObject.AddComponent<WindowWorm>();
        worm._storm = storm;
        worm._t = tuning;
        worm._rect = rect;
        worm._calm = Juice.Motion <= 0f;
        worm._size = ((RectTransform)storm.transform).rect.size;
        // A canvas of its own: the rest of the desktop is not drawn anew while it moves.
        worm._canvas = UiKit.Box(storm.transform, "Worm body", 0, 0, 0, 0, Color.clear);
        var parent = storm.GetComponentInParent<Canvas>();
        var canvas = worm._canvas.gameObject.AddComponent<Canvas>();
        if (parent) canvas.additionalShaderChannels = parent.additionalShaderChannels;
        worm._head = worm.Window(font, ad);
        worm.Lay();
        worm._home = from ?? worm.Along(0f);
        worm._homeSize = from.HasValue ? size : 1f;
        worm._headIn.Value = from.HasValue || worm._calm ? 1f : 0f;
        worm._phase = worm._calm ? Phase.Fill : Phase.Come;
        if (worm._calm) worm._head.gameObject.SetActive(false);
        worm.Bar();
        worm.Draw(0f);
        return worm;
    }

    // The same advert window as the real ones, larger.
    private RectTransform Window(TMP_FontAsset font, int index)
    {
        var ad = PopupStorm.Adverts[index];
        float w = _t.Width, aw = w - 12f, s = aw / ad.W, ah = ad.H * s, h = _height = ah + 54f;
        var body = UiKit.Box(_canvas, "Copy", 0, 0, w, h, Color.clear);
        // The empty middle of the window needs no picture of its own.
        body.GetComponent<Image>().enabled = false;
        UiKit.Window(body, "Window", 0, 0, w, h, "literally bos frame", .4f, Color.white);
        UiKit.Title(body, font, Localization.Get("ad.title"), -22, h / 2 - 25, w - 84, 34, 24, Color.white, TextAlignmentOptions.Left);
        var picture = UiKit.Picture(body, "Advert", 0, -21, aw, ah, VirusArt.Get(ad.Art));
        foreach (var text in ad.Texts)
        {
            var at = text.At.center;
            UiKit.Fit(UiKit.Title(picture.transform, font, Localization.Get(text.Key), at.x * s - aw / 2, ah / 2 - at.y * s, text.At.width * s, text.At.height * s, text.Size * s, text.White ? Color.white : UiKit.Dark, TextAlignmentOptions.Center), 14f);
        }
        UiKit.Picture(body, "Close", w / 2 - 28, h / 2 - 25, 36, 36, VirusArt.Get("X BUT"));
        return body;
    }

    // ------------------------------------------------ the way

    // Rows from side to side with a bend between them. The last row always ends at the right, above the clock.
    private void Lay()
    {
        float w = _t.Width, half = _size.y * .5f;
        // A little over the upper edge. The lowest window ends behind the taskbar.
        _top = half + 24f - _height * .5f;
        _low = -14f - half + _height * .5f * _t.Grow;
        int rows = 3;
        while (rows < 6 && (_top - _low) / (rows - 1) > _height - 60f) rows++;
        float side = rows % 2 == 1 ? -1f : 1f;
        _points.Clear();
        _lengths.Clear();
        float Reach(float y) => _size.x * .5f + 30f - w * .5f * Scale(y);
        for (int row = 0; row < rows; row++, side = -side)
        {
            float y = Mathf.Lerp(_top, _low, row / (rows - 1f));
            Add(new Vector2(side * Reach(y), y));
            _corners.Add(_lengths[^1]);
            Add(new Vector2(-side * Reach(y), y));
            _corners.Add(_lengths[^1]);
            if (row == rows - 1) break;
            float next = Mathf.Lerp(_top, _low, (row + 1f) / (rows - 1f));
            for (int i = 1; i < 8; i++)
            {
                float k = i / 8f;
                Add(new Vector2(-side * (Mathf.Lerp(Reach(y), Reach(next), k) + Mathf.Sin(k * Mathf.PI) * 46f), Mathf.Lerp(y, next, k)));
            }
        }
        _body = _lengths[^1];
        Vector2 end = _points[^1];
        // Straight down, until the last piece is below the screen.
        Add(end + new Vector2(30f, -120f));
        Add(end + new Vector2(30f, -_height * _t.Grow - 220f));
        _all = _lengths[^1];
        _count = Mathf.Clamp(Mathf.RoundToInt(_body / _t.Spacing), _t.Least, _t.Copies);
        _slots = new float[_count];
        for (int i = 0; i < _count; i++) _slots[i] = _body * i / (_count - 1f);
        // One copy stands exactly in each corner, or the wallpaper shows through there.
        foreach (float corner in _corners)
        {
            int near = 0;
            for (int i = 1; i < _count; i++) if (Mathf.Abs(_slots[i] - corner) < Mathf.Abs(_slots[near] - corner)) near = i;
            _slots[near] = corner;
        }
    }

    private void Add(Vector2 point)
    {
        _lengths.Add(_points.Count == 0 ? 0f : _lengths[^1] + (point - _points[^1]).magnitude);
        _points.Add(point);
    }

    private Vector2 Along(float way)
    {
        for (int i = 1; i < _points.Count; i++)
            if (way <= _lengths[i]) return Vector2.Lerp(_points[i - 1], _points[i], Mathf.InverseLerp(_lengths[i - 1], _lengths[i], way));
        return _points[^1];
    }

    private float Scale(float y) => Mathf.Lerp(1f, _t.Grow, Mathf.InverseLerp(_top, _low, y));

    // When the copy at this share of the way comes, as a share of the time. The pace runs evenly from the first to the last.
    private float When(float share) => (_t.PaceFrom * share - (_t.PaceFrom - _t.PaceTo) * .5f * share * share) / ((_t.PaceFrom + _t.PaceTo) * .5f);

    private float Share(float when)
    {
        float a = _t.PaceFrom, b = _t.PaceTo;
        return Mathf.Abs(a - b) < .001f ? when : (a - Mathf.Sqrt(Mathf.Max(0f, a * a - (a * a - b * b) * when))) / (a - b);
    }

    // ------------------------------------------------ every frame

    private void Update()
    {
        if (_dead) return;
        if (Portal.Open) { Kill(); return; }
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
        if (_swallow && !Input.GetMouseButton(0) && !Input.GetMouseButton(1) && !Input.GetMouseButton(2)) _swallow = false;
        if (Working && Input.GetKeyDown(KeyCode.Escape)) Melt(_head.anchoredPosition);
        _time += dt;
        switch (_phase)
        {
            case Phase.Come when _time >= _t.Come: Next(Phase.Shake); Sfx.Play(Sound.Tick, .4f, .8f); break;
            case Phase.Shake when _time >= _t.Shake:
                Next(Phase.Run);
                _run = .12f + (Along(0f) - _home).magnitude / 7000f;
                Sfx.Play(Sound.Swoosh, .4f, 1.1f);
                break;
            case Phase.Run when _time >= _run: Next(Phase.Fill); break;
            case Phase.Fill: Fill(); break;
            case Phase.Hold:
                if (!_waved && !_calm && _time >= _t.Silence) { _waved = true; Sfx.Play(Sound.Swoosh, .35f, .6f); }
                if (_time < _t.Hold) break;
                Next(Phase.Leave);
                Leave();
                if (!_calm) Sfx.Play(Sound.Swoosh, .5f, 1.25f);
                break;
            case Phase.Leave:
                if (!_hit && !_calm && _time >= _t.Leave * _t.RollUp) { _hit = true; Sfx.Play(Sound.Thud, .5f, .8f); }
                if (_time >= _t.Leave) Hide();
                break;
            case Phase.Dissolve when _time >= _t.Dissolve: Hide(); break;
            // The bar still swings back.
            case Phase.Settle when _time >= .8f && !_swallow: Kill(); return;
        }
        Draw(dt);
    }

    private void Next(Phase phase) { _phase = phase; _time = 0f; }

    private void Hide()
    {
        _canvas.gameObject.SetActive(false);
        Next(Phase.Settle);
    }

    private void Fill()
    {
        float share = Mathf.Clamp01(_time / _t.Fill);
        // Without motion: three steps.
        if (_calm) share = (Mathf.Floor(Mathf.Min(share, .99f) * 3f) + 1f) / 3f;
        while (_parts.Count < _count && (_calm ? (_parts.Count + 1f) / _count <= share + .001f : When(_parts.Count / (_count - 1f)) <= share + .0001f))
        {
            int i = _parts.Count;
            var body = Instantiate(_head, _canvas);
            body.name = "Copy";
            body.gameObject.SetActive(true);
            _parts.Add(new Part { Body = body, Way = _slots[i], Wobble = Mathf.Sin(i * 2.3f) * 6f, Tilt = _calm ? 0f : Mathf.Sin(i * 1.7f), In = new Spring { Value = _calm ? 1f : 0f } });
            _head.SetAsLastSibling();
            // A scale that climbs, one note for two windows.
            if (_calm ? i == 0 : i % 2 == 0) Sfx.Play(Sound.Pop, .24f, .8f + .7f * i / _count);
        }
        if (_time >= _t.Fill) Next(Phase.Hold);
    }

    // Up to here everything has been swept together.
    // Faster and faster, one knock against the taskbar, and through.
    private float Front
    {
        get
        {
            if (_phase != Phase.Leave) return _phase == Phase.Dissolve ? _frontWas : 0f;
            float k = Mathf.Clamp01(_time / _t.Leave), roll = Mathf.Min(1f, k / _t.RollUp), push = Mathf.Max(0f, (k - _t.RollUp) / (1f - _t.RollUp));
            return _body * roll * roll + (_all - _body) * push * push;
        }
    }

    private void Draw(float dt)
    {
        float front = Front, wave = _phase == Phase.Hold && !_calm ? (_time - _t.Silence) / _t.Wave : -1f;
        int gone = _calm && _phase == Phase.Leave ? Mathf.CeilToInt(_count * (Mathf.Floor(Mathf.Min(_time / _t.Leave, .99f) * 3f) + 1f) / 3f) : 0;
        for (int i = 0; i < _parts.Count; i++)
        {
            var part = _parts[i];
            if (_calm) { if (i < gone) part.Body.gameObject.SetActive(false); front = 0f; }
            float way = Mathf.Max(part.Way, front - (_parts.Count - i) * 7f), sit = part.In.Step(1f, 5.5f, .42f, dt);
            Vector2 at = Along(way);
            float size = Scale(at.y) * Mathf.LerpUnclamped(.86f, 1f, sit), lift = Lift(i, wave), tilt = part.Tilt;
            at.y += part.Wobble * (_calm ? 0f : 1f) + (1f - sit) * 34f + lift * _t.WaveHeight;
            Set(part.Body, at, size * (1f + lift * .04f), tilt);
        }
        if (!_calm) Head(front, wave, dt);
    }

    // One soft hump that runs from the head to the tail.
    private float Lift(int i, float wave)
    {
        if (wave <= 0f || wave >= 1f) return 0f;
        float far = Mathf.Abs(i - Mathf.Lerp(_count + 3f, -4f, wave)) / 3.5f;
        return far < 1f ? .5f + .5f * Mathf.Cos(far * Mathf.PI) : 0f;
    }

    private void Head(float front, float wave, float dt)
    {
        float turn = 0f, size = _homeSize, side = 1f;
        Vector2 at = _home, lean = Vector2.zero;
        float grown = _headIn.Step(1f, 5.5f, .5f, dt);
        switch (_phase)
        {
            case Phase.Shake:
            {
                float k = _time / _t.Shake, swing = Mathf.Sin(k * Mathf.PI * 6f) * (1f - .4f * k);
                at.x += swing * 17f;
                turn = swing * -5f;
                break;
            }
            case Phase.Run:
            {
                // A little back first.
                float k = Mathf.Clamp01(_time / _run);
                at = Vector2.LerpUnclamped(_home, Along(0f), k * k * (2.2f * k - 1.2f));
                size = Mathf.Lerp(_homeSize, 1f, k);
                break;
            }
            case Phase.Fill:
            {
                float way = _body * Share(Mathf.Clamp01(_time / _t.Fill));
                at = Along(way);
                size = Scale(at.y);
                side = Along(way + 4f).x < at.x - .5f ? -1f : 1f;
                turn = side * -6f;
                break;
            }
            case Phase.Hold:
            case Phase.Leave:
            {
                at = Along(Mathf.Max(_body, front));
                size = Scale(at.y) * (1f + Lift(_count, wave) * .04f);
                at.y += Lift(_count, wave) * _t.WaveHeight;
                if (_phase == Phase.Hold && _time >= _t.Silence)
                {
                    // It has seen the player.
                    Vector2 look = Mouse() - at;
                    turn = Mathf.Clamp(look.x / _size.x, -1f, 1f) * -_t.LookTurn - Mathf.Clamp(look.y / _size.y, -1f, 1f) * _t.LookTurn * .6f;
                    lean = Vector2.ClampMagnitude(look * .08f, _t.LookLean);
                    // Takes a breath before it goes.
                    if (_time > _t.Hold - .22f) { size *= .96f; lean.y += 18f; }
                }
                break;
            }
        }
        if (_phase == Phase.Dissolve) { at = _headWas; size = _sizeWas; }
        _headWas = at;
        _sizeWas = size;
        _side = Mathf.MoveTowards(_side, side, dt * 14f);
        bool shaking = _phase == Phase.Shake;
        float angle = _headTurn.Step(turn, shaking ? 14f : 3.4f, shaking ? .8f : .45f, dt);
        at += new Vector2(_leanX.Step(lean.x, 3f, .5f, dt), _leanY.Step(lean.y, 3f, .5f, dt));
        Set(_head, at, size * Mathf.LerpUnclamped(.5f, 1f, grown), angle);
    }

    private void Set(RectTransform body, Vector2 at, float size, float angle)
    {
        var scale = new Vector3(size, size, 1f);
        if (_phase == Phase.Dissolve)
        {
            // Each one folds into its own X, first the ones under the click.
            float late = Mathf.Min(.35f, (at - _clickAt).magnitude / 4000f), k = Mathf.Clamp01((_time / _t.Dissolve - late) / .65f);
            k = _calm ? 1f : k * k;
            at += new Vector2(_t.Width * .45f, _height * .4f) * (size * k);
            scale = new Vector3(size * (1f - .9f * k), size * (1f - k), 1f);
        }
        body.anchoredPosition = at;
        body.localScale = scale;
        body.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    private Vector2 Mouse()
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_rect, Input.mousePosition, null, out var at);
        return at;
    }

    // ------------------------------------------------ what stays

    private void Leave()
    {
        if (_left) return;
        _left = true;
        // A real window appears as soon as the end of the worm has passed its place.
        _storm.Remain(at =>
        {
            float best = float.MaxValue, way = 0f;
            for (float w = 0f; w <= _body; w += 60f)
            {
                float far = (Along(w) - at).sqrMagnitude;
                if (far < best) { best = far; way = w; }
            }
            return _t.Leave * _t.RollUp * Mathf.Sqrt(Mathf.Clamp01((way + 260f) / _body));
        }, _t.Leave);
    }

    // The player has had enough.
    internal void Melt(Vector2 at)
    {
        if (!Working) return;
        _clickAt = at;
        _frontWas = Front;
        if (!_left)
        {
            _left = true;
            int order = 0;
            _storm.Remain(_ => _t.Dissolve + order++ * .07f, _t.Dissolve);
        }
        Next(Phase.Dissolve);
        Sfx.Play(Sound.Cut, .5f, 1.1f);
    }

    public void OnPointerDown(PointerEventData data)
    {
        // The whole press belongs to the worm, also when it is gone before the button comes up again.
        _swallow = true;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_rect, data.position, null, out var at);
        Melt(at);
    }

    // Only where one of its windows really lies.
    public bool IsRaycastLocationValid(Vector2 screen, Camera eye)
    {
        if (_dead) return false;
        if (_swallow) return true;
        if (!Working || !RectTransformUtility.ScreenPointToLocalPointInRectangle(_rect, screen, eye, out var at)) return false;
        if (Under(_head, at)) return true;
        foreach (var part in _parts) if (Under(part.Body, at)) return true;
        return false;
    }

    private bool Under(RectTransform body, Vector2 at)
    {
        if (!body.gameObject.activeSelf) return false;
        Vector2 far = at - body.anchoredPosition;
        float size = body.localScale.x * .5f;
        return Mathf.Abs(far.x) < _t.Width * size && Mathf.Abs(far.y) < _height * size;
    }

    // ------------------------------------------------ the taskbar

    private void Bar()
    {
        var desk = _storm.transform.parent;
        _bar = desk.Find("Taskbar") as RectTransform;
        _clock = desk.Find("GadgetBar") as RectTransform;
        // Hanging by its screw it stays where it is.
        _hasScrew = desk.Find("Screw");
        if (!_bar) return;
        _barHome = _barSet = _bar.anchoredPosition;
        _barTurn = _bar.localRotation;
    }

    private void LateUpdate()
    {
        if (_dead) return;
        // On top of all windows. The taskbar is a neighbour of the storm and stays higher.
        if (_canvas.GetSiblingIndex() != _canvas.parent.childCount - 1)
        {
            _rect.SetAsLastSibling();
            _canvas.SetAsLastSibling();
        }
        if (_calm || !_bar || _phase < Phase.Leave) return;
        bool pressed = _phase == Phase.Leave && _time >= _t.Leave * _t.RollUp;
        Tilt(_sag.Step(pressed ? 1f : 0f, 4.5f, .32f, Mathf.Min(Time.unscaledDeltaTime, .034f)) * _t.Sag);
    }

    // The right end goes down, the left end with Start and "Play" stays where it is.
    private void Tilt(float angle)
    {
        // Somebody has laid it out anew in the meantime.
        if (_bar.anchoredPosition != _barSet) _barHome = _bar.anchoredPosition;
        var turn = Quaternion.Euler(0f, 0f, -angle);
        float width = _bar.rect.width * _bar.localScale.x;
        Vector2 pin = new(-width * _bar.pivot.x, 0f);
        _bar.anchoredPosition = _barSet = _barHome + pin - (Vector2)(turn * pin);
        _bar.localRotation = turn * _barTurn;
        if (!_clock || _hasScrew || ((RectTransform)_storm.transform).rect.size != _size) return;
        // The desktop puts the clock back every frame. If it did not, last time's way is taken back first.
        LiftClock();
        _clockDrop = Mathf.Sin(angle * Mathf.Deg2Rad) * width;
        _clock.localPosition = _clockSet = _clock.localPosition + Vector3.down * _clockDrop;
    }

    private void LiftClock()
    {
        if (_clock && _clockDrop != 0f && _clock.localPosition == _clockSet) _clock.localPosition += Vector3.up * _clockDrop;
        _clockDrop = 0f;
    }

    // ------------------------------------------------ the end

    // Gone in this frame, with everything back in its place.
    internal void Kill()
    {
        if (_dead) return;
        _dead = true;
        LiftClock();
        if (_bar)
        {
            if (_bar.anchoredPosition == _barSet) _bar.anchoredPosition = _barHome;
            _bar.localRotation = _barTurn;
        }
        if (_canvas) Destroy(_canvas.gameObject);
        Destroy(gameObject);
    }
}

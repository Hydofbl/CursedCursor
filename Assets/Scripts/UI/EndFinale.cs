using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The end of the game in two parts, on a layer above the whole desktop. First everything the player has ever closed
// comes back, and one swipe cuts it in two. Then she locks the player's pointer into a window and tries to close it.
// The photo stays on top of all of it, so nobody's face is ever cut or covered.
public sealed class EndFinale : MonoBehaviour
{
    private sealed class Piece
    {
        public RectTransform Body;
        public Vector2 Size, At, Home, Speed, Printed;
        public Spring X, Y, Scale;
        public float Wait, Turn, Spin, Pull = 1f, Delay;
        public bool Trail, Falls;
    }

    private const int Most = 60, Loose = 10, Sheets = 12, CopyMost = 40, Columns = 8;
    private const float Step = 34f, YouW = 340f, YouH = 230f;
    private static readonly Color32 Green = new(65, 200, 60, 255);
    // From the tip of the player's pointer to the middle of the window it is locked in.
    private static readonly Vector2 Around = new(109f, -19f), Cross = new(YouW * .5f - 28f, YouH * .5f - 25f);
    // Her drawing is held at its tip.
    private static readonly Vector2 HandTip = new(.21f, -.33f);

    private readonly List<Piece> _pile = new(), _big = new(), _copies = new();
    private readonly List<(float Time, Vector2 At)> _trace = new();
    private readonly (float Time, Vector2 At)[] _past = new (float, Vector2)[256];
    private EndDesktop.Cast _cast;
    private EndDesktop.Tuning _t;
    private Action _after;
    private RectTransform _stage, _sheetRoot, _pileRoot, _bigRoot, _copyRoot, _handRoot, _front, _haze, _slash, _hint, _ghost, _tip, _bar, _counter, _skipRect;
    private EndTrail[] _sheets;
    private Image _hand;
    private TMP_Text _percent, _status;
    private Piece _you, _flag;
    private Spring _handX, _handY, _counterPop, _hang;
    private Vector2 _mouse, _photo, _handAt;
    private float _now, _cutAt, _demoFrom, _tipUntil, _fill;
    private int _sheet, _pastAt, _made;
    private bool _calm, _skip, _two, _swiping, _cut, _caught, _through, _chasing, _click, _stopped;

    internal static EndFinale Begin(EndDesktop.Cast cast, EndDesktop.Tuning tuning, Action after)
    {
        var stage = UiKit.Box(cast.Root, "Finale", 0, 0, 0, 0, Color.clear);
        stage.anchorMin = Vector2.zero;
        stage.anchorMax = Vector2.one;
        // The desktop behind waits.
        stage.GetComponent<Image>().raycastTarget = true;
        var finale = stage.gameObject.AddComponent<EndFinale>();
        finale.Build(stage, cast, tuning, after);
        return finale;
    }

    private float W => _stage.rect.width;
    private float H => _stage.rect.height;

    private void Build(RectTransform stage, EndDesktop.Cast cast, EndDesktop.Tuning tuning, Action after)
    {
        _stage = stage;
        _cast = cast;
        _t = tuning;
        _after = after;
        _calm = Juice.Motion <= 0f;
        // Its own canvas: the desktop below is not built again with every moving window.
        Own(stage);
        stage.gameObject.AddComponent<GraphicRaycaster>();
        _sheetRoot = Layer("Trails");
        _sheets = EndTrail.Sheets(_sheetRoot, Sheets);
        _pileRoot = Layer("Pile");
        _haze = Layer("Haze");
        _slash = Layer("Cut");
        _bigRoot = Layer("Names");
        _copyRoot = Layer("You");
        _handRoot = Layer("Hand");
        _photo = cast.Viewer.anchoredPosition;
        cast.Viewer.SetParent(stage, false);
        _front = Layer("Front");
        _hand = UiKit.Picture(_handRoot, "Hand", 0, 0, 110, 110, DesktopHand.Art("arrow"));
        _hand.gameObject.SetActive(false);
        StartCoroutine(Story());
    }

    private static void Own(RectTransform at)
    {
        var canvas = at.gameObject.AddComponent<Canvas>();
        canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2 | AdditionalCanvasShaderChannels.TexCoord3
            | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
    }

    private RectTransform Layer(string id)
    {
        var layer = UiKit.Box(_stage, id, 0, 0, 0, 0, Color.clear);
        layer.GetComponent<Image>().enabled = false;
        return layer;
    }

    // Leaves without a last picture. The photo goes with it: the desktop is being built again.
    internal void Stop()
    {
        if (_stopped) return;
        _stopped = true;
        _cast.HidePointer?.Invoke(false);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    private void Finish()
    {
        if (_stopped) return;
        _stopped = true;
        _caught = false;
        _cast.HidePointer?.Invoke(false);
        if (_cast.Viewer && _cast.View)
        {
            _cast.Viewer.SetParent(_cast.View, false);
            // Below the message and the box.
            _cast.Viewer.SetAsFirstSibling();
            _cast.Viewer.anchoredPosition = _photo;
        }
        gameObject.SetActive(false);
        Destroy(gameObject);
        _after?.Invoke();
    }

    // ------------------------------------------------ windows

    private static string Say(string key) => Localization.Has(key) ? Localization.Get(key) : "";

    // Every window is a canvas of its own: moving it costs nothing but its place.
    private static RectTransform Shell(Transform parent, string id, float w, float h)
    {
        var body = UiKit.Box(parent, id, 0, 0, w, h, Color.clear);
        body.GetComponent<Image>().enabled = false;
        Own(body);
        return body;
    }

    private RectTransform Window(Transform parent, string id, float w, float h, string title, Color paper)
    {
        var body = Shell(parent, id, w, h);
        UiKit.Window(body, "Window", 0, 0, w, h, "literally bos frame", .4f, paper);
        var bar = UiKit.Title(body, _cast.Font, title, -22, h / 2 - 25, w - 84, 34, 24, Color.white, TextAlignmentOptions.Left);
        bar.textWrappingMode = TextWrappingModes.NoWrap;
        UiKit.Fit(bar, 18f);
        UiKit.Picture(body, "Close", w / 2 - 28, h / 2 - 25, 36, 36, VirusArt.Get("X BUT"));
        return body;
    }

    private RectTransform Error(string key)
    {
        const float w = 560f, h = 290f;
        var body = Window(_pileRoot, key, w, h, Say(key + ".title"), UiKit.Paper);
        string art = PopupStorm.ArtOf(key);
        UiKit.Picture(body, "Icon", -174, 10, 176, 176, art == null ? null : VirusArt.Get(art));
        UiKit.Fit(UiKit.Label(body, _cast.Font, Say(key + ".text"), 84, 22, 340, 130, 30, UiKit.Ink, TextAlignmentOptions.Left), 20f);
        int count = 0;
        while (count < 2 && Localization.Has(key + ".b" + (count + 1))) count++;
        for (int i = 0; i < count; i++)
        {
            var button = UiKit.XpButton(body, _cast.Font, "B" + i, (i - (count - 1) * .5f) * 238f, -h / 2 + 38, 230, 46, Localization.Get(key + ".b" + (i + 1)), 22);
            button.navigation = new Navigation { mode = Navigation.Mode.None };
        }
        return body;
    }

    private RectTransform Advert(int index)
    {
        const float s = .5f;
        var ad = PopupStorm.Adverts[index];
        float aw = ad.W * s, ah = ad.H * s;
        var body = Window(_pileRoot, "Advert", aw + 12f, ah + 54f, Say("ad.title"), Color.white);
        var picture = UiKit.Picture(body, "Picture", 0, -21, aw, ah, VirusArt.Get(ad.Art));
        foreach (var text in ad.Texts)
            UiKit.Fit(UiKit.Title(picture.transform, _cast.Font, Say(text.Key), text.At.center.x * s - aw / 2, ah / 2 - text.At.center.y * s, text.At.width * s, text.At.height * s,
                text.Size * s, text.White ? Color.white : UiKit.Dark, TextAlignmentOptions.Center), 14f);
        return body;
    }

    // What the player closed last comes first. Then every other window she has, mixed.
    private List<(string Key, int Ad)> Order(int count)
    {
        var list = new List<(string, int)>();
        var rest = new List<(string, int)>();
        for (int i = PopupStorm.History.Count - 1; i >= 0; i--)
        {
            var closed = PopupStorm.History[i];
            if (closed.Key == "ad" ? closed.Ad >= 0 && closed.Ad < PopupStorm.Adverts.Length : Fits(closed.Key)) list.Add((closed.Key, closed.Ad));
        }
        for (int i = 1; i <= 33; i++)
        {
            string key = "win." + i.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (Fits(key)) rest.Add((key, -1));
        }
        for (int i = 0; i < PopupStorm.Adverts.Length; i++) if (VirusArt.Get(PopupStorm.Adverts[i].Art)) rest.Add(("ad", i));
        for (int i = rest.Count - 1; i > 0; i--)
        {
            int k = UnityEngine.Random.Range(0, i + 1);
            (rest[i], rest[k]) = (rest[k], rest[i]);
        }
        for (int i = 0; list.Count < count && rest.Count > 0; i++) list.Add(rest[i % rest.Count]);
        return list;
    }

    // Only windows with a drawing and a text without numbers to fill in.
    private static bool Fits(string key)
    {
        if (!Localization.Has(key + ".title") || !Localization.Has(key + ".text") || Localization.Get(key + ".text").Contains("{0}")) return false;
        string art = PopupStorm.ArtOf(key);
        return art != null && VirusArt.Get(art);
    }

    private static void Place(Piece piece)
    {
        if (!piece.Body) return;
        piece.Body.anchoredPosition = piece.At;
        piece.Body.localRotation = Quaternion.Euler(0f, 0f, piece.Turn);
    }

    // ------------------------------------------------ every frame

    // The only place that asks for the mouse, so the demo can take it over.
    private Vector2 Mouse()
    {
        if (EndDesktop.Demo)
        {
            float t = _now - _demoFrom;
            if (_two) return new Vector2(330f + Mathf.Sin(t * 1.3f) * 420f, Mathf.Sin(t * 2.1f + .6f) * 260f);
            return Vector2.Lerp(new Vector2(-620f, -330f), new Vector2(760f, 360f), (t - 1f) / .15f);
        }
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_stage, Input.mousePosition, null, out var at);
        return at;
    }

    private bool Clicked(float dt)
    {
        if (!EndDesktop.Demo) return Input.GetMouseButtonDown(0);
        float t = _now - _demoFrom;
        return _chasing && Mathf.FloorToInt(t / 1.6f) != Mathf.FloorToInt((t - dt) / 1.6f);
    }

    private void Update()
    {
        // The story waits until the way back to the desktop is over.
        if (_stopped || Portal.Open) return;
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
        _now += dt;
        _mouse = Mouse();
        _pastAt = (_pastAt + 1) % _past.Length;
        _past[_pastAt] = (_now, _mouse);
        _click = false;
        if (Clicked(dt))
        {
            bool button = _skipRect && RectTransformUtility.RectangleContainsScreenPoint(_skipRect, Input.mousePosition);
            // In the second part a click is a move of the game, and while the cut is awaited it cuts.
            if (_two || _swiping) _click = !button || EndDesktop.Demo;
            // Everybody tries to close these. They only shake their heads.
            else if (!button && !_calm)
                for (int i = _pile.Count - 1; i >= 0; i--)
                {
                    var piece = _pile[i];
                    Vector2 off = _mouse - piece.At;
                    if (piece.Falls || Mathf.Abs(off.x) > piece.Size.x * .5f || Mathf.Abs(off.y) > piece.Size.y * .5f) continue;
                    piece.X.Speed += 900f;
                    piece.Scale.Speed += 2f;
                    Sfx.Play(Sound.Tick, .4f, .7f);
                    break;
                }
        }
        // Only this button leaves a scene early.
        if (!_skipRect && _now > 1f) SkipButton();
        if (_cut) Fall(_pile, dt); else Come(dt);
        Fall(_big, dt);
        Copies(dt);
        if (_caught) _cast.HidePointer?.Invoke(true);
        if (_counter)
        {
            float size = 1f + _counterPop.Step(0f, 6f, .3f, dt);
            _counter.localScale = new Vector3(size, size, 1f);
        }
        Bubble();
    }

    private IEnumerator Until(float time)
    {
        while (_now < time && !_skip) yield return null;
    }

    // Fast away, a little too far, and back.
    private static float Out(float t)
    {
        t = Mathf.Clamp01(t) - 1f;
        return 1f + 2.2f * t * t * t + 1.2f * t * t;
    }

    private void Come(float dt)
    {
        if (_swiping) return;
        foreach (var piece in _pile)
        {
            piece.At = new Vector2(piece.X.Step(piece.Home.x, 3.2f, .62f, dt), piece.Y.Step(piece.Home.y, 3.2f, .62f, dt));
            float size = Mathf.Max(.05f, piece.Scale.Step(1f, 4.5f, .45f, dt));
            piece.Body.localScale = new Vector3(size, size, 1f);
            Place(piece);
        }
    }

    // The winning screen of the old card game: down, up again, and out at the side.
    private void Fall(List<Piece> pieces, float dt)
    {
        if (_calm) return;
        float floor = -H * .5f;
        foreach (var piece in pieces)
        {
            if (!piece.Body || !piece.Falls || !piece.Body.gameObject.activeSelf) continue;
            bool held = piece.Wait > 0f;
            piece.Wait -= dt;
            if (held)
            {
                // The two halves of the pile drift apart first.
                piece.At += piece.Speed * dt;
                piece.Speed *= Mathf.Exp(-3.5f * dt);
                if (piece.Wait <= 0f) piece.Speed = new Vector2((piece.Speed.x < 0f ? -1f : 1f) * UnityEngine.Random.Range(180f, 520f), UnityEngine.Random.Range(40f, 380f));
                Place(piece);
                continue;
            }
            piece.Speed.y -= _t.Gravity * piece.Pull * dt;
            piece.At += piece.Speed * dt;
            piece.Turn += piece.Spin * dt;
            float low = floor + piece.Size.y * .5f;
            if (!_through && piece.At.y < low && piece.Speed.y < 0f)
            {
                piece.At.y = low;
                piece.Speed.y *= -_t.Bounce;
                piece.Spin *= -.6f;
                Sfx.Play(Sound.Thud, piece.Pull < 1f ? .35f : .12f, UnityEngine.Random.Range(.9f, 1.4f), 0f, true);
            }
            Place(piece);
            if (piece.Trail && (piece.At - piece.Printed).sqrMagnitude > Step * Step)
            {
                piece.Printed = piece.At;
                if (_sheets[_sheet].Full)
                {
                    // The newest prints lie on top.
                    _sheet = (_sheet + 1) % Sheets;
                    _sheets[_sheet].Wipe();
                    _sheets[_sheet].transform.SetAsLastSibling();
                }
                _sheets[_sheet].Print(piece.At, piece.Size);
            }
            if (piece.At.y < floor - piece.Size.y || Mathf.Abs(piece.At.x) > (W + piece.Size.x) * .5f + 40f) piece.Body.gameObject.SetActive(false);
        }
    }

    // ------------------------------------------------ the story

    private IEnumerator Story()
    {
        yield return Until(_t.QuietTime);
        yield return Pour();
        if (!_skip) yield return Swipe();
        if (!_skip) yield return Cut();
        Clean();
        _skip = false;
        float from = _now;
        if (_cast.Shadow) _cast.Shadow.gameObject.SetActive(false);
        yield return Silence(from);
        _skip = false;
        _two = true;
        _demoFrom = _now;
        yield return Catch();
        if (!_skip) yield return Chase();
        if (!_skip) yield return Surrender();
        Finish();
    }

    private void Clean()
    {
        if (_cling != null) StopCoroutine(_cling);
        _cling = null;
        foreach (var piece in _pile) if (piece.Body) Destroy(piece.Body.gameObject);
        foreach (var piece in _big) if (piece.Body) Destroy(piece.Body.gameObject);
        _pile.Clear();
        _big.Clear();
        foreach (var sheet in _sheets) sheet.Wipe();
        _haze.gameObject.SetActive(false);
        _slash.gameObject.SetActive(false);
        if (_hint) Destroy(_hint.gameObject);
        if (_ghost) Destroy(_ghost.gameObject);
        Speak(null);
        _hand.gameObject.SetActive(false);
        _swiping = false;
    }

    private IEnumerator Pour()
    {
        float start = _now;
        var window = Window(_bigRoot, "Removing", 760, 210, Say("end.remove.title"), UiKit.Paper);
        var progress = new Piece { Body = window, Size = new Vector2(760, 210), At = new Vector2(330, 350) };
        _big.Add(progress);
        Place(progress);
        _status = UiKit.Fit(UiKit.Label(window, _cast.Font, Say("end.remove.text"), 0, 30, 690, 44, 30, UiKit.Ink, TextAlignmentOptions.Left), 20f);
        UiKit.Box(window, "Rim", -50, -38, 594, 48, UiKit.Edge);
        UiKit.Box(window, "Well", -50, -38, 588, 42, Color.white);
        _bar = UiKit.Box(window, "Bar", -341, -38, 0, 34, Green);
        _bar.pivot = new Vector2(0f, .5f);
        _percent = UiKit.Title(window, _cast.Font, "", 304, -38, 110, 48, 36, UiKit.Ink, TextAlignmentOptions.Center);
        _percent.textWrappingMode = TextWrappingModes.NoWrap;
        Percent(0);
        Sfx.Play(Sound.Pop, .5f);

        // The last windows lie on a grid, so no place stays free. The first ones lie anywhere.
        int columns = Mathf.Clamp(Mathf.CeilToInt(W / 470f), 4, 7), rows = Mathf.Clamp(Mathf.CeilToInt(H / 235f), 4, 6);
        int count = Mathf.Min(columns * rows + Loose, 46);
        var order = Order(count);
        count = order.Count;
        var cells = new List<int>();
        for (int i = 0; i < columns * rows; i++) cells.Insert(UnityEngine.Random.Range(0, cells.Count + 1), i);
        float sum = 0f;
        for (int i = 0; i < count; i++) sum += Gap(i, count);
        float at = start;
        for (int i = 0; i < count && !_skip; i++)
        {
            at += Gap(i, count) / sum * _t.PourTime;
            while (_now < at && !_skip)
            {
                float k = Mathf.Clamp01((_now - start) / _t.PourTime);
                Percent(Mathf.FloorToInt(99f * (1f - (1f - k) * (1f - k))));
                yield return null;
            }
            if (_skip) yield break;
            var (key, ad) = order[i];
            var body = key == "ad" ? Advert(ad) : Error(key);
            int cell = i - Loose;
            Vector2 home = cell >= 0 && cell < cells.Count
                ? new Vector2((cells[cell] % columns + .5f) / columns * W - W * .5f, (cells[cell] / columns + .5f) / rows * H - H * .5f) + UnityEngine.Random.insideUnitCircle * 24f
                : new Vector2(UnityEngine.Random.Range(-.36f, .4f) * W, UnityEngine.Random.Range(-.36f, .2f) * H);
            var piece = new Piece { Body = body, Size = body.sizeDelta, Home = home };
            // They shoot out of the window that should remove them.
            Vector2 from = _calm ? home : progress.At;
            piece.X.Value = from.x;
            piece.Y.Value = from.y;
            piece.Scale.Value = _calm ? 1f : .15f;
            piece.At = from;
            body.localScale = Vector3.one * piece.Scale.Value;
            Place(piece);
            _pile.Add(piece);
            if (i < 12 || i % 3 == 0) Sfx.Play(Sound.Pop, .4f, .8f + .7f * i / count, 0f, true);
        }
        Percent(99);
        _status.text = Say("end.remove.stuck");
        yield return Until(_now + .3f);
    }

    private float Gap(int i, int count) => _calm ? 1f : _t.FirstGap * Mathf.Pow(Mathf.Max(.01f, _t.LastGap) / _t.FirstGap, i / Mathf.Max(1f, count - 1f));

    private void Percent(int value)
    {
        _bar.sizeDelta = new Vector2(582f * value / 100f, 34f);
        _percent.text = string.Format(Localization.Get("hud.percent"), value);
    }

    // Nothing answers any more. One fast stroke of the mouse, a click, or enough patience.
    private IEnumerator Swipe()
    {
        foreach (var piece in _pile)
        {
            piece.At = piece.Home;
            piece.Turn = 0f;
            piece.Body.localScale = Vector3.one;
            Place(piece);
        }
        _swiping = true;
        _demoFrom = _now;
        _trace.Clear();
        var white = UiKit.Box(_haze, "White", 0, 0, W, H, new Color(1f, 1f, 1f, 0f)).GetComponent<Image>();
        Sfx.Play(Sound.Thud, .5f, .6f);
        float start = _now, asked = -1f;
        Vector2 a = new(-700f, -330f), b = new(820f, 380f);
        while (_now < start + _t.FreezeTime + _t.SwipeWait)
        {
            float age = _now - start;
            white.color = new Color(1f, 1f, 1f, .38f * Mathf.Clamp01(age / .25f));
            if (asked < 0f && age >= _t.FreezeTime)
            {
                asked = _now;
                Hint();
            }
            if (_ghost) Show((_now - asked) % 1.5f);
            _trace.Add((_now, _mouse));
            while (_trace.Count > 1 && _trace[0].Time < _now - _t.SwipeTime) _trace.RemoveAt(0);
            if (age > _t.SwipeFrom && (_mouse - _trace[0].At).sqrMagnitude > _t.SwipeWay * _t.SwipeWay)
            {
                a = _trace[0].At;
                b = _mouse;
                break;
            }
            if (_click && age > _t.SwipeFrom)
            {
                Vector2 way = (b - a) * .5f;
                a = _mouse - way;
                b = _mouse + way;
                break;
            }
            yield return null;
        }
        if (_hint) Destroy(_hint.gameObject);
        if (_ghost) Destroy(_ghost.gameObject);
        _slashFrom = a;
        _slashTo = b;
    }

    private Vector2 _slashFrom, _slashTo;
    private Coroutine _cling;

    private void Hint()
    {
        string text = Say("end.cut");
        if (text.Length == 0) return;
        _hint = UiKit.Tip(_front, _cast.Font, text);
        _hint.localScale = Vector3.one * 1.6f;
        _hint.anchoredPosition = new Vector2(330f - _hint.rect.width * .8f, 215f);
        _ghost = UiKit.Picture(_front, "Like this", 0, 0, 120, 120, VirusArt.Get("cursor_plain")).rectTransform;
    }

    // A pale pointer shows the stroke. It starts slowly and leaves fast.
    private void Show(float t)
    {
        float k = _calm ? .5f : Mathf.Clamp01((t - .3f) / .4f);
        _ghost.anchoredPosition = Vector2.Lerp(new Vector2(60f, -330f), new Vector2(760f, 60f), k * k * (3f - 2f * k));
        _ghost.GetComponent<Image>().color = new Color(1f, 1f, 1f, .7f * Mathf.Clamp01(t / .2f) * Mathf.Clamp01((1.2f - t) / .3f));
    }

    private IEnumerator Cut()
    {
        Vector2 point = (_slashFrom + _slashTo) * .5f, way = (_slashTo - _slashFrom).normalized;
        if (way == Vector2.zero) way = Vector2.right;
        var normal = new Vector2(-way.y, way.x);
        if (normal.y < 0f) normal = -normal;
        // The line, in ink. It runs below the photo.
        float length = W + H;
        var ink = UiKit.Box(_slash, "Ink", point.x, point.y, length, 14, UiKit.Ink);
        var core = UiKit.Box(ink, "Core", 0, 0, length, 5, Color.white);
        ink.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
        Sfx.Play(Sound.Cut, .8f, .8f);
        yield return Until(_now + .1f);
        if (_skip) yield break;
        var all = _pile.ToArray();
        int room = Most - all.Length - _big.Count - 4;
        if (_big.Count > 0) { _big[0].Turn = 0f; Split(_big[0], _big, point, normal, true); }
        // The windows on top are seen best, so they are halved first.
        for (int i = all.Length - 1; i >= 0; i--) if (Split(all[i], _pile, point, normal, room > 0)) room--;
        int trails = 0;
        for (int i = _pile.Count - 1; i >= 0 && trails < 10; i -= 4) { _pile[i].Trail = true; trails++; }
        _swiping = false;
        _cut = true;
        _cutAt = _now;
        _haze.gameObject.SetActive(false);
        Sfx.Play(Sound.Death, .5f, 1.2f);
        if (_calm) { yield return CalmCut(normal, point); yield break; }
        _cling = StartCoroutine(Cling());

        string[] blocks = Blocks();
        string[] arts = { "pop_poll", "pop_flip", "pop_clip" };
        float start = _now;
        for (int i = 1; i < blocks.Length && i <= 3; i++)
        {
            while (_now < start + .5f + _t.NameEvery * (i - 1) && !_skip)
            {
                ink.sizeDelta = new Vector2(length, 14f * Mathf.Clamp01(1f - (_now - start) / .35f));
                core.sizeDelta = new Vector2(length, 5f * Mathf.Clamp01(1f - (_now - start) / .35f));
                yield return null;
            }
            if (_skip) yield break;
            var name = Name(blocks[i], arts[i - 1]);
            // Side by side, each one free of the others and inside the screen.
            name.At = new Vector2(Mathf.Min(110f + 230f * (i - 1), W * .5f - 360f), H * .5f + 170f);
            name.Speed = new Vector2(110f - 60f * (i - 1), -250f);
            name.Pull = .4f;
            name.Trail = name.Falls = true;
            name.Spin = i % 2 == 0 ? 3f : -3f;
            Place(name);
            _big.Add(name);
            Sfx.Play(Sound.Swoosh, .4f, 1f + .1f * i);
        }
        _slash.gameObject.SetActive(false);
        yield return Until(start + .5f + _t.NameEvery * 3f + .3f);
        if (_skip) yield break;
        var team = Team(blocks.Length > 0 ? blocks[0] : "");
        _big.Add(team);
        var drop = new Spring { Value = H * .5f + 300f };
        bool landed = false;
        while (_now < start + _t.FallTime - .7f && !_skip)
        {
            team.At = new Vector2(415f, drop.Step(20f, 2.4f, .45f, Mathf.Min(Time.unscaledDeltaTime, .034f)));
            Place(team);
            if (!landed && team.At.y < 20f)
            {
                landed = true;
                Sfx.Play(Sound.Thud, .8f, .6f);
                _through = true;
            }
            yield return null;
        }
        if (_skip) yield break;
        // It lets go as well.
        team.Falls = true;
        team.Speed = new Vector2(0f, -500f);
        team.Spin = -14f;
        for (int i = 0; i < Sheets && !_skip; i++)
        {
            _sheets[(_sheet + 1 + i) % Sheets].Wipe();
            yield return Until(_now + .05f);
        }
        yield return Until(start + _t.FallTime);
    }

    // true when it became two.
    private bool Split(Piece piece, List<Piece> into, Vector2 point, Vector2 normal, bool allowed)
    {
        float side = Vector2.Dot(piece.At - point, normal), reach = (Mathf.Abs(normal.x) * piece.Size.x + Mathf.Abs(normal.y) * piece.Size.y) * .5f;
        bool two = !_calm && allowed && Mathf.Abs(side) < reach - 8f;
        if (two)
        {
            var copy = Instantiate(piece.Body, piece.Body.parent);
            copy.SetSiblingIndex(piece.Body.GetSiblingIndex() + 1);
            var other = new Piece { Body = copy, Size = piece.Size, At = piece.At, Home = piece.Home };
            HalfCut.Cut(piece.Body, point - piece.At, normal);
            HalfCut.Cut(copy, point - piece.At, -normal);
            Send(piece, normal);
            Send(other, -normal);
            into.Add(other);
            Place(other);
            return true;
        }
        Send(piece, side < 0f ? -normal : normal);
        return false;
    }

    private void Send(Piece piece, Vector2 away)
    {
        piece.Falls = true;
        piece.Speed = away * UnityEngine.Random.Range(240f, 430f);
        piece.Wait = UnityEngine.Random.Range(.35f, 1.7f);
        piece.Spin = UnityEngine.Random.Range(-40f, 40f);
        piece.Printed = piece.At;
    }

    // The jam, then one block for each of the three: what they did, and their name.
    private static string[] Blocks() => Say("thanks.body").Replace("<br>", "\n").Replace("\r", "").Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries);

    private Piece Name(string block, string art)
    {
        const float w = 680f, h = 300f;
        int cut = block.IndexOf('\n');
        string role = cut < 0 ? "" : block[..cut].Trim(), name = (cut < 0 ? block : block[(cut + 1)..].Replace('\n', ' ')).Trim();
        var body = Window(_bigRoot, "Name", w, h, role, Color.white);
        UiKit.Picture(body, "Art", -225, -20, 200, 200, VirusArt.Get(art));
        UiKit.Fit(UiKit.Title(body, _cast.Font, role, 105, 62, 420, 50, 34, new Color32(15, 76, 191, 255), TextAlignmentOptions.Left), 24f);
        UiKit.Fit(UiKit.Title(body, _cast.Font, name, 105, -45, 420, 160, 56, UiKit.Ink, TextAlignmentOptions.Left), 34f);
        return new Piece { Body = body, Size = new Vector2(w, h) };
    }

    private Piece Team(string header)
    {
        const float w = 1050f, h = 480f;
        var parts = header.Split('\u2022');
        var body = Window(_bigRoot, "Team", w, h, parts.Length > 1 ? parts[0].Trim() : "", Color.white);
        UiKit.Fit(UiKit.Title(body, _cast.Font, parts[^1].Trim().ToUpperInvariant(), 0, -22, w - 60, h - 80, 176, UiKit.Ink, TextAlignmentOptions.Center), 80f);
        return new Piece { Body = body, Size = new Vector2(w, h) };
    }

    // She holds on to the upper edge of the screen. It does not help.
    private IEnumerator Cling()
    {
        _hand.sprite = DesktopHand.Art("arrow");
        _hand.gameObject.SetActive(true);
        var hand = _hand.rectTransform;
        var grip = new Vector2(W * .5f - 230f, H * .5f - 6f);
        yield return Until(_cutAt + .4f);
        if (!_skip) Speak("end.hold", 3f);
        float loose = _cutAt + _t.FallTime - 1.1f;
        _hang.Speed = 300f;
        while (_now < loose && !_skip)
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .034f), k = Mathf.Clamp01((_now - _cutAt) / (loose - _cutAt));
            // The pull grows, and one finger after the other goes.
            float turn = _hang.Step(Mathf.Sin(_now * (6f + 10f * k)) * (8f + 26f * k), 4f, .3f, dt);
            Hold(grip + Vector2.down * (24f * k * k), turn, new Vector3(1f - .12f * k, 1f + .3f * k, 1f));
            yield return null;
        }
        if (_skip) yield break;
        Sfx.Play(Sound.Hurt, .4f, 1.4f);
        Speak(null);
        Vector2 at = _handAt, speed = new(-160f, 420f);
        float spin = 0f;
        while (at.y > -H * .5f - 160f && !_skip)
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
            speed.y -= _t.Gravity * dt;
            at += speed * dt;
            spin += 540f * dt;
            Hold(at, spin, Vector3.one);
            yield return null;
        }
        hand.gameObject.SetActive(false);
    }

    // at: where her tip is.
    private void Hold(Vector2 at, float turn, Vector3 size)
    {
        _handAt = at;
        var hand = _hand.rectTransform;
        var turned = Quaternion.Euler(0f, 0f, turn);
        hand.localScale = size;
        hand.localRotation = turned;
        hand.anchoredPosition = at + (Vector2)(turned * Vector3.Scale(HandTip * hand.sizeDelta.x, size));
    }

    // Without motion: the windows leave in six steps, away from the line, and the names stand still.
    private IEnumerator CalmCut(Vector2 normal, Vector2 point)
    {
        _slash.gameObject.SetActive(true);
        var order = new List<Piece>(_pile);
        order.Sort((a, b) => Mathf.Abs(Vector2.Dot(b.At - point, normal)).CompareTo(Mathf.Abs(Vector2.Dot(a.At - point, normal))));
        for (int step = 1, i = 0; step <= 6 && !_skip; step++)
        {
            for (; i < order.Count * step / 6; i++) order[i].Body.gameObject.SetActive(false);
            Sfx.Play(Sound.Tick, .3f, .8f, 0f, true);
            yield return Until(_now + .2f);
        }
        _slash.gameObject.SetActive(false);
        foreach (var piece in _big) piece.Body.gameObject.SetActive(false);
        string[] blocks = Blocks(), arts = { "pop_poll", "pop_flip", "pop_clip" };
        for (int i = 0; i < 4 && !_skip; i++)
        {
            int block = i < 3 ? i + 1 : 0;
            if (block >= blocks.Length) continue;
            var piece = i < 3 ? Name(blocks[block], arts[i]) : Team(blocks[0]);
            piece.At = new Vector2(415f, 20f);
            Place(piece);
            _big.Add(piece);
            yield return Until(_now + (i < 3 ? 1.2f : 1.6f));
        }
    }

    // Quiet. Only something green looks around the corner.
    private IEnumerator Silence(float from)
    {
        _hand.sprite = DesktopHand.Art("arrow");
        _hand.gameObject.SetActive(true);
        var peek = new Spring();
        float edge = W * .5f, low = -H * .5f + 170f;
        Hold(new Vector2(edge + 90f, low), 0f, Vector3.one);
        while (_now < from + _t.SilenceTime && !_skip)
        {
            float t = (_now - from) / _t.SilenceTime, goal = t < .5f ? 0f : t < .72f ? .6f : t < .84f ? .15f : 1f;
            float out1 = _calm ? goal : peek.Step(goal, 2.6f, .55f, Mathf.Min(Time.unscaledDeltaTime, .034f));
            Hold(new Vector2(edge + 90f - 150f * out1, low), 0f, Vector3.one);
            yield return null;
        }
    }

    // ------------------------------------------------ now you are the window

    private Piece You(int number)
    {
        string title = number == 0 ? Say("end.you.title") : Localization.Has("end.you.copy") ? Localization.Format("end.you.copy", number + 1) : "";
        var body = Window(_copyRoot, "You", YouW, YouH, title, UiKit.Paper);
        UiKit.Picture(body, "Pointer", -90, -12, 100, 100, VirusArt.Get("cursor_plain"));
        string text = number == 0 ? Say("end.you.now") : Say("end.you." + (1 + (number - 1) % 4));
        UiKit.Fit(UiKit.Label(body, _cast.Font, text, 62, -20, 180, 140, 27, UiKit.Ink, TextAlignmentOptions.Left), 18f);
        return new Piece { Body = body, Size = new Vector2(YouW, YouH) };
    }

    private void SkipButton()
    {
        var skip = UiKit.XpButton(_front, _cast.Font, "Skip", W * .5f - 90f, H * .5f - 44f, 140, 50, Say("end.skip"), 26);
        skip.navigation = new Navigation { mode = Navigation.Mode.None };
        skip.onClick.AddListener(() => _skip = true);
        _skipRect = (RectTransform)skip.transform;
    }

    private IEnumerator Catch()
    {
        _you = You(0);
        float start = _now;
        Vector2 from = new(W * .5f + 260f, -H * .5f + 170f);
        Sfx.Play(Sound.Swoosh, .4f, .8f);
        while (_now < start + _t.CatchTime && !_skip)
        {
            // It goes to where the mouse is now, however the player runs.
            float k = _calm ? 1f : Mathf.Clamp01((_now - start) / _t.CatchTime);
            k = k * k * (3f - 2f * k);
            _you.At = Vector2.Lerp(from, _mouse + Around, k) + Vector2.up * (Mathf.Sin(k * Mathf.PI) * 150f);
            _you.Turn = Mathf.Sin(k * Mathf.PI) * -9f;
            Place(_you);
            Hold(_you.At + new Vector2(YouW * .5f - 80f, YouH * .5f - 20f), 0f, Vector3.one);
            yield return null;
        }
        if (_skip) yield break;
        // The lid falls. From here on the player is the window.
        _caught = true;
        _you.Turn = 0f;
        _you.Scale = new Spring { Value = 1f, Speed = _calm ? 0f : -7f };
        Sfx.Play(Sound.Door, .7f, 1.1f);
        _handX = new Spring { Value = _handAt.x };
        _handY = new Spring { Value = _handAt.y };

        // She steps back and enjoys it.
        float seen = _now;
        while (_now < seen + _t.WaitTime && !_skip)
        {
            var away = _you.At + new Vector2(_you.At.x > 250f ? -300f : 300f, 60f);
            // Never where the photo would hide her.
            away.x = Mathf.Max(away.x, _photo.x + 300f);
            Hand(away, 1.6f, .7f);
            yield return null;
        }
    }

    private void Hand(Vector2 goal, float hertz, float damping)
    {
        if (_calm) { Hold(goal, 0f, Vector3.one); return; }
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
        Hold(new Vector2(_handX.Step(goal.x, hertz, damping, dt), _handY.Step(goal.y, hertz, damping, dt)), 0f, Vector3.one);
    }

    private IEnumerator Chase()
    {
        _counter = Shell(_front, "Counter", 420, 70);
        _counter.anchoredPosition = new Vector2(330f, H * .5f - 60f);
        UiKit.Round(_counter, "Rim", 0, 0, 420, 70, 7, UiKit.Ink);
        UiKit.Round(_counter, "Paper", 0, 0, 414, 64, 5, UiKit.Paper);
        UiKit.Fit(UiKit.Title(_counter, _cast.Font, string.Format(Localization.Get("task.closed"), 0, _t.CloseLimit), 0, 0, 390, 56, 36, UiKit.Ink, TextAlignmentOptions.Center), 24f);
        _counterPop.Speed = _calm ? 0f : 6f;
        _chasing = true;
        int presses = 0;
        float start = _now, last = _now, rest = _now + (_calm ? .6f : 0f);
        while (_now < start + _t.ChaseTime && _copies.Count < CopyMost - 4 && !_skip)
        {
            if (_click) { Grow(2); Sfx.Play(Sound.Tick, .4f, 1.2f); }
            Vector2 goal = _you.At + Cross;
            if (_now >= rest)
            {
                // Too fast for her? Then the nearest copy will do.
                if (_now > last + 1.1f)
                    foreach (var copy in _copies)
                        if ((copy.At + Cross - _handAt).sqrMagnitude < (goal - _handAt).sqrMagnitude) goal = copy.At + Cross;
                Hand(goal, Mathf.Min(1.4f + .25f * presses + (_now - last) * .6f, 3.4f), .8f);
                if (_calm || (_handAt - goal).sqrMagnitude < 38f * 38f || _now > last + 1.8f)
                {
                    presses++;
                    last = _now;
                    rest = _now + (_calm ? .8f : _t.PressRest);
                    Grow(presses < 4 ? presses : presses * 2 - 3);
                    _counterPop.Speed = _calm ? 0f : 5f;
                    Sfx.Play(Sound.Tick, .6f, .7f);
                    if (presses == 1) Speak("end.rude", 2f);
                    else if (presses == 4) Speak("end.everyday", 2.4f);
                }
            }
            // After a click she draws back a little, like a finger.
            else Hand(goal + new Vector2(70f, -60f), 2.4f, .7f);
            yield return null;
        }
        _chasing = false;
        if (presses < 4 && !_skip) Speak("end.everyday", 2f);
        float burst = _now;
        while (_copies.Count < CopyMost && !_skip)
        {
            Grow(1);
            Hand(new Vector2(660f, -60f), 2f, .8f);
            burst = _now;
            yield return null;
        }
        // Full. The windows still lean after the mouse, and she does not know what to do next.
        while (_now < burst + _t.StareTime && !_skip)
        {
            yield return null;
        }
    }

    // Closing it makes more of it.
    private void Grow(int count)
    {
        for (int i = 0; i < count && _copies.Count < CopyMost; i++)
        {
            int number = ++_made;
            var copy = You(number);
            float angle = number * 2.39996f, far = 165f * Mathf.Sqrt(number);
            copy.Home = new Vector2(Mathf.Cos(angle) * far * 1.25f, Mathf.Sin(angle) * far * .8f);
            copy.Delay = Mathf.Min(.07f * number, 1.2f);
            copy.Scale.Value = _calm ? 1f : .2f;
            // The newest lies at the bottom, the player's own window stays on top.
            copy.Body.SetAsFirstSibling();
            copy.Body.localScale = new Vector3(copy.Scale.Value, copy.Scale.Value, 1f);
            _copies.Add(copy);
            copy.At = CopyAt(copy, _copies.Count - 1);
            Place(copy);
        }
        if (!_calm) _you.Scale.Speed = 3f;
        Sfx.Play(Sound.Pop, .35f, UnityEngine.Random.Range(.9f, 1.3f), 0f, true);
    }

    // Where the mouse was a moment ago.
    private Vector2 Past(float delay)
    {
        float time = _now - delay;
        for (int i = 0; i < _past.Length; i++)
        {
            var sample = _past[(_pastAt - i + _past.Length) % _past.Length];
            if (sample.Time <= time) return sample.Time > 0f ? sample.At : _mouse;
        }
        return _past[(_pastAt + 1) % _past.Length].At;
    }

    private Vector2 CopyAt(Piece copy, int index)
    {
        // At last they stand in rows and fill the screen, and still lean after the mouse.
        int rows = CopyMost / Columns;
        var seat = new Vector2((index % Columns + .5f) / Columns * W - W * .5f, (index / Columns % rows + .5f) / rows * H - H * .5f);
        if (_calm) return seat;
        var late = Past(copy.Delay);
        return Vector2.Lerp(late + Around + copy.Home, seat + late * .08f, _fill);
    }

    private void Copies(float dt)
    {
        if (!_caught || _you == null || _homing) return;
        // Exactly where the mouse is, in the same frame.
        _you.At = _mouse + Around;
        Place(_you);
        float own = _calm ? 1f : _you.Scale.Step(1f, 5f, .3f, dt);
        _you.Body.localScale = new Vector3(own, 2f - own, 1f);
        _fill = Mathf.MoveTowards(_fill, _copies.Count >= CopyMost ? 1f : 0f, dt * 2f);
        for (int i = 0; i < _copies.Count; i++)
        {
            var copy = _copies[i];
            copy.At = CopyAt(copy, i);
            float size = _calm ? 1f : copy.Scale.Step(1f, 4f, .4f, dt);
            copy.Body.localScale = new Vector3(size, size, 1f);
            Place(copy);
        }
    }

    private bool _homing;

    private IEnumerator Surrender()
    {
        _hand.sprite = DesktopHand.Art("no");
        const float w = 640f, h = 330f;
        var body = Window(_front, "Flag", w, h, Localization.Get("win.flag.title"), UiKit.Paper);
        UiKit.Picture(body, "Icon", -205, -4, 220, 220, VirusArt.Get("pop_flag"));
        UiKit.Fit(UiKit.Title(body, _cast.Font, Say("end.flag"), 95, -18, 370, 190, 40, UiKit.Ink, TextAlignmentOptions.Left), 26f);
        _flag = new Piece { Body = body, Size = new Vector2(w, h), At = new Vector2(330f, 10f) };
        _flag.Scale.Value = _calm ? 1f : .1f;
        Place(_flag);
        Speak(null);
        Sfx.Play(Sound.Bought, .6f, .8f);
        float start = _now;
        // The crowd cheers, row after row.
        for (int i = 0; i < _copies.Count && !_calm; i++) _copies[i].Scale.Speed = 2.4f + .05f * i;
        while (_now < start + _t.FlagTime && !_skip)
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .034f), size = _calm ? 1f : Mathf.Max(.05f, _flag.Scale.Step(1f, 3.4f, .4f, dt));
            body.localScale = new Vector3(size, size, 1f);
            Hand(new Vector2(720f, -110f - 40f * Mathf.Clamp01((_now - start) / _t.FlagTime)), 1.4f, .7f);
            yield return null;
        }
        if (_skip) yield break;
        // The player gets the mouse back at once. The one in the window moves into the photo.
        _homing = true;
        _caught = false;
        _cast.HidePointer?.Invoke(false);
        if (_calm) yield break;
        _copies.Add(_you);
        var from = new Vector2[_copies.Count];
        for (int i = 0; i < from.Length; i++) from[i] = _copies[i].At;
        var hole = _photo + _cast.Print.anchoredPosition + new Vector2(.36f, .1f) * _cast.PrintSize;
        _copyRoot.SetSiblingIndex(_bigRoot.GetSiblingIndex());
        Sfx.Play(Sound.Swoosh, .6f, .7f);
        start = _now;
        Vector2 flagFrom = _flag.At, handFrom = _handAt, countFrom = _counter ? _counter.anchoredPosition : default;
        var frame = _cast.Viewer;
        if (!frame.TryGetComponent<Springy>(out _)) Springy.Add(frame, 0f);
        while (_now < start + _t.HomeTime && !_skip)
        {
            float t = (_now - start) / _t.HomeTime;
            for (int i = 0; i < from.Length; i++)
            {
                // Her copies first. The one that is really the player goes last and alone.
                bool own = i == from.Length - 1;
                float k = own ? Mathf.Clamp01((t - .68f) / .32f) : Mathf.Clamp01(t * 2.4f - .6f * i / from.Length);
                k *= k;
                _copies[i].At = Vector2.Lerp(from[i], hole, k);
                _copies[i].Body.localScale = Vector3.one * Mathf.Max(0f, 1f - k);
                Place(_copies[i]);
            }
            float drop = Mathf.Min(1f, t / .6f);
            _flag.At = flagFrom + Vector2.down * (drop * drop * (H + 200f));
            if (_counter) _counter.anchoredPosition = countFrom + Vector2.down * (drop * drop * (H + 200f));
            Place(_flag);
            Hold(handFrom + new Vector2(t * t * 700f, 0f), 0f, Vector3.one);
            yield return null;
        }
        // The photo takes the player in.
        frame.GetComponent<Springy>().Knock(1.6f);
        Sfx.Play(Sound.Pop, .5f, .7f);
    }

    // ------------------------------------------------ what she says

    private void Speak(string key, float seconds = 2f)
    {
        if (_tip) Destroy(_tip.gameObject);
        _tip = null;
        string text = key == null ? "" : Say(key);
        if (text.Length == 0) return;
        _tip = UiKit.Tip(_handRoot, _cast.Font, text);
        _tip.localScale = Vector3.one * 1.4f;
        _tipUntil = _now + seconds;
        Bubble();
        Sfx.Play(Sound.Message, .3f, 1.2f, 0f, true);
    }

    // Beside her, inside the screen, and never behind the photo.
    private void Bubble()
    {
        if (!_tip) return;
        if (_now > _tipUntil) { Speak(null); return; }
        float w = _tip.rect.width * 1.4f, h = _tip.rect.height * 1.4f;
        float x = Mathf.Clamp(_handAt.x + 60f, -W * .5f + 10f, W * .5f - w - 10f), y = Mathf.Clamp(_handAt.y - 80f, -H * .5f + h + 60f, H * .5f - 130f);
        var half = _cast.Viewer.sizeDelta * .5f;
        if (x < _photo.x + half.x && x + w > _photo.x - half.x && y > _photo.y - half.y && y - h < _photo.y + half.y) x = _photo.x + half.x + 10f;
        _tip.anchoredPosition = new Vector2(x, y);
    }
}

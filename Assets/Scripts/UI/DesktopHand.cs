using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

// Hansette's own pointer on the desktop: as large as the player's, the same arrow, only green like a watermelon.
// It moves like a mouse in a hand: a quick dash, a little too far, a rest, a click. The yellow hint says what she is
// doing while she does it. She never moves a button under the player's pointer.
public sealed class DesktopHand : MonoBehaviour
{
    [Serializable]
    public class Tuning
    {
        [Tooltip("Size of the square drawing. The arrow in it is about half as wide")] public float Size = 100f;
        [Tooltip("Seconds of one dash: at least, and added per 1000 pixels")] public float Dash = .13f, DashPerThousand = .1f;
        [Tooltip("How far she overshoots, as a share of the way")] public float Overshoot = .06f;
        [Tooltip("Rest between arriving and clicking")] public float Rest = .12f;
        [Tooltip("Seconds between two tricks, one entry per level")] public float[] Every = { 6f, 4.8f, 3.6f, 2.5f };
        [Tooltip("She never works closer than this to the player's pointer, and runs when it comes")] public float Distance = 120f;
        [Tooltip("How far she drags a window, from and to")] public float PullFrom = 200f, PullTo = 400f;
        [Tooltip("Longest time in front of an X")] public float Guard = 3f;
    }

    private const float Keep = 120f;
    private RecoveryDesktop _desk;
    private RectTransform _body, _tip, _box, _load;
    private Image _picture;
    private TMP_Text _tipText;
    private Tuning _t;
    private Spring _press;
    private Vector2 _at;
    private bool _holding, _stamping, _did;
    private int _turn;
    // A hand that pulls: a little back first, then too far, then right.
    private AnimationCurve _pull;

    internal static DesktopHand Come(RecoveryDesktop desk, RectTransform layer, TMP_FontAsset font, Tuning tuning)
    {
        var rect = UiKit.Box(layer, "Hansette's pointer", 0, 0, 0, 0, Color.clear);
        var hand = rect.gameObject.AddComponent<DesktopHand>();
        hand._desk = desk;
        hand._t = tuning;
        hand._body = rect;
        hand._box = UiKit.Box(layer, "Selection", 0, 0, 0, 0, new Color32(49, 106, 197, 70));
        // The old dotted frame: four thin lines are enough at this size.
        for (int i = 0; i < 4; i++)
        {
            var line = UiKit.Box(hand._box, "Line", 0, 0, 0, 0, new Color32(49, 106, 197, 255));
            bool flat = i < 2;
            line.anchorMin = new Vector2(i == 3 ? 1f : 0f, i == 1 ? 1f : 0f);
            line.anchorMax = new Vector2(i == 2 ? 0f : 1f, i == 0 ? 0f : 1f);
            line.sizeDelta = flat ? new Vector2(0f, 2f) : new Vector2(2f, 0f);
        }
        hand._box.gameObject.SetActive(false);
        rect.SetAsLastSibling();
        hand._picture = UiKit.Picture(rect, "Arrow", 0, 0, tuning.Size, tuning.Size, null);
        // What she carries out of the bin: a window folded up small.
        // The kit hands back the frame. The window with its paper is one step up.
        hand._load = (RectTransform)UiKit.Window(rect, "Load", 46, -52, 132, 92, "mini frame", .3f, UiKit.Paper).transform.parent;
        UiKit.Picture(hand._load, "Icon", 0, -8, 44, 44, VirusArt.Get("uyari icon"));
        hand._load.gameObject.SetActive(false);
        hand._load.SetAsFirstSibling();
        hand._pull = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(.14f, -.035f), new Keyframe(.78f, 1.05f), new Keyframe(1f, 1f));
        hand._tip = UiKit.Tip(rect, font, "");
        hand._tip.anchoredPosition = new Vector2(34f, -56f);
        hand._tipText = hand._tip.GetComponentInChildren<TMP_Text>();
        hand._tip.gameObject.SetActive(false);
        hand.Shape("arrow");
        hand._at = hand.Outside(false);
        rect.anchoredPosition = hand._at;
        hand.StartCoroutine(hand.Play());
        return hand;
    }

    private PopupStorm Storm => _desk.Storm;

    // The whole screen, seen from the layer she lives on.
    private Rect Screen()
    {
        var area = ((RectTransform)Storm.transform).rect;
        Vector2 low = In(Storm.transform, area.min), high = In(Storm.transform, area.max);
        return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
    }

    private Vector2 Outside(bool left)
    {
        var screen = Screen();
        return new Vector2(left ? screen.xMin - 160f : screen.xMax + 160f, screen.center.y + Random.Range(-260f, 260f));
    }

    private Vector2 InStorm(Vector2 at) => Storm.transform.InverseTransformPoint(transform.parent.TransformPoint(at));
    private bool Close(Vector2 at) => (Mouse() - at).sqrMagnitude < _t.Distance * _t.Distance;

    private Vector2 Mouse()
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform.parent, Input.mousePosition, null, out var at);
        return at;
    }

    private Vector2 In(Transform other, Vector2 offset) => (Vector2)transform.parent.InverseTransformPoint(other.TransformPoint(offset));

    // The tip of the arrow is the place she points at. The other shapes work with their middle.
    private void Shape(string job)
    {
        var sprite = Art(job);
        bool arrow = job == "arrow";
        _picture.sprite = sprite;
        _picture.enabled = sprite;
        _picture.rectTransform.anchoredPosition = arrow ? new Vector2(.21f, -.33f) * _t.Size : Vector2.zero;
    }

    // arrow, wait, cross, move, no. The painted hand stands in until the new drawings are in the project.
    internal static Sprite Art(string job)
    {
        var sprite = VirusArt.Get("hans_" + job);
        return sprite ? sprite : VirusArt.Get("hansette_hand_r");
    }

    // name: what the job is about. No key, no hint.
    private void Hint(string key = null, string name = null)
    {
        string text = key != null && Localization.Has(key) ? Localization.Format(key, name) : "";
        _tip.gameObject.SetActive(text.Length > 0);
        if (text.Length == 0) return;
        _tipText.text = text;
        // As large as its words from the first picture on.
        LayoutRebuilder.ForceRebuildLayoutImmediate(_tip);
    }

    // Follows the game clock, so recorded pictures and slow frames keep the order of things.
    private static IEnumerator Pause(float seconds)
    {
        for (; seconds > 0f; seconds -= Mathf.Min(Time.unscaledDeltaTime, .05f)) yield return null;
    }

    // Fast away, past the goal, back onto it, and a short rest.
    private IEnumerator Dash(Vector2 to)
    {
        Vector2 from = _at, past = to + (to - from) * _t.Overshoot;
        float time = _t.Dash + _t.DashPerThousand * (to - from).magnitude / 1000f;
        for (float t = 0f; t < time; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            float k = 1f - t / time;
            _at = Vector2.LerpUnclamped(from, past, 1f - k * k * k);
            yield return null;
        }
        for (float t = 0f; t < .08f; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            _at = Vector2.Lerp(past, to, Mathf.SmoothStep(0f, 1f, t / .08f));
            yield return null;
        }
        _at = to;
        yield return Pause(_t.Rest);
    }

    private void Click()
    {
        _press.Speed = -5f;
        Sfx.Play(Sound.Tick, .2f, 1.3f, 0f, true);
    }

    private IEnumerator Play()
    {
        yield return Pause(1.6f);
        if (_desk.Traces.Newest && !_desk.Traces.AlbumFull) yield return Straighten();
        else if (_desk.LauncherOpen) yield return Drag();
        Showing = false;
        yield return Away();
        yield return Idle();
    }

    private IEnumerator Away()
    {
        Hint();
        Shape("arrow");
        _box.gameObject.SetActive(false);
        // Never across the player's pointer.
        yield return Dash(Outside(Mouse().x > _at.x));
    }

    // Lets go of everything, before another job starts.
    private void Clean()
    {
        _pressing = _stamping = false;
        _desk.LetGo();
        _box.gameObject.SetActive(false);
        _load.gameObject.SetActive(false);
        Hint();
        Shape("arrow");
        StopAllCoroutines();
    }

    // One show at a time: her windows wait for the end of this one.
    internal bool Showing { get; private set; } = true;

    // ------------------------------------------------ one click for a whole pile of windows

    // Same rhythm as PopupStorm.Stack. False when she is busy.
    internal bool Stamp(Vector3 at, Vector3 step, int count, string name)
    {
        if (_holding || _pressing || Showing || !isActiveAndEnabled) return false;
        Clean();
        StartCoroutine(Stamping(transform.parent.InverseTransformPoint(at), transform.parent.InverseTransformVector(step), count, name));
        return true;
    }

    private IEnumerator Stamping(Vector2 at, Vector2 step, int count, string name)
    {
        _stamping = true;
        Shape("wait");
        Hint("tip.install", name);
        // The first window does not wait for her. She is there for the second one, and then keeps its rhythm.
        float gap = VirusTuning.I.Popups.StackGap, way = gap * 2.6f;
        Vector2 from = _at;
        for (float t = 0f; t < way; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            float k = 1f - t / way;
            _at = Vector2.Lerp(from, at + step, 1f - k * k * k);
            yield return null;
        }
        Shape("arrow");
        for (int i = 2; i <= count; i++)
        {
            _at = at + step * (i - 1);
            _press.Speed = -5f;
            yield return Pause(i == count ? .1f : gap * (i < 3 ? 1.6f : i == count - 1 ? 3f : .7f));
        }
        _stamping = false;
        // Clear of the X on the front window: that one is for the player.
        yield return Dash(_at + new Vector2(150f, 60f));
        yield return Away();
        yield return Idle();
    }

    // ------------------------------------------------ an answer the player does not give

    private bool _pressing;
    internal bool Pressing => _pressing;

    // False when she is busy, or when the player is about to do it.
    internal bool Press(Transform button, Action done)
    {
        if (_holding || _stamping || _pressing || Showing || !isActiveAndEnabled || Close(In(button, Vector2.zero))) return false;
        Clean();
        _pressing = true;
        StartCoroutine(PressIt(button, done));
        return true;
    }

    private IEnumerator PressIt(Transform button, Action done)
    {
        yield return Dash(In(button, new Vector2(24f, -4f)));
        Hint("tip.answer");
        yield return Pause(.45f);
        if (button && button.gameObject.activeInHierarchy && !Close(_at))
        {
            Click();
            done();
            yield return Pause(.35f);
        }
        _pressing = false;
        yield return Away();
        yield return Idle();
    }

    // ------------------------------------------------ the other user of this computer

    private IEnumerator Idle()
    {
        while (true)
        {
            float wait = _t.Every[Mathf.Clamp(_desk.Level, 1, _t.Every.Length) - 1] * Random.Range(.8f, 1.2f);
            for (; wait > 0f && !_desk.Bored; wait -= Mathf.Min(Time.unscaledDeltaTime, .05f)) yield return null;
            if (_desk.Bored)
            {
                yield return _desk.Asleep ? Steal() : Shuffle();
                yield return null;
                continue;
            }
            // Pull, bring back, guard, and from the start. What is not possible now is skipped.
            _did = false;
            for (int i = 0; i < 3 && !_did; i++)
                yield return (_turn++ % 3) switch { 0 => Pull(), 1 => Bring(), _ => Guard() };
            // No window left to play with.
            if (!_did) yield return Select();
        }
    }

    // A way of that length which stays on the screen and does not come near the player's pointer.
    private bool Free(Vector2 from, float shortest, float longest, out Vector2 way)
    {
        var screen = Screen();
        Vector2 mouse = Mouse();
        float turn = Random.Range(0f, 360f);
        for (int i = 0; i < 12; i++)
        {
            way = Quaternion.Euler(0f, 0f, turn + i * 150f) * Vector3.right * Random.Range(shortest, longest);
            Vector2 to = from + way;
            if (to.x < screen.xMin + 150f || to.x > screen.xMax - 150f || to.y < screen.yMin + 220f || to.y > screen.yMax - 30f) continue;
            float k = Mathf.Clamp01(Vector2.Dot(mouse - from, way) / way.sqrMagnitude);
            if ((from + way * k - mouse).magnitude > _t.Distance + 40f) return true;
        }
        way = default;
        return false;
    }

    // One of her windows does not hang right.
    private IEnumerator Pull()
    {
        var window = Storm.Toy(InStorm(Mouse()), out int id);
        if (!window) yield break;
        Vector2 hold = new(-window.rect.width * .16f, window.rect.height * .5f - 22f), from = In(window, hold);
        if (Close(from) || !Free(from, _t.PullFrom, _t.PullTo, out var way)) yield break;
        _did = true;
        yield return Dash(from);
        if (window && !Close(_at))
        {
            Click();
            Storm.Front(id);
            Shape("move");
            Hint("tip.move", Storm.NameOf(id));
            yield return Pause(.14f);
            Vector2 done = Vector2.zero;
            float time = .35f + way.magnitude / 900f;
            for (float t = 0f; t < time && window && !Close(_at);)
            {
                t += Mathf.Min(Time.unscaledDeltaTime, .034f);
                float k = Mathf.Min(1f, t / time);
                Vector2 now = way * _pull.Evaluate(k) + Vector2.up * (Mathf.Sin(k * Mathf.PI) * 16f);
                Storm.Shift(id, now - done);
                done = now;
                _at = In(window, hold);
                yield return null;
            }
            if (!Close(_at)) Click();
            yield return Pause(.12f);
        }
        yield return Away();
    }

    // The last closed window comes back out of the bin.
    private IEnumerator Bring()
    {
        var bin = _desk.BinAt;
        if (Storm.Beaten || PopupStorm.History.Count == 0 || !bin) yield break;
        Vector2 from = In(bin, Vector2.zero);
        if (Close(from) || !Free(from, 420f, 900f, out var way)) yield break;
        _did = true;
        yield return Dash(from);
        if (!Close(_at) && PopupStorm.History.Count > 0)
        {
            Click();
            bin.GetComponent<Springy>()?.Knock(2f, 160f);
            Shape("move");
            Hint("tip.restore", PopupStorm.History[0].Name);
            _load.gameObject.SetActive(true);
            var swing = new Spring();
            float time = .3f + way.magnitude / 1100f, last = _at.x;
            bool scared = false;
            for (float t = 0f; t < time && !scared;)
            {
                float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
                t += dt;
                float k = Mathf.Min(1f, t / time);
                _at = from + way * _pull.Evaluate(k) + Vector2.up * (Mathf.Sin(k * Mathf.PI) * 40f);
                // It hangs from her hand and comes along late.
                float speed = (_at.x - last) / Mathf.Max(.001f, dt);
                last = _at.x;
                _load.localRotation = Quaternion.Euler(0f, 0f, swing.Step(Mathf.Clamp(speed * -.02f, -24f, 24f), 3f, .3f, dt));
                scared = Close(_at);
                yield return null;
            }
            _load.gameObject.SetActive(false);
            if (!scared)
            {
                Click();
                Storm.Bring(InStorm(_at));
                Hint();
                yield return Pause(.2f);
            }
        }
        yield return Away();
    }

    // Stands in front of an X. The pictures take no clicks, and she is gone before the player gets there.
    private IEnumerator Guard()
    {
        var window = Storm.Toy(InStorm(Mouse()), out _);
        if (!window) yield break;
        var cross = window.Find("Close");
        Vector2 hold = cross ? Vector2.zero : new Vector2(window.rect.width * .5f - 28f, window.rect.height * .5f - 24f);
        if (!cross) cross = window;
        if (Close(In(cross, hold))) yield break;
        _did = true;
        yield return Dash(In(cross, hold));
        Shape("no");
        Hint("tip.guard");
        for (float t = 0f; t < _t.Guard && cross && cross.gameObject.activeInHierarchy && !Close(_at); t += Mathf.Min(Time.unscaledDeltaTime, .05f))
        {
            // Shakes its head now and then, in steps.
            int beat = (int)(t / .119f) % 10;
            _at = In(cross, hold) + new Vector2(beat is 1 or 3 ? -9f : beat is 2 or 4 ? 9f : 0f, 0f);
            yield return null;
        }
        yield return Away();
    }

    // Nothing open: she pulls a selection box over an icon, looks at it and lets go.
    private IEnumerator Select()
    {
        var icon = _desk.AnyIcon();
        if (!icon) yield break;
        Vector2 middle = In(icon, new Vector2(0f, -14f)), corner = middle + new Vector2(-72f, 78f), end = middle + new Vector2(78f, -84f);
        if ((Mouse() - middle).sqrMagnitude < 200f * 200f) yield break;
        yield return Dash(corner);
        Shape("cross");
        Click();
        var label = icon.GetComponentInChildren<TMP_Text>();
        Hint("tip.select", label ? label.text : icon.name);
        _box.gameObject.SetActive(true);
        bool scared = false;
        for (float t = 0f; t < 1.6f && !scared; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            // Hands do not pull evenly.
            float k = Mathf.Min(1f, t / .5f);
            _at = Vector2.Lerp(corner, end, k * k * (3f - 2f * k)) + new Vector2(0f, Mathf.Sin(k * 9f) * 5f * (1f - k));
            _box.anchoredPosition = (corner + _at) * .5f;
            _box.sizeDelta = new Vector2(Mathf.Abs(_at.x - corner.x), Mathf.Abs(_at.y - corner.y));
            scared = Close(_at) || _desk.Bored;
            yield return null;
        }
        if (!scared && icon) icon.GetComponent<Springy>()?.Knock(-1.6f, 120f);
        yield return Away();
    }

    // ------------------------------------------------ nobody is looking

    // Two icons change places, and again, until somebody moves the mouse.
    private IEnumerator Shuffle()
    {
        Vector2 grip = new(26f, -30f);
        while (_desk.Bored && !_desk.Asleep)
        {
            if (!_desk.Pair(out int a, out int b)) yield break;
            Vector2 from = In(_desk.IconAt(a), Vector2.zero), to = In(_desk.IconAt(b), Vector2.zero);
            if (Close(from) || Close(to)) { yield return null; continue; }
            Hint();
            Shape("arrow");
            yield return Dash(from + grip);
            if (!_desk.Bored) break;
            Click();
            Shape("move");
            Hint("tip.mix");
            for (float t = 0f; t < .32f && _desk.Bored;)
            {
                t += Mathf.Min(Time.unscaledDeltaTime, .034f);
                _at = Vector2.LerpUnclamped(from, to, _pull.Evaluate(Mathf.Min(1f, t / .32f))) + grip;
                _desk.Carry(a, transform.parent.TransformPoint(_at - grip));
                yield return null;
            }
            if (!_desk.Bored) { _desk.LetGo(); break; }
            _desk.Swap(a, b);
            Click();
            yield return Pause(.12f);
        }
        if (!_desk.Bored) yield return Away();
    }

    // The player's pointer goes into the bin. It is only a picture of it: the real one works on, and is seen
    // again with the first movement.
    private IEnumerator Steal()
    {
        var bin = _desk.BinAt;
        if (_desk.Stolen || !bin) yield break;
        Hint();
        Shape("arrow");
        Vector2 from = Mouse();
        yield return Dash(from + new Vector2(16f, -12f));
        if (_desk.Bored)
        {
            Click();
            Shape("move");
            Hint("tip.steal");
            yield return Pause(.3f);
            Vector2 to = In(bin, Vector2.zero);
            from = _at;
            if (_desk.Bored) _desk.Steal();
            for (float t = 0f; t < 1.1f && _desk.Bored;)
            {
                t += Mathf.Min(Time.unscaledDeltaTime, .034f);
                float k = Mathf.Min(1f, t / 1.1f);
                _at = Vector2.LerpUnclamped(from, to, _pull.Evaluate(k)) + Vector2.up * (Mathf.Sin(k * Mathf.PI) * 60f);
                _desk.CarryPointer(transform.parent.TransformPoint(_at), 1f - .35f * k);
                yield return null;
            }
            if (_desk.Bored)
            {
                bin.GetComponent<Springy>()?.Knock(2.4f, -180f);
                Sfx.Play(Sound.Thud, .3f, 1.3f);
            }
        }
        yield return Away();
        while (_desk.Bored) yield return null;
    }

    // ------------------------------------------------ after a loss

    // The new print hangs crooked. She cannot leave it like that.
    private IEnumerator Straighten()
    {
        var print = _desk.Traces.Newest;
        yield return Dash(In(print, new Vector2(50f, 62f)));
        Click();
        Shape("move");
        Hint("tip.move", RecoveryDesktop.FileName);
        yield return Pause(.3f);
        _desk.Traces.Crooked = 0f;
        yield return Dash(_at + new Vector2(8f, 12f));
        Click();
        Hint();
        Shape("arrow");
        // One step back to look at it.
        yield return Dash(_at + new Vector2(110f, 70f));
        yield return Pause(.9f);
    }

    // ------------------------------------------------ the launcher is too heavy

    private bool Near()
    {
        var window = _desk.LauncherBody;
        if (!window || !_desk.LauncherOpen) return true;
        Vector2 m = window.InverseTransformPoint(Input.mousePosition);
        return Mathf.Abs(m.x) < window.rect.width * .5f + Keep && Mathf.Abs(m.y) < window.rect.height * .5f + Keep;
    }

    private IEnumerator Drag()
    {
        if (Near()) yield break;
        yield return Dash(In(_desk.LauncherBody, new Vector2(210f, 324f)));
        if (Near()) yield break;
        Click();
        Shape("move");
        Hint("tip.move", Localization.Get("game.title") + ".exe");
        _holding = true;
        Vector2 grip = _at;
        for (int pull = 0; pull < 2 && _holding; pull++)
        {
            float from = pull == 0 ? 0f : 34f, to = pull == 0 ? 34f : 80f;
            for (float t = 0f; t < 1f && _holding; t += Mathf.Min(Time.unscaledDeltaTime, .034f) / .3f)
            {
                float k = 1f - t, down = Mathf.Lerp(from, to, 1f - k * k * k);
                _desk.Push = new Vector2(down * .22f, -down);
                _desk.PushTilt = -down * .02f;
                _at = grip + _desk.Push;
                yield return null;
            }
            yield return Pause(.14f);
        }
        if (_holding)
        {
            Shape("no");
            Hint();
            _desk.Say("hans.heavy");
            yield return Pause(.5f);
        }
        Drop();
        yield return Dash(_at + new Vector2(90f, 70f));
        yield return Pause(.5f);
    }

    private void Drop()
    {
        if (!_holding) return;
        _holding = false;
        _desk.Release(Near());
    }

    private void Update()
    {
        if (Portal.Open)
        {
            Drop();
            Clean();
            _picture.enabled = false;
            Showing = false;
            // The desktop may come back into view behind a picture that turns over.
            _gone = true;
            return;
        }
        if (_gone)
        {
            _gone = false;
            _at = Outside(false);
            Shape("arrow");
            StartCoroutine(Play());
        }
        if (_holding && Near()) Drop();
        _body.anchoredPosition = _at;
        float size = 1f + _press.Step(0f, 9f, .5f, Mathf.Min(Time.unscaledDeltaTime, .034f));
        _picture.rectTransform.localScale = new Vector3(size, size, 1f);
        // Near the right edge the hint hangs on the other side.
        if (!_tip.gameObject.activeSelf) return;
        float room = ((RectTransform)transform.parent).rect.width * .5f - 20f;
        _tip.anchoredPosition = new Vector2(_at.x + 34f + _tip.rect.width > room ? -20f - _tip.rect.width : 34f, _stamping ? 60f : -56f);
    }

    private bool _gone;
}

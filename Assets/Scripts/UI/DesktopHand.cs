using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

// Hansette's own pointer on the desktop: as large as the player's, the same arrow, only green like a watermelon.
// It moves like a mouse in a hand: a quick dash, a little too far, a rest, a click. The yellow hint says what she is
// doing while she does it. She never moves a button under the player's pointer.
// She is somebody: curious, bored, jealous, quickly offended. Between two jobs she stays on the screen and breathes.
// Nothing of her takes clicks, and she never touches the real pointer.
public sealed class DesktopHand : MonoBehaviour
{
    [Serializable]
    public class Tuning
    {
        [Tooltip("Size of the square drawing. The arrow in it is about half as wide")] public float Size = 140f;
        [Tooltip("Seconds of one dash: at least, and added per 1000 pixels")] public float Dash = .13f, DashPerThousand = .1f;
        [Tooltip("How far she overshoots, as a share of the way")] public float Overshoot = .06f;
        [Tooltip("Rest between arriving and clicking")] public float Rest = .12f;
        [Tooltip("Seconds between two tricks, one entry per level")] public float[] Every = { 6f, 4.8f, 3.6f, 2.5f };
        [Tooltip("She never works closer than this to the player's pointer, and runs when it comes")] public float Distance = 120f;
        [Tooltip("How far she drags a window, from and to")] public float PullFrom = 200f, PullTo = 400f;
        [Tooltip("Longest time in front of an X")] public float Guard = 3f;
        [Header("Somebody lives in it")]
        [Tooltip("Longest rest between two jobs")] public float MostRest = 2.2f;
        [Tooltip("How often she stays on the screen after a job, 0-1")] public float Stays = .8f;
        [Tooltip("Hesitation before each job, from and to")] public float ThinkFrom = .1f, ThinkTo = .24f;
        [Tooltip("The pointer is this near for so many seconds: she jumps away")] public float Personal = 85f, Startled = .2f;
        [Tooltip("The pointer rests for so long: she comes to look. And seconds until the next time")] public float CuriousAfter = 1.5f, CuriousGap = 9f;
        [Tooltip("Distance of her half circle, and its seconds")] public float Circle = 105f, CircleTime = .9f;
        [Tooltip("Copying: how far behind the player, and for how long")] public float CopyLag = .48f, CopyTime = 1.1f;
        [Tooltip("She gives up a goal after this share of the way")] public float Doubt = .6f;
        [Tooltip("In front of the X the player wants: longest time, and seconds until the next time")] public float JealousTime = .9f, JealousGap = 9f;
        [Tooltip("Clicks on her until she is offended, and seconds with her back turned")] public int Pokes = 3;
        public float Sulk = 1.2f;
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
    private bool _riding, _sulking;
    private int _turn, _pokes;
    // Which way the arrow points: degrees away from its drawing, and the lean of a fast hand.
    private Spring _face, _lean;
    private float _faceGoal, _lastX;
    private Vector2 _offset;
    // The player: how long the pointer rests, how fast it is, and where it was, 60 times a second.
    private const int Memory = 64;
    private readonly Vector2[] _path = new Vector2[Memory];
    private int _pathAt;
    private float _pathTime, _still, _curiousAt, _jealousAt, _pokedAt;
    private Vector2 _mouseWas, _mouseSpeed;
    private bool _seen;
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
        _offset = arrow ? new Vector2(.21f, -.33f) * _t.Size : Vector2.zero;
        if (!arrow) Face();
    }

    // The drawing points up and a little to the left.
    private const float Points = 113f;

    // Turns on the tip, the short way round. No direction: as drawn.
    private void Face(Vector2 way = default)
    {
        float goal = way.sqrMagnitude < 1f ? 0f : Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg - Points;
        _faceGoal = _face.Value + Mathf.DeltaAngle(_face.Value, goal);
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
    private IEnumerator Dash(Vector2 to, bool rest = true)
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
        if (rest) yield return Pause(_t.Rest);
    }

    // The same way on springs: softer, with a small swing at the end.
    private IEnumerator Glide(Vector2 to, float hertz = 3.4f, float damping = .62f)
    {
        Spring x = new() { Value = _at.x }, y = new() { Value = _at.y };
        for (float t = 0f; t < .9f; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
            _at = new Vector2(x.Step(to.x, hertz, damping, dt), y.Step(to.y, hertz, damping, dt));
            if ((_at - to).sqrMagnitude < 9f && Mathf.Abs(x.Speed) + Mathf.Abs(y.Speed) < 60f) break;
            yield return null;
        }
    }

    private Vector2 OnScreen(Vector2 at)
    {
        var screen = Screen();
        return new Vector2(Mathf.Clamp(at.x, screen.xMin + 60f, screen.xMax - 100f), Mathf.Clamp(at.y, screen.yMin + 170f, screen.yMax - 50f));
    }

    // A place on the screen where she disturbs nobody.
    private bool Quiet(out Vector2 at)
    {
        var screen = Screen();
        Vector2 mouse = Mouse();
        for (int i = 0; i < 14; i++)
        {
            at = new Vector2(Random.Range(screen.xMin + 150f, screen.xMax - 170f), Random.Range(screen.yMin + 200f, screen.yMax - 110f));
            Vector2 way = at - _at;
            float k = way.sqrMagnitude < 1f ? 0f : Mathf.Clamp01(Vector2.Dot(mouse - _at, way) / way.sqrMagnitude);
            if ((mouse - at).sqrMagnitude > 280f * 280f && (_at + way * k - mouse).sqrMagnitude > 130f * 130f) return true;
        }
        at = _at;
        return false;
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
        Face();
        _box.gameObject.SetActive(false);
        if (_living && Random.value < _t.Stays && Quiet(out var place))
        {
            yield return Glide(place);
            yield break;
        }
        // Never across the player's pointer.
        yield return Dash(Outside(Mouse().x > _at.x));
    }

    // Lets go of everything, before another job starts.
    private void Clean()
    {
        _pressing = _stamping = _riding = _sulking = false;
        Face();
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
        if (_holding || _pressing || _riding || Showing || !isActiveAndEnabled) return false;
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

    // ------------------------------------------------ she drags one window over the whole desktop

    internal bool Busy => _hangs || _holding || _stamping || _pressing || _riding || Showing || !isActiveAndEnabled;

    internal void Ride(WindowWorm worm)
    {
        if (!isActiveAndEnabled) return;
        Drop();
        Clean();
        Showing = false;
        _riding = true;
        StartCoroutine(Riding(worm));
    }

    // Without the delay of one picture: at this speed it would be seen.
    private void Hang(Vector3 world, Vector2 beside = default) => _body.anchoredPosition = _at = (Vector2)transform.parent.InverseTransformPoint(world) + beside;

    private IEnumerator Riding(WindowWorm worm)
    {
        Vector2 from = _at;
        for (float t = 0f; worm && worm.Coming; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            float k = 1f - Mathf.Clamp01(t / (worm.ComeTime * .85f));
            _at = Vector2.Lerp(from, In(worm.transform.parent, worm.transform.parent.InverseTransformPoint(worm.Grip)), 1f - k * k * k);
            yield return null;
        }
        if (worm && worm.Dragging)
        {
            _press.Speed = -5f;
            Shape("move");
            Hint("tip.worm");
        }
        while (worm && worm.Dragging) { Hang(worm.Grip); yield return null; }
        if (worm && worm.Working)
        {
            // Lets go, one step aside, and looks at the player as well.
            Shape("arrow");
            Hint("tip.worm.full");
            Vector2 beside = Vector2.zero;
            for (float t = 0f; worm && worm.Working && !worm.Leaving; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
            {
                beside = Vector2.Lerp(Vector2.zero, new Vector2(-150f, 70f), Mathf.SmoothStep(0f, 1f, (t - .15f) / .25f));
                Hang(worm.Grip, beside);
                if (t > .15f) Face(Mouse() - _at);
                yield return null;
            }
            Hint();
            Shape("move");
            for (float t = 0f; worm && worm.Working; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
            {
                Hang(worm.Grip, Vector2.Lerp(beside, Vector2.zero, t / .15f));
                yield return null;
            }
        }
        Hint();
        Shape("arrow");
        _riding = false;
        if (Out) yield return Pause(.5f);
        else
        {
            // Somebody has taken it out of her hand.
            _press.Speed = -7f;
            yield return Flee();
        }
        yield return Idle();
    }

    // ------------------------------------------------ an answer the player does not give

    private bool _pressing;
    internal bool Pressing => _pressing;

    // False when she is busy, or when the player is about to do it.
    internal bool Press(Transform button, Action done)
    {
        if (Busy || Close(In(button, Vector2.zero))) return false;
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

    private bool _living;
    private bool Out => !Screen().Contains(_at);
    private const int Tricks = 8;
    private readonly int[] _deck = new int[Tricks];

    private IEnumerator Idle()
    {
        _living = true;
        while (true)
        {
            float wait = Mathf.Min(_t.Every[Mathf.Clamp(_desk.Level, 1, _t.Every.Length) - 1], _t.MostRest) * Random.Range(.45f, 1f);
            yield return Linger(wait);
            if (_desk.Bored)
            {
                yield return _desk.Asleep ? Steal() : Shuffle();
                yield return null;
                continue;
            }
            yield return Pause(Random.Range(_t.ThinkFrom, _t.ThinkTo));
            // Everything once before anything comes again. What is not possible now is skipped.
            _did = false;
            for (int i = 0; i < Tricks && !_did; i++) yield return Trick();
            if (!_did) yield return Away();
        }
    }

    private IEnumerator Trick()
    {
        if (_turn % Tricks == 0)
        {
            int last = _deck[Tricks - 1];
            for (int i = 0; i < Tricks; i++) _deck[i] = i;
            for (int i = Tricks - 1; i > 0; i--)
            {
                int k = Random.Range(0, i + 1);
                (_deck[i], _deck[k]) = (_deck[k], _deck[i]);
            }
            // Not the same one twice in a row.
            if (_turn > 0 && _deck[0] == last) (_deck[0], _deck[1]) = (_deck[1], _deck[0]);
        }
        return _deck[_turn++ % Tricks] switch
        {
            0 => Pull(), 1 => Bring(), 2 => Guard(), 3 => Copy(), 4 => Waver(), 5 => Fidget(), 6 => Peek(), _ => Select()
        };
    }

    // She waits like somebody who holds a mouse: never quite still, an eye on the player.
    private IEnumerator Linger(float wait)
    {
        Vector2 home = _at;
        float near = 0f;
        for (float t = 0f; t < wait && !_desk.Bored;)
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .05f), now = Time.unscaledTime;
            t += dt;
            if (!Out)
            {
                _at = home + new Vector2(Mathf.Sin(t * 2.1f) * 5f, Mathf.Sin(t * 3.3f) * 4f);
                near = (Mouse() - _at).sqrMagnitude < _t.Personal * _t.Personal ? near + dt : 0f;
                if (near > _t.Startled)
                {
                    yield return Flee();
                    yield break;
                }
            }
            if (now >= _jealousAt && _mouseSpeed.sqrMagnitude > 260f * 260f)
            {
                var cross = Storm.Aimed(InStorm(Mouse()), _mouseSpeed.normalized);
                if (cross)
                {
                    _jealousAt = now + _t.JealousGap;
                    yield return Jealous(cross);
                    yield break;
                }
            }
            if (now >= _curiousAt && _still > _t.CuriousAfter)
            {
                _curiousAt = now + _t.CuriousGap;
                yield return Curious();
                yield break;
            }
            yield return null;
        }
    }

    // Straight away from the pointer, not into a corner.
    private IEnumerator Flee()
    {
        Vector2 mouse = Mouse(), way = _at - mouse;
        if (way.sqrMagnitude < 1f) way = Vector2.up;
        Vector2 to = OnScreen(_at + (Vector2)(Quaternion.Euler(0f, 0f, Random.Range(-35f, 35f)) * way.normalized) * Random.Range(260f, 420f));
        if ((to - mouse).sqrMagnitude < 220f * 220f && Quiet(out var other)) to = other;
        Hint();
        Shape("arrow");
        Face();
        yield return Glide(to, 5f, .6f);
    }

    // The player reads something. She comes closer, walks half round the pointer and pokes at the air beside it.
    private IEnumerator Curious()
    {
        Vector2 mouse = Mouse();
        // From above on the left to below on the right, or the other way round the other side.
        float start = 135f, turn = Random.value < .5f ? 180f : -180f;
        Vector2 Round(float angle, float far) => mouse + new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)) * far;
        bool Moved() => (Mouse() - mouse).sqrMagnitude > 24f * 24f;
        yield return Dash(Round(start, _t.Circle * 2.3f));
        Face(mouse - _at);
        if (!Moved()) yield return Glide(Round(start, _t.Circle), 2.6f, .8f);
        if (!Moved()) Hint("tip.curious");
        for (float t = 0f; t < _t.CircleTime && !Moved();)
        {
            t += Mathf.Min(Time.unscaledDeltaTime, .034f);
            // Two steps with a stop between them.
            float k = Mathf.Min(1f, t / _t.CircleTime) * 2f, part = Mathf.Floor(Mathf.Min(k, 1.999f)), step = Mathf.SmoothStep(0f, 1f, k - part);
            _at = Round(start + turn * (part + step) * .5f, _t.Circle);
            Face(mouse - _at);
            yield return null;
        }
        for (int i = 0; i < 2 && !Moved(); i++)
        {
            Vector2 back = Round(start + turn, _t.Circle), front = Round(start + turn, 46f);
            for (float t = 0f; t < .2f && !Moved(); t += Mathf.Min(Time.unscaledDeltaTime, .034f))
            {
                _at = Vector2.Lerp(back, front, Mathf.Sin(t / .2f * Mathf.PI));
                yield return null;
            }
            Click();
            yield return Pause(.1f);
        }
        Hint();
        if (Moved()) { _press.Speed = -6f; yield return Flee(); }
        else yield return Away();
    }

    private Vector2 Past(float seconds)
    {
        float back = Mathf.Clamp(seconds * 60f, 0f, Memory - 2f);
        int whole = (int)back;
        Vector2 a = _path[(_pathAt - whole + Memory) % Memory], b = _path[(_pathAt - whole - 1 + Memory) % Memory];
        return Vector2.Lerp(a, b, back - whole);
    }

    // The same way as the player, a moment later, and one throw too far at the end.
    private IEnumerator Copy()
    {
        if (_still > .3f || (Mouse() - Past(_t.CopyLag)).sqrMagnitude < 150f * 150f) yield break;
        _did = true;
        Vector2 from = _at, last = _at, speed = Vector2.zero;
        Hint("tip.copy");
        float time = _t.CopyTime + .16f;
        for (float t = 0f; t < time && _still < .25f;)
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
            t += dt;
            Vector2 to = Past(_t.CopyLag);
            _at = t < .16f ? Vector2.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / .16f)) : to;
            if (t > .16f) speed = Vector2.Lerp(speed, (_at - last) / Mathf.Max(.001f, dt), .3f);
            last = _at;
            yield return null;
        }
        Hint();
        Vector2 way = speed.sqrMagnitude > 100f ? speed.normalized : Vector2.right;
        // Turns off to the side if the player stands there.
        if (Vector2.Dot(Mouse() - _at, way) > 0f) way = new Vector2(-way.y, way.x);
        _face.Speed += way.x > 0f ? -700f : 700f;
        yield return Glide(OnScreen(_at + way * 320f), 4f, .4f);
        yield return Away();
    }

    // There. No, there.
    private IEnumerator Waver()
    {
        var window = Storm.Toy(InStorm(Mouse()), out _);
        var icon = _desk.AnyIcon();
        if (!window || !icon) yield break;
        Vector2 a = In(window, new Vector2(window.rect.width * .5f - 40f, window.rect.height * .5f - 30f)), b = In(icon, new Vector2(16f, -20f));
        if (Random.value < .5f) (a, b) = (b, a);
        if (Close(a) || Close(b) || (a - b).sqrMagnitude < 300f * 300f) yield break;
        _did = true;
        yield return Glide(Vector2.Lerp(_at, a, _t.Doubt), 3f, .55f);
        for (int i = 0; i < 3 && !Close(_at); i++)
        {
            Face((i % 2 == 0 ? a : b) - _at);
            yield return Pause(i == 2 ? .16f : .26f);
        }
        Face();
        if (!Close(b))
        {
            yield return Dash(b);
            if (!Close(_at)) Click();
            if (icon) icon.GetComponent<Springy>()?.Knock(1.2f, 90f);
        }
        yield return Away();
    }

    // Small boxes around nothing, and clicks on nothing.
    private IEnumerator Fidget()
    {
        if (!Quiet(out var place)) yield break;
        _did = true;
        yield return Dash(place);
        Hint("tip.bored");
        for (int i = 0; i < 3 && !Close(_at) && !_desk.Bored; i++)
        {
            Shape("cross");
            Vector2 corner = _at, end = corner + new Vector2(Random.Range(70f, 170f), -Random.Range(50f, 120f)) * (i % 2 == 0 ? 1f : -.7f);
            _box.gameObject.SetActive(true);
            for (float t = 0f; t < .26f && !Close(_at); t += Mathf.Min(Time.unscaledDeltaTime, .034f))
            {
                _at = Vector2.Lerp(corner, end, Mathf.SmoothStep(0f, 1f, t / .2f));
                _box.anchoredPosition = (corner + _at) * .5f;
                _box.sizeDelta = new Vector2(Mathf.Abs(_at.x - corner.x), Mathf.Abs(_at.y - corner.y));
                yield return null;
            }
            _box.gameObject.SetActive(false);
            yield return Pause(.07f);
        }
        Shape("arrow");
        for (int i = 0; i < 4 && !Close(_at); i++)
        {
            Click();
            yield return Pause(i == 2 ? .3f : .12f);
        }
        yield return Away();
    }

    // The player wants that X. So does she, until the player is there.
    private IEnumerator Jealous(RectTransform cross)
    {
        yield return Dash(In(cross, Vector2.zero), false);
        Shape("no");
        Hint("tip.guard");
        for (float t = 0f; t < _t.JealousTime && cross && cross.gameObject.activeInHierarchy && !Close(_at); t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            _at = In(cross, new Vector2(Mathf.Sin(t * 22f) * 9f * Mathf.Max(0f, 1f - t * 1.6f), 0f));
            yield return null;
        }
        yield return Flee();
    }

    // Only the tip of the arrow, at the edge of the screen.
    private IEnumerator Peek()
    {
        var screen = Screen();
        bool left = Mouse().x > screen.center.x;
        float y = Random.Range(screen.yMin + 260f, screen.yMax - 160f);
        Vector2 hidden = new(left ? screen.xMin - 90f : screen.xMax + 90f, y), seen = new(left ? screen.xMin + 46f : screen.xMax - 46f, y);
        if ((Mouse() - seen).sqrMagnitude < 420f * 420f) yield break;
        _did = true;
        if (!Out) yield return Dash(hidden, false);
        _at = hidden;
        // Comes in with the tip first.
        Face(left ? Vector2.right * 9f : Vector2.left * 9f);
        yield return Pause(.35f);
        bool scared = false;
        yield return Glide(seen, 2.2f, .7f);
        for (float t = 0f; t < 1.3f && !scared; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            // Up, down, and then at the player.
            Vector2 look = t < .35f ? new Vector2(left ? 9f : -9f, 6f) : t < .7f ? new Vector2(left ? 9f : -9f, -6f) : Mouse() - _at;
            Face(look);
            scared = (Mouse() - _at).sqrMagnitude < 260f * 260f;
            yield return null;
        }
        yield return scared ? Dash(hidden, false) : Glide(hidden, 2.4f, .9f);
        _at = hidden;
        Face();
    }

    // Three clicks on her were too many: the farthest corner, her back to the player, and three hard clicks when it is over.
    private IEnumerator Offended()
    {
        var screen = Screen();
        bool left = Mouse().x > screen.center.x, low = Mouse().y > screen.center.y;
        Vector2 corner = new(left ? screen.xMin + 130f : screen.xMax - 130f, low ? screen.yMin + 200f : screen.yMax - 130f);
        yield return Dash(corner);
        Face(new Vector2(left ? -9f : 9f, low ? -9f : 9f));
        Hint("tip.sulk");
        for (float t = 0f; t < _t.Sulk + .2f; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            // Shoulders that go up and down.
            _at = corner + new Vector2(0f, Mathf.Abs(Mathf.Sin(t * 5f)) * 4f);
            yield return null;
        }
        Hint();
        Face();
        yield return Pause(.3f);
        for (int i = 0; i < 3; i++)
        {
            _press.Speed = -9f;
            Sfx.Play(Sound.Tick, .45f, .75f);
            yield return Pause(.17f);
        }
        _sulking = false;
        yield return Away();
        yield return Idle();
    }

    // What the player does with the pointer. Reads only.
    private void Watch(float dt)
    {
        Vector2 mouse = Mouse();
        if (!_seen)
        {
            _seen = true;
            _mouseWas = mouse;
            for (int i = 0; i < Memory; i++) _path[i] = mouse;
        }
        Vector2 step = mouse - _mouseWas;
        _mouseWas = mouse;
        _still = step.sqrMagnitude > 4f ? 0f : _still + dt;
        _mouseSpeed = Vector2.Lerp(_mouseSpeed, step / Mathf.Max(.001f, dt), 1f - Mathf.Exp(-dt * 18f));
        for (_pathTime += dt; _pathTime >= 1f / 60f; _pathTime -= 1f / 60f) _path[_pathAt = (_pathAt + 1) % Memory] = mouse;
        if (_sulking || Busy || !Input.GetMouseButtonDown(0) || (mouse - _at - _offset * .8f).sqrMagnitude > 48f * 48f) return;
        // Ouch.
        float now = Time.unscaledTime;
        _pokes = now - _pokedAt > 14f ? 1 : _pokes + 1;
        _pokedAt = now;
        _press.Speed = -8f;
        _face.Speed += 500f;
        Sfx.Play(Sound.Tick, .3f, .6f);
        if (_pokes < _t.Pokes) return;
        _pokes = 0;
        Clean();
        _sulking = true;
        StartCoroutine(Offended());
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
        _did = true;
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
        // The whole desktop hangs, and she with it.
        if (_desk.Storm.Hangs != _hangs)
        {
            _hangs = !_hangs;
            if (_hangs) { Drop(); Clean(); Showing = false; }
            else StartCoroutine(Play());
        }
        if (_hangs) return;
        if (_holding && Near()) Drop();
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
        Watch(dt);
        _body.anchoredPosition = _at;
        float size = 1f + _press.Step(0f, 9f, .5f, dt);
        // A fast hand leans, and swings back when it stops.
        float speed = (_at.x - _lastX) / Mathf.Max(.001f, dt);
        _lastX = _at.x;
        float turn = _face.Step(_faceGoal, 4.5f, .5f, dt) + _lean.Step(Mathf.Clamp(speed * -.006f, -12f, 12f), 5f, .5f, dt);
        var rotation = Quaternion.Euler(0f, 0f, turn);
        _picture.rectTransform.localScale = new Vector3(size, size, 1f);
        _picture.rectTransform.localRotation = rotation;
        _picture.rectTransform.anchoredPosition = rotation * _offset;
        // Near the right edge the hint hangs on the other side.
        if (!_tip.gameObject.activeSelf) return;
        float room = ((RectTransform)transform.parent).rect.width * .5f - 20f;
        _tip.anchoredPosition = new Vector2(_at.x + 34f + _tip.rect.width > room ? -20f - _tip.rect.width : 34f, _stamping ? 60f : -56f);
    }

    private bool _gone, _hangs;
}

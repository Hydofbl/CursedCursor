using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Hansette's own pointer on the desktop. After a loss she straightens the new print, otherwise she tries to carry
// the launcher away and finds it too heavy. Later she only pokes at icons. She never moves a button under the pointer.
public sealed class DesktopHand : MonoBehaviour
{
    private const float Reach = 90f, Slap = 2200f, Keep = 120f;
    private RecoveryDesktop _desk;
    private RectTransform _body, _tag;
    private Image _picture;
    private Vector2 _speed, _goal, _last;
    private Spring _dip;
    private bool _holding, _hurt;

    internal static DesktopHand Come(RecoveryDesktop desk, RectTransform layer, TMP_FontAsset font)
    {
        var rect = UiKit.Box(layer, "Hansette's hand", 1240, -60, 200, 200, Color.clear);
        var hand = rect.gameObject.AddComponent<DesktopHand>();
        hand._desk = desk;
        hand._body = rect;
        hand._picture = UiKit.Picture(rect, "Hand", 0, 0, 200, 200, VirusArt.Get("hansette_hand_r"));
        hand._tag = UiKit.Box(rect, "Name", 112, -88, 176, 52, Color.white);
        var plate = hand._tag.GetComponent<Image>();
        plate.sprite = UiKit.Sliced("label_name", new Vector4(50, 24, 24, 24), .5f);
        plate.type = Image.Type.Sliced;
        UiKit.Label(hand._tag, font, "<b>" + Localization.Get("hans.name") + "</b>", 14, 1, 136, 40, 26, UiKit.Dark, TextAlignmentOptions.Center);
        hand._goal = rect.anchoredPosition;
        hand._last = hand.Mouse();
        hand.StartCoroutine(hand.Play());
        return hand;
    }

    private Vector2 Mouse()
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform.parent, Input.mousePosition, null, out var at);
        return at;
    }

    // The tip of the arrow, or the fist, sits on the target.
    private static readonly Vector2 Tip = new(62f, -78f);
    private Vector2 In(Transform other, Vector2 offset) => (Vector2)transform.parent.InverseTransformPoint(other.TransformPoint(offset)) + Tip;

    private void Fist(bool closed)
    {
        _picture.sprite = VirusArt.Get(closed ? "hansette_hand_grab_r" : "hansette_hand_r");
        _dip.Speed = closed ? -120f : 60f;
    }

    // Follows the game clock, so recorded pictures and slow frames keep the order of things.
    private static IEnumerator Pause(float seconds)
    {
        for (; seconds > 0f; seconds -= Mathf.Min(Time.unscaledDeltaTime, .05f)) yield return null;
    }

    private IEnumerator Play()
    {
        yield return Pause(_desk.Traces.Newest ? 1.9f : 2.4f);
        if (_desk.Traces.Newest && !_desk.Traces.AlbumFull) yield return Straighten();
        else yield return Drag();
        Showing = false;
        yield return Away();
        yield return Fidget();
    }

    // Steps out of the way, so the player sees what was bought.
    private float _aside;
    internal void Wait(float seconds) => _aside = seconds;

    internal const float Way = .24f;
    private bool _led;

    // One fist, a whole pile of windows. Same rhythm as PopupStorm.Stack.
    internal bool Stamp(Vector3 at, Vector3 step, int count)
    {
        if (_holding || _hurt || Showing) return false;
        StopAllCoroutines();
        StartCoroutine(Stamping(transform.parent.InverseTransformPoint(at), transform.parent.InverseTransformVector(step), count));
        return true;
    }

    private IEnumerator Stamping(Vector2 at, Vector2 step, int count)
    {
        _led = true;
        Vector2 from = _body.anchoredPosition;
        for (float t = 0f; t < Way; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            _goal = Vector2.Lerp(from, at + Tip, Mathf.SmoothStep(0f, 1f, t / Way));
            yield return null;
        }
        Fist(true);
        for (int i = 0; i <= count; i++)
        {
            _goal = at + Tip + step * i;
            _dip.Speed = -160f;
            yield return Pause(i == count ? .1f : i == count - 1 ? .24f : i < 2 ? .119f : .06f);
        }
        Fist(false);
        _led = false;
        // Clear of the X on the front window: that one is for the player.
        _goal += new Vector2(120f, 44f);
        yield return Pause(1f);
        yield return Away();
        yield return Fidget();
    }

    private IEnumerator Fidget()
    {
        // From now on she only fidgets with things that do nothing.
        while (true)
        {
            yield return Pause(Random.Range(9f, 15f));
            _hurt = false;
            var icon = _desk.AnyIcon();
            if (!icon) continue;
            _goal = In(icon, new Vector2(30f, 0f));
            yield return Pause(1.1f);
            for (int i = 0; i < 2 && !_hurt && Vector2.Distance(Mouse(), _body.anchoredPosition) > 200f; i++)
            {
                _dip.Speed = -200f;
                yield return Pause(.09f);
                icon.GetComponent<Springy>()?.Knock(-1.6f, i == 0 ? 90f : -140f);
                yield return Pause(.24f);
            }
            yield return Away();
        }
    }

    private IEnumerator Straighten()
    {
        var print = _desk.Traces.Newest;
        _goal = In(print, new Vector2(60f, 70f));
        yield return Pause(.8f);
        if (_hurt) yield break;
        Fist(true);
        yield return Pause(.2f);
        _desk.Traces.Crooked = 0f;
        _goal += new Vector2(8f, 12f);
        yield return Pause(.45f);
        Fist(false);
        // One step back to look at it.
        _goal += new Vector2(90f, 60f);
        _desk.Say("hans.frame");
        yield return Pause(1.3f);
    }

    private bool Near()
    {
        var window = _desk.LauncherBody;
        if (!window || !_desk.LauncherOpen) return true;
        Vector2 m = window.InverseTransformPoint(Input.mousePosition);
        return Mathf.Abs(m.x) < window.rect.width * .5f + Keep && Mathf.Abs(m.y) < window.rect.height * .5f + Keep;
    }

    private IEnumerator Drag()
    {
        var window = _desk.LauncherBody;
        if (Near()) { _goal = In(window, new Vector2(330f, 420f)); yield return Pause(1.4f); yield break; }
        _goal = In(window, new Vector2(230f, 312f));
        yield return Pause(.8f);
        if (_hurt || Near()) yield break;
        Fist(true);
        _holding = true;
        yield return Pause(.25f);
        Vector2 grip = _goal;
        for (int pull = 0; pull < 2 && Holding(); pull++)
        {
            float from = pull == 0 ? 0f : 34f, to = pull == 0 ? 34f : 80f;
            for (float t = 0f; t < 1f && Holding(); t += Time.unscaledDeltaTime / .32f)
            {
                float k = t < .2f ? -.1f * Mathf.Sin(t / .2f * Mathf.PI) : Mathf.SmoothStep(0f, 1f, (t - .2f) / .8f);
                float down = Mathf.LerpUnclamped(from, to, k);
                _desk.Push = new Vector2(down * .22f, -down);
                _desk.PushTilt = -down * .022f;
                _goal = grip + _desk.Push;
                yield return null;
            }
            yield return Pause(.14f);
        }
        if (Holding())
        {
            // Too heavy: the arm shakes, the window goes home.
            _desk.Say("hans.heavy");
            Vector2 at = _goal;
            for (float t = 0f; t < .45f && Holding(); t += Time.unscaledDeltaTime)
            {
                _goal = at + new Vector2(Mathf.Sin(t * 70f) * 7f, 0f);
                yield return null;
            }
        }
        Drop();
        _goal += new Vector2(70f, 60f);
        yield return Pause(.9f);
    }

    // One show at a time: her windows wait for the end of this one.
    internal bool Showing { get; private set; } = true;

    private bool Holding() => _holding && !_hurt;

    private void Drop()
    {
        if (!_holding) return;
        _holding = false;
        Fist(false);
        _desk.Release(Near());
    }

    private IEnumerator Away()
    {
        _goal = new Vector2(1260, Mathf.Clamp(_body.anchoredPosition.y + 80f, -200f, 300f));
        yield return Pause(_hurt ? .8f : 1.3f);
    }

    private void Update()
    {
        if (Portal.Open) { Drop(); _picture.enabled = false; _tag.gameObject.SetActive(false); return; }
        if (!_picture.enabled) { _picture.enabled = true; _tag.gameObject.SetActive(true); }
        float dt = Mathf.Min(Time.unscaledDeltaTime, .025f);
        const float w = 9f, damping = .72f;
        _aside -= dt;
        Vector2 goal = _aside > 0f && !_holding ? _goal + new Vector2(-240f, 160f) : _goal;
        if (_led) { _body.anchoredPosition = _goal; _speed = Vector2.zero; }
        else _speed += (w * w * (goal - _body.anchoredPosition) - 2f * damping * w * _speed) * dt;
        _body.anchoredPosition += _speed * dt;
        _picture.rectTransform.anchoredPosition = Vector2.up * _dip.Step(0f, 6f, .4f, dt);
        _picture.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Clamp(-_speed.x * .012f, -14f, 14f));
        Vector2 mouse = Mouse();
        if (_holding && Near()) Drop();
        // The fighting verb works here too: a fast stroke through her hand.
        if (!_hurt && dt > 0f && (mouse - _last).magnitude / dt > Slap && Bullets.Distance(_body.anchoredPosition, _last, mouse) < Reach)
        {
            _hurt = true;
            _led = false;
            Showing = false;
            Drop();
            StopAllCoroutines();
            _speed = (mouse - _last).normalized * 1500f;
            _desk.Say("hans.handCut");
            StartCoroutine(After());
        }
        _last = mouse;
    }

    private IEnumerator After()
    {
        yield return Away();
        _hurt = false;
    }
}

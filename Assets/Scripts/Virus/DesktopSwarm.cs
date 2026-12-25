using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The virus on the desktop: a hedge that grows from the taskbar, and error windows that bounce like
// the winning cards of solitaire and leave every copy behind. After a loss the winner bounces in front.
public sealed class DesktopSwarm : MonoBehaviour
{
    private sealed class Trail
    {
        public readonly List<Vector2> Path = new();
        public readonly List<Image> Copies = new();
        public Sprite Live, Copy;
        public Vector2 Size;
        public string Text;
        public bool Head;
    }

    private const float Floor = 1028f, Step = .06f, Gap = .5f, Rest = 7f;
    private readonly List<Trail> _trails = new();
    private TMP_FontAsset _font;
    private RectTransform _liveText;
    private int _trail, _level, _window;
    private float _next, _replayAt;
    private bool _removing, _done;

    // start x, y, speed x, y, gravity, copies. Pixels from the top left of a 1920 x 1080 desktop.
    private static readonly float[] First = { 1400, 640, -50, 10, 8, 17 }, Ground = { 1590, 640, -52, -20, 8, 24 },
        Top = { 330, -20, 58, 0, 5, 28 }, Corner = { 1700, -60, -40, 0, 3, 14 }, Flood = { 1960, 330, -50, -30, 5, 34 };

    internal void Set(int level, bool windows, Sprite head, TMP_FontAsset font)
    {
        _level = Mathf.Clamp(level, 1, 4);
        _font = font;
        foreach (Transform child in transform) Destroy(child.gameObject);
        _trails.Clear();
        _trail = 0;
        _removing = _done = false;
        if (!gameObject.GetComponent<Canvas>()) gameObject.AddComponent<Canvas>();
        if (_level > 1) Hedge("hedge_" + _level, 0, 695, 1920, 333);
        if (_level == 4) Hedge("hedge_4b", 910, 0, 1010, 271);
        float[][] plan = _level == 1 ? new[] { First } : _level == 2 ? new[] { Top, Ground } :
            _level == 3 ? new[] { Corner, Top, Ground } : new[] { Flood, Corner, Top, Ground };
        for (int i = 0; windows && i < plan.Length; i++) Add(plan[i], new Vector2(340, 176), .86f, "trail." + _level + (i % 2 == 0 ? "a" : "b"));
        // Only the trail on the floor ends in a window that talks. After a loss the heads take the front.
        _window = _trails.Count - 1;
        if (head)
        {
            Add(new[] { 1130f, 640f, -46, -26, 9, 19 }, new Vector2(170, 170 * head.rect.height / head.rect.width), .8f, null);
            _trails[^1].Live = _trails[^1].Copy = head;
        }
        _next = Time.unscaledTime + 1.2f;
        if (GameFeel.IsScreenShakeOn) return;
        foreach (var trail in _trails) while (trail.Copies.Count < trail.Path.Count) Put(trail);
        _done = true;
    }

    // Copies taken away for good while the player shops.
    internal void Retreat(int copies) => _gone += copies;
    private int _gone;
    private float _nextGone;

    private void Shrink()
    {
        if (_gone <= 0 || Time.unscaledTime < _nextGone) return;
        _nextGone = Time.unscaledTime + .05f;
        _gone--;
        foreach (var trail in _trails)
        {
            int last = trail.Copies.Count - 1;
            if (last < 1) continue;
            Destroy(trail.Copies[last].gameObject);
            trail.Copies.RemoveAt(last);
            trail.Path.RemoveAt(trail.Path.Count - 1);
            trail.Copies[last - 1].sprite = trail.Live;
            if (_gone == 0 && !trail.Head) Message(trail.Copies[last - 1].transform, trail.Text);
            return;
        }
    }

    private RectTransform _hedge;
    private float _side;

    private void Hedge(string sprite, float x, float y, float w, float h)
    {
        var picture = UiKit.Picture(transform, sprite, x + w / 2 - 960, 540 - y - h / 2, w, h, VirusArt.Get(sprite)).rectTransform;
        if (w < 1900f) return;
        _hedge = picture;
        picture.GetComponent<UnityEngine.UI.Image>().preserveAspect = false;
        Widen(_side);
    }

    // side: how much wider than 16:9 the screen is on each side. The windows sit on the right, the hedge spans everything.
    internal void Widen(float side)
    {
        _side = side;
        if (!_hedge) return;
        _hedge.sizeDelta = new Vector2(1920f + side * 2f, _hedge.sizeDelta.y);
        _hedge.anchoredPosition = new Vector2(-side, _hedge.anchoredPosition.y);
    }

    private void Add(float[] p, Vector2 size, float bounce, string text)
    {
        var trail = new Trail { Size = size, Text = text, Head = text == null, Live = VirusArt.Get("trail_" + _level), Copy = VirusArt.Get("trail_bake_" + _level) };
        var at = new Vector2(p[0], p[1]);
        var speed = new Vector2(p[2], p[3]);
        for (int i = 0; i < p[5]; i++)
        {
            // Nothing may cover the desktop icons.
            if (at.x >= 306 || at.y >= 560 || trail.Head) trail.Path.Add(new Vector2(at.x + size.x / 2 - 960, 540 - at.y - size.y / 2));
            speed.y += p[4];
            at += speed;
            if (at.y > Floor - size.y) { at.y = Floor - size.y; speed.y *= -bounce; }
        }
        _trails.Add(trail);
    }

    private void Put(Trail trail)
    {
        if (trail.Copies.Count > 0)
        {
            var old = trail.Copies[^1];
            old.rectTransform.anchoredPosition = trail.Path[trail.Copies.Count - 1];
            old.sprite = trail.Copy;
            if (_liveText && _liveText.parent == old.transform) Destroy(_liveText.gameObject);
        }
        Vector2 at = trail.Path[trail.Copies.Count];
        var copy = UiKit.Picture(transform, "Copy", at.x, at.y, trail.Size.x, trail.Size.y, trail == _trails[_window] ? trail.Live : trail.Copy);
        trail.Copies.Add(copy);
        if (trail.Head) return;
        UiKit.Label(copy.transform, _font, "<b>" + Localization.Get(trail.Text) + "</b>", -20, 72, 268, 30, 22, Color.white, TextAlignmentOptions.Left);
        if (trail == _trails[_window] && (trail.Copies.Count == trail.Path.Count || GameFeel.IsScreenShakeOn)) Message(copy.transform, trail.Text);
    }

    private void Message(Transform window, string key)
    {
        _liveText = UiKit.Box(window, "Message", 0, 0, 0, 0, Color.clear);
        if (_level == 4)
        {
            // Only a missing thing is written in the big serif.
            var serif = VirusArt.I.Serif ? VirusArt.I.Serif : _font;
            UiKit.Label(_liveText, serif, Localization.Get(key + ".body"), 0, -4, 320, 84, 36, Color.black, TextAlignmentOptions.Center).lineSpacing = -14;
            UiKit.Label(_liveText, serif, Localization.Get("trail.4.ok"), 0, -66, 160, 28, 24, Color.black, TextAlignmentOptions.Center);
            return;
        }
        UiKit.Label(_liveText, _font, Localization.Get(key + ".body"), 34, 0, 232, 66, 24, UiKit.Ink, TextAlignmentOptions.Left);
        UiKit.Label(_liveText, _font, Localization.Get("trail." + _level + ".ok"), 0, -60, 120, 35, 20, UiKit.Ink, TextAlignmentOptions.Center);
    }

    private void Update()
    {
        if (_trails.Count == 0) return;
        Shrink();
        if (!GameFeel.IsScreenShakeOn) return;
        // Only the newest copy of a trail trembles, so the eye finds the living one.
        float tick = Mathf.Floor(Time.unscaledTime * 10f);
        foreach (var trail in _trails)
        {
            int last = trail.Copies.Count - 1;
            if (last < 0 || (_removing && trail == _trails[_trail])) continue;
            trail.Copies[last].rectTransform.anchoredPosition = trail.Path[last] +
                new Vector2(Mathf.Repeat(tick * 1.7f, 3f) - 1.5f, Mathf.Repeat(tick * 2.3f, 3f) - 1.5f) * 2f;
        }
        if (Time.unscaledTime < _next) return;
        var now = _trails[_trail];
        _next = Time.unscaledTime + Step;
        if (_done)
        {
            if (Time.unscaledTime < _replayAt) return;
            _done = false;
            _removing = true;
        }
        if (_removing)
        {
            if (now.Copies.Count > 0)
            {
                Destroy(now.Copies[0].gameObject);
                now.Copies.RemoveAt(0);
                return;
            }
            _removing = false;
        }
        if (now.Copies.Count < now.Path.Count) { Put(now); return; }
        _trail = (_trail + 1) % _trails.Count;
        _next += Gap;
        _done = _trails[_trail].Copies.Count > 0;
        _replayAt = Time.unscaledTime + Rest;
    }
}

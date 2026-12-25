using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// The last desktop. The hole in the middle is Hansette's empty shape: everything streams out of it, she moves in as
// one more icon that never likes its place, and the pointers the player lost walk home. Everything goes in steps.
public sealed class EndDesktop : MonoBehaviour
{
    private const float Beat = .119f, Shrink = .78f, Floor = -463f;
    private const int Outer = 3, Rings = 12;
    private static readonly Color32 Rim = new(167, 193, 240, 255), Void = new(3, 4, 23, 255), Near = new(24, 143, 255, 255), Far = new(8, 8, 108, 255);
    // Empty places between the icons and the photo.
    private static readonly Vector2[] Homes = { new(-728, 277), new(-560, 277), new(-560, 460) };
    private static readonly Vector2 Centre = new(21, 47);

    private readonly List<RectTransform> _rings = new();
    private readonly List<Image> _titles = new();
    private RectTransform _eye, _face, _hand;
    private Image _handView;
    private Vector2 _eyeHome, _watched;
    private Spring _hang;
    private float _age;
    private int _beat = -1, _out;
    private bool _carrying;

    // Between the hole and the windows, so nothing covers a button. tunnel: the middle of the hole.
    internal static void Attach(RectTransform view, RectTransform tunnel, float width)
    {
        var layer = UiKit.Box(view, "End acts", 0, 0, 0, 0, Color.clear);
        layer.gameObject.AddComponent<EndDesktop>().Build(tunnel, width);
    }

    private void Build(RectTransform tunnel, float width)
    {
        for (int i = 0; i < Rings; i++)
        {
            var ring = UiKit.Box(tunnel, "Ring", 0, 0, 0, 0, Color.clear);
            float w = width, h = width * .82f;
            UiKit.Box(ring, "Rim", 0, 0, w, h, Rim);
            UiKit.Box(ring, "Void", 0, 0, w * .954f, h * .925f, Void);
            _titles.Add(UiKit.Box(ring, "Title", 0, h * .43f, w, h * .14f, Near).GetComponent<Image>());
            _rings.Add(ring);
        }
        Stream(0);
        _eye = UiKit.Box(tunnel, "Eye", -11, 5, 0, 0, Color.clear);
        _eye.localRotation = Quaternion.Euler(0, 0, 11);
        UiKit.Box(_eye, "Violet", 0, 5, 168, 25, new Color32(162, 74, 244, 255));
        UiKit.Box(_eye, "Cyan", 0, -5, 168, 25, new Color32(149, 232, 230, 255));
        UiKit.Box(_eye, "White", 0, 0, 168, 22, Color.white);
        _eyeHome = _eye.anchoredPosition;

        _face = UiKit.Picture(transform, "Hansette", Homes[0].x, Homes[0].y, 84, 84, VirusArt.Get("hansette_face")).rectTransform;
        if (Juice.Motion <= 0f)
        {
            Pointer(new Vector2(-300, Floor)).localRotation = Quaternion.Euler(0, 0, 90);
            enabled = false;
            return;
        }
        _face.gameObject.SetActive(false);
        _handView = UiKit.Picture(transform, "Hand", 0, 0, 150, 150, VirusArt.Get("hansette_hand_r"));
        _hand = _handView.rectTransform;
        _hand.gameObject.SetActive(false);
        StartCoroutine(Settle());
        StartCoroutine(Walkers());
    }

    // Four steps bring every window to the place of the one outside it, so the stream has no seam.
    private void Stream(int step)
    {
        for (int i = 0; i < Rings; i++)
        {
            float depth = i - Outer - step * .25f;
            _rings[i].localScale = Vector3.one * Mathf.Pow(Shrink, depth);
            // Past the mouth of the hole a title goes dark, otherwise the nearest one covers the whole roof.
            _titles[i].color = depth < 0f ? Color32.Lerp(Near, Void, -depth) : Color32.Lerp(Near, Far, depth / 7f);
        }
    }

    private void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
        _age += dt;
        if (_face.gameObject.activeSelf) _face.localRotation = Quaternion.Euler(0, 0, _hang.Step(0f, 5f, .4f, dt));
        int beat = (int)(_age / Beat);
        if (beat == _beat) return;
        _beat = beat;
        Stream(beat % 4);
        // The eye that stayed behind follows whatever moves.
        _eye.anchoredPosition = _eyeHome + Vector2.ClampMagnitude((_watched - Centre) * .03f, 14f);
        _eye.localScale = new Vector3(1f, beat % 32 == 31 ? .15f : 1f, 1f);
    }

    private static WaitForSecondsRealtime Hold(float seconds) => new(seconds);

    private IEnumerator Walk(Vector2 to, int steps, bool carry)
    {
        Vector2 from = _hand.anchoredPosition;
        for (int i = 1; i <= steps; i++)
        {
            _hand.anchoredPosition = _watched = Vector2.Lerp(from, to, (float)i / steps);
            if (carry) _face.anchoredPosition = _hand.anchoredPosition + new Vector2(-34f, 26f);
            yield return Hold(Beat);
        }
    }

    private IEnumerator Settle()
    {
        yield return Hold(1.2f);
        for (int place = 0; ; place = (place + 1) % Homes.Length)
        {
            bool first = !_face.gameObject.activeSelf;
            _hand.anchoredPosition = first ? Centre + new Vector2(34f, -26f) : new Vector2(-1080f, _face.anchoredPosition.y - 60f);
            _hand.gameObject.SetActive(true);
            _handView.sprite = VirusArt.Get("hansette_hand_r");
            if (!first) yield return Walk(_face.anchoredPosition + new Vector2(34f, -26f), 4, false);
            while (_out > 0 && _falling) yield return null;
            _carrying = true;
            _handView.sprite = VirusArt.Get("hansette_hand_grab_r");
            _face.gameObject.SetActive(true);
            if (first) _face.anchoredPosition = Centre;
            Sfx.Play(Sound.Thud, .25f, 1.5f, 0f, true);
            yield return Hold(Beat);
            yield return Walk(Homes[place] + new Vector2(34f, -26f), 6, true);
            _handView.sprite = VirusArt.Get("hansette_hand_r");
            _hang.Speed = 420f;
            Sfx.Play(Sound.Tick, .25f, .8f, 0f, true);
            _carrying = false;
            // Steps back and looks at it.
            yield return Walk(_hand.anchoredPosition + new Vector2(80f, -50f), 2, false);
            yield return Hold(4f * Beat);
            yield return Walk(new Vector2(-1080f, _hand.anchoredPosition.y), 4, false);
            _hand.gameObject.SetActive(false);
            yield return Hold(4.5f);
        }
    }

    private bool _falling;

    private RectTransform Pointer(Vector2 at)
    {
        var broken = RunProgress.Album.Count > 0 ? VirusArt.Get("cursor_broken_top") : VirusArt.I.Pointer;
        return UiKit.Picture(transform, "Old pointer", at.x, at.y, 72, 72, broken).rectTransform;
    }

    private IEnumerator Walkers()
    {
        yield return Hold(2.6f);
        while (true)
        {
            while (_carrying || _out >= 3) yield return null;
            StartCoroutine(Home());
            yield return Hold(32f * Beat);
        }
    }

    // Falls out of the hole, lands on the taskbar and crawls to Start.
    private IEnumerator Home()
    {
        _out++;
        _falling = true;
        var body = Pointer(new Vector2(-20f, -300f));
        body.SetAsFirstSibling();
        for (int i = 1; i <= 4; i++)
        {
            body.anchoredPosition = _watched = new Vector2(-20f - i * 8f, Mathf.Lerp(-300f, Floor, i * i / 16f));
            body.localRotation = Quaternion.Euler(0, 0, i * 22.5f);
            yield return Hold(Beat);
        }
        _falling = false;
        Sfx.Play(Sound.Tick, .2f, 1.3f, 0f, true);
        // It lies on its side, so its height runs along the taskbar.
        body.localScale = new Vector3(.6f, 1.6f, 1f);
        yield return Hold(Beat);
        for (int i = 0; body.anchoredPosition.x > -1000f; i++)
        {
            bool reach = i % 2 == 0;
            body.localScale = reach ? new Vector3(.8f, 1.25f, 1f) : new Vector3(1.12f, .9f, 1f);
            body.anchoredPosition += Vector2.left * 12f;
            if (!_carrying) _watched = body.anchoredPosition;
            yield return Hold(Beat);
        }
        Destroy(body.gameObject);
        _out--;
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// The last desktop, told in order: the photo, the shadow that walks out of it, the hole, Hansette who comes out of
// the hole, her message, the button, and one line of the friend. A click shows everything at once.
// Afterwards it stays alive: clouds, a window that drifts, an icon that never likes its place, and the lost pointers.
public sealed class EndDesktop : MonoBehaviour
{
    [Serializable]
    public class Tuning
    {
        [Header("When what happens, in seconds")]
        public float ShadowLeaves = 1.2f;
        public float ShadowTime = .7f, PhotoHome = 2f, PhotoTime = .4f, HoleOpens = 2.6f, HoleTime = .4f, SheComes = 3.2f, SheStep = .3f, Message = 4.5f, Button = 6f, Friend = 6.5f;
        [Header("Sizes in pixels of the 1920 x 1080 desktop")]
        public float PhotoSize = 560f;
        [Tooltip("The hole, as a share of its drawing")] public float HoleSize = .75f;
        public float SheFrom = 40f, SheTo = 320f;
        [Header("Afterwards")]
        [Tooltip("Pixels per second")] public float Clouds = 12f;
        [Tooltip("Her window: seconds between two moves, pixels of one, seconds until the last copy is gone")] public float DriftEvery = 9f;
        public float DriftWay = 40f, DriftFade = 3f;
        [Tooltip("The pointers straighten the photo every so many seconds, and hold it this long")] public float LiftEvery = 15f;
        public float LiftHold = 1.4f;
        [Tooltip("Rest between two moves of her icon: the first three, and from then on")] public float MoveEvery = 4.5f, MoveLater = 12f;
    }

    // Everything RecoveryDesktop has built. Positions are where things belong in the end.
    internal sealed class Cast
    {
        public RectTransform View, Hole, Tunnel, Viewer, Print, Shadow, Chrome, Chat, Note;
        public RectTransform[] Ghosts;
        public GameObject Button;
        public float PrintSize;
        // Opens her window, and moves it.
        public Action Open;
        public Action<Vector2> Push;
    }

    private const float Beat = .119f, Shrink = .78f, Floor = -463f, Icon = 84f, Lean = 6f;
    private const int Outer = 3, Rings = 12;
    private static readonly Color32 Rim = new(167, 193, 240, 255), Void = new(3, 4, 23, 255), Near = new(24, 143, 255, 255), Far = new(8, 8, 108, 255);
    // Empty places between the icons and the photo.
    private static readonly Vector2[] Homes = { new(-560, 277), new(-560, 460), new(-728, -96) };
    private static readonly Vector2 Grip = new(34f, -26f);

    private readonly List<RectTransform> _rings = new();
    private readonly List<Image> _titles = new();
    private Cast _cast;
    private Tuning _t;
    private RectTransform _face, _hand;
    private Image _handView;
    private Vector2 _centre, _viewer;
    private Spring _hang, _lean;
    private float _age, _tilt;
    private int _beat = -1, _out;
    private bool _carrying, _falling, _lifting, _placed, _skip, _done;

    // Between the hole and the windows, so nothing covers a button. at once: the story was already told.
    internal static void Attach(Cast cast, Tuning tuning, bool atOnce)
    {
        var layer = UiKit.Box(cast.View, "End acts", 0, 0, 0, 0, Color.clear);
        layer.SetSiblingIndex(cast.Hole.GetSiblingIndex() + 1);
        layer.gameObject.AddComponent<EndDesktop>().Build(cast, tuning, atOnce);
    }

    private void Build(Cast cast, Tuning tuning, bool atOnce)
    {
        _cast = cast;
        _t = tuning;
        const float width = 606f;
        for (int i = 0; i < Rings; i++)
        {
            var ring = UiKit.Box(cast.Tunnel, "Ring", 0, 0, 0, 0, Color.clear);
            float w = width, h = width * .82f;
            UiKit.Box(ring, "Rim", 0, 0, w, h, Rim);
            UiKit.Box(ring, "Void", 0, 0, w * .954f, h * .925f, Void);
            _titles.Add(UiKit.Box(ring, "Title", 0, h * .43f, w, h * .14f, Near).GetComponent<Image>());
            _rings.Add(ring);
        }
        Stream(0);
        _viewer = cast.Viewer.anchoredPosition;
        _centre = cast.Hole.anchoredPosition + cast.Tunnel.anchoredPosition * _t.HoleSize;
        _face = UiKit.Picture(transform, "Hansette", _centre.x, _centre.y, Icon, Icon, VirusArt.Get("hansette_face")).rectTransform;
        _handView = UiKit.Picture(transform, "Hand", 0, 0, 100, 100, DesktopHand.Art("arrow"));
        _hand = _handView.rectTransform;
        _hand.gameObject.SetActive(false);
        if (Juice.Motion <= 0f)
        {
            Finished();
            _face.sizeDelta = Vector2.one * Icon;
            _face.anchoredPosition = Homes[0];
            cast.Viewer.localRotation = Quaternion.Euler(0f, 0f, Lean);
            Pointer(new Vector2(-300, Floor)).localRotation = Quaternion.Euler(0, 0, 90);
            enabled = false;
            return;
        }
        _skip = atOnce;
        float s = _t.PhotoSize / cast.PrintSize;
        cast.Chrome.gameObject.SetActive(false);
        cast.Viewer.localScale = Vector3.one * s;
        cast.Viewer.localRotation = Quaternion.identity;
        cast.Viewer.anchoredPosition = Middle(s);
        cast.Hole.gameObject.SetActive(false);
        _face.gameObject.SetActive(false);
        cast.Button.SetActive(false);
        if (cast.Note) cast.Note.gameObject.SetActive(false);
        StartCoroutine(Story());
    }

    // The photo itself stands in the middle, not the window around it.
    private Vector2 Middle(float scale) => new Vector2(0f, 34f) - _cast.Print.anchoredPosition * scale;

    // ------------------------------------------------ the story

    private IEnumerator Until(float time)
    {
        while (_age < time && !_skip) yield return null;
    }

    private IEnumerator Story()
    {
        yield return Until(_t.ShadowLeaves);
        // It walks: up on every other step, and out behind the edge of the picture.
        float way = _cast.PrintSize * .32f, start = 0f;
        // The whole figure, without the cut on its right side. It may be wider than the photo: the left edges match.
        var whole = VirusArt.Get("photo_shadow_walk");
        if (whole && !_skip)
        {
            float wide = _cast.PrintSize * whole.rect.width / whole.rect.height;
            _cast.Shadow.GetComponent<Image>().sprite = whole;
            _cast.Shadow.sizeDelta = new Vector2(wide, _cast.PrintSize);
            start = (wide - _cast.PrintSize) * .5f;
        }
        for (int i = 1; i <= 6 && !_skip; i++)
        {
            _cast.Shadow.anchoredPosition = new Vector2(start + way * i / 6f, i % 2 == 0 ? 0f : 4f);
            Sfx.Play(Sound.Tick, .25f, .6f, 0f, true);
            yield return Until(_t.ShadowLeaves + _t.ShadowTime * i / 6f);
        }
        _cast.Shadow.gameObject.SetActive(false);
        yield return Until(_t.PhotoHome);
        float big = _t.PhotoSize / _cast.PrintSize;
        if (!_skip) Sfx.Play(Sound.Swoosh, .3f, .9f);
        while (_age < _t.PhotoHome + _t.PhotoTime && !_skip)
        {
            float k = Out((_age - _t.PhotoHome) / _t.PhotoTime), s = Mathf.LerpUnclamped(big, 1f, k);
            _cast.Viewer.localScale = Vector3.one * s;
            _cast.Viewer.anchoredPosition = Vector2.LerpUnclamped(Middle(big), _viewer, k);
            yield return null;
        }
        Land();
        yield return Until(_t.HoleOpens);
        _cast.Hole.gameObject.SetActive(true);
        if (!_skip) Sfx.Play(Sound.Curse, .35f, .7f);
        while (_age < _t.HoleOpens + _t.HoleTime && !_skip)
        {
            float k = (_age - _t.HoleOpens) / _t.HoleTime;
            // First a slit, then a mouth.
            _cast.Hole.localScale = new Vector3(Out(k * 1.6f), Out(k * 1.3f - .3f), 1f) * _t.HoleSize;
            yield return null;
        }
        _cast.Hole.localScale = Vector3.one * _t.HoleSize;
        yield return Until(_t.SheComes);
        _face.gameObject.SetActive(true);
        for (int i = 0; i < 4 && !_skip; i++)
        {
            She(i / 3f);
            Sfx.Play(Sound.Thud, .2f + .08f * i, 1.4f - .2f * i, 0f, true);
            yield return Until(_t.SheComes + _t.SheStep * (i + 1));
        }
        She(1f);
        yield return Until(_t.Message);
        _cast.Open();
        yield return Until(_t.Button);
        Button();
        yield return Until(_t.Friend);
        Friend();
        _done = true;
        StartCoroutine(Settle());
        StartCoroutine(Walkers());
        StartCoroutine(Lift());
        StartCoroutine(Drift());
    }

    // Fast away, a little too far, and back.
    private static float Out(float t)
    {
        t = Mathf.Clamp01(t) - 1f;
        return 1f + 2.2f * t * t * t + 1.2f * t * t;
    }

    private void She(float share)
    {
        _face.sizeDelta = Vector2.one * Mathf.Lerp(_t.SheFrom, _t.SheTo, share);
        _face.anchoredPosition = _centre + Vector2.down * (30f * share);
    }

    private void Land()
    {
        _cast.Viewer.localScale = Vector3.one;
        _cast.Viewer.anchoredPosition = _viewer;
        _cast.Chrome.gameObject.SetActive(true);
        _tilt = Lean;
        _placed = true;
        if (_skip) _lean.Value = Lean; else Sfx.Play(Sound.Tick, .4f, .8f);
    }

    private void Button()
    {
        _cast.Button.SetActive(true);
        _cast.Button.GetComponent<Button>().Select();
    }

    private void Friend()
    {
        if (!_cast.Note) return;
        _cast.Note.gameObject.SetActive(true);
        Springy.Add(_cast.Note, 0f).Knock(2f);
        Sfx.Play(Sound.Message, .4f);
    }

    // Without any motion: the last picture.
    private void Finished()
    {
        _cast.Shadow.gameObject.SetActive(false);
        _cast.Hole.localScale = Vector3.one * _t.HoleSize;
        _cast.Open();
        Button();
    }

    // ------------------------------------------------ every frame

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
        // The story waits until the way back to the desktop is over.
        if (Portal.Open) return;
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
        _age += dt;
        if (!_done && _age > .3f && Input.GetMouseButtonDown(0)) _skip = true;
        if (_done && _face.gameObject.activeSelf) _face.localRotation = Quaternion.Euler(0, 0, _hang.Step(0f, 5f, .4f, dt));
        if (_placed)
        {
            float angle = _lean.Step(_tilt, 3.2f, .4f, dt);
            _cast.Viewer.localRotation = Quaternion.Euler(0f, 0f, angle);
            _cast.Viewer.anchoredPosition = _viewer + Vector2.up * ((Lean - angle) * 1.5f);
        }
        int beat = (int)(_age / Beat);
        if (beat == _beat) return;
        _beat = beat;
        Stream(beat % 4);
    }

    private static WaitForSecondsRealtime Hold(float seconds) => new(seconds);

    // ------------------------------------------------ her icon

    private IEnumerator Walk(Vector2 to, int steps, bool carry)
    {
        Vector2 from = _hand.anchoredPosition, size = _face.sizeDelta;
        for (int i = 1; i <= steps; i++)
        {
            _hand.anchoredPosition = Vector2.Lerp(from, to, (float)i / steps);
            if (carry)
            {
                _face.anchoredPosition = _hand.anchoredPosition - Grip;
                // On the way she becomes an icon like all the others.
                _face.sizeDelta = Vector2.Lerp(size, Vector2.one * Icon, Mathf.Min(1f, i / 3f));
            }
            yield return Hold(Beat);
        }
    }

    private IEnumerator Settle()
    {
        yield return Hold(1.6f);
        int moved = 0;
        for (int place = 0; ; place = (place + 1) % Homes.Length)
        {
            _hand.anchoredPosition = new Vector2(-1080f, _face.anchoredPosition.y - 60f);
            _hand.gameObject.SetActive(true);
            _handView.sprite = DesktopHand.Art("arrow");
            yield return Walk(_face.anchoredPosition + Grip, 4, false);
            while (_out > 0 && _falling) yield return null;
            _carrying = true;
            _handView.sprite = DesktopHand.Art("move");
            Sfx.Play(Sound.Thud, .25f, 1.5f, 0f, true);
            yield return Hold(Beat);
            yield return Walk(Homes[place] + Grip, 6, true);
            _handView.sprite = DesktopHand.Art("arrow");
            _hang.Speed = 420f;
            Sfx.Play(Sound.Tick, .25f, .8f, 0f, true);
            _carrying = false;
            // Steps back and looks at it.
            yield return Walk(_hand.anchoredPosition + new Vector2(80f, -50f), 2, false);
            yield return Hold(4f * Beat);
            yield return Walk(new Vector2(-1080f, _hand.anchoredPosition.y), 4, false);
            _hand.gameObject.SetActive(false);
            yield return Hold(++moved < 3 ? _t.MoveEvery : _t.MoveLater);
        }
    }

    // ------------------------------------------------ her window

    // A window that hangs leaves its copies behind. It never moves away under the player's pointer.
    private IEnumerator Drift()
    {
        for (int turn = 0; ; turn++)
        {
            yield return Hold(_t.DriftEvery - _t.DriftFade);
            while (RectTransformUtility.RectangleContainsScreenPoint(_cast.Chat, Input.mousePosition)) yield return Hold(1f);
            Vector2 way = (turn % 4) switch { 0 => Vector2.right, 1 => Vector2.up, 2 => Vector2.left, _ => Vector2.down };
            var ghosts = _cast.Ghosts;
            for (int i = 0; i < ghosts.Length; i++)
            {
                ghosts[i].anchoredPosition = _cast.Chat.anchoredPosition;
                ghosts[i].gameObject.SetActive(true);
                _cast.Push(way * (_t.DriftWay / ghosts.Length));
                Sfx.Play(Sound.Tick, .15f, .7f + .05f * i, 0f, true);
                yield return Hold(.06f);
            }
            foreach (var ghost in ghosts)
            {
                yield return Hold(_t.DriftFade / ghosts.Length);
                ghost.gameObject.SetActive(false);
            }
        }
    }

    // ------------------------------------------------ the lost pointers

    private RectTransform Pointer(Vector2 at)
    {
        var broken = RunProgress.Album.Count > 0 ? VirusArt.Get("cursor_broken_top") : VirusArt.I.Pointer;
        return UiKit.Picture(transform, "Old pointer", at.x, at.y, 72, 72, broken).rectTransform;
    }

    private IEnumerator Walkers()
    {
        yield return Hold(1f);
        while (true)
        {
            while (_carrying || _lifting || _out >= 3) yield return null;
            StartCoroutine(Home());
            yield return Hold(32f * Beat);
        }
    }

    // It lies on its side, so its height runs along the taskbar.
    private static void Crawl(RectTransform body, bool reach, float way)
    {
        body.localScale = reach ? new Vector3(.8f, 1.25f, 1f) : new Vector3(1.12f, .9f, 1f);
        body.anchoredPosition += Vector2.right * way;
    }

    // Falls out of the hole, lands on the taskbar and crawls to Start.
    private IEnumerator Home()
    {
        _out++;
        _falling = true;
        var body = Pointer(new Vector2(-20f, -240f));
        body.SetAsFirstSibling();
        for (int i = 1; i <= 4; i++)
        {
            body.anchoredPosition = new Vector2(-20f - i * 8f, Mathf.Lerp(-240f, Floor, i * i / 16f));
            body.localRotation = Quaternion.Euler(0, 0, i * 22.5f);
            yield return Hold(Beat);
        }
        _falling = false;
        Sfx.Play(Sound.Tick, .2f, 1.3f, 0f, true);
        body.localScale = new Vector3(.6f, 1.6f, 1f);
        yield return Hold(Beat);
        for (int i = 0; body.anchoredPosition.x > -1000f; i++)
        {
            Crawl(body, i % 2 == 0, -12f);
            yield return Hold(Beat);
        }
        Destroy(body.gameObject);
        _out--;
    }

    // Three of them get under the crooked photo and push. When they leave, it slips back.
    private IEnumerator Lift()
    {
        var team = new RectTransform[3];
        while (true)
        {
            yield return Hold(_t.LiftEvery);
            _lifting = true;
            float under = _viewer.y - _cast.Viewer.sizeDelta.y * .5f - 34f, first = _viewer.x + 110f;
            for (int i = 0; i < team.Length; i++)
            {
                team[i] = Pointer(new Vector2(-1010f - i * 110f, Floor));
                team[i].localRotation = Quaternion.Euler(0f, 0f, -90f);
            }
            for (int step = 0; team[0].anchoredPosition.x < first; step++)
            {
                float way = Mathf.Min(30f, first - team[0].anchoredPosition.x);
                for (int i = 0; i < team.Length; i++) Crawl(team[i], (step + i) % 2 == 0, way);
                yield return Hold(.08f);
            }
            // Up on their feet, a deep breath, and jump.
            foreach (var body in team) { body.localRotation = Quaternion.identity; body.localScale = new Vector3(1.25f, .7f, 1f); }
            yield return Hold(Beat * 2f);
            for (int i = 0; i < team.Length; i++)
            {
                team[i].anchoredPosition = new Vector2(team[i].anchoredPosition.x, under);
                team[i].localScale = new Vector3(.85f, 1.2f, 1f);
                _tilt = Lean * (2 - i) / 3f;
                Sfx.Play(Sound.Thud, .2f, 1.3f + .15f * i, 0f, true);
                yield return Hold(Beat * 1.5f);
            }
            // It is heavy.
            for (float t = 0f; t < _t.LiftHold; t += .08f)
            {
                for (int i = 0; i < team.Length; i++) team[i].localScale = (int)(t / .08f) % 2 == i % 2 ? new Vector3(1.08f, .94f, 1f) : Vector3.one;
                yield return Hold(.08f);
            }
            foreach (var body in team)
            {
                body.anchoredPosition = new Vector2(body.anchoredPosition.x, Floor);
                body.localRotation = Quaternion.Euler(0f, 0f, 90f);
            }
            Sfx.Play(Sound.Tick, .25f, .9f, 0f, true);
            for (int step = 0; team[0].anchoredPosition.x > -1000f; step++)
            {
                // Just long enough to believe it.
                if (step == 4) { _tilt = Lean; Sfx.Play(Sound.Tick, .3f, .6f, 0f, true); }
                for (int i = 0; i < team.Length; i++) Crawl(team[i], (step + i) % 2 == 0, -30f);
                yield return Hold(.08f);
            }
            foreach (var body in team) Destroy(body.gameObject);
            _lifting = false;
        }
    }
}

// The sky of the wallpaper once more, drifting to the right. The hill stays: the picture is cut along its edge and
// fades out there. At the end of the picture it is mirrored, so there is no seam.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class CloudLayer : MaskableGraphic
{
    private const int Columns = 64;
    private const float Soft = 14f / 1080f;
    // Upper edge of the hill in the artist's wallpaper at 33 places, measured from the picture.
    private static readonly float[] Hill =
    {
        .4125f, .4236f, .4319f, .4398f, .4491f, .4560f, .4606f, .4630f, .4639f, .4620f, .4597f, .4579f, .4565f, .4556f, .4523f, .4477f, .4412f,
        .4333f, .4255f, .4181f, .4116f, .4032f, .3968f, .3880f, .3782f, .3685f, .3565f, .3458f, .3352f, .3236f, .3097f, .2949f, .2796f
    };

    internal Sprite Art;
    internal float Speed;
    private float _way;

    public override Texture mainTexture => Art ? Art.texture : Texture2D.whiteTexture;

    private static float Edge(float x)
    {
        x = Mathf.Clamp01(x) * (Hill.Length - 1);
        int i = Mathf.Min((int)x, Hill.Length - 2);
        return Mathf.Lerp(Hill[i], Hill[i + 1], x - i) + 2f / 1080f;
    }

    private void Update()
    {
        if (!Art || Portal.Open || rectTransform.rect.width <= 0f) return;
        _way += Mathf.Min(Time.unscaledDeltaTime, .034f) * Speed / rectTransform.rect.width;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if (!Art) return;
        var uv = UnityEngine.Sprites.DataUtility.GetOuterUV(Art);
        var rect = rectTransform.rect;
        Color32 full = color, none = new(full.r, full.g, full.b, 0);
        // The corners sit on the picture, not on the screen, so the mirror always falls between two of them.
        int first = Mathf.FloorToInt(-_way * Columns);
        for (int i = 0; i <= Columns + 1; i++)
        {
            float from = (float)(first + i) / Columns, x = from + _way, u = Mathf.PingPong(from, 1f);
            float here = Edge(x), there = Edge(u);
            for (int row = 0; row < 3; row++)
            {
                // Edge of the hill, a little above it, top of the sky.
                float y = row == 0 ? here : row == 1 ? here + Soft : 1f, v = row == 0 ? there : row == 1 ? there + Soft : 1f;
                mesh.AddVert(new Vector3(rect.x + rect.width * x, rect.y + rect.height * y), row == 0 ? none : full,
                    new Vector2(Mathf.Lerp(uv.x, uv.z, u), Mathf.Lerp(uv.y, uv.w, v)));
            }
            if (i == 0) continue;
            int b = i * 3, a = b - 3;
            for (int row = 0; row < 2; row++)
            {
                mesh.AddTriangle(a + row, a + row + 1, b + row + 1);
                mesh.AddTriangle(b + row + 1, b + row, a + row);
            }
        }
    }
}

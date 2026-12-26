using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The last desktop: the photo with the player's pointer behind the friend, his message, and the box that turns the
// computer off. The first time EndFinale tells the story before it. Afterwards small things keep moving.
public sealed class EndDesktop : MonoBehaviour
{
    [Serializable]
    public class Tuning
    {
        [Header("The big removal, in seconds")]
        [Tooltip("Clean desktop before anything comes")] public float QuietTime = 1.5f;
        [Tooltip("All closed windows come back within this time")] public float PourTime = 5.5f;
        [Tooltip("Rest between two windows: the first and the last")] public float FirstGap = .4f, LastGap = .04f;
        [Tooltip("Everything stands still this long before the hint comes")] public float FreezeTime = .3f;
        [Tooltip("A stroke before this is only the player still moving")] public float SwipeFrom = .6f;
        [Tooltip("Without a swipe the cut happens by itself")] public float SwipeWait = 6f;
        [Tooltip("A swipe: pixels within so many seconds")] public float SwipeWay = 320f, SwipeTime = .16f;
        [Tooltip("From the cut to the empty desktop")] public float FallTime = 6.8f;
        [Tooltip("Between two names")] public float NameEvery = 1.2f;
        [Tooltip("Pixels per second squared, and what is left after a bounce")] public float Gravity = 2400f, Bounce = .72f;
        public float SilenceTime = 2.6f;
        [Header("Now you are the window, in seconds")]
        public float CatchTime = 1.1f;
        public float WaitTime = 2f, ChaseTime = 5.4f, FlagTime = 2f, HomeTime = 1.1f, StareTime = .8f;
        [Tooltip("Rest between two of her clicks")] public float PressRest = .45f;
        [Tooltip("The number the counter never reaches")] public int CloseLimit = 45;
        [Header("Afterwards")]
        [Tooltip("Pixels per second")] public float Clouds = 12f;
        [Tooltip("The pointer in the photo hides, she looks at the box")] public float PeekEvery = 7f, VisitEvery = 11f;
    }

    // What RecoveryDesktop gives. Root is the whole canvas, View the last desktop below icons and taskbar.
    internal sealed class Cast
    {
        public RectTransform Root, View, Viewer, Print, Inside, Shadow;
        public float PrintSize;
        public TMP_FontAsset Font;
        public Sprite Avatar;
        public Action<bool> HidePointer;
    }

    // For pictures and tests: the player's moves are made by the scene itself.
    public static bool Demo;

    // Where the pointer stands in the photo, as a share of its size. Right of the hair, above the shoulder.
    private static readonly Vector2 Spot = new(.357f, .107f);
    private const float SpotSize = .3f, BoxW = 740f, BoxH = 350f;
    // The restart button has always been at 742, -324.
    private static readonly Vector2 BoxAt = new(546f, -226f);

    private Cast _cast;
    private Tuning _t;
    private EndFinale _finale;
    private const float SeatAt = 90f, SeatSize = 190f;
    private RectTransform _box, _note, _guest, _sitter, _fingers, _hand, _dark;
    private Button _restart;
    private TMP_Text _line;
    private Spring _guestX, _sit, _handX, _handY;
    private float _now, _peek, _hide, _visit, _darkUntil, _quitAt = -1f;
    private bool _shown;
    // What still has to appear on the last desktop, and when she next does something.
    private int _waits;
    private float _fidget, _leanUntil, _swapAt = -1f, _seat;
    private Spring _lean;

    internal static void Attach(Cast cast, Tuning tuning, bool atOnce)
    {
        var layer = UiKit.Box(cast.View, "End", 0, 0, 0, 0, Color.clear);
        layer.gameObject.AddComponent<EndDesktop>().Build(cast, tuning, atOnce);
    }

    private static string Say(string key) => Localization.Has(key) ? Localization.Get(key) : "";

    private void Build(Cast cast, Tuning tuning, bool atOnce)
    {
        _cast = cast;
        _t = tuning;
        float size = cast.PrintSize;
        _guest = UiKit.Picture(cast.Inside, "You", Spot.x * size, Spot.y * size, SpotSize * size, SpotSize * size, VirusArt.Get("cursor_plain")).rectTransform;
        Note();
        Box();
        _hand = UiKit.Picture(transform, "Hand", 0, 0, 100, 100, DesktopHand.Art("arrow")).rectTransform;
        _hand.gameObject.SetActive(false);
        if (atOnce) { Reveal(false); return; }
        _guest.gameObject.SetActive(false);
        if (_note) _note.gameObject.SetActive(false);
        _box.gameObject.SetActive(false);
        _sitter.gameObject.SetActive(false);
        _finale = EndFinale.Begin(cast, tuning, () => Reveal(true));
    }

    private void Note()
    {
        if (!Localization.Has("sirac.2")) return;
        // One line of the friend, in the same small window her messages came in.
        _note = UiKit.Box(transform, "Friend", 620, 250, 560, 176, Color.white);
        var back = _note.GetComponent<Image>();
        back.sprite = UiKit.Sliced("msn notification", new Vector4(150, 60, 130, 130), .5f);
        back.type = Image.Type.Sliced;
        UiKit.Picture(_note, "Face", -198, 8, 104, 104, _cast.Avatar);
        UiKit.Title(_note, _cast.Font, Localization.Get("recovery.contact"), 22, 46, 300, 34, 26, new Color32(15, 76, 191, 255), TextAlignmentOptions.Left);
        UiKit.Fit(UiKit.Label(_note, _cast.Font, Localization.Get("sirac.2"), 58, -8, 372, 76, 30, UiKit.Ink, TextAlignmentOptions.TopLeft), 21f);
        Springy.Add(_note, 0f);
    }

    private void Box()
    {
        var font = _cast.Font;
        // She holds on to the upper edge, from behind.
        // To the right of the title, so no finger lies on it.
        (_sitter, _fingers) = UiKit.Holder(transform, transform, SeatSize);
        _sitter.anchoredPosition = new Vector2(BoxAt.x + SeatAt, 0f);
        _box = UiKit.Box(transform, "Turn off", BoxAt.x, BoxAt.y, BoxW, BoxH, Color.clear);
        // Nothing behind it can be clicked through it.
        _box.GetComponent<Image>().raycastTarget = true;
        UiKit.Window(_box, "Window", 0, 0, BoxW, BoxH, "literally bos frame", .4f, UiKit.Paper);
        UiKit.Fit(UiKit.Title(_box, font, Say("end.off.title"), 0, BoxH / 2 - 25, BoxW - 50, 34, 26, Color.white, TextAlignmentOptions.Left), 18f);
        _line = UiKit.Fit(UiKit.Label(_box, font, Say("end.site"), 0, 98, BoxW - 60, 44, 28, UiKit.Ink, TextAlignmentOptions.Center), 20f);
        _line.gameObject.AddComponent<WebLink>();
        UiKit.Picture(_box, "Wait art", -251, 14, 122, 122, VirusArt.Get("pop_frozen"));
        UiKit.Picture(_box, "Off art", -55, 14, 122, 122, VirusArt.Get("pop_off"));
        UiKit.Picture(_box, "Again art", 196, 14, 122, 122, VirusArt.Get("pop_next"));
        UiKit.XpButton(_box, font, "Stand by", -251, -98, 180, 64, Say("end.off.wait")).onClick.AddListener(StandBy);
        UiKit.XpButton(_box, font, "Off", -55, -98, 180, 64, Localization.Get("desktop.quit")).onClick.AddListener(TurnOff);
        _restart = UiKit.PlateButton(_box, font, "Restart", 196, -98, 290, 78, Localization.Get("recovery.restart"));
        // Air on both sides of the word.
        var again = _restart.GetComponentInChildren<TMP_Text>();
        again.fontSizeMax = 30f;
        again.fontSizeMin = 24f;
        _restart.onClick.AddListener(RunProgress.NewRun);
        _fingers.SetAsLastSibling();
        Springy.Add(_box, 0f);
    }

    private void Reveal(bool knock)
    {
        _finale = null;
        _shown = true;
        _now = 0f;
        _peek = _t.PeekEvery;
        _visit = knock ? 5.9f : 3f;
        _fidget = knock ? 6.5f : 4f;
        if (_cast.Shadow) _cast.Shadow.gameObject.SetActive(false);
        _guest.gameObject.SetActive(true);
        _box.gameObject.SetActive(!knock);
        _sitter.gameObject.SetActive(!knock);
        if (_note) _note.gameObject.SetActive(!knock);
        _waits = knock ? 3 : 0;
        _guestX.Value = knock && Juice.Motion > 0f ? .2f * _cast.PrintSize : 0f;
        _sit.Value = Juice.Motion > 0f ? -1f : 0f;
        Sit();
        if (!knock) _restart.Select();
    }

    // First only the photo and the pointer in it. Then his message, then the box, and she climbs on it.
    private void Appear()
    {
        if (_waits == 3 && _now >= 1.2f)
        {
            _waits = 2;
            if (!_note) return;
            _note.gameObject.SetActive(true);
            _note.GetComponent<Springy>().Knock(2f);
            Sfx.Play(Sound.Message, .4f);
        }
        else if (_waits == 2 && _now >= 2.4f)
        {
            _waits = 1;
            _box.gameObject.SetActive(true);
            _box.GetComponent<Springy>().Knock(1.4f);
            _restart.Select();
            Sfx.Play(Sound.Pop, .4f, .9f);
        }
        else if (_waits == 1 && _now >= 2.9f)
        {
            _waits = 0;
            _sit = new Spring { Value = Juice.Motion > 0f ? -1f : 0f };
            Sit();
            _sitter.gameObject.SetActive(true);
        }
    }

    // Now and then she looks after the pointer, or goes down and comes up somewhere else.
    private void Fidget(Vector2 mouse, float dt)
    {
        if (_now >= _fidget)
        {
            _fidget = _now + UnityEngine.Random.Range(4f, 7f);
            if (UnityEngine.Random.value < .5f) _leanUntil = _now + 1.1f;
            else { _hide = _now + .78f; _swapAt = _now + .45f; }
        }
        if (_swapAt >= 0f && _now >= _swapAt) { _swapAt = -1f; _seat = _seat > 0f ? -30f : 30f; }
        float side = Mathf.Sign(mouse.x - _sitter.anchoredPosition.x);
        float lean = _lean.Step(_now < _leanUntil ? side * 10f : 0f, 3f, .5f, dt);
        _sitter.anchoredPosition = new Vector2(BoxAt.x + SeatAt + _seat + lean, _sitter.anchoredPosition.y);
    }

    // ------------------------------------------------ the three buttons

    // The light goes out, but not in there.
    private void StandBy()
    {
        if (_dark) return;
        _dark = UiKit.Box(_cast.Root, "Stand by", 0, 0, 0, 0, UiKit.Ink);
        _dark.anchorMin = Vector2.zero;
        _dark.anchorMax = Vector2.one;
        _dark.GetComponent<Image>().raycastTarget = true;
        float low = -_cast.Root.rect.height * .5f;
        UiKit.Picture(_dark, "Hansette", 0, low + (Juice.Motion > 0f ? -300f : 215f), 520, 520, VirusArt.Get("hans_hold"));
        UiKit.Title(_dark, _cast.Font, Say("end.off.peek"), 0, 190, 1300, 120, 52, Color.white, TextAlignmentOptions.Center);
        _sit = default;
        _darkUntil = _now + 4.5f;
        Sfx.Play(Sound.Door, .4f, .7f);
    }

    private void Dark(float dt)
    {
        if (_dark.childCount > 0 && Juice.Motion > 0f)
        {
            var her = (RectTransform)_dark.GetChild(0);
            her.anchoredPosition = new Vector2(0f, -_cast.Root.rect.height * .5f + Mathf.LerpUnclamped(-300f, 215f, _sit.Step(1f, 2.2f, .5f, dt)));
        }
        if (_now < _darkUntil && !(_now > _darkUntil - 4f && Input.GetMouseButtonDown(0))) return;
        Destroy(_dark.gameObject);
        _dark = null;
        _sit = new Spring { Value = -1f };
        _restart.Select();
        Sfx.Play(Sound.Pop, .4f, 1.1f);
    }

    // A browser tab cannot be closed by the game.
    private void TurnOff()
    {
        _box.GetComponent<Springy>().Knock(1.2f, 60f);
        Sfx.Play(Sound.Tick, .5f, .7f);
#if UNITY_WEBGL || UNITY_EDITOR
        _line.text = Say("end.off.web");
#else
        _line.text = Say("end.off.bye");
        if (_quitAt < 0f) _quitAt = _now + 1.4f;
#endif
    }

    // ------------------------------------------------ every frame

    private Vector2 Mouse()
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, Input.mousePosition, null, out var at);
        return at;
    }

    private void Sit()
    {
        float edge = BoxAt.y + BoxH * .5f;
        _sitter.anchoredPosition = new Vector2(_sitter.anchoredPosition.x, edge + SeatSize * (UiKit.HoldEdge + _sit.Value));
        // The fingers come first and let go last. They never leave the edge.
        bool on = _sitter.gameObject.activeSelf && _sit.Value > -.72f;
        if (_fingers.gameObject.activeSelf != on) _fingers.gameObject.SetActive(on);
        _fingers.anchoredPosition = new Vector2(_sitter.anchoredPosition.x, edge + SeatSize * (UiKit.HoldEdge + Mathf.Max(0f, _sit.Value)) - 26f * Mathf.Clamp01((-.5f - _sit.Value) / .22f));
    }

    private void Update()
    {
        if (!_shown || Portal.Open) return;
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
        _now += dt;
        if (_quitAt >= 0f && _now >= _quitAt) { _quitAt = -1f; Application.Quit(); }
        if (_dark) { Dark(dt); return; }
        if (_waits > 0) Appear();
        if (Juice.Motion <= 0f) return;
        var mouse = Mouse();
        // It hides behind the frame now and then, and whenever the player comes near.
        if (_now >= _peek + .9f) _peek = _now + _t.PeekEvery;
        bool near = ((Vector2)transform.InverseTransformPoint(_guest.position) - mouse).sqrMagnitude < 70f * 70f;
        float size = _cast.PrintSize;
        _guest.anchoredPosition = new Vector2(Spot.x * size + Mathf.Max(0f, _guestX.Step(near || _now >= _peek ? .2f * size : 0f, 2.6f, .6f, dt)),
            Spot.y * size + Mathf.Sin(_now * 1.7f) * 3f);
        // She ducks when the pointer comes.
        if ((_sitter.anchoredPosition - mouse).sqrMagnitude < 150f * 150f) _hide = _now + 1.2f;
        if (_waits == 0) { Fidget(mouse, dt); _sit.Step(_now < _hide ? -1f : 0f, _now < _hide ? 4f : 2.4f, .5f, dt); }
        Sit();
        Visit(mouse, dt);
    }

    // The green pointer comes, thinks about "turn off", and goes. Never while the player is there.
    private void Visit(Vector2 mouse, float dt)
    {
        const float stay = 3.2f;
        float age = _now - _visit, side = _cast.Root.rect.width * .5f + 120f;
        if (age < 0f) return;
        if (!_hand.gameObject.activeSelf)
        {
            _hand.gameObject.SetActive(true);
            _handX = new Spring { Value = side };
            _handY = new Spring { Value = -20f };
        }
        var goal = BoxAt + new Vector2(-30f, -132f);
        if (age > 1.2f && age < stay) goal += new Vector2(Mathf.Sin(age * 5f) * 26f, Mathf.Cos(age * 3.4f) * 10f);
        if (age < stay && (new Vector2(_handX.Value, _handY.Value) - mouse).sqrMagnitude < 220f * 220f) _visit = _now - stay;
        if (age >= stay) goal = new Vector2(side + 60f, 60f);
        _hand.anchoredPosition = new Vector2(_handX.Step(goal.x, .9f, .8f, dt), _handY.Step(goal.y, .9f, .7f, dt));
        if (age < stay || _handX.Value < side) return;
        _hand.gameObject.SetActive(false);
        _visit = _now + _t.VisitEvery;
    }

    // Also when the language changes in the middle of it: the new desktop starts at the end.
    private void OnDisable()
    {
        if (_finale) _finale.Stop();
        _finale = null;
        if (_dark) Destroy(_dark.gameObject);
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

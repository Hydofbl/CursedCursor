using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Windows that behave like a virus. They open on top of whatever the player looks at, every closed one brings
// more, and they never repeat by themselves. The way out is the verb of the game: a fast stroke cuts them for good.
public sealed class PopupStorm : MonoBehaviour
{
    // Balance values, all of them guesses until somebody plays.
    [Serializable]
    public class Tuning
    {
        [Tooltip("Seconds until the first window, normally and after a loss")] public float First = 2.5f, FirstAfterLoss = 4f;
        [Tooltip("Seconds without any answer until one more opens")] public float Patience = 9f;
        [Tooltip("How many open by themselves while nobody touches them")] public int Lonely = 3;
        [Tooltip("New windows for the first, second, third... closed one")] public int[] Answer = { 1, 2, 2, 3 };
        [Tooltip("Windows she owns per level, and after a loss. When they run out she gives up.")] public int[] Stock = { 14, 18, 22, 26 };
        public int StockAfterLoss = 7;
        [Tooltip("Most windows at once per level, and after a loss")] public int[] Most = { 7, 9, 10, 12 };
        public int MostAfterLoss = 4;
        [Tooltip("After this many closed ones a single word takes over every name on the desktop")] public int Spread = 8;
        [Tooltip("From this many closed ones on, some X buttons step aside once")] public int Dodge = 5;
        [Tooltip("Speed of a cut in pixels per second")] public float CutSpeed = 2200f;
        [Tooltip("A new window ignores clicks for this long")] public float Deaf = .25f;
    }

    private sealed class Popup
    {
        public RectTransform Body, Close;
        public CanvasGroup Fade;
        public Vector2 Size, From, Home, Speed;
        public RectTransform Icon;
        public TMP_Text Text;
        public readonly List<Image> Buttons = new();
        public Spring Hop;
        public float Bumped;
        public int Beat;
        public bool Changed;
        public float Mute;
        public Spring In, Turn;
        public float Age, Wait, Shown;
        public bool Leaving, Coward, Dodged, Eaten;
        public RectTransform Coin;
        // What it is, whose turn it is in a conversation, and how often its button has to be hit.
        public string Key;
        public int Chain, Step, Hits, Need;
        // The same window standing behind it: pictures only, the front one is real.
        public readonly List<(RectTransform Body, float At)> Copies = new();
    }

    private sealed class Half { public RectTransform Body; public Vector2 Speed; public float Age, Spin; }

    // One advert: picture, second drawing, and its texts in pixels of the picture (x, y from the top left, w, h, size).
    internal sealed class Advert
    {
        public string Art, Other;
        public float W, H;
        public (string Key, Rect At, float Size, bool White)[] Texts;
    }

    internal static readonly Advert[] Adverts =
    {
        new() { Art = "ad4_once_sonra", W = 840, H = 520, Texts = new[] { ("ad.4.a", new Rect(24, 20, 390, 110), 42f, false), ("ad.4.b", new Rect(76, 434, 260, 50), 38f, false), ("ad.4.c", new Rect(506, 434, 260, 50), 38f, false) } },
        new() { Art = "ad8_engelleyici_a", Other = "ad8_engelleyici_b", W = 1280, H = 240, Texts = new[] { ("ad.8.a", new Rect(500, 24, 750, 192), 52f, false) } },
        new() { Art = "ad1_kart", W = 840, H = 520, Texts = new[] { ("ad.1.a", new Rect(36, 22, 768, 126), 50f, true) } },
        new() { Art = "ad7_destek_a", Other = "ad7_destek_b", W = 600, H = 600, Texts = new[] { ("ad.7.a", new Rect(24, 14, 300, 122), 38f, false), ("ad.7.b", new Rect(30, 484, 540, 104), 42f, false) } },
        new() { Art = "ad5_coin_banner", W = 1280, H = 240, Texts = new[] { ("ad.5.a", new Rect(24, 24, 524, 192), 50f, false) } },
        new() { Art = "ad2_satilik_x_a", Other = "ad2_satilik_x_b", W = 600, H = 600, Texts = new[] { ("ad.2.a", new Rect(30, 22, 540, 128), 46f, false), ("ad.2.b", new Rect(455, 278, 96, 64), 52f, false) } },
        new() { Art = "ad6_bekleme_a", Other = "ad6_bekleme_b", W = 840, H = 520, Texts = new[] { ("ad.6.a", new Rect(26, 20, 520, 140), 48f, true), ("ad.6.b", new Rect(56, 396, 208, 104), 36f, false), ("ad.6.c", new Rect(316, 336, 208, 164), 36f, false), ("ad.6.d", new Rect(576, 276, 208, 224), 36f, false) } },
        new() { Art = "ad3_klasor_a", Other = "ad3_klasor_b", W = 840, H = 520, Texts = new[] { ("ad.3.a", new Rect(30, 16, 780, 84), 48f, false), ("ad.3.b", new Rect(512, 190, 280, 142), 36f, false) } }
    };
    private static readonly Dictionary<string, int> LastLine = new(StringComparer.Ordinal);
    private readonly List<Popup> _open = new();
    private readonly List<Half> _halves = new();
    private readonly List<(float At, Vector2 Where, string Key)> _due = new();
    private readonly Vector3[] _corners = new Vector3[4];
    private TMP_FontAsset _font;
    private Action<string> _say;
    private Func<RectTransform> _keepClear;
    private Func<bool> _wait;
    private Tuning _t;
    private RectTransform _rect;
    private Vector2 _last;
    private int _closed, _cut, _level, _next, _lonely, _serial, _stock, _most;
    // Own clock: stands still while the player is inside the photo.
    private float _now, _lineAt, _lastTouch;
    private bool _beaten;

    internal bool Beaten => _beaten;
    internal int Count => _open.Count;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() { LastLine.Clear(); _advert = _talk = 0; }

    internal void Build(TMP_FontAsset font, int level, bool afterLoss, Action<string> say, Func<RectTransform> keepClear, Func<bool> wait)
    {
        _font = font;
        _say = say;
        _keepClear = keepClear;
        _wait = wait;
        _level = Mathf.Clamp(level, 1, 4);
        _t = VirusTuning.I.Popups;
        _rect = (RectTransform)transform;
        _stock = afterLoss ? _t.StockAfterLoss : _t.Stock[_level - 1];
        _most = afterLoss || Juice.Motion <= 0f ? _t.MostAfterLoss : _t.Most[_level - 1];
        _next = UnityEngine.Random.Range(0, Kinds.Length);
        _last = Mouse();
        _lastTouch = _now;
        _due.Add((_now + (afterLoss ? _t.FirstAfterLoss : _t.First), Vector2.positiveInfinity, null));
    }

    private Vector2 Mouse()
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_rect, Input.mousePosition, null, out var at);
        return at;
    }

    // ------------------------------------------------ opening

    // How each single window behaves. Hits: its button wants to be pressed that often. Grey: only the X works.
    private enum Kind { Plain, Grey, Hits, Flip, Long }
    private static readonly (Kind Kind, int Need)[] Kinds =
    {
        (Kind.Plain, 0), (Kind.Hits, 5), (Kind.Grey, 0), (Kind.Plain, 0), (Kind.Flip, 0), (Kind.Long, 0), (Kind.Hits, 4),
        (Kind.Plain, 0), (Kind.Grey, 0), (Kind.Plain, 0), (Kind.Flip, 0), (Kind.Hits, 10), (Kind.Plain, 0), (Kind.Plain, 0)
    };
    private static readonly int[] KindText = { 2, 7, 5, 12, 10, 14, 8, 1, 6, 4, 11, 9, 13, 3 };
    private const int Steps = 4, Chains = 4;
    private static int _talk;

    // She opens with a question, then mixes. Never two adverts at once and never two conversations.
    private string Pick()
    {
        _serial++;
        bool talking = _open.Exists(p => p.Chain > 0) || _due.Exists(d => d.Key != null && d.Key[0] != 'w');
        if (_serial % 6 == 1 && !talking) return "chain." + (1 + _talk++ % Chains) + ".1";
        if (_serial % 3 == 0 && !_open.Exists(p => p.Key == "ad")) return "ad";
        return "win." + KindText[_next++ % Kinds.Length];
    }

    // One beside the pointer, the next one anywhere, and always the emptiest of a few places.
    private Vector2 Place(Vector2 near)
    {
        Vector2 room = _rect.rect.size * .5f - new Vector2(200f, 150f), best = near;
        float least = float.MaxValue;
        bool anywhere = _serial % 2 == 0;
        for (int i = 0; i < 8; i++)
        {
            Vector2 at = anywhere ? Vector2.Scale(room, new Vector2(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f))) : Vector2.Lerp(near, Vector2.zero, .25f) + UnityEngine.Random.insideUnitCircle * (260f + i * 60f);
            at = new Vector2(Mathf.Clamp(at.x, -room.x, room.x), Mathf.Clamp(at.y, -room.y, room.y));
            float cover = 0f;
            foreach (var popup in _open)
            {
                Vector2 d = popup.Home - at;
                cover += Mathf.Max(0f, 384f - Mathf.Abs(d.x)) * Mathf.Max(0f, 230f - Mathf.Abs(d.y));
            }
            var shop = Avoid?.Invoke();
            if (shop)
            {
                // Prices stay readable as long as there is room somewhere else.
                Vector2 d = (Vector2)_rect.InverseTransformPoint(shop.TransformPoint(shop.rect.center)) - at;
                cover += .5f * Mathf.Max(0f, shop.rect.width * .5f + 192f - Mathf.Abs(d.x)) * Mathf.Max(0f, shop.rect.height * .5f + 103f - Mathf.Abs(d.y));
            }
            if (cover >= least) continue;
            least = cover;
            best = at;
        }
        return best;
    }

    private Popup Open(Vector2 at, string key)
    {
        if (_open.Count >= _most || _stock <= 0) return null;
        key ??= Pick();
        _stock--;
        var popup = new Popup { Key = key, Coward = key[0] != 'c' && _closed >= _t.Dodge && UnityEngine.Random.value < .3f };
        bool pile = key.EndsWith("pile", StringComparison.Ordinal);
        if (key == "ad") MakeAdvert(popup); else MakeError(popup, pile);
        if (float.IsInfinity(at.x)) at = Place(Mouse());
        Vector2 half = popup.Size * .5f, room = _rect.rect.size * .5f, step = new(at.x > 0f ? -32f : 32f, -30f), tail = Vector2.zero;
        int copies = pile ? Juice.Motion > 0f ? 9 : 3 : 0;
        // The whole stack is placed as one thing, or its line would break at the edge.
        tail = step * copies;
        half += new Vector2(Mathf.Abs(tail.x), Mathf.Abs(tail.y)) * .5f;
        at -= tail * .5f;
        at = new Vector2(Mathf.Clamp(at.x, half.x - room.x + 8f, room.x - half.x - 8f), Mathf.Clamp(at.y, half.y - room.y + 66f, room.y - half.y - 8f));
        popup.Home = Clear(at, half) + tail * .5f;
        popup.From = popup.Home + new Vector2(0f, -26f);
        popup.In.Value = Juice.Motion > 0f ? 0f : 1f;
        popup.Body.anchoredPosition = popup.Home;
        popup.Body.localScale = Vector3.one * .01f;
        if (copies > 0) Stack(popup, copies, step);
        _open.Add(popup);
        if (popup.Wait <= 0f) Sfx.Play(Sound.Pop, .35f, 1.1f + .08f * (_serial % 5), 0f, true);
        return popup;
    }

    internal DesktopHand Hand;
    internal Func<RectTransform> Avoid;

    // The windows play their own jokes. Two at a time, or it is only noise.
    private void Live(Popup popup, float now, ref int acting)
    {
        if (popup.Copies.Count > 0 || popup.Key == "ad") return;
        // Left alone for long: the window has something else to say.
        if (!popup.Changed && popup.Chain == 0 && popup.Age > 8f && now > _changeAt)
        {
            popup.Changed = true;
            _changeAt = now + 3f;
            string line = Line(UnityEngine.Random.value < .5f ? "idle" : "wait");
            if (line == null) return;
            popup.Text.textWrappingMode = TextWrappingModes.Normal;
            popup.Text.text = Localization.Get(line);
            popup.Turn.Speed = 90f;
            popup.Mute = now + .238f;
            Sfx.Play(Sound.Tick, .3f, .8f, 0f, true);
        }
        if (popup.Mute > 0f)
        {
            // The buttons belonged to the old question. One is left and it has nothing to say either.
            if (now < popup.Mute) return;
            popup.Mute = 0f;
            for (int i = 0; i < popup.Buttons.Count; i++)
            {
                var button = popup.Buttons[i];
                if (i > 0) { button.gameObject.SetActive(false); continue; }
                button.rectTransform.anchoredPosition = new Vector2(0f, button.rectTransform.anchoredPosition.y);
                button.transform.localScale = Vector3.one;
                foreach (var label in button.GetComponentsInChildren<TMP_Text>()) label.text = "...";
            }
            Sfx.Play(Sound.Tick, .3f, .6f, 0f, true);
        }
        if (popup.Changed || popup.Key is not ("win.8" or "win.11" or "win.1" or "win.12") || ++acting > 2) return;
        int beat = (int)(now / .119f);
        if (beat == popup.Beat) return;
        popup.Beat = beat;
        switch (popup.Key)
        {
            case "win.8":
                // Knock, knock.
                int knock = beat % 20;
                popup.Home += Vector2.right * (knock is 0 or 2 ? 8f : knock is 1 or 3 ? -8f : 0f);
                if (knock is 0 or 2) Sfx.Play(Sound.Thud, .16f, 1.5f, 0f, true);
                break;
            case "win.11":
                popup.Icon.localRotation = Quaternion.Euler(0f, 0f, -90f * Mathf.Min(4, beat % 12));
                break;
            default:
                // She counts out who it is going to be.
                for (int i = 0; i < popup.Buttons.Count; i++)
                    popup.Buttons[i].transform.localScale = Vector3.one * (beat / 2 % popup.Buttons.Count == i ? .9f : 1f);
                break;
        }
    }

    private float _changeAt;

    // Something drives past below. True when a window was hit.
    internal bool Bump(float x, float top)
    {
        bool any = false;
        Vector2 mouse = Mouse();
        foreach (var popup in _open)
        {
            Vector2 half = popup.Size * .5f, d = mouse - popup.Home;
            if (_now < popup.Bumped || popup.Home.y - half.y > top || Mathf.Abs(x - popup.Home.x) > half.x) continue;
            popup.Bumped = _now + 6f;
            // Never below the pointer: somebody may be about to click there.
            if (Mathf.Abs(d.x) < half.x + 10f && Mathf.Abs(d.y) < half.y + 10f) continue;
            popup.Hop.Speed = 820f;
            popup.Turn.Speed = x < popup.Home.x ? -90f : 90f;
            any = true;
        }
        if (any) Sfx.Play(Sound.Thud, .3f, 1.2f, 0f, true);
        return any;
    }

    // The computer hangs and prints the same window again and again: stumbles, pours, holds its breath, and the last one is real.
    private void Stack(Popup popup, int copies, Vector2 step)
    {
        // Her fist stamps them, if it is free. It needs a moment to get there.
        Vector2 first = popup.Home - step * copies;
        float at = Juice.Motion > 0f && Hand && Hand.Stamp(_rect.TransformPoint(first + new Vector2(popup.Size.x * .5f - 60f, popup.Size.y * .5f)), _rect.TransformVector(step), copies) ? DesktopHand.Way : 0f;
        for (int i = 0; i < copies; i++)
        {
            var copy = UiKit.Box(transform, "Copy", 0, 0, popup.Size.x, popup.Size.y, Color.clear);
            copy.anchoredPosition = popup.Home - step * (copies - i);
            Face(copy, popup.Size.x, popup.Size.y, Title(popup.Key));
            // Never an empty window: that looks like something that failed to load.
            UiKit.Picture(copy, "Icon", -popup.Size.x / 2 + 52, 8, 58, 58, VirusArt.Get("uyari icon"));
            UiKit.Label(copy, _font, "<b>" + Localization.Get(popup.Key) + "</b>", 36, 8, popup.Size.x - 122, 78, 40, UiKit.Ink, TextAlignmentOptions.Left);
            copy.gameObject.SetActive(Juice.Motion <= 0f);
            popup.Copies.Add((copy, at));
            at += i < 2 ? .119f : .06f;
        }
        popup.Body.SetAsLastSibling();
        popup.Wait = Juice.Motion > 0f ? at + .18f : 0f;
        popup.Body.gameObject.SetActive(popup.Wait <= 0f);
    }

    // The button that starts the game is the one thing she never covers: she wants you to come.
    private Vector2 Clear(Vector2 at, Vector2 half)
    {
        var keep = _keepClear?.Invoke();
        if (!keep || !keep.gameObject.activeInHierarchy) return at;
        keep.GetWorldCorners(_corners);
        Vector2 low = _rect.InverseTransformPoint(_corners[0]), high = _rect.InverseTransformPoint(_corners[2]);
        low -= half + Vector2.one * 14f;
        high += half + Vector2.one * 14f;
        if (at.x <= low.x || at.x >= high.x || at.y <= low.y || at.y >= high.y) return at;
        // Shortest way out that stays on the desktop.
        Vector2 room = _rect.rect.size * .5f - half;
        var best = at;
        float cost = float.MaxValue;
        void Try(Vector2 p)
        {
            float d = (p - at).sqrMagnitude;
            if (d >= cost || Mathf.Abs(p.x) > room.x || p.y > room.y || p.y < 58f - room.y) return;
            cost = d;
            best = p;
        }
        Try(new Vector2(low.x, at.y));
        Try(new Vector2(high.x, at.y));
        Try(new Vector2(at.x, low.y));
        Try(new Vector2(at.x, high.y));
        return best;
    }

    private RectTransform Shell(Popup popup, float w, float h)
    {
        popup.Size = new Vector2(w, h);
        popup.Body = UiKit.Box(transform, "Popup", 0, 0, w, h, Color.clear);
        // The whole window takes clicks: it really lies on top of what is behind it.
        popup.Body.GetComponent<Image>().raycastTarget = true;
        popup.Fade = popup.Body.gameObject.AddComponent<CanvasGroup>();
        popup.Body.gameObject.AddComponent<PopupGrip>().Moved = (delta, down) =>
        {
            _lastTouch = _now;
            if (down) popup.Body.SetAsLastSibling();
            popup.Home += delta;
            foreach (var copy in popup.Copies) copy.Body.anchoredPosition += delta;
        };
        return popup.Body;
    }

    private void Cross(Popup popup, float x, float y, float size)
    {
        var picture = UiKit.Picture(popup.Body, "Close", x, y, size, size, VirusArt.Get("X BUT"));
        picture.raycastTarget = true;
        // A bit larger than it looks.
        picture.raycastPadding = Vector4.one * -7f;
        popup.Close = picture.rectTransform;
        Click(picture, () => Close(popup, false));
        Springy.Add(picture, .12f);
    }

    private static void Click(Image face, Action act)
    {
        face.raycastTarget = true;
        var button = face.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(() => act());
    }

    private static string Title(string key) => Localization.Get(key.EndsWith("pile", StringComparison.Ordinal) ? key : key + ".title");

    private void Face(RectTransform body, float w, float h, string title)
    {
        string frame = _level == 1 ? "literally bos frame" : _level == 2 ? "ds_literally bos frame" : _level == 3 ? "ds_mini frame" : "menu_frame";
        UiKit.Window(body, "Window", 0, 0, w, h, frame, .4f, UiKit.Paper);
        var bar = UiKit.Label(body, _font, "<b>" + title + "</b>", -22, h / 2 - 25, w - 84, 34, 24, _level == 2 ? UiKit.Dark : Color.white, TextAlignmentOptions.Left);
        bar.textWrappingMode = TextWrappingModes.NoWrap;
    }

    private void MakeError(Popup popup, bool pile)
    {
        string key = popup.Key, buttons = key;
        var parts = key.Split('.');
        var (kind, need) = (Kind.Plain, 0);
        if (parts[0] == "chain")
        {
            popup.Chain = parts[1][0] - '0';
            popup.Step = pile ? Steps + 1 : parts[2][0] - '0';
            // The stack answers with the last thing the player said.
            if (pile) buttons = "chain." + popup.Chain + "." + Steps;
        }
        else (kind, need) = Kinds[Array.IndexOf(KindText, int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture))];
        popup.Need = need;
        int count = 1;
        while (count < 3 && Localization.Has(buttons + ".b" + (count + 1))) count++;
        float w = count == 3 ? 470f : 384f, h = 206f;
        var body = Shell(popup, w, h);
        Face(body, w, h, Title(key));
        popup.Icon = UiKit.Picture(body, "Icon", -w / 2 + 52, 8, 58, 58, VirusArt.Get("uyari icon")).rectTransform;
        var text = popup.Text = UiKit.Label(body, _font, pile ? "<b>" + Localization.Get(key) + "</b>" : Localization.Get(key + ".text"), 36, 8, w - 122, 78, pile ? 40 : 26, UiKit.Ink, TextAlignmentOptions.Left);
        // This one does not fit, and that is all it has to say.
        if (kind == Kind.Long) text.textWrappingMode = TextWrappingModes.NoWrap;
        Cross(popup, w / 2 - 28, h / 2 - 25, 36);
        float wide = count == 1 ? 188f : count == 2 ? 170f : 138f;
        for (int i = 0; i < count; i++)
        {
            string caption = Localization.Get(buttons + ".b" + (i + 1));
            var button = UiKit.XpButton(body, _font, "B" + i, (i - (count - 1) * .5f) * (wide + 8f), -h / 2 + 38, wide, 46, caption, 22);
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var label = button.GetComponentInChildren<TMP_Text>();
            popup.Buttons.Add(button.GetComponent<Image>());
            if (kind == Kind.Grey) { button.interactable = false; label.color = new Color32(120, 118, 105, 255); }
            if (kind == Kind.Flip && i == 0) button.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
            button.onClick.AddListener(() => Press(popup, label, caption));
        }
    }

    private void Press(Popup popup, TMP_Text label, string caption)
    {
        if (popup.Leaving || popup.Age < _t.Deaf) return;
        if (++popup.Hits >= popup.Need) { Close(popup, true); return; }
        // It counts, it shakes, it does not leave.
        _lastTouch = _now;
        label.text = int.TryParse(caption, out _) ? (popup.Hits + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)
            : caption + " " + popup.Hits.ToString(System.Globalization.CultureInfo.InvariantCulture);
        popup.Turn.Speed = (popup.Hits % 2 == 0 ? 160f : -160f) * Juice.Motion;
        Sfx.Play(Sound.Thud, .4f, 1f + popup.Hits * .08f);
    }

    private static int _advert;

    private void MakeAdvert(Popup popup)
    {
        var ad = Adverts[_advert++ % Adverts.Length];
        // Drawn at half of its pixels.
        const float s = .5f;
        float aw = ad.W * s, ah = ad.H * s, w = aw + 12f, h = ah + 54f;
        var body = Shell(popup, w, h);
        UiKit.Window(body, "Window", 0, 0, w, h, "literally bos frame", .4f, Color.white);
        UiKit.Label(body, _font, "<b>" + Localization.Get("ad.title") + "</b>", -22, h / 2 - 25, w - 84, 34, 22, Color.white, TextAlignmentOptions.Left);
        var picture = UiKit.Picture(body, "Advert", 0, -21, aw, ah, VirusArt.Get(ad.Art));
        if (ad.Other != null) picture.gameObject.AddComponent<TwoFrames>().Other = VirusArt.Get(ad.Other);
        Vector2 In(float x, float y) => new(x * s - aw / 2, ah / 2 - y * s);
        foreach (var text in ad.Texts)
        {
            var at = In(text.At.center.x, text.At.center.y);
            var label = UiKit.Label(picture.transform, _font, "<b>" + Localization.Get(text.Key) + "</b>", at.x, at.y, text.At.width * s, text.At.height * s, text.Size * s, text.White ? Color.white : UiKit.Dark, TextAlignmentOptions.Center);
            label.enableAutoSizing = true;
            label.fontSizeMax = text.Size * s;
            label.fontSizeMin = 14f;
        }
        if (ad.Art == "ad1_kart")
            // The loyalty card is honest: it counts what this player really closed.
            for (int i = 0; i < Mathf.Min(10, _closed); i++)
            {
                var at = In(StampX[i % 5], i < 5 ? StampY : StampY + StampDown);
                UiKit.Picture(picture.transform, "Stamp", at.x, at.y, 52, 52, VirusArt.Get("ad1_damga")).rectTransform.localRotation = Quaternion.Euler(0f, 0f, i * 37 % 36 - 18);
            }
        if (ad.Art == "ad5_coin_banner")
        {
            var coin = UiKit.Picture(picture.transform, "Coin", 60, 4, 78, 78, VirusArt.Get("ad5_coin_a"));
            coin.gameObject.AddComponent<TwoFrames>().Other = VirusArt.Get("ad5_coin_b");
            popup.Coin = coin.rectTransform;
        }
        Cross(popup, w / 2 - 28, h / 2 - 25, 36);
        // Who clicks an advert gets what an advert gives.
        Click(picture, () => Close(popup, true));
    }

    // ------------------------------------------------ closing

    private void Close(Popup popup, bool believed)
    {
        if (popup.Leaving || popup.Age < _t.Deaf) return;
        popup.Leaving = true;
        popup.Speed = Vector2.zero;
        popup.Age = 0f;
        _open.Remove(popup);
        _leaving.Add(popup);
        popup.Fade.blocksRaycasts = false;
        _closed++;
        _cut = 0;
        _lastTouch = _now;
        Sfx.Play(Sound.Tick, .4f, 1f);
        if (_beaten) return;
        Gone(popup);
        int more = _t.Answer[Mathf.Min(_closed, _t.Answer.Length) - 1] + (believed ? 1 : 0);
        float at = _now + .16f;
        if (popup.Chain > 0 && popup.Step <= Steps)
        {
            // Whatever the answer was, she has heard something else in it.
            Vector2 next = popup.Home + new Vector2(popup.Home.x > 0f ? -32f : 32f, -30f);
            _due.Add((at, next, "chain." + popup.Chain + (popup.Step == Steps ? ".pile" : "." + (popup.Step + 1))));
            more = Mathf.Min(more - 1, 1);
        }
        for (int i = 0; i < more; i++) _due.Add((at + .12f + i * .119f, i == 0 && popup.Chain == 0 ? popup.Home + new Vector2(-32f, -30f) : Vector2.positiveInfinity, null));
        if (_closed == _t.Spread) Spread();
        Nag(_closed % 6 == 0 ? "rage" : "close");
        Finished();
    }

    // Out of windows: everything the player closed falls off the desktop like a won game of solitaire.
    private void Finished()
    {
        if (_beaten || _stock > 0 || _open.Count > 0) return;
        _beaten = true;
        _due.Clear();
        Sfx.Play(Sound.Bought, .7f, 1f, .4f);
        Nag("clear", true);
        if (Juice.Motion <= 0f) return;
        var art = VirusArt.Get("trail_" + _level);
        Vector2 room = _rect.rect.size * .5f;
        for (int i = 0; i < 7; i++)
            _cards.Add(new Card { Art = art, Wait = .4f + i * .22f, At = new Vector2(Mathf.Lerp(-room.x * .5f, room.x * .6f, i / 6f), room.y - 160f), Speed = new Vector2((i % 2 == 0 ? -1f : 1f) * (360f + i * 45f), 60f) });
    }

    private sealed class Card { public Sprite Art; public Vector2 At, Speed, Left; public float Wait; }
    private readonly List<Card> _cards = new();
    private readonly List<(Image Body, float Until)> _prints = new();

    private void Cards(float dt)
    {
        float now = _now;
        for (int i = _prints.Count - 1; i >= 0; i--)
            if (now > _prints[i].Until) { Destroy(_prints[i].Body.gameObject); _prints.RemoveAt(i); }
        for (int i = _cards.Count - 1; i >= 0; i--)
        {
            var card = _cards[i];
            if ((card.Wait -= dt) > 0f) continue;
            card.Speed.y -= 2100f * dt;
            card.At += card.Speed * dt;
            float floor = 140f - _rect.rect.height * .5f;
            if (card.At.y < floor) { card.At.y = floor; card.Speed.y = Mathf.Abs(card.Speed.y) * .78f; }
            if ((card.At - card.Left).sqrMagnitude > 46f * 46f)
            {
                card.Left = card.At;
                _prints.Add((UiKit.Picture(transform, "Card", card.At.x, card.At.y, 238, 123, card.Art), now + 1.3f));
            }
            if (Mathf.Abs(card.At.x) > _rect.rect.width * .5f + 200f) _cards.RemoveAt(i);
        }
    }

    private static readonly float[] StampX = { 128f, 232f, 336f, 440f, 544f };
    private const float StampY = 256f, StampDown = 118f;

    // The copies behind a window go one by one, from the front.
    private void Gone(Popup popup)
    {
        for (int i = popup.Copies.Count - 1, n = 0; i >= 0; i--, n++) _rest.Add((popup.Copies[i].Body, _now + .045f * (n + 1)));
        popup.Copies.Clear();
    }

    private readonly List<(RectTransform Body, float At)> _rest = new();

    // One word on every icon, every button and the clock. It runs outwards from the pointer and back again.
    private sealed class Word { public TMP_Text Label; public string Was; public float On, Off; public bool Set; }
    private readonly List<Word> _words = new();
    private string _word;

    private void Spread()
    {
        if (_words.Count > 0) return;
        _word = Localization.Get("spread." + (1 + (_level - 1) % 3));
        var keep = _keepClear?.Invoke();
        Vector2 mouse = Input.mousePosition;
        foreach (var label in transform.parent.GetComponentsInChildren<TMP_Text>(false))
        {
            int length = label.GetParsedText().Length;
            if (length < 2 || length > 22 || keep && label.transform.IsChildOf(keep)) continue;
            // Prices stay prices.
            if (label.text.IndexOfAny(Digits) >= 0 && !label.text.Contains(':')) continue;
            float d = ((Vector2)label.transform.position - mouse).magnitude / Mathf.Max(1f, Screen.height);
            _words.Add(new Word { Label = label, On = _now + .2f + d * .9f, Off = _now + 6.2f + d * .9f });
        }
    }

    private static readonly char[] Digits = "0123456789".ToCharArray();

    private void Words()
    {
        for (int i = _words.Count - 1; i >= 0; i--)
        {
            var word = _words[i];
            if (!word.Label) { _words.RemoveAt(i); continue; }
            if (!word.Set && _now >= word.On)
            {
                word.Set = true;
                word.Was = word.Label.text;
                word.Label.text = word.Was.StartsWith("<b>", StringComparison.Ordinal) ? "<b>" + _word + "</b>" : _word;
                if (i % 4 == 0) Sfx.Play(Sound.Tick, .15f, 1.4f, 0f, true);
            }
            if (_now < word.Off) continue;
            Return(word);
            _words.RemoveAt(i);
        }
    }

    private void Return(Word word)
    {
        // Something else may have written there in the meantime.
        if (word.Set && word.Label && word.Label.text.Contains(_word)) word.Label.text = word.Was;
    }

    private void OnDisable()
    {
        foreach (var word in _words) Return(word);
        _words.Clear();
    }

    private readonly List<Popup> _leaving = new();

    // Everything goes with the player into the photo.
    internal void Give(List<Transform> things)
    {
        _due.Clear();
        _beaten = true;
        foreach (var popup in _open)
        {
            foreach (var copy in popup.Copies) things.Add(copy.Body);
            things.Add(popup.Body);
        }
        foreach (var rest in _rest) if (rest.Body) things.Add(rest.Body);
        enabled = false;
    }

    // Somebody knocked at the snail. The door answers.
    internal void Knock(Vector2 at)
    {
        if (_beaten || _open.Exists(p => p.Key == "win.8")) return;
        _lastTouch = _now;
        Open(at, "win.8");
    }

    // A window that nobody has answered for a while. Something may move in.
    internal RectTransform Lonely(float age, out Vector2 size)
    {
        foreach (var popup in _open)
            if (popup.Age > age && popup.Key != "ad" && popup.Copies.Count == 0 && !popup.Eaten)
            {
                popup.Eaten = true;
                size = popup.Size;
                return popup.Body;
            }
        size = default;
        return null;
    }

    // A bought upgrade frightens two of them.
    internal void Scare(int count)
    {
        for (int i = 0; i < count && _open.Count > 0; i++) Slice(_open[^1], new Vector2(1f, .3f), _open[^1].Home);
    }

    // ------------------------------------------------ cutting

    private static bool Hits(Popup popup, Vector2 a, Vector2 b)
    {
        // Through the inner part of the window, not only past its edge.
        Vector2 half = popup.Size * .5f - Vector2.one * 26f;
        for (int i = 0; i <= 12; i++)
        {
            Vector2 at = Vector2.Lerp(a, b, i / 12f), p = at - popup.Home;
            if (Mathf.Abs(p.x) < half.x && Mathf.Abs(p.y) < half.y) return true;
            foreach (var copy in popup.Copies)
            {
                p = at - copy.Body.anchoredPosition;
                if (copy.Body.gameObject.activeSelf && Mathf.Abs(p.x) < half.x && Mathf.Abs(p.y) < half.y) return true;
            }
        }
        return false;
    }

    private void Slice(Popup popup, Vector2 way, Vector2 through)
    {
        _open.Remove(popup);
        Gone(popup);
        way = way.normalized;
        float angle = Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg;
        Vector2 across = new(-way.y, way.x);
        if (Juice.Motion > 0f)
            for (int side = -1; side <= 1; side += 2)
            {
                // Each half is the whole window behind a turned mask that ends at the cut.
                const float big = 900f;
                var mask = UiKit.Box(transform, "Half", 0, 0, big, big, Color.white);
                mask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                mask.pivot = new Vector2(.5f, side > 0 ? 0f : 1f);
                mask.anchoredPosition = through;
                mask.localRotation = Quaternion.Euler(0f, 0f, angle);
                var copy = (RectTransform)Instantiate(popup.Body.gameObject, mask).transform;
                foreach (var part in copy.GetComponentsInChildren<MonoBehaviour>(true)) if (part is Springy || part is Button || part is PopupGrip) Destroy(part);
                copy.anchorMin = copy.anchorMax = new Vector2(.5f, side > 0 ? 0f : 1f);
                copy.localRotation = Quaternion.Euler(0f, 0f, -angle);
                copy.localScale = Vector3.one;
                copy.anchoredPosition = Quaternion.Euler(0f, 0f, -angle) * (popup.Home - through);
                copy.GetComponent<CanvasGroup>().blocksRaycasts = false;
                _halves.Add(new Half { Body = mask, Speed = across * (side * 210f) + way * 260f + Vector2.up * 160f, Spin = side * 70f });
            }
        Destroy(popup.Body.gameObject);
        Sfx.Play(Sound.Cut, .8f, 1f + Mathf.Min(_cut, 6) * .06f);
    }

    private void Cut(Vector2 from, Vector2 to)
    {
        Vector2 way = to - from;
        bool any = false;
        for (int i = _open.Count - 1; i >= 0; i--)
        {
            var popup = _open[i];
            if (popup.Age < .15f || !Hits(popup, from, to)) continue;
            Vector2 through = popup.Home + Vector2.ClampMagnitude(Vector2.Perpendicular(way.normalized) * Vector2.Dot(from - popup.Home, Vector2.Perpendicular(way.normalized)), 70f);
            Slice(popup, way, through);
            any = true;
            _cut++;
        }
        if (!any) return;
        _lastTouch = _now;
        // A cut brings nothing back. That is the whole trick.
        if (_cut == 1 || _cut % 5 == 0) Nag("rage");
        Finished();
    }

    // ------------------------------------------------ her voice

    internal void Nag(string group, bool now = false)
    {
        if (!now && _now < _lineAt) return;
        _lineAt = _now + 4f;
        string line = Line(group);
        if (line != null) _say?.Invoke(line);
    }

    // The next line of a group, never the same twice in a row. Counts what the text table has.
    internal static string Line(string group)
    {
        int count = 0;
        while (Localization.Has("nag." + group + "." + (count + 1))) count++;
        if (count == 0) return null;
        LastLine.TryGetValue(group, out int last);
        int pick = last == 0 ? UnityEngine.Random.Range(1, count + 1) : (last - 1 + UnityEngine.Random.Range(1, Mathf.Max(2, count))) % count + 1;
        LastLine[group] = pick;
        return "nag." + group + "." + pick;
    }

    private void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
        Vector2 mouse = Mouse();
        if (Portal.Open) { _last = mouse; return; }
        // Her hand is busy showing something else first.
        if (_open.Count == 0 && _closed == 0 && _wait()) { _last = mouse; return; }
        float now = _now += dt;
        Cards(dt);
        if ((mouse - _last).magnitude / Mathf.Max(.001f, Time.unscaledDeltaTime) > _t.CutSpeed) Cut(_last, mouse);
        for (int i = _due.Count - 1; i >= 0; i--)
        {
            if (now < _due[i].At) continue;
            var due = _due[i];
            _due.RemoveAt(i);
            Open(due.Where, due.Key);
        }
        // Nobody answers: she tries again, a little closer each time, and then complains.
        if (!_beaten && _due.Count == 0 && now - _lastTouch > _t.Patience)
        {
            _lastTouch = now;
            if (_lonely++ < _t.Lonely) Open(Vector2.positiveInfinity, null);
            Nag(_lonely % 2 == 1 ? "idle" : "wait");
        }
        Words();
        for (int i = _rest.Count - 1; i >= 0; i--)
        {
            if (now < _rest[i].At) continue;
            if (_rest[i].Body) Destroy(_rest[i].Body.gameObject);
            _rest.RemoveAt(i);
        }
        int acting = 0;
        foreach (var popup in _open)
        {
            popup.Shown += dt;
            foreach (var copy in popup.Copies)
                if (!copy.Body.gameObject.activeSelf && popup.Shown >= copy.At)
                {
                    copy.Body.gameObject.SetActive(true);
                    Sfx.Play(Sound.Pop, .3f, 1f, 0f, true);
                }
            if (popup.Wait > 0f)
            {
                if ((popup.Wait -= dt) > 0f) continue;
                popup.Body.gameObject.SetActive(true);
                Sfx.Play(Sound.Pop, .55f, .8f);
            }
            // Nobody touched the stack: it is taken back from the far end.
            if (popup.Copies.Count > 0 && popup.Age > 1.9f + .06f * (9 - popup.Copies.Count))
            {
                Destroy(popup.Copies[0].Body.gameObject);
                popup.Copies.RemoveAt(0);
            }
            popup.Age += dt;
            float t = popup.In.Step(1f, 5.5f, .5f, dt);
            popup.Body.localScale = new Vector3(Mathf.LerpUnclamped(.5f, 1f, t), Mathf.LerpUnclamped(.08f, 1f, t), 1f);
            popup.Body.anchoredPosition = Vector2.LerpUnclamped(popup.From, popup.Home, t) + new Vector2(0f, popup.Hop.Step(0f, 5f, .35f, dt));
            if (popup.Age > 1f && Juice.Motion > 0f) Live(popup, now, ref acting);
            popup.Body.localRotation = Quaternion.Euler(0f, 0f, popup.Turn.Step(0f, 4f, .3f, dt));
            if (popup.Coin)
            {
                // The coin runs from the pointer, straight into the fist at the end.
                Vector2 near = popup.Body.InverseTransformPoint(Input.mousePosition);
                bool chased = (near - popup.Coin.anchoredPosition).sqrMagnitude < 90f * 90f;
                float x = popup.Coin.anchoredPosition.x;
                x = Mathf.MoveTowards(x, chased ? 214f : 60f, dt * (chased ? 520f : 90f));
                popup.Coin.anchoredPosition = new Vector2(x, 4f + Mathf.Abs(Mathf.Sin(x * .06f)) * 14f);
            }
            if (!popup.Coward || popup.Dodged) continue;
            Vector2 cross = popup.Home + popup.Close.anchoredPosition;
            if ((mouse - cross).sqrMagnitude > 70f * 70f) continue;
            // Once per window the X steps to the other end of the bar. It is honest after that.
            popup.Dodged = true;
            popup.Close.anchoredPosition = new Vector2(-popup.Close.anchoredPosition.x, popup.Close.anchoredPosition.y);
            popup.Close.GetComponent<Springy>().Knock(4f, 300f);
            popup.Turn.Speed = 120f * Juice.Motion;
            Nag("close");
        }
        for (int i = _leaving.Count - 1; i >= 0; i--)
        {
            // Squeezed into its own X.
            var popup = _leaving[i];
            popup.Age += dt;
            float t = Mathf.Clamp01(popup.Age / .13f), k = Juice.Motion > 0f ? t * t : 1f;
            popup.Body.localScale = new Vector3(1f - .9f * k, 1f - k, 1f);
            popup.Body.anchoredPosition = popup.Home + new Vector2(popup.Size.x * .45f, popup.Size.y * .4f) * k;
            if (t < 1f) continue;
            Destroy(popup.Body.gameObject);
            _leaving.RemoveAt(i);
        }
        for (int i = _halves.Count - 1; i >= 0; i--)
        {
            var half = _halves[i];
            half.Age += dt;
            half.Speed.y -= 2600f * dt;
            half.Body.anchoredPosition += half.Speed * dt;
            half.Body.localRotation *= Quaternion.Euler(0f, 0f, half.Spin * dt);
            if (half.Age < 1.1f) continue;
            Destroy(half.Body.gameObject);
            _halves.RemoveAt(i);
        }
        _last = mouse;
    }
}

// Lets a window be dragged by any empty part, as every real one can.
public sealed class PopupGrip : MonoBehaviour, IDragHandler, IPointerDownHandler
{
    internal Action<Vector2, bool> Moved;
    public void OnPointerDown(PointerEventData data) => Moved?.Invoke(Vector2.zero, true);
    public void OnDrag(PointerEventData data) => Moved?.Invoke(data.delta / Mathf.Max(.01f, transform.lossyScale.x), false);
}

// Two drawings in steps, like the banners of that time. Every one keeps its own time.
public sealed class TwoFrames : MonoBehaviour
{
    private const float Step = .119f;
    internal Sprite Other;
    private Sprite _first;
    private Image _image;
    private float _phase, _half;

    private void Awake()
    {
        _image = GetComponent<Image>();
        _first = _image.sprite;
        _phase = UnityEngine.Random.Range(0, 4) * Step;
        _half = UnityEngine.Random.Range(3, 6) * Step;
    }

    private void Update() => _image.sprite = Juice.Motion > 0f && Mathf.Repeat(Time.unscaledTime + _phase, _half * 2f) > _half ? Other : _first;
}

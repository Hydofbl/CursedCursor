using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Windows that behave like a virus. They come in waves as soon as the desktop is there, and closing them brings more.
// Every single one is real: it stays until the player closes it. After enough of them she gives up and pays.
public sealed class PopupStorm : MonoBehaviour
{
    // Balance values, all of them guesses until somebody plays.
    [Serializable]
    public class Tuning
    {
        [Tooltip("Most windows at once, one entry per level")] public int[] Crowd = { 10, 14, 18, 24 };
        [Tooltip("Closed windows until she gives up, one entry per level")] public int[] GiveUp = { 15, 22, 34, 45 };
        [Tooltip("Coins in her last window, one entry per level")] public int[] Reward = { 10, 15, 20, 30 };
        [Tooltip("New windows for each closed one, one entry per level")] public float[] Answers = { .5f, .67f, .75f, 1f };
        [Tooltip("After the waves: seconds between two windows nobody asked for, one entry per level")] public float[] Every = { 6f, 5f, 4f, 3f };
        [Tooltip("When each wave comes, in seconds, and how many windows it brings")]
        public float[] WaveAt = { .5f, 2.4f, 4.3f, 7.1f, 9.5f, 11.9f, 16f, 17.1f };
        public int[] Wave = { 1, 1, 2, 5, 3, 6, 2, 4 };
        [Tooltip("This wave comes as one stack of the same window")] public int StackWave = 3;
        [Tooltip("Copies in the stack at the end of a conversation")] public int PileCopies = 4;
        [Tooltip("The conversation in the messenger stays free for so many seconds")] public float TalkFree = 12f;
        [Tooltip("With a full desktop one window twitches every so many seconds")] public float Twitch = 2f;
        [Tooltip("Seconds between the windows of a wave, and inside a stack")] public float Gap = .24f, StackGap = .1f;
        [Tooltip("From one window of a stack to the next, in pixels. The next X lies close to the hand")] public Vector2 Stair = new(34f, -44f);
        [Tooltip("Seconds until the answer to a closed window, and between two answers")] public float Answer = .6f, AnswerGap = .3f;
        [Tooltip("After so many closed windows she takes a breath of so many seconds")] public int BreathAfter = 10;
        public float Breath = 3f;
        [Tooltip("A new window keeps clicks for this long and answers them afterwards")] public float DeafTime = .2f;
        [Tooltip("Closed faster than this nobody can have read it")] public float Quick = 1f;
        [Tooltip("Windows closer than this are pushed when one closes, and how hard")] public float PushReach = 300f, Push = 150f;
        [Tooltip("The cleanup: seconds until the folder bursts by itself")] public float FolderHolds = 6f;
        [Tooltip("The update window comes back after so many seconds")] public float UpdateBack = 10f;
        [Tooltip("The bouncing window: pixels per second")] public float BounceSpeed = 210f;
        [Tooltip("The sticky window: seconds it hangs on the pointer")] public float Sticks = 1.5f;
        [Tooltip("The shutdown window: seconds on its clock, and how long the screen is black")] public float Shutdown = 60f, Black = 1.1f;
        [Tooltip("The windows that crawl over the whole desktop. They come instead of the stack")] public WindowWorm.Tuning Worm = new();
    }

    private sealed class Popup
    {
        public RectTransform Body, Close, Coin, Bar;
        public CanvasGroup Fade;
        public Vector2 Size, From, Home, Speed;
        public Spring In, Turn, PushX, PushY;
        public float Tilt;
        public float Age, Clock;
        // Copy: one of a stack or a small one that came out of another. It brings nobody along.
        public bool Leaving, Eaten, Restored, Copy, Small, Asked, Away, Mail;
        // What it is, whose turn it is in a conversation, and how often its button has to be hit.
        public string Key;
        public int Id, Chain, Step, Presses, Need, Ad, Pick, Pitch;
        public Kind Kind;
        public TMP_Text Title, Text;
        public string TitleWas, TextWas;
        public Vector2 Goal => Away ? AwayTo : Home;
        public Vector2 AwayTo;
    }

    // A window in the recycle bin.
    internal readonly struct Closed
    {
        internal readonly string Key;
        internal readonly int Ad;
        internal Closed(string key, int ad) { Key = key; Ad = ad; }
        internal string Name => TitleOf(Key, Ad);
    }

    private readonly struct Stay
    {
        internal readonly string Key;
        internal readonly int Ad;
        internal readonly Vector2 Home;
        internal readonly bool Small;
        internal Stay(string key, int ad, Vector2 home, bool small) { Key = key; Ad = ad; Home = home; Small = small; }
    }

    // One advert: picture, second drawing, and its texts in pixels of the picture (x, y from the top left, w, h, size).
    internal sealed class Advert
    {
        public string Art, Other;
        public float W, H;
        public (string Key, Rect At, float Size, bool White)[] Texts;
    }

    internal static readonly Advert[] Adverts =
    {
        new() { Art = "ad4_once_sonra", W = 840, H = 520, Texts = new[] { ("ad.4.a", new Rect(24, 20, 390, 110), 42f, false), ("ad.4.b", new Rect(76, 434, 260, 50), 44f, false), ("ad.4.c", new Rect(506, 434, 260, 50), 44f, false) } },
        new() { Art = "ad8_engelleyici_a", Other = "ad8_engelleyici_b", W = 1280, H = 240, Texts = new[] { ("ad.8.a", new Rect(500, 24, 750, 192), 52f, false) } },
        new() { Art = "ad1_kart", W = 840, H = 520, Texts = new[] { ("ad.1.a", new Rect(36, 22, 768, 126), 50f, true) } },
        new() { Art = "ad7_destek_a", Other = "ad7_destek_b", W = 600, H = 600, Texts = new[] { ("ad.7.a", new Rect(24, 14, 300, 122), 38f, false), ("ad.7.b", new Rect(30, 484, 540, 104), 42f, false) } },
        new() { Art = "ad5_coin_banner", W = 1280, H = 240, Texts = new[] { ("ad.5.a", new Rect(24, 24, 524, 192), 50f, false) } },
        new() { Art = "ad2_satilik_x_a", Other = "ad2_satilik_x_b", W = 600, H = 600, Texts = new[] { ("ad.2.a", new Rect(30, 22, 540, 128), 46f, false), ("ad.2.b", new Rect(455, 278, 96, 64), 52f, false) } },
        new() { Art = "ad6_bekleme_a", Other = "ad6_bekleme_b", W = 840, H = 520, Texts = new[] { ("ad.6.a", new Rect(26, 20, 520, 140), 48f, true), ("ad.6.b", new Rect(56, 396, 208, 104), 36f, false), ("ad.6.c", new Rect(316, 336, 208, 164), 36f, false), ("ad.6.d", new Rect(576, 276, 208, 224), 36f, false) } },
        new() { Art = "ad3_klasor_a", Other = "ad3_klasor_b", W = 840, H = 520, Texts = new[] { ("ad.3.a", new Rect(30, 16, 780, 84), 48f, false), ("ad.3.b", new Rect(512, 190, 280, 142), 36f, false) } }
    };
    private const int Steps = 4, Chains = 4, Kept = 5, FirstId = 1;
    private const string Pile = "pile", Flag = "win.flag";
    // The last closed windows, newest first.
    internal static readonly List<Closed> History = new();
    // What stood open when the player left, and how far she is from giving up. Both survive a run.
    private static readonly List<Stay> _stayed = new();
    private static int _advert, _talk, _spent, _trial;
    private static bool _calm, _paid;

    private struct Order { public float At; public Vector2 Where; public string Key; public int Ad; public bool Copy, Small, Restored, Force; }

    private readonly List<Popup> _open = new(), _leaving = new();
    private readonly List<Order> _due = new();
    private readonly List<int> _bag = new();
    private readonly Vector3[] _corners = new Vector3[4];
    private TMP_FontAsset _font;
    private Action<string, object> _say;
    private Func<RectTransform> _keepClear;
    private Tuning _t;
    private RectTransform _rect, _black;
    private Popup _folder;
    private Image _folderFace;
    private int _level, _made, _most, _id = FirstId, _wave, _streak;
    // Own clock: stands still while the player is inside the photo.
    private float _now, _tide, _nextAt, _breathUntil, _blackUntil, _owed, _lastClose = -9f, _loudAt = -9f, _twitchAt;
    private bool _begun;

    internal bool Beaten => _calm && _open.Count == 0;
    internal event Action Changed;
    // Where her last window stood and how many coins were in it.
    internal event Action<Vector3, int> Paid;
    // For the counter in the taskbar. No limit: she has nothing left.
    internal int ClosedCount => Mathf.Min(_spent, Limit);
    internal int Limit => _calm && _open.Count == 0 ? 0 : Of(_t.GiveUp);
    internal DesktopHand Hand;
    internal Func<RectTransform> Avoid, Free;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() { History.Clear(); _stayed.Clear(); _advert = _talk = _spent = _trial = 0; _calm = _paid = false; }

    internal void Build(TMP_FontAsset font, int level, Action<string, object> say, Func<RectTransform> keepClear, Func<bool> wait)
    {
        _font = font;
        _say = say;
        _keepClear = keepClear;
        // As bad as the player has seen it, not only as this run is.
        _level = Mathf.Clamp(level, 1, 4);
        _t = VirusTuning.I.Popups;
        _rect = (RectTransform)transform;
        _most = Of(_t.Crowd);
    }

    private int Row => Mathf.Clamp(Mathf.Max(_level, RunProgress.Deepest + 1), 1, 4) - 1;
    private T Of<T>(T[] list) => list[Mathf.Min(Row, list.Length - 1)];

    // She does not wait for anybody. What stood open last time stands there again.
    internal void Begin()
    {
        if (_begun) return;
        _begun = true;
        for (int i = 0; i < _stayed.Count; i++)
            _due.Add(new Order { At = _now + .3f + i * .08f, Where = _stayed[i].Home, Key = _stayed[i].Key, Ad = _stayed[i].Ad, Copy = true, Small = _stayed[i].Small });
        _tide = _stayed.Count > 0 ? -.08f * _stayed.Count - 1f : 0f;
        _stayed.Clear();
    }

    private Vector2 Mouse()
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_rect, Input.mousePosition, null, out var at);
        return at;
    }

    // ------------------------------------------------ for the taskbar and for her pointer

    internal int Count => _open.Count;
    internal int Shown(int index) => _open[index].Id;
    internal string NameOf(int id) => Find(id) is { } popup ? TitleOf(popup.Key, popup.Ad) : "";
    internal string PictureOf(int id) => Find(id) is { } popup ? ArtOf(popup.Key) : null;
    private Popup Find(int id) { foreach (var popup in _open) if (popup.Id == id) return popup; return null; }

    internal void Front(int id)
    {
        var popup = Find(id);
        if (popup == null) return;
        // Somebody wants to see that one.
        if (Crawling) _worm.Melt(popup.Home);
        popup.Body.SetAsLastSibling();
        popup.Turn.Speed = 90f * Juice.Motion;
        popup.PushY.Speed = 500f * Juice.Motion;
        Sfx.Play(Sound.Pop, .3f, 1.1f);
    }

    // All of them at once, thrown out from the middle.
    internal void Burst()
    {
        foreach (var popup in _open)
        {
            Vector2 way = popup.Home.sqrMagnitude > 1f ? popup.Home.normalized : Vector2.up;
            popup.PushX.Speed = way.x * 1500f * Juice.Motion;
            popup.PushY.Speed = way.y * 1500f * Juice.Motion;
            popup.Turn.Speed = UnityEngine.Random.Range(-160f, 160f) * Juice.Motion;
        }
        Sfx.Play(Sound.Swoosh, .4f, .8f);
    }

    internal RectTransform Toy(Vector2 awayFrom, out int id)
    {
        id = 0;
        int start = _open.Count > 0 ? UnityEngine.Random.Range(0, _open.Count) : 0;
        for (int i = 0; i < _open.Count; i++)
        {
            var popup = _open[(start + i) % _open.Count];
            if (popup.Away || popup.Age < 1f || popup.Kind == Kind.Bounce || (popup.Home - awayFrom).sqrMagnitude < 300f * 300f) continue;
            id = popup.Id;
            return popup.Body;
        }
        return null;
    }

    // The X the player is on the way to. way: direction of the pointer, length 1.
    internal RectTransform Aimed(Vector2 from, Vector2 way)
    {
        RectTransform found = null;
        float least = float.MaxValue;
        foreach (var popup in _open)
        {
            if (popup.Away || popup.Age < 1f || popup.Kind == Kind.Bounce) continue;
            Vector2 d = popup.Home + popup.Close.anchoredPosition - from;
            float far = d.magnitude;
            if (far < 170f || far > 620f || far >= least || Vector2.Dot(d / far, way) < .95f) continue;
            least = far;
            found = popup.Close;
        }
        return found;
    }

    internal void Shift(int id, Vector2 delta)
    {
        if (Find(id) is { } popup) Move(popup, delta);
    }

    // The last one the player got rid of. It counts as a new one.
    internal bool Bring(Vector2 at)
    {
        if (History.Count == 0 || _calm || _open.Count >= _most) return false;
        var old = History[0];
        History.RemoveAt(0);
        return Open(at, old.Key, old.Ad, true) != null;
    }

    // ------------------------------------------------ opening

    // How a window behaves. Presses: its button wants to be hit that often, the numbers stand in its text too.
    // 6 and 12 come as stacks only. Grey: only the X works. Flip: the first button hangs upside down. The others are named after what they do.
    private enum Kind { Plain, Grey, Presses, Flip, Printer, Frozen, Update, Mail, Toolbar, Scan, Bounce, Sticky, Shutdown, Nudge, Cleanup, Trial, Love, Report, Helper, Password, Flag }
    private static readonly (int Text, Kind Kind, int Need, string Art)[] Kinds =
    {
        (1, Kind.Plain, 0, null), (23, Kind.Scan, 0, "pop_scan"), (7, Kind.Presses, 5, "pop_press"), (18, Kind.Printer, 0, "pop_printer"), (5, Kind.Grey, 0, "pop_next"), (21, Kind.Mail, 0, "pop_mail"),
        (19, Kind.Frozen, 0, "pop_frozen"), (10, Kind.Flip, 0, "pop_flip"), (24, Kind.Bounce, 0, "pop_logo"), (14, Kind.Plain, 0, "pop_terms"), (20, Kind.Update, 0, "pop_update"),
        (3, Kind.Plain, 0, "pop_cousin"), (27, Kind.Nudge, 0, "pop_nudge"), (22, Kind.Toolbar, 3, "pop_toolbar"), (15, Kind.Plain, 0, "pop_copy"), (30, Kind.Love, 0, "pop_mail"),
        (9, Kind.Presses, 10, "pop_count"), (28, Kind.Cleanup, 0, "pop_folder"), (13, Kind.Plain, 0, "pop_usb"), (32, Kind.Helper, 0, "pop_clip"), (16, Kind.Plain, 0, "pop_disk"), (31, Kind.Report, 0, "pop_report"),
        (17, Kind.Plain, 0, "pop_last"), (25, Kind.Sticky, 0, "pop_sticky"), (29, Kind.Trial, 0, "pop_trial"), (33, Kind.Password, 0, "pop_pass"), (26, Kind.Shutdown, 0, "pop_off")
    };

    // The drawing that belongs to a window, or null. The fights use it too.
    internal static string ArtOf(string key)
    {
        if (key == Flag) return "pop_flag";
        if (key.StartsWith("chain.", StringComparison.Ordinal)) return key[6] switch { '1' => "pop_ask", '2' => "pop_new", '3' => "pop_poll", _ => "pop_prize" };
        if (key == "win.6") return "pop_keys";
        if (key == "win.12") return "pop_bar";
        foreach (var kind in Kinds) if (key == "win." + kind.Text) return kind.Art;
        return null;
    }

    private static string TitleOf(string key, int ad) => Localization.Get(key == "ad" ? Adverts[ad].Texts[0].Key : TitleKey(key));

    // She starts with a question, then mixes. Every joke once before any of them comes again.
    private string Pick()
    {
        bool talking = _open.Exists(p => p.Chain > 0) || _due.Exists(d => d.Key != null && d.Key[0] == 'c');
        if (_made % 7 == 1 && !talking) return "chain." + (1 + _talk++ % Chains) + ".1";
        if (_made % 4 == 2 && !_open.Exists(p => p.Key == "ad")) return "ad";
        for (int tries = 0; tries < Kinds.Length; tries++)
        {
            if (_bag.Count == 0) for (int i = Kinds.Length - 1; i >= 0; i--) _bag.Add(i);
            // Nearly in the order of the list, so the strongest ones come early, but not the same every time.
            int at = Mathf.Max(0, _bag.Count - 1 - UnityEngine.Random.Range(0, 4)), row = _bag[at];
            _bag.RemoveAt(at);
            // These need something to work with.
            if (Kinds[row].Kind == Kind.Cleanup && (_open.Count < 6 || _folder != null)) continue;
            if (Kinds[row].Kind == Kind.Sticky && WindowTally.Session < 5) continue;
            if (Kinds[row].Kind == Kind.Shutdown && _open.Exists(p => p.Kind == Kind.Shutdown)) continue;
            string key = "win." + Kinds[row].Text;
            if (Localization.Has(key + ".text")) return key;
        }
        return "win.1";
    }

    // One beside the pointer, the next one anywhere, and always the emptiest of a few places.
    private Vector2 Place(Vector2 near)
    {
        Vector2 room = _rect.rect.size * .5f - new Vector2(200f, 150f), best = near;
        float least = float.MaxValue;
        bool anywhere = _made % 3 != 0;
        for (int i = 0; i < 24; i++)
        {
            Vector2 at = anywhere ? Vector2.Scale(room, new Vector2(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f))) : Vector2.Lerp(near, Vector2.zero, .25f) + UnityEngine.Random.insideUnitCircle * (300f + i * 60f);
            at = new Vector2(Mathf.Clamp(at.x, -room.x, room.x), Mathf.Clamp(at.y, -room.y, room.y));
            float cover = 0f;
            // Never right under the hand: a click in full swing would hit it.
            if ((at - near).sqrMagnitude < 240f * 240f) cover += 5e5f;
            foreach (var popup in _open)
            {
                Vector2 d = popup.Home - at;
                cover += Mathf.Max(0f, 384f - Mathf.Abs(d.x)) * Mathf.Max(0f, 230f - Mathf.Abs(d.y));
                // Its X is the only way to get rid of it.
                Vector2 cross = d + popup.Close.anchoredPosition;
                if (Mathf.Abs(cross.x) < 225f && Mathf.Abs(cross.y) < 135f) cover += 1e6f;
            }
            // A stack that is still on its way has its places already.
            foreach (var due in _due)
            {
                if (float.IsInfinity(due.Where.x)) continue;
                Vector2 d = due.Where - at;
                cover += Mathf.Max(0f, 384f - Mathf.Abs(d.x)) * Mathf.Max(0f, 230f - Mathf.Abs(d.y));
            }
            // What he has to say comes first.
            if (_now < _t.TalkFree && _keepClear?.Invoke() is { } play && play && play.parent is RectTransform talk && talk != _rect)
            {
                Vector2 d = (Vector2)_rect.InverseTransformPoint(talk.TransformPoint(talk.rect.center)) - at;
                cover += 6f * Mathf.Max(0f, talk.rect.width * .5f + 200f - Mathf.Abs(d.x)) * Mathf.Max(0f, talk.rect.height * .5f + 110f - Mathf.Abs(d.y));
            }
            var shop = Avoid?.Invoke();
            if (shop)
            {
                // Prices stay readable as long as there is room somewhere else.
                Vector2 d = (Vector2)_rect.InverseTransformPoint(shop.TransformPoint(shop.rect.center)) - at;
                cover += .5f * Mathf.Max(0f, shop.rect.width * .5f + 192f - Mathf.Abs(d.x)) * Mathf.Max(0f, shop.rect.height * .5f + 103f - Mathf.Abs(d.y));
            }
            var free = Free?.Invoke();
            if (free)
            {
                // The joke in the wallpaper wants to be read.
                Vector2 d = (Vector2)_rect.InverseTransformPoint(free.position) - at;
                cover += 2f * Mathf.Max(0f, free.rect.width * .5f + 200f - Mathf.Abs(d.x)) * Mathf.Max(0f, free.rect.height * .5f + 110f - Mathf.Abs(d.y));
            }
            if (cover >= least) continue;
            least = cover;
            best = at;
        }
        return best;
    }

    private Vector2 Inside(Vector2 at, Vector2 half)
    {
        Vector2 room = _rect.rect.size * .5f;
        return new Vector2(Mathf.Clamp(at.x, half.x - room.x + 8f, room.x - half.x - 8f), Mathf.Clamp(at.y, half.y - room.y + 66f, room.y - half.y - 8f));
    }

    // An answer in a conversation always comes. Everything else has to fit into the crowd.
    private Popup Open(Vector2 at, string key, int ad = -1, bool restored = false, bool copy = false, bool small = false, bool force = false)
    {
        bool reply = key != null && (key[0] == 'c' || key == Flag);
        if (!reply && !restored && !force && _open.Count >= _most) return null;
        _made++;
        key ??= Pick();
        var popup = new Popup { Key = key, Restored = restored, Copy = copy, Small = small, Id = _id++, Pitch = _made % 5 };
        if (key == "ad") MakeAdvert(popup, ad >= 0 ? ad : _advert++ % Adverts.Length); else MakeError(popup);
        if (float.IsInfinity(at.x)) at = Place(Mouse());
        Vector2 half = popup.Size * .5f;
        popup.Home = copy && !small ? Inside(at, half) : Clear(Inside(at, half), half);
        popup.From = popup.Home + new Vector2(0f, -26f);
        popup.In.Value = Juice.Motion > 0f ? 0f : 1f;
        popup.Body.anchoredPosition = popup.Home;
        popup.Body.localScale = Vector3.one * .01f;
        _open.Add(popup);
        Arrive(popup);
        Changed?.Invoke();
        // The computer has printed the same thing nine times.
        if (!restored && !copy && key.EndsWith(Pile, StringComparison.Ordinal)) Stack(popup.Home, key, -1, _t.PileCopies);
        return popup;
    }

    private static readonly float[] Notes = { 1f, 1.122f, 1.26f, 1.498f, 1.682f };

    // It is seen now. Four windows still ring one by one; a crowd is a tune of short notes with a bell in between.
    private void Arrive(Popup popup)
    {
        if (_open.Count <= 4 || _now - _loudAt > 2f) { _loudAt = _now; Sfx.Play(Sound.Message, .4f, 1f, 0f, true); }
        else Sfx.Play(Sound.Pop, .22f, Notes[popup.Pitch], 0f, true);
        Shove(popup, .5f);
        if (popup.Kind == Kind.Nudge && !popup.Copy) Shake();
        if (popup.Kind == Kind.Cleanup && !popup.Copy) Sweep(popup);
    }

    // The same window again and again, each one real. She clicks them into place if her pointer is free.
    private void Stack(Vector2 from, string key, int ad, int count)
    {
        Vector2 room = _rect.rect.size * .5f, step = _t.Stair;
        if (from.x + step.x * count > room.x - 200f) step.x = -step.x;
        float gap = Juice.Motion > 0f ? _t.StackGap : 0f, at = gap;
        if (gap > 0f && Hand) Hand.Stamp(_rect.TransformPoint(from + step + new Vector2(140f, 87f)), _rect.TransformVector(step), count, TitleOf(key, Mathf.Max(0, ad)));
        for (int i = 1; i <= count; i++)
        {
            _due.Add(new Order { At = _now + at, Where = from + step * i, Key = key, Ad = ad, Copy = true });
            // Stumbles, pours, and catches its breath before the last one.
            at += i < 3 ? gap * 1.6f : i == count - 1 ? gap * 3f : gap * .7f;
        }
    }

    // Small ones that come out of another window and fly apart.
    private void Spill(Popup from, string key, int count)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (i + .5f) / count * Mathf.PI * 2f;
            _due.Add(new Order { At = _now + .12f + i * .09f, Where = from.Home + new Vector2(Mathf.Cos(angle) * 330f, Mathf.Sin(angle) * 200f), Key = key, Ad = -1, Copy = true, Small = true });
        }
    }

    private void OnEnable() => Localization.LanguageChanged += Relabel;
    private void OnDisable() => Localization.LanguageChanged -= Relabel;

    // Another language: the same windows at the same places, written anew.
    private void Relabel()
    {
        if (_worm) _worm.Kill();
        foreach (var popup in _open)
        {
            int order = popup.Body.GetSiblingIndex();
            Destroy(popup.Body.gameObject);
            popup.Presses = 0;
            popup.Coin = popup.Bar = null;
            if (popup.Key == "ad") MakeAdvert(popup, popup.Ad); else MakeError(popup);
            popup.Body.SetSiblingIndex(order);
            popup.Body.anchoredPosition = popup.Goal;
            popup.Body.localScale = Vector3.one * Mathf.Max(.01f, popup.In.Value);
        }
        if (_folder != null) _folderFace = null;
        Changed?.Invoke();
    }

    // From the recycle bin. It brings nobody along when it is closed again.
    internal void Reopen(int index)
    {
        if (index < 0 || index >= History.Count) return;
        var old = History[index];
        History.RemoveAt(index);
        Open(Vector2.zero, old.Key, old.Ad, true);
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

    private void Move(Popup popup, Vector2 delta)
    {
        Vector2 room = _rect.rect.size * .5f, to = popup.Home + delta;
        // The title bar stays within reach.
        to = new Vector2(Mathf.Clamp(to.x, -room.x, room.x), Mathf.Clamp(to.y, 80f - room.y - popup.Size.y * .5f, room.y - popup.Size.y * .5f));
        popup.From += to - popup.Home;
        popup.Home = to;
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
            if (popup.Away) return;
            if (down) { popup.Body.SetAsLastSibling(); popup.Tilt = 0f; }
            Move(popup, delta);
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
        Click(picture, () => Ask(popup, 0));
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

    private static string TitleKey(string key)
    {
        string title = key + ".title";
        return key.EndsWith(Pile, StringComparison.Ordinal) && !Localization.Has(title) ? key : title;
    }

    private TMP_Text Face(RectTransform body, float w, float h, string title)
    {
        string frame = _level == 1 ? "literally bos frame" : _level == 2 ? "ds_literally bos frame" : _level == 3 ? "ds_mini frame" : "menu_frame";
        UiKit.Window(body, "Window", 0, 0, w, h, frame, .4f, UiKit.Paper);
        var bar = UiKit.Title(body, _font, title, -22, h / 2 - 25, w - 84, 34, 24, _level == 2 ? UiKit.Dark : Color.white, TextAlignmentOptions.Left);
        bar.textWrappingMode = TextWrappingModes.NoWrap;
        return UiKit.Fit(bar, 18f);
    }

    // Three sizes: small ones out of others, the usual one, and a big one with a drawing.
    private void MakeError(Popup popup)
    {
        string key = popup.Key, buttons = key, art = ArtOf(key);
        var parts = key.Split('.');
        bool pile = key.EndsWith(Pile, StringComparison.Ordinal);
        popup.Kind = Kind.Plain;
        popup.Need = 0;
        if (parts[0] == "chain")
        {
            popup.Chain = parts[1][0] - '0';
            popup.Step = pile ? Steps + 1 : parts[2][0] - '0';
            if (pile && !Localization.Has(key + ".b1")) buttons = "chain." + popup.Chain + "." + Steps;
        }
        else if (key == Flag) popup.Kind = Kind.Flag;
        else
        {
            int text = int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture), row = Array.FindIndex(Kinds, k => k.Text == text);
            if (row >= 0) { popup.Kind = Kinds[row].Kind; popup.Need = Kinds[row].Need; }
        }
        // A copy is only the window, without its tricks.
        if (popup.Copy && popup.Kind != Kind.Grey) { popup.Kind = Kind.Plain; popup.Need = 0; }
        var drawing = art == null ? null : VirusArt.Get(art);
        bool big = drawing && !popup.Small;
        int count = 1;
        while (count < 3 && Localization.Has(buttons + ".b" + (count + 1))) count++;
        if (popup.Small) count = 1;
        float w = popup.Small ? 300f : big ? 560f : count == 3 ? 470f : 400f, h = popup.Small ? 170f : big ? 290f : 214f;
        var body = Shell(popup, w, h);
        popup.TitleWas = popup.Small && key == "win.33" ? "********" : Localization.Get(TitleKey(key));
        if (popup.Kind == Kind.Trial) popup.TitleWas += " (" + UiKit.Number(41 + _trial++) + ")";
        popup.Title = Face(body, w, h, popup.TitleWas);
        float face = popup.Small ? 54f : big ? 176f : 58f, left = -w / 2 + face * .5f + (big ? 18f : 22f);
        UiKit.Picture(body, "Icon", left, big ? 10 : 8, face, face, drawing ? drawing : VirusArt.Get("uyari icon"));
        popup.TextWas = pile ? Localization.Get(key) : key == Flag ? Localization.Format(key + ".text", Of(_t.Reward)) : Localization.Get(key + (popup.Copy && Localization.Has(key + ".copy") ? ".copy" : ".text"));
        float from = left + face * .5f + 14f, room = w / 2 - 20f - from;
        popup.Text = UiKit.Fit(UiKit.Label(body, _font, popup.TextWas, from + room * .5f, big ? 22 : 8, room, popup.Small ? 62 : big ? 130 : 90, popup.Small ? 21 : big ? 30 : 26, UiKit.Ink, TextAlignmentOptions.Left), popup.Small ? 16f : 20f);
        if (popup.Kind is Kind.Update or Kind.Scan)
        {
            var well = UiKit.Box(body, "Well", from + room * .5f, -44, room, 24, Color.white);
            popup.Bar = UiKit.Box(well, "Bar", 0, 0, 0, 18, new Color32(65, 200, 60, 255));
            popup.Bar.pivot = popup.Bar.anchorMin = popup.Bar.anchorMax = new Vector2(0f, .5f);
            popup.Bar.anchoredPosition = new Vector2(3f, 0f);
        }
        Cross(popup, w / 2 - 28, h / 2 - 25, 36);
        float wide = popup.Small ? 130f : big ? Mathf.Min(230f, (w - 60f) / Mathf.Max(2, count) - 8f) : count == 1 ? 200f : count == 2 ? 178f : 138f;
        for (int i = 0; i < count; i++)
        {
            int number = i + 1;
            string caption = Localization.Get(buttons + ".b" + number);
            var button = UiKit.XpButton(body, _font, "B" + i, (i - (count - 1) * .5f) * (wide + 8f), -h / 2 + (popup.Small ? 32 : 38), wide, popup.Small ? 38 : 46, caption, popup.Small ? 22 : 24);
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var label = button.GetComponentInChildren<TMP_Text>();
            if (popup.Kind == Kind.Grey) { button.interactable = false; label.color = new Color32(110, 108, 96, 255); }
            if (popup.Kind == Kind.Flip && i == 0) button.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
            button.onClick.AddListener(() => Press(popup, label, caption, number));
        }
    }

    private void Press(Popup popup, TMP_Text label, string caption, int number)
    {
        if (popup.Leaving || popup.Away) return;
        switch (popup.Kind)
        {
            case Kind.Presses:
                if (++popup.Presses >= popup.Need) break;
                // It counts, it shakes, it does not leave.
                label.text = int.TryParse(caption, out _) ? (popup.Presses + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)
                    : caption + " " + popup.Presses.ToString(System.Globalization.CultureInfo.InvariantCulture);
                Rattle(popup);
                return;
            case Kind.Frozen when popup.Presses == 0:
                // Goes white first, like everything that does not answer.
                popup.Presses = 1;
                popup.Clock = 1f;
                popup.Bar = UiKit.Box(popup.Body, "White", 0, -21, popup.Size.x - 10f, popup.Size.y - 54f, new Color(1f, 1f, 1f, .72f));
                Rattle(popup);
                return;
            case Kind.Toolbar when number == 2 && ++popup.Presses < popup.Need:
                UiKit.Box(popup.Body, "Toolbar", 0, popup.Size.y * .5f - 44f - 24f * popup.Presses, popup.Size.x - 12f, 22f, popup.Presses == 1 ? new Color32(240, 200, 60, 255) : new Color32(150, 210, 90, 255));
                Rattle(popup);
                return;
            case Kind.Nudge when number == 1 && popup.Presses++ == 0:
                Shake();
                return;
            case Kind.Password when number == 1: Spill(popup, popup.Key, 1); break;
            case Kind.Love when number == 1: Spill(popup, popup.Key, 5); break;
            case Kind.Mail: Spill(popup, popup.Key, number == 1 ? 7 : 1); break;
            case Kind.Scan when number == 2: Spill(popup, popup.Key, 3); break;
            case Kind.Printer: Spill(popup, popup.Key, 3); break;
            case Kind.Update: _due.Add(new Order { At = _now + _t.UpdateBack, Where = popup.Home, Key = popup.Key, Ad = -1 }); break;
        }
        Ask(popup, number);
    }

    private static void Rattle(Popup popup)
    {
        popup.Turn.Speed = (popup.Presses % 2 == 0 ? 160f : -160f) * Juice.Motion;
        Sfx.Play(Sound.Tick, .4f, 1f + popup.Presses * .08f);
    }

    // A nudge: everything rattles, in turn, and the crowd loosens.
    private void Shake()
    {
        for (int i = 0; i < _open.Count; i++)
        {
            var popup = _open[i];
            popup.PushX.Speed = (i % 2 == 0 ? 1100f : -1100f) * Juice.Motion;
            popup.PushY.Speed = UnityEngine.Random.Range(-700f, 700f) * Juice.Motion;
            popup.Turn.Speed = (i % 2 == 0 ? -190f : 190f) * Juice.Motion;
        }
        Sfx.Play(Sound.Thud, .5f, 1.2f);
    }

    // The neighbours feel it when one lands or goes.
    private void Shove(Popup middle, float share)
    {
        if (Juice.Motion <= 0f) return;
        foreach (var popup in _open)
        {
            if (popup == middle) continue;
            Vector2 way = popup.Home - middle.Home;
            float far = way.magnitude;
            if (far > _t.PushReach || far < 1f) continue;
            way *= _t.Push * share * (1f - far / _t.PushReach) * 6f / far;
            popup.PushX.Speed += way.x;
            popup.PushY.Speed += way.y;
        }
    }

    private static readonly float[] StampX = { 128f, 232f, 336f, 440f, 544f };
    private const float StampY = 256f, StampDown = 118f;

    private void MakeAdvert(Popup popup, int index)
    {
        popup.Ad = index;
        var ad = Adverts[index];
        // Drawn at half of its pixels.
        const float s = .5f;
        float aw = ad.W * s, ah = ad.H * s, w = aw + 12f, h = ah + 54f;
        var body = Shell(popup, w, h);
        UiKit.Window(body, "Window", 0, 0, w, h, "literally bos frame", .4f, Color.white);
        popup.Title = UiKit.Title(body, _font, Localization.Get("ad.title"), -22, h / 2 - 25, w - 84, 34, 22, Color.white, TextAlignmentOptions.Left);
        var picture = UiKit.Picture(body, "Advert", 0, -21, aw, ah, VirusArt.Get(ad.Art));
        if (ad.Other != null) picture.gameObject.AddComponent<TwoFrames>().Other = VirusArt.Get(ad.Other);
        Vector2 In(float x, float y) => new(x * s - aw / 2, ah / 2 - y * s);
        foreach (var text in ad.Texts)
        {
            var at = In(text.At.center.x, text.At.center.y);
            UiKit.Fit(UiKit.Title(picture.transform, _font, Localization.Get(text.Key), at.x, at.y, text.At.width * s, text.At.height * s, text.Size * s, text.White ? Color.white : UiKit.Dark, TextAlignmentOptions.Center), 14f);
        }
        if (ad.Art == "ad1_kart")
            // The loyalty card is honest: it counts what this player really closed.
            for (int i = 0; i < Mathf.Min(10, WindowTally.Session); i++)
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
        Click(picture, () => Ask(popup, 0));
    }

    // ------------------------------------------------ the cleanup

    // Everything flies into one folder. It gets thicker with each one, and it does not hold.
    private void Sweep(Popup folder)
    {
        _folder = folder;
        folder.Clock = _t.FolderHolds;
        folder.Body.SetAsLastSibling();
        _folderFace = folder.Body.Find("Icon").GetComponent<Image>();
        foreach (var popup in _open)
        {
            if (popup == folder || popup.Kind == Kind.Shutdown) continue;
            popup.Away = true;
            popup.AwayTo = folder.Home + _folderFace.rectTransform.anchoredPosition;
            popup.Clock = 0f;
            popup.Fade.blocksRaycasts = false;
        }
        Sfx.Play(Sound.Swoosh, .5f, 1.3f);
    }

    private void Unpack()
    {
        _folder = null;
        foreach (var popup in _open)
        {
            if (!popup.Away) continue;
            popup.Away = false;
            popup.Fade.blocksRaycasts = true;
            // Tidied up means: nothing is where it was.
            if (popup.Kind != Kind.Bounce)
            {
                Vector2 was = popup.Home, half = popup.Size * .5f;
                for (int i = 0; i < 6 && (popup.Home - was).sqrMagnitude < 200f * 200f; i++)
                    popup.Home = popup.From = Clear(Inside(Vector2.Scale(_rect.rect.size * .5f, new Vector2(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f))), half), half);
                popup.Tilt = Juice.Motion > 0f ? UnityEngine.Random.Range(-6f, 6f) : 0f;
            }
            Vector2 way = popup.Home - popup.AwayTo;
            // Starts in the folder and overshoots its old place.
            popup.PushX.Value = -way.x;
            popup.PushY.Value = -way.y;
            popup.Turn.Speed = UnityEngine.Random.Range(-420f, 420f);
            if (Juice.Motion <= 0f) popup.PushX.Value = popup.PushY.Value = 0f;
        }
        Sfx.Play(Sound.Death, .5f, 1.2f);
    }

    // ------------------------------------------------ closing

    // The click counts at once. A window that has just opened keeps it for a moment and then obeys.
    private void Ask(Popup popup, int number)
    {
        if (popup.Leaving || popup.Asked || popup.Away) return;
        popup.Pick = number;
        if (popup.Copy || popup.Age >= _t.DeafTime) Close(popup); else popup.Asked = true;
    }

    private void Close(Popup popup)
    {
        if (popup.Leaving) return;
        bool quick = popup.Age < _t.Quick && !popup.Copy;
        popup.Leaving = true;
        popup.Mail = popup.Kind == Kind.Report && popup.Pick > 0;
        popup.Age = 0f;
        _open.Remove(popup);
        _leaving.Add(popup);
        popup.Fade.blocksRaycasts = false;
        popup.Body.localScale = new Vector3(1.03f, .97f, 1f);
        // Fast hands play a scale.
        _streak = _now - _lastClose < .8f ? Mathf.Min(_streak + 1, 10) : 0;
        _lastClose = _now;
        Sfx.Play(Sound.Tick, .45f, Mathf.Pow(1.0595f, Mathf.Min(_streak, 8)));
        if (_streak == 9) Sfx.Play(Sound.Cut, .5f);
        Shove(popup, 1f);
        if (popup == _folder) Unpack();
        if (popup.Kind == Kind.Flag)
        {
            if (!_paid)
            {
                _paid = true;
                GameDataManager.Instance.AddCoin(Of(_t.Reward));
                Sfx.Play(Sound.Bought, .6f);
                Paid?.Invoke(_rect.TransformPoint(popup.Home), Of(_t.Reward));
            }
            Finish();
            Changed?.Invoke();
            return;
        }
        WindowTally.Count();
        if (!popup.Copy)
        {
            History.Insert(0, new Closed(popup.Key, popup.Ad));
            if (History.Count > Kept) History.RemoveAt(Kept);
        }
        Changed?.Invoke();
        if (_calm) return;
        int limit = Of(_t.GiveUp);
        _spent++;
        if (popup.Chain > 0 && popup.Step <= Steps && !popup.Restored && !popup.Copy)
        {
            // Whatever the answer was, she has heard something else in it. It goes on in the same place.
            Vector2 next = popup.Home + new Vector2(popup.Home.x > 0f ? -32f : 32f, -30f);
            _due.Add(new Order { At = _now + _t.Answer, Where = next, Ad = -1, Key = "chain." + popup.Chain + "." + (popup.Step == Steps ? Pile : (popup.Step + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)) });
        }
        if (_spent >= limit)
        {
            // That was enough. Nothing new comes; what is open stays for the player.
            _calm = true;
            _due.Clear();
            _say?.Invoke("say.tier.4", null);
            return;
        }
        if (!popup.Restored)
            // The last third thins out: the player sees the desktop come back.
            for (_owed += Of(_t.Answers) * (_spent * 3 >= limit * 2 ? .5f : 1f); _owed >= 1f; _owed -= 1f)
                _due.Add(new Order { At = _now + _t.Answer + _t.AnswerGap * _owed, Where = Vector2.positiveInfinity, Ad = -1 });
        if (_spent % _t.BreathAfter == 0) _breathUntil = _now + _t.Breath;
        // At most one sentence for one click.
        if (_spent == limit / 4) _say?.Invoke("say.tier.1", null);
        else if (_spent == limit / 2) _say?.Invoke("say.tier.2", null);
        else if (_spent == limit * 3 / 4) _say?.Invoke("say.tier.3", null);
        else if (quick && _spent % 5 == 2) _say?.Invoke("say.quick", null);
        else if (_spent % 12 == 0) _say?.Invoke("say.close6", WindowTally.Session);
    }

    // Out of windows: one sentence and a won game of solitaire.
    private void Finish()
    {
        _say?.Invoke("say.clear", null);
        if (Juice.Motion <= 0f) return;
        var art = VirusArt.Get("trail_" + _level);
        Vector2 room = _rect.rect.size * .5f;
        for (int i = 0; i < 7 && art; i++)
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

    // Everything goes with the player into the photo. What was open waits here, and three of them come along into the fight.
    internal void Give(List<Transform> things)
    {
        if (_worm) _worm.Kill();
        _stayed.Clear();
        WindowTally.Left.Clear();
        foreach (var popup in _open)
        {
            things.Add(popup.Body);
            if (popup.Kind == Kind.Flag) continue;
            if (WindowTally.Left.Count < 3 && !popup.Small && popup.Key.StartsWith("win.", StringComparison.Ordinal) && !WindowTally.Left.Contains(popup.Key)) WindowTally.Left.Add(popup.Key);
            else _stayed.Add(new Stay(popup.Key, popup.Ad, popup.Home, popup.Small));
        }
        // Whoever came back from a run has a virus that is rested again.
        if (_calm) { _calm = false; _spent = 0; }
        _due.Clear();
        enabled = false;
    }

    // Somebody knocked at the snail. The cousin who knows computers answers.
    internal void Knock(Vector2 at)
    {
        if (!_begun || _calm || _open.Exists(p => p.Key == "win.3")) return;
        Open(at, "win.3");
    }

    // A window that nobody has answered for a while. Something may move in.
    internal RectTransform Lonely(float age, out Vector2 size)
    {
        foreach (var popup in _open)
            if (popup.Age > age && popup.Key != "ad" && !popup.Copy && !popup.Away && !popup.Eaten)
            {
                popup.Eaten = true;
                size = popup.Size;
                return popup.Body;
            }
        size = default;
        return null;
    }

    // The next line of a group, for the windows of a level. Null when the text table has none.
    internal static string Line(string group)
    {
        int count = 0;
        while (Localization.Has("nag." + group + "." + (count + 1))) count++;
        return count == 0 ? null : "nag." + group + "." + UnityEngine.Random.Range(1, count + 1);
    }

    // ------------------------------------------------ every frame

    private void Tide(float dt)
    {
        if (!_begun || Crawling || _calm || _now < _breathUntil || _folder != null || _now - _lastClose < _t.Answer) return;
        _tide += dt;
        if (_wave < _t.WaveAt.Length)
        {
            if (_tide < _t.WaveAt[_wave]) return;
            int count = Mathf.Min(_t.Wave[_wave++], _most - _open.Count - _due.Count);
            _nextAt = _tide + Of(_t.Every);
            if (_wave - 1 == _t.StackWave && _t.Worm.Most > 0)
            {
                // The friend may finish his sentence first.
                _wormAt = _level == 1 && RunProgress.LastLevel <= 0 ? Mathf.Max(_now, _t.TalkFree) : _now;
                return;
            }
            if (_wave - 1 == _t.StackWave && count > 1)
            {
                // One joke, many times, in one line.
                string key = "win." + (UnityEngine.Random.value < .5f ? 6 : 12);
                Vector2 at = Place(Mouse());
                // Always downwards, so that every X and every title stays in sight.
                at.y = Mathf.Max(at.y, 190f - _rect.rect.height * .5f - _t.Stair.y * count);
                Open(at, key);
                Stack(at, key, -1, count - 1);
            }
            else for (int i = 0; i < count; i++) _due.Add(new Order { At = _now + i * _t.Gap, Where = Vector2.positiveInfinity, Ad = -1 });
            return;
        }
        if (_tide < _nextAt || _spent * 3 >= Of(_t.GiveUp) * 2) return;
        _nextAt = _tide + Of(_t.Every);
        Open(Vector2.positiveInfinity, null);
    }

    // ------------------------------------------------ the worm

    // Adverts that fill a large window.
    private static readonly int[] Wide = { 0, 6, 2, 7 };
    private WindowWorm _worm;
    private int _worms, _wormAd;
    private float _wormAt = float.PositiveInfinity;
    private bool _wormNow;

    // Covers the desktop: nothing else happens meanwhile.
    internal bool Crawling => _worm && _worm.Working;
    internal void CrawlNow() => _wormNow = true;

    private void Crawl()
    {
        if (_worm || _black || _folder != null) return;
        bool due = _begun && !_calm && _now >= _wormAt && _worms < _t.Worm.Most && _spent * 3 < Of(_t.GiveUp) * 2 && !(Hand && Hand.Busy);
        if (!due && !_wormNow) return;
        _wormNow = false;
        _wormAd = Wide[_worms++ % Wide.Length];
        // An open window of that kind is the first piece.
        var first = _open.Find(p => p.Key == "ad" && !p.Away && p.Age > 1f && Array.IndexOf(Wide, p.Ad) >= 0);
        if (first != null) _wormAd = first.Ad;
        _worm = WindowWorm.Come(this, _font, _t.Worm, _wormAd, first?.Home, first != null ? first.Size.x / _t.Worm.Width : 1f);
        _wormAt = _now + _t.Worm.Every;
        if (Hand && Juice.Motion > 0f) Hand.Ride(_worm);
    }

    // What it leaves behind is real, and comes even when the desktop is full.
    internal void Remain(Func<Vector2, float> when, float time)
    {
        int count = Mathf.Clamp(_most - _open.Count, _t.Worm.RealLeast, _t.Worm.RealMost);
        Vector2 half = new Vector2(Adverts[_wormAd].W * .5f + 12f, Adverts[_wormAd].H * .5f + 54f) * .5f;
        for (int i = 0; i < count; i++)
        {
            Vector2 at = Clear(Inside(Place(Mouse()), half), half);
            _due.Add(new Order { At = _now + when(at), Where = at, Key = "ad", Ad = _wormAd, Copy = true, Force = true });
        }
        _wormAt = _now + time + _t.Worm.Every;
        _breathUntil = Mathf.Max(_breathUntil, _now + time + 1.5f);
    }

    // What some of them do while they are open.
    private void Act(Popup popup, float dt)
    {
        switch (popup.Kind)
        {
            case Kind.Frozen when popup.Presses == 1 && popup.Clock > 0f:
                if ((popup.Clock -= dt) > 0f) break;
                popup.Presses = 2;
                if (popup.Bar) Destroy(popup.Bar.gameObject);
                popup.Bar = null;
                break;
            case Kind.Update when popup.Bar:
            {
                // Runs to 99, thinks, and falls back.
                float t = Mathf.Repeat(popup.Age, 7f), share = t < 3f ? Mathf.Floor(t * 8f) / 24f * .99f : t < 6f ? .99f : .12f;
                popup.Bar.sizeDelta = new Vector2((((RectTransform)popup.Bar.parent).sizeDelta.x - 6f) * share, 18f);
                break;
            }
            case Kind.Scan when popup.Bar && popup.Clock < 1f:
                popup.Clock = Mathf.Min(1f, popup.Clock + dt / 2.6f);
                popup.Bar.sizeDelta = new Vector2((((RectTransform)popup.Bar.parent).sizeDelta.x - 6f) * popup.Clock, 18f);
                int found = Mathf.RoundToInt(312f * popup.Clock * popup.Clock);
                if (found == popup.Presses && popup.Clock < 1f) break;
                popup.Presses = found;
                popup.Text.text = popup.TextWas.Replace("312", UiKit.Number(found));
                break;
            case Kind.Bounce when Juice.Motion > 0f:
            {
                if (popup.Speed == Vector2.zero) popup.Speed = new Vector2(1f, .72f) * _t.BounceSpeed;
                Vector2 room = _rect.rect.size * .5f - popup.Size * .5f, to = popup.Home + popup.Speed * dt;
                float low = 58f - room.y;
                bool side = Mathf.Abs(to.x) > room.x, end = to.y > room.y || to.y < low;
                // So close to the corner. It turns round just before.
                bool corner = Mathf.Abs(to.x) > room.x - 10f && (to.y > room.y - 10f || to.y < low + 10f);
                if (side || corner) popup.Speed.x = -popup.Speed.x;
                if (end || corner) popup.Speed.y = -popup.Speed.y;
                if (side || end || corner) { popup.Turn.Speed = 80f; Sfx.Play(Sound.Tick, .2f, .8f, 0f, true); }
                popup.Home = popup.From = new Vector2(Mathf.Clamp(to.x, -room.x, room.x), Mathf.Clamp(to.y, low, room.y));
                break;
            }
            case Kind.Sticky when popup.Age < _t.Sticks && Juice.Motion > 0f:
                popup.Home = popup.From = Inside(Mouse() + new Vector2(60f, -140f), popup.Size * .5f);
                break;
            case Kind.Shutdown:
            {
                int left = Mathf.Max(0, Mathf.CeilToInt(_t.Shutdown - popup.Clock));
                popup.Clock += dt;
                int now = Mathf.Max(0, Mathf.CeilToInt(_t.Shutdown - popup.Clock));
                if (now != left || popup.Presses == 0) popup.Title.text = popup.TitleWas + " 0:" + now.ToString("00", System.Globalization.CultureInfo.InvariantCulture);
                popup.Presses = 1;
                if (now > 0) break;
                popup.Clock = 0f;
                _black = UiKit.Box(transform, "Off", 0, 0, _rect.rect.width + 40f, _rect.rect.height + 40f, Color.black);
                _blackUntil = _now + _t.Black;
                Sfx.Play(Sound.Curse, .5f, .9f);
                break;
            }
            case Kind.Helper when !popup.Eaten && popup.Presses == 0:
                // Once, and only once: she pulls it away from the hand.
                if ((Mouse() - popup.Home - popup.Close.anchoredPosition).sqrMagnitude > 90f * 90f || popup.Age < .5f) break;
                popup.Presses = 1;
                Vector2 way = popup.Home.x > 0f ? Vector2.left : Vector2.right, was = popup.Home;
                Move(popup, way * 110f);
                popup.PushX.Value = was.x - popup.Home.x;
                Sfx.Play(Sound.Swoosh, .3f, 1.4f);
                break;
            case Kind.Cleanup when popup == _folder:
                if ((popup.Clock -= dt) <= 0f) { Unpack(); break; }
                if (!_folderFace) break;
                float full = 1f - popup.Clock / _t.FolderHolds;
                if (full > .35f && VirusArt.Get("pop_folder_full") is { } fat && _folderFace.sprite != fat) { _folderFace.sprite = fat; popup.Turn.Speed = 140f; Sfx.Play(Sound.Thud, .4f, .8f); }
                // The seams give: it swells and trembles harder and harder.
                _folderFace.rectTransform.localScale = Vector3.one * (1f + full * .35f + Mathf.Sin(popup.Age * 38f) * .05f * full * Juice.Motion);
                break;
        }
    }

    private void Update()
    {
        if (Portal.Open) return;
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
        float now = _now += dt;
        Cards(dt);
        if (_black)
        {
            _black.SetAsLastSibling();
            if (now < _blackUntil) return;
            Destroy(_black.gameObject);
            _black = null;
        }
        Tide(dt);
        Crawl();
        bool crawling = Crawling;
        if (!crawling && Juice.Motion > 0f && _open.Count > 3 && now >= _twitchAt)
        {
            _twitchAt = now + _t.Twitch;
            var one = _open[UnityEngine.Random.Range(0, _open.Count)];
            one.PushY.Speed += 260f;
            one.Turn.Speed += UnityEngine.Random.value < .5f ? 70f : -70f;
        }
        for (int i = 0; i < _due.Count; i++)
        {
            if (now < _due[i].At || _folder != null || crawling && !_due[i].Force) continue;
            var due = _due[i];
            _due.RemoveAt(i--);
            Open(due.Where, due.Key, due.Ad, due.Restored, due.Copy, due.Small, due.Force);
        }
        if (_calm && _open.Count == 0 && _leaving.Count == 0 && _spent > 0 && !_paid && now - _lastClose > 1.2f && _due.Count == 0 && Localization.Has(Flag + ".text")) Open(Vector2.zero, Flag);
        for (int i = 0; i < _open.Count; i++)
        {
            var popup = _open[i];
            popup.Age += dt;
            if (popup.Asked && popup.Age >= _t.DeafTime) { popup.Asked = false; Close(popup); i--; continue; }
            if (!crawling) Act(popup, dt);
            float t = popup.In.Step(1f, 5.5f, .5f, dt), far = 0f;
            if (popup.Away) far = popup.Clock = Mathf.Min(1f, popup.Clock + dt * 3.2f);
            far *= far;
            Vector2 at = Vector2.LerpUnclamped(popup.From, popup.Home, t) + new Vector2(popup.PushX.Step(0f, 4f, .35f, dt), popup.PushY.Step(0f, 4f, .35f, dt));
            popup.Body.localScale = new Vector3(Mathf.LerpUnclamped(.5f, 1f, t), Mathf.LerpUnclamped(.08f, 1f, t), 1f) * (1f - .97f * far);
            popup.Body.anchoredPosition = popup.Away ? Vector2.Lerp(at, popup.AwayTo, far) : at;
            popup.Body.localRotation = Quaternion.Euler(0f, 0f, popup.Turn.Step(popup.Tilt, 4f, .3f, dt) + far * 200f);
            if (!popup.Coin) continue;
            // The coin runs from the pointer, straight into the fist at the end.
            Vector2 near = popup.Coin.parent.InverseTransformPoint(Input.mousePosition);
            bool chased = (near - popup.Coin.anchoredPosition).sqrMagnitude < 90f * 90f;
            float x = Mathf.MoveTowards(popup.Coin.anchoredPosition.x, chased ? 214f : 60f, dt * (chased ? 520f : 90f));
            popup.Coin.anchoredPosition = new Vector2(x, 4f + Mathf.Abs(Mathf.Sin(x * .06f)) * 14f);
        }
        for (int i = _leaving.Count - 1; i >= 0; i--)
        {
            // Squeezed into its own X. The report folds itself and flies down to the taskbar.
            var popup = _leaving[i];
            popup.Age += dt;
            float t = Mathf.Clamp01((popup.Age - .03f) / (popup.Mail ? .5f : .11f)), k = Juice.Motion > 0f ? t * t : 1f;
            if (popup.Mail)
            {
                popup.Body.localScale = new Vector3(1f - .8f * k, 1f - .85f * k, 1f);
                popup.Body.anchoredPosition = Vector2.Lerp(popup.Home, new Vector2(popup.Home.x * .3f, -_rect.rect.height * .5f), k) + new Vector2(0f, Mathf.Sin(t * Mathf.PI) * 90f);
                popup.Body.localRotation = Quaternion.Euler(0f, 0f, 35f * k);
            }
            else
            {
                popup.Body.localScale = t <= 0f ? new Vector3(1.03f, .97f, 1f) : new Vector3(1f - .9f * k, 1f - k, 1f);
                popup.Body.anchoredPosition = popup.Home + new Vector2(popup.Size.x * .45f, popup.Size.y * .4f) * k;
            }
            if (t < 1f) continue;
            Destroy(popup.Body.gameObject);
            _leaving.RemoveAt(i);
        }
    }
}

public sealed class PopupGrip : MonoBehaviour, IDragHandler, IPointerDownHandler
{
    internal Action<Vector2, bool> Moved;
    public void OnPointerDown(PointerEventData data) => Moved?.Invoke(Vector2.zero, true);
    public void OnDrag(PointerEventData data) => Moved?.Invoke(data.delta / Mathf.Max(.01f, transform.parent.lossyScale.x), false);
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

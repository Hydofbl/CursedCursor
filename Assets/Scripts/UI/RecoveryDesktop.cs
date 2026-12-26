using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

// Keep the desktop's own wallpaper, taskbar and shortcut buttons. All program windows are made here.
// ScreensManager chooses the wallpaper and loads the save in its Start.
[DefaultExecutionOrder(100)]
public sealed class RecoveryDesktop : MonoBehaviour
{
    [Serializable]
    public class Tuning
    {
        [Header("The first minute")]
        [Tooltip("Seconds of clean desktop before the friend's window opens")] public float CleanTime = 1.4f;
        [Tooltip("Seconds until the purple block jumps, and seconds of each of its three jumps")] public float BlockAfter = 1.2f, BlockHop = .33f;
        [Tooltip("Seconds between the lock and Hansette's first message")] public float FirstWord = .4f;
        [Tooltip("The friend: seconds of typing, and of silence before it")] public float Typing = 1.1f, Breath = .8f;
        [Tooltip("The game icon jumps when nobody opens it: first after, then every so many seconds")] public float NudgeAfter = 15f, NudgeEvery = 10f;
        [Tooltip("Nobody answers the friend for so long: Hansette does it")] public float AnswerFor = 8f;
        [Header("Nobody touches anything")]
        [Tooltip("Seconds until she mixes the icons, and until she takes the pointer")] public float MixAfter = 6f, StealAfter = 12f;
        [Header("Her messages")]
        [Tooltip("Her very first sentence makes room for the next one after this")] public float FirstSay = 5f;
        [Tooltip("Seconds between two sentences, and how long one stays")] public float SayGap = 30f, SayTime = 9f;
        [Header("Windows")]
        [Tooltip("Narrowest button in the taskbar: only its picture. What has no room even then shares one button")] public float TabLeast = 48f;
        [Tooltip("Seconds until a closed window is gone")] public float Shrink = .12f;
        [Tooltip("View menu: sizes of small and large")] public float Small = .8f, Large = 1.15f;
        [Tooltip("Copies of one document at the same time")] public int Copies = 3;
        [Header("Her pointer and the rotting wallpaper")]
        public DesktopHand.Tuning Hand = new();
        public DesktopSwarm.Tuning Decay = new();
        [Header("Coins for the player who closed them all")]
        [Tooltip("Coins that fly, at least and at most, and seconds between two")] public int CoinsFrom = 6, CoinsTo = 10;
        public float CoinGap = .045f;
        [Tooltip("Speed of their spring, and how long the balance stays afterwards")] public float CoinSpring = 1.1f, CoinStay = 2.5f;
        [Header("The shadow behind the player")]
        [Tooltip("Pixels it comes nearer each time the friend's window was shut, and how often")] public float ShadowStep = 6f;
        public int ShadowSteps = 5;
        [Header("The last desktop")]
        public EndDesktop.Tuning Ending = new();
    }

    internal const string FileName = "IMG_0022.jpg";
    // The plain arrow: size of its square drawing, and the way from the tip to the middle of it.
    internal const float PointerSize = 100f;
    internal static readonly Vector2 PointerTip = new(.19f, -.31f);

    private static readonly Color32 Ink = new(17, 17, 17, 255), Blue = new(16, 68, 179, 255), Green = new(20, 111, 66, 255),
        Paper = new(242, 242, 230, 255), Ice = new(214, 228, 254, 255), Line = new(81, 121, 175, 255), Surface = new(221, 228, 234, 255),
        Lime = new(146, 216, 37, 255), Chosen = new(49, 106, 197, 255), Faint = new(110, 108, 96, 255);

    // How far the first visit and the talk with the friend have come. Gone when the game closes.
    private const int TalkEnd = 6;
    private static bool _welcomed;
    private static int _step, _reply, _near;

    private TMP_FontAsset _font;
    private Transform _desktop, _tabs, _credits;
    private RectTransform _view, _taskbar, _tasks, _corner;
    private RecoveryArt _art;
    private Image _wallpaper, _pointer;
    private Tuning _t;
    private int _level;
    private bool _fresh, _first, _intro, _leaving;
    private float _born;
    private DesktopSwarm _swarm;
    private DesktopTraces _traces;
    private PopupStorm _storm;
    private DesktopCritters _critters;
    private DesktopHand _hand;

    internal DesktopTraces Traces => _traces;
    internal PopupStorm Storm => _storm;
    // As bad as the player has seen it, like her windows.
    internal int Level => Mathf.Clamp(Mathf.Max(_level, RunProgress.Deepest + 1), 1, 4);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() { _welcomed = false; _step = _reply = _near = 0; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        SceneManager.sceneLoaded -= OnLoaded;
        SceneManager.sceneLoaded += OnLoaded;
    }

    private static void OnLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "MainMenuScene") return;
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.name != "Canvas" || !root.TryGetComponent<Canvas>(out _)) continue;
            if (!root.GetComponent<RecoveryDesktop>()) root.AddComponent<RecoveryDesktop>();
            return;
        }
    }

    private void Start()
    {
        _t = VirusTuning.I.Desktop;
        _level = GameDataManager.Instance.GetLevel();
        _desktop = transform.Find(RunProgress.Finished ? "Desktop Final" : "Desktop Level " + Mathf.Clamp(_level, 1, 3));
        _font = GetComponentInChildren<TextMeshProUGUI>(true).font;
        // Nothing shrinks on other screens, there is only more desktop.
        GetComponent<CanvasScaler>().screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        _fresh = true;
        _born = Time.unscaledTime;
        _nudge = _t.NudgeAfter;
        _muted = AudioManager.IsMuted;
        _art = Resources.Load<RecoveryArt>("RecoveryArt");
        // After a run the friend has said everything.
        if (RunProgress.LastLevel > 0 || _level > 1) { _welcomed = true; _step = TalkEnd; }
        _first = !_welcomed && !RunProgress.Finished;
        PrepareShell();
        Localization.LanguageChanged += Refresh;
        Refresh();
        _pointer = UiKit.Picture(transform, "Pointer", 0, 0, PointerSize, PointerSize, VirusArt.Get("cursor_plain"));
        var intro = transform.Find("İntro");
        var opening = intro ? intro.GetComponent<İntroController>() : null;
        if (opening && !İntroController.Played && !RunProgress.Finished)
        {
            _intro = true;
            opening.Play(block =>
            {
                _intro = false;
                _born = Time.unscaledTime;
                _block = block;
                if (_first) StartCoroutine(Arrive());
                else Destroy(block.gameObject);
            });
        }
        else if (_first) StartCoroutine(Arrive());
    }

    private void OnDestroy() => Localization.LanguageChanged -= Refresh;

    // ------------------------------------------------ wallpaper, taskbar, icons

    private static readonly string[] ShellParts = { "Taskbar", "StartMenu", "StartMenu(Opened)", "GadgetBar" };
    private readonly Sprite[] _clean = new Sprite[ShellParts.Length];
    private readonly Dictionary<string, Vector2> _homes = new();
    private int _shell;

    private void PrepareShell()
    {
        var original = transform.Find("Desktop Level 1");
        var sky = original.Find("Backgrounds").GetComponent<Image>().sprite;
        // Taken before anything is repainted: on level 2 these are the very images that change.
        var sick = transform.Find("Desktop Level 2");
        _hill = sick.Find("Backgrounds").GetComponent<Image>().sprite;
        for (int i = 0; i < ShellParts.Length; i++)
        {
            _clean[i] = original.Find(ShellParts[i]).GetComponent<Image>().sprite;
            var part = sick.Find(ShellParts[i]);
            _rotten[i] = part ? part.GetComponent<Image>().sprite : null;
        }
        if (RunProgress.Finished)
        {
            // Keep the credits and the original sound/quit actions, behind the new ending.
            var ending = _desktop.Find("Tabs");
            ending.name = "Ending";
            _desktop.Find("Icons").name = "Keepsakes";
            ending.Find("BeniOku.txt").gameObject.SetActive(false);
            _credits = ending.Find("BeniOku.txt (1)");
            var heart = _desktop.Find("Keepsakes/Heart of Null (1)");
            var shortcuts = original.Find("Icons");
            shortcuts.Find("CurseOfTheCursor").gameObject.SetActive(false);
            heart.SetParent(shortcuts, false);
            for (int i = original.childCount - 1; i > 0; --i)
            {
                var item = original.GetChild(i);
                item.SetParent(_desktop, false);
                item.SetSiblingIndex(1);
            }
            _tabs = _desktop.Find("Tabs");
            ending.SetAsLastSibling();
        }
        else _tabs = _desktop.Find(_level == 1 ? "Tabs" : "Tabs Distorted");
        _start = _tabs.Find("Start Tab");
        // The start menu belongs to the taskbar, and that lies on top of her windows.
        if (!RunProgress.Finished) _start.SetParent(_desktop, true);
        _tabOn = new bool[_tabs.childCount];

        _wallpaper = _desktop.Find("Backgrounds").GetComponent<Image>();
        _wallpaper.sprite = sky;
        _wallpaper.color = Color.white;
        _taskbar = (RectTransform)_desktop.Find("Taskbar");
        Shell(1);
        var upgrade = _desktop.Find("Icons/Upgrade.exe") ?? _desktop.Find("Icons/Upgrade.exe (Unleashed)");
        if (upgrade) upgrade.gameObject.SetActive(!RunProgress.Finished && Resources.Load<UpgradeData>("UpgradeData"));
        var old = _tabs.Find("Upgrade");
        if (old) old.gameObject.SetActive(false);
        FitDesktop();
    }

    // The bar rots with the wallpaper: first the bar and Start, then the clock.
    private void Shell(int stage)
    {
        if (stage == _shell) return;
        _shell = stage;
        for (int i = 0; i < ShellParts.Length; i++)
        {
            bool rotten = stage >= (ShellParts[i] == "GadgetBar" ? 3 : 2);
            var image = _desktop.Find(ShellParts[i]).GetComponent<Image>();
            image.sprite = rotten && _rotten[i] ? _rotten[i] : _clean[i];
            image.color = Color.white;
            if (ShellParts[i] != "GadgetBar") continue;
            // Clean: a darker blue, so the time can be white like every other word on the bar.
            if (!rotten) image.color = new Color(1f, .7f, .73f);
            foreach (var label in image.GetComponentsInChildren<TMP_Text>(true))
            {
                if (label.transform.parent != image.transform) continue;
                label.fontSize = 30f;
                label.rectTransform.anchoredPosition = new Vector2(label.rectTransform.anchoredPosition.x, -9f);
                label.color = rotten ? (Color)Ink : Color.white;
            }
            if (image.GetComponentInChildren<LanguageButton>(true) is not { } language || !language.TryGetComponent<Image>(out var face)) continue;
            face.sprite = UiKit.Sliced("taskbar button", Vector4.one * 10f, 1f);
            face.type = Image.Type.Sliced;
            face.color = new Color32(219, 219, 229, 255);
            ((RectTransform)language.transform).sizeDelta = new Vector2(50f, 42f);
            var word = language.GetComponentInChildren<TMP_Text>(true);
            word.color = Color.white;
        }
    }

    private readonly Sprite[] _rotten = new Sprite[ShellParts.Length];
    private Transform _start;

    // Taskbar, Start and clock on top of her windows. Only her pointer and her message are higher.
    private void Raise()
    {
        for (int i = 0; i < ShellParts.Length; i++)
        {
            if (ShellParts[i] == "GadgetBar" && _under) _under.SetAsLastSibling();
            _desktop.Find(ShellParts[i]).SetAsLastSibling();
        }
        if (_screw) _screw.SetAsLastSibling();
        if (_patch) _patch.SetAsLastSibling();
        _start.SetAsLastSibling();
    }

    private void OnRectTransformDimensionsChange()
    {
        if (_taskbar) FitDesktop();
    }

    // Extra width on each side, and extra height, of the authored 1920 x 1080.
    private float Wide => (((RectTransform)transform).rect.width - 1920f) * .5f;
    private float Tall => ((RectTransform)transform).rect.height - 1080f;

    private void FitDesktop()
    {
        var size = ((RectTransform)transform).rect.size;
        if (size.y <= 0) return;
        float d = Wide, inset = Tall * .5f;
        // The hill keeps its shape and covers everything.
        float cover = Mathf.Max(size.x / 1920f, size.y / 1080f);
        _wallpaper.rectTransform.sizeDelta = new Vector2(1920, 1080) * cover;
        _taskbar.anchoredPosition = new Vector2(22.6f, -511.94f - inset);
        _taskbar.sizeDelta = new Vector2(1874.8f + d * 2f, _taskbar.sizeDelta.y);
        for (int i = 1; i < ShellParts.Length; i++)
        {
            string path = ShellParts[i];
            var item = (RectTransform)_desktop.Find(path);
            if (!_homes.TryGetValue(path, out var home)) _homes[path] = home = item.localPosition;
            item.localPosition = new Vector3(home.x + (path == "GadgetBar" ? d : -d), -509.45f - inset);
        }
        _start.localPosition = new Vector3(-d, -inset);
        if (_view) _view.anchoredPosition = new Vector2(0f, Tall * .15f);
        if (_corner) _corner.anchoredPosition = new Vector2(d, -inset);
        if (_storm)
        {
            var storm = (RectTransform)_storm.transform;
            storm.anchoredPosition = Vector2.zero;
            storm.sizeDelta = ((RectTransform)_critters.transform).sizeDelta = new Vector2(1920f + d * 2f, 1080f + inset * 2f);
        }
        if (_tasks) _tasks.anchoredPosition = new Vector2(-22.6f - d, 2f);
        if (_swarm) _swarm.Fit(size, _wallpaper.rectTransform.sizeDelta);
        if (_traces) ((RectTransform)_traces.transform).anchoredPosition = new Vector2(0f, -inset);
        Shortcuts();
        _clockHome = null;
    }

    private const int ReadMeIcon = 0, TutorialIcon = 1, LogIcon = 2, LogIcon2 = 3, GameIcon = 4, HeartIcon = 5, BinIcon = 6, ShopIcon = 7, ShopIcon2 = 8, ChatIcon = 9, HerIcon = 10;
    private static readonly string[] IconNames = { "ReadMe.txt", "Tutorial.txt", "LogBook.txt", "LogBook.txt (Unleashed)", "CurseOfTheCursor", "Heart of Null", "../Geri Dönüşüm Kutusu", "Upgrade.exe", "Upgrade.exe (Unleashed)", "Messenger", "Hansette" };
    private static readonly Vector2[] IconCells = { new(86, 264), new(232, 78), new(86, 450), new(86, 450), new(232, 264), new(232, 450), new(86, 78), new(86, 636), new(86, 636), new(232, 636), new(232, 264) };
    private Vector3 _gameHome;
    private Spring _hop;
    private float _nudge;

    private readonly Transform[] _icons = new Transform[IconNames.Length];
    private Vector2 Spot(int i) => new(IconCells[i].x - 960 - Wide, 540 - IconCells[i].y + Tall * .5f);

    private Transform Icon(int i) => IconNames[i][0] == '.' ? _desktop.Find(IconNames[i].Substring(3)) : _desktop.Find("Icons/" + IconNames[i]) ?? _desktop.Find("Icons/" + IconNames[i] + " (1)");

    // Two clean icon columns in the upper left corner, on every screen shape.
    private void Shortcuts()
    {
        for (int i = 0; i < IconNames.Length; i++)
        {
            var icon = _icons[i] = Icon(i);
            if (!icon) continue;
            icon.position = transform.TransformPoint(Spot(i));
            if (i == GameIcon) _gameHome = icon.position;
            if (!icon.GetComponent<Springy>()) Springy.Add(icon, .06f);
        }
    }

    internal Transform AnyIcon()
    {
        int from = Random.Range(0, IconNames.Length);
        for (int i = 0; i < IconNames.Length; i++)
        {
            var icon = Icon((from + i) % IconNames.Length);
            if (icon && icon.gameObject.activeInHierarchy) return icon;
        }
        return null;
    }

    private static TMP_Text Caption(Transform icon)
    {
        foreach (var label in icon.GetComponentsInChildren<TMP_Text>(true)) if (label.name != "Shade") return label;
        return null;
    }

    // She renames what she owns: the file nobody read, and at last the Start button.
    private void Rename(string path, string key)
    {
        var target = _desktop.Find(path);
        var label = target ? Caption(target) : null;
        if (!label || !Localization.Has(key)) return;
        if (label.TryGetComponent<LocalizedText>(out var text)) text.enabled = false;
        label.text = Localization.Get(key);
    }

    private void Icons()
    {
        if (!RunProgress.Finished && RunProgress.SessionLosses >= 4) Rename("Icons/ReadMe.txt", "desktop.readme.late");
        if (!RunProgress.Finished && RunProgress.SessionLosses >= 7) Rename("StartMenu", "hans.name");
        if (!RunProgress.Finished && !Icon(ChatIcon))
        {
            // The friend had no icon of his own, and a closed window needs a way back.
            var icon = UiKit.Picture(_desktop.Find("Icons"), IconNames[ChatIcon], 0, 0, 92, 92, _art.Messenger);
            icon.raycastTarget = true;
            Text(icon.transform, 0, -70, 134, 30, "Messenger", 20, Color.white, TextAlignmentOptions.Center);
            Shortcuts();
        }
        Opens(ReadMeIcon, () => { Show(_docs[0]); GameEventsManager.instance.ReadMeOpened(); });
        Opens(TutorialIcon, Tutorial);
        Opens(LogIcon, () => Show(_docs[2]));
        Opens(LogIcon2, () => Show(_docs[2]));
        Opens(BinIcon, () => Show(_bin));
        Opens(HeartIcon, null);
        if (RunProgress.Finished)
        {
            // Everything is clean again. One icon is still here, and it cannot be opened.
            if (!Icon(HerIcon))
            {
                var her = UiKit.Picture(_desktop.Find("Icons"), IconNames[HerIcon], 0, 0, 92, 92, VirusArt.Get("hans icon"));
                her.raycastTarget = true;
                Text(her.transform, 0, -70, 134, 30, "Hansette", 20, Color.white, TextAlignmentOptions.Center);
                Shortcuts();
            }
            Opens(HerIcon, () => Notice("Hansette", "menu.inUse"));
            return;
        }
        Opens(GameIcon, () => Show(_launcher));
        Opens(ChatIcon, () => Show(_chat));
        _chat.From = Icon(ChatIcon);
        Opens(ShopIcon, () => Show(_shop));
        Opens(ShopIcon2, () => Show(_shop));
    }

    // act: what a double click does. None keeps the old behaviour of the icon.
    private void Opens(int i, Action act)
    {
        var icon = Icon(i);
        if (!icon) return;
        if (!icon.TryGetComponent<DesktopIcon>(out var click)) click = icon.gameObject.AddComponent<DesktopIcon>();
        click.Open = act;
        click.Over = on => Eaten(icon, on);
        if (act != null && icon.TryGetComponent<DoubleClick>(out var old)) old.enabled = false;
    }

    private RectTransform _eaten;

    // A name full of question marks was somebody's meal.
    private void Eaten(Transform icon, bool on)
    {
        if (_eaten) _eaten.gameObject.SetActive(false);
        var label = on && _corner ? Caption(icon) : null;
        if (!label || !label.text.Contains("??") || !Localization.Has("tip.eaten")) return;
        if (!_eaten) _eaten = UiKit.Tip(_corner, _font, Localization.Get("tip.eaten"));
        _eaten.gameObject.SetActive(true);
        _eaten.anchoredPosition = (Vector2)_corner.InverseTransformPoint(icon.position) + new Vector2(44f, -8f);
    }

    private static readonly Vector3[] Around = { new(1.5f, -2f), new(-2f, -1.5f), new(2f, 1.5f), new(-1.5f, 2f) };

    // White names with a thin dark shadow, blue behind the chosen one, as on the real thing.
    private IEnumerator Dress()
    {
        yield return null;
        var model = Icon(TutorialIcon) ? Caption(Icon(TutorialIcon)) : null;
        // A broken wallpaper needs a dark edge all around the names.
        bool all = !RunProgress.Finished && RunProgress.Deepest > 0;
        for (int i = 0; i < IconNames.Length; i++)
        {
            var icon = Icon(i);
            var label = icon ? Caption(icon) : null;
            if (!label) continue;
            for (int k = icon.childCount - 1; k >= 0; k--) if (icon.GetChild(k).name == "Shade") Destroy(icon.GetChild(k).gameObject);
            // The icons made here look like the ones of the scene.
            if (i is ChatIcon or HerIcon && model)
            {
                label.enableAutoSizing = model.enableAutoSizing;
                label.fontSizeMin = model.fontSizeMin;
                label.fontSizeMax = model.fontSizeMax;
                label.font = model.font;
                label.fontSharedMaterial = model.fontSharedMaterial;
                label.fontStyle = model.fontStyle;
                label.fontWeight = model.fontWeight;
                label.fontSize = model.fontSize;
                label.alignment = model.alignment;
            }
            // Neighbours must not touch.
            if (label.rectTransform.rect.width > 134f) label.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 134f);
            label.color = Color.white;
            for (int k = 0; k < (all ? Around.Length : 1); k++)
            {
                var shade = Instantiate(label, icon);
                shade.name = "Shade";
                shade.color = new Color(0f, 0f, 0f, .9f);
                shade.raycastTarget = false;
                shade.transform.SetSiblingIndex(label.transform.GetSiblingIndex());
                shade.transform.localPosition = label.transform.localPosition + Around[k];
            }
            if (!icon.TryGetComponent<DesktopIcon>(out var click)) continue;
            label.ForceMeshUpdate();
            var bounds = label.textBounds;
            if (!click.Mark) click.Mark = UiKit.Box(icon, "Chosen", 0, 0, 10, 10, Chosen).GetComponent<Image>();
            click.Mark.transform.SetSiblingIndex(0);
            click.Mark.transform.localPosition = label.transform.localPosition + bounds.center;
            click.Mark.rectTransform.sizeDelta = new Vector2(bounds.size.x + 10f, bounds.size.y + 4f);
            click.Mark.enabled = false;
        }
    }

    // ------------------------------------------------ everything that has words

    private readonly HashSet<string> _wereOpen = new(StringComparer.Ordinal), _wereKept = new(StringComparer.Ordinal);

    private void Refresh()
    {
        Rebuild();
        foreach (var pane in _panes) if (!pane.Open) pane.Body.gameObject.SetActive(false);
    }

    private void Rebuild()
    {
        _wereOpen.Clear();
        _wereKept.Clear();
        bool again = _view;
        if (_view)
        {
            foreach (var pane in _panes)
            {
                if (pane.Temp) continue;
                if (pane.Open) _wereOpen.Add(pane.Id);
                if (pane.Kept) _wereKept.Add(pane.Id);
            }
            _view.gameObject.SetActive(false);
            _tasks.gameObject.SetActive(false);
            Destroy(_view.gameObject);
            Destroy(_tasks.gameObject);
            if (_corner) Destroy(_corner.gameObject);
            _panes.Clear();
            _plates.Clear();
            _group = null;
            _tally = null;
            _list = null;
        }
        _view = Rect(_desktop, "Recovery", 0, 0, 1920, 1080);
        _tasks = Rect(_taskbar, "Running", -22.6f, 2, 0, 0);
        _popsChanged = true;
        if (RunProgress.Finished)
        {
            _view.SetSiblingIndex(2);
            FitDesktop();
            Ending();
            Documents();
            Icons();
            StartCoroutine(Dress());
            Restore(again);
            return;
        }

        // Below the scene's own dialogs, above every icon.
        _view.SetSiblingIndex(_tabs.GetSiblingIndex());
        if (!_swarm)
        {
            _swarm = Rect(_desktop, "Rot", 0, 0, 0, 0).gameObject.AddComponent<DesktopSwarm>();
            _traces = Rect(_desktop, "Traces", 0, 0, 1920, 1080).gameObject.AddComponent<DesktopTraces>();
        }
        _corner = Rect(_desktop, "Corner", 0, 0, 1920, 1080);
        _swarm.transform.SetSiblingIndex(1);
        _traces.transform.SetSiblingIndex(2);
        // Her windows lie on top of everything except her own message.
        if (!_storm)
        {
            _storm = Rect(_desktop, "Storm", 0, 0, 0, 0).gameObject.AddComponent<PopupStorm>();
            _critters = Rect(_desktop, "Critters", 0, 0, 0, 0).gameObject.AddComponent<DesktopCritters>();
            _critters.Build(_storm, () => !_welcomed);
            _storm.Changed += () => _popsChanged = true;
            _storm.Paid += (from, coins) => StartCoroutine(Pay(from, coins));
            _storm.Free = () => _swarm ? _swarm.Reserved : null;
            _storm.Avoid = () => _shop != null && _shop.Open ? _shop.Body : null;
            _storm.Build(_font, _level, (key, value) => Say(key, value, key is "say.clear" or "say.close2"),
                () => LauncherOpen ? _play : _chat != null && _chat.Open ? _enter : null, () => _hand && _hand.Showing);
        }
        _critters.transform.SetAsLastSibling();
        _storm.transform.SetAsLastSibling();
        Raise();
        _corner.SetAsLastSibling();
        Way();
        // Lost ground stays lost: the wallpaper shows the furthest level ever reached.
        _swarm.Set(RunProgress.Deepest + 1, _hill, _font, _t.Decay);
        _traces.Build(_fresh && RunProgress.LastLoss);
        FitDesktop();
        Shell(_swarm.Old);
        Messenger();
        if (_level > 1) Viewer(0);
        Documents();
        if (Resources.Load<UpgradeData>("UpgradeData")) Shop();
        Launcher();
        Toast();
        Icons();
        StartCoroutine(Dress());
        if (again) Restore(true);
        else if (!_first)
        {
            // Back from a run: the way in is open, and after a loss also the shop.
            Keep(_chat);
            if (RunProgress.LastLoss && _shop != null) Show(_shop);
            Show(_launcher);
            _storm.Begin();
        }
        if (!_first || again && _welcomed) Greet();
        _fresh = false;
        if (_welcomed && _level == 1) Continue();
    }

    private Sprite _hill;

    private void Greet()
    {
        if (Juice.Motion > 0f) _storm.Hand = _hand = DesktopHand.Come(this, _corner, _font, _t.Hand);
    }

    private void Restore(bool again)
    {
        if (!again) return;
        for (int i = 0; i < _panes.Count; i++)
        {
            var pane = _panes[i];
            if (_wereOpen.Contains(pane.Id))
            {
                // Built again in front of the player: that is not a new visit for the shadow.
                if (pane == _chat) _seen = false;
                Show(pane);
                pane.T.Value = 1f;
            }
            else if (_wereKept.Contains(pane.Id)) Keep(pane);
        }
    }

    // ------------------------------------------------ the first visit

    private RectTransform _block, _lock;
    private Coroutine _talk;

    private static IEnumerator Pause(float seconds)
    {
        for (; seconds > 0f; seconds -= Mathf.Min(Time.unscaledDeltaTime, .05f)) yield return null;
    }

    // Clean desktop, the friend's window, and then the block from the loading bar finds the photo.
    private IEnumerator Arrive()
    {
        if (_block) _block.SetAsLastSibling();
        yield return Pause(_t.CleanTime);
        if (_leaving) yield break;
        Show(_chat);
        // The virus does not wait for anybody: it starts with the friend's first line.
        _storm.Begin();
        yield return Pause(_t.BlockAfter);
        if (_block && Juice.Motion > 0f)
        {
            Vector3 from = _block.position;
            for (int hop = 0; hop < 3 && _block; hop++)
            {
                Vector3 a = _block.position;
                Sfx.Play(Sound.Tick, .3f, .7f + hop * .15f);
                for (float t = 0f; t < _t.BlockHop && _block && _lock; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
                {
                    float k = t / _t.BlockHop;
                    // The window may be moved while it jumps.
                    Vector3 b = Vector3.Lerp(from, _lock.position, (hop + 1) / 3f);
                    _block.position = Vector3.Lerp(a, b, k) + Vector3.up * (Mathf.Sin(k * Mathf.PI) * 90f * transform.lossyScale.y);
                    // Long in the air, flat at both ends.
                    float stretch = Mathf.Abs(Mathf.Cos(k * Mathf.PI)) * .3f - .15f;
                    _block.localScale = new Vector3(1f + stretch, 1f - stretch, 1f) * (1f + (hop + k) * .5f);
                    yield return null;
                }
                yield return Pause(.06f);
            }
        }
        if (_block) Destroy(_block.gameObject);
        if (_leaving) yield break;
        _welcomed = true;
        _way.gameObject.SetActive(true);
        _way.GetComponent<Springy>().Knock(3f);
        if (_lock)
        {
            _lock.gameObject.SetActive(true);
            _lock.GetComponent<Springy>().Knock(5f, 260f);
        }
        Sfx.Play(Sound.Door, .4f, 1.4f);
        yield return Pause(_t.FirstWord);
        if (_leaving) yield break;
        Continue();
        Say("hans.first", null, true);
        _toastUntil = _nextSay = Time.unscaledTime + _t.FirstSay;
        yield return Pause(2f);
        if (!_leaving && !_hand) Greet();
    }

    private void Continue()
    {
        if (_talk != null) StopCoroutine(_talk);
        _talk = _step < TalkEnd ? StartCoroutine(Talk()) : null;
    }

    // 1 the photo, 2 the question, 3 the player's answer, 4 to 6 the friend again.
    private static string Spoken(int step) => step switch
    {
        1 => "sirac.1", 2 => "sirac.2", 3 => _reply == 2 ? "sirac.2.b2" : "sirac.2.b1", 4 => "sirac.3", 5 => "sirac.4", _ => "sirac.5"
    };

    private IEnumerator Talk()
    {
        while (_step < TalkEnd)
        {
            if (_step == 2)
            {
                foreach (var button in _answers) button.SetActive(true);
                float wait = _t.AnswerFor;
                while (_reply == 0)
                {
                    if (_chat.Open && !_storm.Hangs && (wait -= Mathf.Min(Time.unscaledDeltaTime, .05f)) <= 0f)
                    {
                        // Somebody else answers in the player's name. If she cannot get there, the answer still comes.
                        if (Juice.Motion <= 0f || wait < -6f) _reply = 1;
                        else if (_hand && !_hand.Pressing) _hand.Press(_answers[0].transform, () => { if (_reply == 0) _reply = 1; });
                    }
                    yield return null;
                }
                foreach (var button in _answers) button.SetActive(false);
            }
            else
            {
                yield return Pause(_t.Breath);
                while (!_chat.Open || _storm.Hangs) yield return null;
                _typing.SetActive(true);
                yield return Pause(_t.Typing);
                _typing.SetActive(false);
                while (!_chat.Open || _storm.Hangs) yield return null;
            }
            _step++;
            Say(Localization.Get(Spoken(_step)), _step == 3);
            Sfx.Play(_step == 3 ? Sound.Tick : Sound.Message, .35f);
            if (_step is 2 or 4)
            {
                // A hard cut in front of the player's eyes: there she is, and later her hand is on the shoulder.
                Shadow();
                if (_shadow) Sfx.Play(Sound.Curse, .4f, _step == 2 ? .6f : .5f);
            }
            if (_step == TalkEnd) Hop();
        }
        _talk = null;
    }

    // Once level 2 of this run is behind the player, nobody stands in the photo any more. A new run starts with her in it again:
    // the friend asks about her.
    private static bool Escaped => RunProgress.Finished || GameDataManager.Instance && GameDataManager.Instance.GetLevel() >= 3;

    // Somebody stands behind the player from the moment the friend asks about it, and a little nearer each time
    // the window was shut.
    private void Shadow()
    {
        if (!_shadow) return;
        bool hand = _step >= 4;
        float near = _near * _t.ShadowStep;
        _shadow.sprite = VirusArt.Get(hand ? "photo_shadow_2" : "photo_shadow_1");
        _shadow.enabled = _shadow.sprite && _step >= 2;
        _shadow.rectTransform.anchoredPosition = Vector2.left * near;
        // The drawing with the hand ends at the edge of the photo. What it leaves behind is filled up.
        _shadowRest.enabled = hand && near > 0f && _shadow.sprite;
        _shadowRest.rectTransform.sizeDelta = new Vector2(near + 1f, PhotoSize * .36f);
        _shadowRest.rectTransform.anchoredPosition = new Vector2(PhotoSize * .5f - near * .5f, PhotoSize * (.5f - .616f));
    }

    private void Hop()
    {
        if (Juice.Motion <= 0f) return;
        _hop.Speed = 760f;
        var icon = Icon(GameIcon);
        if (icon) icon.GetComponent<Springy>().Knock(1.6f, 90f);
        Sfx.Play(Sound.Tick, .25f, 1.2f, 0f, true);
    }

    // ------------------------------------------------ the friend's window

    private Pane _chat;
    private bool _seen;
    private RectTransform _enter, _log, _chatPhoto;
    private const float PhotoSize = 296f;
    private Image _shadow, _shadowRest;
    private GameObject _typing;
    private GameObject[] _answers;
    private float _logEnd;
    private RectTransform _lockTip;
    private float _lockTipTime;

    private void Messenger()
    {
        const float w = 760f, h = 620f;
        bool opening = _level == 1;
        string contact = Localization.Get("recovery.contact"), sender = _level <= 2 ? contact : "Hansette";
        var chat = Program("Messenger", 1080, 190, w, h, sender, _art.Messenger, Ice, () => Hide(_chat), () => Close(_chat));
        _chat = Hold(chat, "chat", sender, _art.Messenger, Icon(ChatIcon));

        _chatPhoto = Print(chat, -205, 84, 296);
        _shadow = _shadowRest = null;
        _lock = _lockTip = null;
        if (!Escaped)
        {
            // Layers of their own: nobody paints on the photo.
            _shadow = UiKit.Picture(_chatPhoto, "Behind you", 0, 0, PhotoSize, PhotoSize, null);
            _shadowRest = UiKit.Box(_chatPhoto, "Behind you too", 0, 0, 0, 0, new Color32(9, 6, 11, 255)).GetComponent<Image>();
            Shadow();
        }
        var photo = Clickable(Box(_chatPhoto, "Touch", 0, 0, 296, 296, Color.clear));
        if (opening)
        {
            _lock = UiKit.Picture(chat, "Lock", -78, -40, 84, 96, VirusArt.Get("badge_lock")).rectTransform;
            Springy.Add(_lock, 0f, .02f);
            _lock.gameObject.SetActive(_welcomed);
            _lockTip = UiKit.Tip(chat, _font, Localization.Get("tip.lock"));
            _lockTip.anchoredPosition = new Vector2(-190f, -96f);
            _lockTip.gameObject.SetActive(false);
            photo.onClick.AddListener(() =>
            {
                if (!_welcomed || !_lock) return;
                _lock.GetComponent<Springy>().Knock(2f, 320f);
                Sfx.Play(Sound.Tick, .4f, .6f);
                _lockTip.gameObject.SetActive(true);
                _lockTipTime = 2.2f;
                Say("say.lock");
            });
        }
        else photo.onClick.AddListener(() => Show(_viewer));
        Text(chat, -205, -86, 300, 34, FileName, 24, Ink, TextAlignmentOptions.Center);

        // The empty shoulder: what stood there is behind the friend now.
        float face = opening ? 88f : 128f;
        // Everything on the right begins at the same line, clear of the photo and its lock.
        const float edge = -21f;
        float px = edge + face * .5f + 3f;
        Box(chat, "Portrait rim", px, 172, face + 12, face + 12, Line);
        var frame = Box(chat, "Portrait", px, 172, face + 6, face + 6, Color.white).rectTransform;
        frame.gameObject.AddComponent<RectMask2D>();
        if (Escaped)
        {
            Picture(frame, "Sky", 0, 0, face, face, _wallpaper.sprite);
            float reach = face * (_level <= 2 ? 1f : 1.25f);
            var shade = Picture(frame, "Escaped shadow", face * .2f, face * .06f, reach, reach, ShadowArt.Sprite);
            if (Juice.Motion > 0f) Springy.Add(shade, 0f, .03f);
        }
        Picture(frame, "Friend", Escaped ? face * -.09f : 0f, 0, face, face, _art.Avatar);
        float left = px + face * .5f + 20f, room = 356f - left;
        Text(chat, left + room * .5f, 196, room, 46, sender, 34, Ink, TextAlignmentOptions.Left, true);
        var light = Box(chat, "Presence", left + 12, 156, 22, 22, Green);
        Box(light.transform, "Light", 0, 0, 16, 16, Lime);
        Text(chat, left + room * .5f + 18, 156, room - 36, 36, Localization.Get("recovery.online"), 24, Ink);

        const float logW = 383f, logH = 216f, logX = edge + logW * .5f;
        float logY = opening ? 0f : -16f;
        Box(chat, "Talk rim", logX, logY, logW + 6, logH + 6, Line);
        _log = Box(chat, "Talk", logX, logY, logW, logH, Color.white).rectTransform;
        _log.gameObject.AddComponent<RectMask2D>();
        _lines.Clear();
        _logEnd = 0f;
        var typing = Text(chat, logX, -128, logW, 32, Localization.Get("sirac.typing"), 22, Faint);
        _typing = typing.gameObject;
        _typing.SetActive(false);
        if (opening)
        {
            _answers = new GameObject[2];
            for (int i = 0; i < 2; i++)
            {
                int answer = i + 1;
                var button = UiKit.XpButton(chat, _font, "Answer", i == 0 ? edge + logW - 313f : edge + logW - 115f, -168, i == 0 ? 150 : 230, 50, Localization.Get("sirac.2.b" + answer), 24);
                button.onClick.AddListener(() => _reply = answer);
                _answers[i] = button.gameObject;
                _answers[i].SetActive(false);
            }
            if (_step == 0) { _step = 1; }
            for (int i = 1; i <= _step; i++) Say(Localization.Get(Spoken(i)), i == 3);
            if (RunProgress.Files > 0) StarterShield(chat);
            else Text(chat, -145, -248, 430, 76, Localization.Get("recovery.guide"), 26, Ink);
        }
        else
        {
            Say(Localization.Get(_level == 2 ? "recovery.reply" : _level == 3 ? "recovery.hijack" : "recovery.last"), false);
            Text(chat, -205, -128, 300, 34, Localization.Format("recovery.files", RunProgress.Files), 24, Ink, TextAlignmentOptions.Center);
            Text(chat, -145, -232, 430, 38, Localization.Format("recovery.access", RunProgress.Corruption), 26, Ink);
            Text(chat, -145, -268, 430, 38, Localization.Get("recovery.cost"), 24, Ink);
        }
        var launch = Button(chat, "Launch", w / 2 - 155, 62 - h / 2, 248, 76, opening
            ? Localization.Get("recovery.play") : Localization.Format("recovery.continue", _level));
        launch.onClick.AddListener(ScenesManager.Instance.LoadSavedLevel);
        _enter = (RectTransform)launch.transform;
    }

    private readonly List<RectTransform> _lines = new();

    // The newest line stands at the bottom, the older ones move up.
    private void Say(string text, bool own)
    {
        float room = _log.rect.width - 24f, wide = room - 48f;
        // The way the old messengers wrote it: a name, a colon, the words.
        var bubble = Rect(_log, "Line", 0, 0, 10, 10);
        text = "<b><color=" + (own ? "#8A1230" : "#1F4FC4") + ">" + Localization.Get(own ? "chat.you" : "recovery.contact") + ":</color></b> " + text;
        var label = UiKit.Label(bubble, _font, text, 0, 0, wide, 40, 24, Ink, TextAlignmentOptions.Left);
        Vector2 size = label.GetPreferredValues(text, wide, 0f);
        size.x = Mathf.Min(size.x + 2f, wide);
        label.rectTransform.sizeDelta = size;
        bubble.sizeDelta = size + new Vector2(8f, 4f);
        float half = _log.rect.height * .5f, high = bubble.sizeDelta.y;
        bubble.anchoredPosition = new Vector2(-_log.rect.width * .5f + 12f + bubble.sizeDelta.x * .5f, half - 8f - _logEnd - high * .5f);
        _lines.Add(bubble);
        _logEnd += high + 6f;
        float over = _logEnd + 10f - _log.rect.height;
        if (over > 0f)
        {
            foreach (var line in _lines) line.anchoredPosition += Vector2.up * over;
            _logEnd -= over;
        }
        Springy.Add(bubble, 0f).Knock(1.5f);
    }

    private void StarterShield(Transform chat)
    {
        var strip = Box(chat, "Starter shield", -145, -248, 430, 66, Color.clear);
        var shield = Clickable(strip);
        Box(strip.transform, "Outline", -190, 0, 32, 32, Ink);
        Box(strip.transform, "Checkbox", -190, 0, 26, 26, Color.white);
        var tick = Rect(strip.transform, "Check", -190, 0, 30, 30);
        Box(tick, "Short", -6, -2, 13, 6, Green).transform.localRotation = Quaternion.Euler(0, 0, -45);
        Box(tick, "Long", 4, 1, 22, 6, Green).transform.localRotation = Quaternion.Euler(0, 0, 52);
        tick.gameObject.SetActive(RunProgress.StartShield);
        Text(strip.transform, 22, 0, 368, 58, Localization.Get("recovery.shield"), 25, Ink);
        shield.onClick.AddListener(() =>
        {
            RunProgress.StartShield = !RunProgress.StartShield;
            tick.gameObject.SetActive(RunProgress.StartShield);
        });
    }

    // ------------------------------------------------ windows

    private sealed class Pane
    {
        // Kept: it has a tab. Temp: gone for good when it is closed.
        public string Id, Title, Group;
        public RectTransform Body;
        public Plate Tab;
        public Sprite Icon;
        public Transform From;
        public Vector2 Home, Origin, Before;
        public bool Open, Kept, Temp, ByIcon, Full;
        public float Wait, Zoom = 1f;
        public Spring T, Size = new() { Value = 1f };
        public Func<int, Pane> Copy;
    }

    private sealed class Plate
    {
        public RectTransform Body, Edge, Face;
        public TMP_Text Name;
        // Hers: one of the virus windows, with its id there. Born: when it started to blink.
        public bool Icon, Placed, Hers, Lit, Painted;
        public int Id;
        public float Width, Born;
        public Spring X, W;
    }

    private const float TabWidth = 284f;
    private readonly List<Pane> _panes = new();
    private readonly List<Plate> _plates = new();
    private Pane _launcher, _shop, _viewer, _bin;
    private readonly Pane[] _docs = new Pane[3];
    // Where her pointer has carried the launcher.
    internal Vector2 Push;
    internal float PushTilt;
    private Spring _backX, _backY, _backTurn;
    private bool _pushed, _frozen;
    private bool[] _tabOn;

    internal RectTransform LauncherBody => _launcher?.Body;
    internal bool LauncherOpen => _launcher != null && _launcher.Open;

    // near: the pointer is close, so the window waits where it is.
    internal void Release(bool near)
    {
        _backX = new Spring { Value = Push.x };
        _backY = new Spring { Value = Push.y };
        _backTurn = new Spring { Value = PushTilt };
        _pushed = true;
        _frozen = near;
    }

    // Places a rectangle given in pixels from the top left corner of the 1920 x 1080 desktop.
    private RectTransform At(string id, float x, float y, float w, float h) => Rect(_view, id, x + w / 2 - 960, 540 - y - h / 2, w, h);

    // A window of the artist with its two buttons. "_" keeps the tab, X does not.
    private RectTransform Program(string id, float x, float y, float w, float h, string title, Sprite icon, Color paper, Action hide, Action close, string frame = "literally bos frame")
    {
        var window = At(id, x, y, w, h);
        window.gameObject.AddComponent<Image>().color = Color.clear;
        UiKit.Window(window, "Window", 0, 0, w, h, frame, .5f, paper);
        if (icon) UiKit.Picture(window, "Icon", -w / 2 + 42, h / 2 - 30, 42, 42, icon);
        float left = icon ? 74f : 28f, room = w - left - (hide != null ? 114f : 66f);
        UiKit.Fit(UiKit.Title(window, _font, title, -w / 2 + left + room / 2, h / 2 - 28, room, 44, 30, Color.white, TextAlignmentOptions.Left), 20f);
        var cross = Picture(window, "Close", w / 2 - 32, h / 2 - 30, 42, 42, VirusArt.Get("X BUT"));
        Clickable(cross).onClick.AddListener(() => close());
        Springy.Add(cross, .1f);
        if (hide == null) return window;
        var small = UiKit.Round(window, "Minimise", w / 2 - 80, h / 2 - 30, 42, 42, 8, Color.white);
        UiKit.Round(small, "Face", 0, 0, 37, 37, 6, new Color32(43, 98, 222, 255));
        UiKit.Box(small, "Line", -4, -9, 17, 5, Color.white);
        Clickable(small.GetComponent<Image>()).onClick.AddListener(() => hide());
        Springy.Add(small, .1f);
        return window;
    }

    private Pane Hold(RectTransform window, string id, string title, Sprite icon, Transform from)
    {
        var pane = new Pane { Body = window, Id = id, Group = id, Title = title, Icon = icon, From = from, Home = window.anchoredPosition };
        pane.Origin = pane.Home + Vector2.down * 60f;
        _panes.Add(pane);
        if (window.TryGetComponent<Image>(out var back))
        {
            back.raycastTarget = true;
            window.gameObject.AddComponent<PopupGrip>().Moved = (delta, down) =>
            {
                if (down) Focus(pane);
                Vector2 room = ((RectTransform)transform).rect.size * .5f, to = pane.Home + delta;
                float up = window.sizeDelta.y * .5f * pane.Zoom;
                // The title bar stays within reach.
                pane.Home = new Vector2(Mathf.Clamp(to.x, -room.x, room.x), Mathf.Clamp(to.y, 90f - room.y - up, room.y - up));
            };
        }
        // Stays active while it is filled, or text cannot be measured. Refresh hides it before the frame is drawn.
        return pane;
    }

    private void Focus(Pane pane)
    {
        pane.Body.SetAsLastSibling();
        Front(true);
    }

    // The scene's own dialogs or the new windows on top, whatever was opened last.
    private void Front(bool ours)
    {
        int own = _view.GetSiblingIndex(), other = _tabs.GetSiblingIndex();
        if (own > other != ours) _view.SetSiblingIndex(other);
    }

    private void Show(Pane pane)
    {
        if (pane == null || !pane.Body) return;
        if (!pane.Open)
        {
            if (pane == _chat)
            {
                if (_seen && !_fresh) _near = Mathf.Min(_t.ShadowSteps, _near + 1);
                _seen = true;
                Shadow();
            }
            pane.ByIcon = !pane.Kept;
            pane.Open = true;
            pane.T.Speed = 0f;
            if (Juice.Motion <= 0f) pane.T.Value = 1f;
            Keep(pane);
            pane.Tab.Body.GetComponent<Springy>().Knock(1.6f);
            if (!_fresh) Sfx.Play(Sound.Tick, .3f, 1.1f);
        }
        if (pane == _bin) Fill();
        Move(pane, 0f);
        Focus(pane);
        if (pane == _launcher && _play) _play.GetComponent<Button>().Select();
    }

    // Running, with a tab, whether it is seen or not.
    private void Keep(Pane pane)
    {
        if (pane == null || pane.Kept) return;
        pane.Kept = true;
        pane.Tab = Tab(pane.Title, pane.Icon, () =>
        {
            if (!pane.Open) Show(pane);
            else if (pane.Body.GetSiblingIndex() == _view.childCount - 1) Hide(pane);
            else Focus(pane);
        });
        // Programs stand before her windows.
        _plates.Remove(pane.Tab);
        int first = _plates.FindIndex(p => p.Hers);
        _plates.Insert(first < 0 ? _plates.Count : first, pane.Tab);
    }

    private void Hide(Pane pane)
    {
        if (!pane.Open) return;
        pane.Open = pane.ByIcon = false;
        pane.T.Speed = 1.6f;
        if (Juice.Motion <= 0f) pane.T.Value = 0f;
        Sfx.Play(Sound.Tick, .3f, .9f);
        pane.Tab.Body.GetComponent<Springy>().Knock(-1.6f);
    }

    private void Close(Pane pane)
    {
        if (!pane.Kept) return;
        pane.ByIcon = pane.From;
        pane.Open = pane.Kept = false;
        if (Juice.Motion <= 0f) pane.T.Value = 0f;
        _plates.Remove(pane.Tab);
        Destroy(pane.Tab.Body.gameObject);
        pane.Tab = null;
        Sfx.Play(Sound.Tick, .4f);
    }

    // Into the tab or the icon and out again: one spring for both ways, so a window never just appears.
    private void Move(Pane pane, float dt)
    {
        if (pane.Wait > 0f) pane.Wait -= dt;
        float t = pane.T.Value;
        if (!pane.Open && !pane.Kept) t = pane.T.Value = Mathf.MoveTowards(t, 0f, dt / Mathf.Max(.01f, _t.Shrink));
        else if (pane.Wait <= 0f) t = pane.T.Step(pane.Open ? 1f : 0f, pane.Open ? 3.6f : 5.5f, pane.Open ? .78f : .95f, dt);
        bool shown = pane.Open || t > .04f;
        if (pane.Body.gameObject.activeSelf != shown) pane.Body.gameObject.SetActive(shown);
        if (pane.Tab != null)
        {
            Press(pane.Tab, pane.Open);
        }
        float zoom = pane.Size.Step(pane.Zoom, 4.5f, .75f, dt);
        if (Juice.Motion <= 0f) zoom = pane.Size.Value = pane.Zoom;
        if (!shown) return;
        if (pane.ByIcon && pane.From) pane.Origin = pane.Body.parent.InverseTransformPoint(pane.From.position);
        else if (pane.Tab != null) pane.Origin = pane.Body.parent.InverseTransformPoint(pane.Tab.Body.position);
        Vector2 at = Vector2.LerpUnclamped(pane.Origin, pane.Home, t);
        float turn = 0f;
        if (pane == _launcher) { at += Push; turn = PushTilt; }
        pane.Body.anchoredPosition = at;
        // The width arrives a little before the height.
        pane.Body.localScale = new Vector3(Mathf.Max(.02f, Mathf.LerpUnclamped(.25f, 1f, t)) * zoom, Mathf.Max(.02f, Mathf.LerpUnclamped(.04f, 1f, t)) * zoom, 1f);
        pane.Body.localRotation = Quaternion.Euler(0f, 0f, turn);
    }

    private Plate Tab(string name, Sprite icon, Action act)
    {
        var tab = Box(_tasks, "Task " + name, 0, 0, TabWidth, TabHeight, Color.clear);
        var plate = new Plate { Body = tab.rectTransform, Icon = icon, Width = 0f };
        // The artist's own taskbar button. Its picture alone would leave white letters too little contrast.
        var edge = Box(tab.transform, "Edge", 0, 0, TabWidth, TabHeight, TabUp);
        edge.sprite = UiKit.Sliced("taskbar button", Vector4.one * 10f, 1f);
        edge.type = Image.Type.Sliced;
        plate.Edge = edge.rectTransform;
        plate.Face = Rect(tab.transform, "Face", 0, 0, 0, 0);
        if (icon) UiKit.Picture(plate.Face, "Icon", 0, 0, 32, 32, icon);
        plate.Name = Text(plate.Face, 0, 0, TabWidth - 68, 40, name, TabLetters, Color.white);
        plate.Name.enableAutoSizing = false;
        plate.Name.fontSize = TabLetters;
        plate.Name.textWrappingMode = TextWrappingModes.NoWrap;
        plate.Name.overflowMode = TextOverflowModes.Ellipsis;
        var button = Clickable(tab);
        button.targetGraphic = edge;
        var colors = button.colors;
        colors.normalColor = colors.selectedColor = new Color(.93f, .93f, .93f);
        colors.highlightedColor = Color.white;
        button.colors = colors;
        button.onClick.AddListener(() => act());
        Springy.Add(tab, .03f);
        _plates.Add(plate);
        return plate;
    }

    private const float TabHeight = 46f, TabLetters = 24f;
    private static readonly Color32 TabUp = new(236, 236, 246, 255), TabDown = new(140, 150, 194, 255);

    // Pressed in while its window is in front: the light comes from below, and what stands on it goes down with it.
    private static void Press(Plate plate, bool down)
    {
        var edge = plate.Edge.GetComponent<Image>();
        edge.color = down ? TabDown : TabUp;
        plate.Edge.localScale = new Vector3(1f, down ? -1f : 1f, 1f);
        plate.Face.anchoredPosition = new Vector2(0f, down ? -2f : 0f);
    }

    private RectTransform _way;
    private Plate _group;
    private bool _popsChanged;
    private int _popCount;
    private readonly List<int> _popIds = new();

    // The way into the game: beside Start, always the same size, and nothing can lie on it.
    private void Way()
    {
        _way = Rect(_tasks, "Enter game", TabStart + TabWidth * .5f, 0, TabWidth, 54);
        Springy.Add(_way, 0f);
        var way = UiKit.PlateButton(_way, _font, "Plate", 0, 0, TabWidth, 50, Localization.Get("recovery.play"), .5f);
        var label = way.GetComponentInChildren<TMP_Text>();
        label.fontSizeMax = 26f;
        label.fontSizeMin = 22f;
        way.onClick.AddListener(ScenesManager.Instance.LoadSavedLevel);
        _way.gameObject.SetActive(_welcomed);
    }

    // One button for each of her windows. When even the narrowest have no room, the oldest share one.
    private void Pops()
    {
        if (!_storm) return;
        int own = 0;
        foreach (var plate in _plates) if (!plate.Hers) own++;
        float least = _t.TabLeast + TabGap, space = RowEnd - RowStart;
        int alone = Mathf.FloorToInt(space / least) - own;
        if (_storm.Count > alone) alone = Mathf.Max(0, Mathf.FloorToInt((space - GroupWidth - TabGap) / least) - own);
        if (!_popsChanged && _storm.Count == _popCount && alone == _alone) return;
        _popsChanged = false;
        _alone = alone;
        _popCount = _storm.Count;
        bool grouped = _popCount > alone;
        int before = _shared;
        _shared = grouped ? _popCount - alone : 0;
        _popIds.Clear();
        for (int i = _shared; i < _popCount; i++) _popIds.Add(_storm.Shown(i));
        for (int i = _plates.Count - 1; i >= 0; i--)
        {
            var plate = _plates[i];
            if (!plate.Hers || (plate == _group ? grouped : _popIds.Contains(plate.Id))) continue;
            Destroy(plate.Body.gameObject);
            _plates.RemoveAt(i);
            if (plate == _group) _group = null;
        }
        foreach (int id in _popIds)
        {
            if (_plates.Exists(p => p.Hers && p.Id == id)) continue;
            var plate = Tab(_storm.NameOf(id), VirusArt.Get(_storm.PictureOf(id) ?? "uyari icon"), () => _storm.Front(id));
            plate.Hers = true;
            plate.Id = id;
            plate.Born = Time.unscaledTime;
            plate.Body.GetComponent<Springy>().Knock(1.6f);
        }
        if (!grouped) return;
        if (_group == null)
        {
            _group = Tab("", VirusArt.Get("hansette_face"), () => _storm.Burst());
            _group.Hers = true;
            _group.Id = -1;
            before = 0;
        }
        // Its place is always the same: after the programs, before her single windows.
        _plates.Remove(_group);
        _plates.Insert(own, _group);
        _group.Name.text = Localization.Get("hans.name") + " (" + UiKit.Number(_shared) + ")";
        if (_shared <= before) return;
        _group.Born = Time.unscaledTime;
        _group.Body.GetComponent<Springy>().Knock(1.2f);
    }

    private const float TabStart = -764f, TabGap = 4f, GroupWidth = 236f;
    private int _alone, _shared;
    private float RowStart => TabStart + (_way && _way.gameObject.activeSelf ? TabWidth + 12f : 0f);
    private float RowEnd => 712f + Wide * 2f - (_tally && _tally.gameObject.activeSelf ? _tally.sizeDelta.x + 12f : 0f);

    private RectTransform _tally;
    private TMP_Text _tallyText;
    private Spring _tallyPop;
    private int _tallied, _tallyLimit;

    // How many she still has in her, beside the clock.
    private void Tally(float dt)
    {
        if (!_storm || !_tally && !Localization.Has("task.closed")) return;
        if (!_tally)
        {
            _tally = Rect(_tasks, "Closed", 0, 0, 10, 46);
            _tallyText = Text(_tally, 0, 0, 10, 42, "", 24, Ink, TextAlignmentOptions.Center);
            _tallyText.textWrappingMode = TextWrappingModes.NoWrap;
            _tallied = -1;
            _tally.gameObject.SetActive(false);
        }
        int closed = _storm.ClosedCount, limit = _storm.Limit;
        bool shown = _welcomed && limit > 0 && (closed > 0 || _storm.Count > 0);
        if (_tally.gameObject.activeSelf != shown) _tally.gameObject.SetActive(shown);
        if (!shown) return;
        if (closed != _tallied || limit != _tallyLimit)
        {
            // This spring comes to about 1.15 with that push.
            if (closed > _tallied && _tallied >= 0) _tallyPop.Speed = 16.8f * Juice.Motion;
            _tallied = closed;
            _tallyLimit = limit;
            _tallyText.text = string.Format(Localization.Get("task.closed"), closed, limit);
            // Room for the largest number at once, so the row beside it does not shift with every window.
            float wide = Mathf.Ceil(_tallyText.GetPreferredValues(string.Format(Localization.Get("task.closed"), limit, limit)).x) + 28f;
            _tally.sizeDelta = new Vector2(wide, 46f);
            _tallyText.rectTransform.sizeDelta = new Vector2(wide - 12f, 42f);
        }
        _tally.anchoredPosition = new Vector2(712f + Wide * 2f - _tally.sizeDelta.x * .5f, 0f);
        float size = 1f + _tallyPop.Step(0f, 8f, .35f, dt);
        _tally.localScale = new Vector3(size, size, 1f);
    }

    // Her last window was full of coins. They fly to the way into the game, and the balance counts along.
    private IEnumerator Pay(Vector3 from, int coins)
    {
        if (!_corner || !_way || coins <= 0) yield break;
        var layer = _corner;
        int total = GameDataManager.Instance.GetCoin(), count = Mathf.Clamp(coins / 3, _t.CoinsFrom, _t.CoinsTo), landed = 0;
        Vector2 start = layer.InverseTransformPoint(from), goal = layer.InverseTransformPoint(_way.position);
        var balance = UiKit.Round(layer, "Balance", goal.x, goal.y + 62f, 176, 52, 6, Ink);
        UiKit.Round(balance, "Paper", 0, 0, 172, 48, 5, Paper);
        UiKit.Picture(balance, "Coin", -60, 0, 36, 36, VirusArt.Get("shop_coin"));
        var number = UiKit.Fit(UiKit.Title(balance, _font, UiKit.Number(total - coins), 20, 0, 112, 42, 30, Ink, TextAlignmentOptions.Left), 20f);
        var pop = new Spring { Value = Juice.Motion > 0f ? -.6f : 0f };
        var body = new RectTransform[count];
        var x = new Spring[count];
        var y = new Spring[count];
        if (Juice.Motion <= 0f) landed = count;
        else for (int i = 0; i < count; i++)
        {
            body[i] = UiKit.Picture(layer, "Coin", start.x, start.y, 46, 46, VirusArt.Get("shop_coin")).rectTransform;
            body[i].gameObject.SetActive(false);
            // Thrown up and apart first.
            x[i] = new Spring { Value = start.x, Speed = Random.Range(-900f, 900f) };
            y[i] = new Spring { Value = start.y, Speed = Random.Range(700f, 1500f) };
        }
        if (landed == count) number.text = UiKit.Number(total);
        float age = 0f, stay = _t.CoinStay;
        while (layer && !_leaving && stay > 0f)
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
            age += dt;
            for (int i = 0; i < count; i++)
            {
                float own = age - i * _t.CoinGap;
                if (!body[i] || own < 0f) continue;
                if (!body[i].gameObject.activeSelf) body[i].gameObject.SetActive(true);
                // Sideways without a swing, down with one: it falls into the button.
                var at = new Vector2(x[i].Step(goal.x, _t.CoinSpring * 1.5f, 1f, dt), y[i].Step(goal.y, _t.CoinSpring, .75f, dt));
                body[i].anchoredPosition = at;
                body[i].localRotation = Quaternion.Euler(0f, 0f, own * -360f);
                if (at.y > goal.y + 14f && own < 2f) continue;
                Destroy(body[i].gameObject);
                body[i] = null;
                landed++;
                number.text = UiKit.Number(total - coins + coins * landed / count);
                pop.Speed = 5f;
                Sfx.Play(Sound.Tick, .3f, .9f + .07f * landed, 0f, true);
                if (landed == count && _way) _way.GetComponent<Springy>().Knock(6f);
            }
            if (landed == count) stay -= dt;
            float size = Mathf.Max(.02f, 1f + (Juice.Motion > 0f ? pop.Step(stay < .15f ? -1f : 0f, 6f, .5f, dt) : 0f));
            balance.localScale = new Vector3(size, size, 1f);
            yield return null;
        }
        if (!layer) yield break;
        foreach (var coin in body) if (coin) Destroy(coin.gameObject);
        Destroy(balance.gameObject);
    }

    // From Start to the clock. Many tabs get narrower, as they always did, and close up when one is gone.
    private void Row(float dt)
    {
        float at = RowStart, space = RowEnd - at - (_group != null ? GroupWidth + TabGap : 0f);
        int several = _plates.Count - (_group != null ? 1 : 0);
        float even = several == 0 ? TabWidth : Mathf.Clamp(space / several - TabGap, 20f, TabWidth);
        for (int i = 0; i < _plates.Count; i++)
        {
            var plate = _plates[i];
            // One alone is as long as its word.
            float width = plate == _group ? GroupWidth : several == 1 ? Mathf.Min(even, plate.Name.GetPreferredValues(plate.Name.text).x + (plate.Icon ? 66f : 32f)) : even, goal = at + width * .5f;
            at += width + TabGap;
            if (!plate.Placed || Juice.Motion <= 0f)
            {
                plate.Placed = true;
                plate.X = new Spring { Value = goal };
                plate.W = new Spring { Value = width };
            }
            float x = plate.X.Step(goal, 3.4f, .6f, dt), wide = Mathf.Max(20f, plate.W.Step(width, 3.4f, .8f, dt));
            if (Mathf.Abs(plate.Width - wide) > .25f)
            {
                plate.Width = wide;
                plate.Body.sizeDelta = plate.Edge.sizeDelta = new Vector2(wide, TabHeight);
                // Too narrow for a word: only the picture is left.
                bool named = wide > 130f || !plate.Icon;
                if (plate.Name.gameObject.activeSelf != named) plate.Name.gameObject.SetActive(named);
                if (plate.Icon) ((RectTransform)plate.Face.GetChild(0)).anchoredPosition = new Vector2(named ? 25f - wide * .5f : 0f, 0f);
                plate.Name.rectTransform.sizeDelta = new Vector2(Mathf.Max(0f, wide - (plate.Icon ? 58f : 24f)), 40f);
                plate.Name.rectTransform.anchoredPosition = new Vector2(plate.Icon ? 19f : 0f, 0f);
            }
            plate.Body.anchoredPosition = new Vector2(x, 0f);
            if (plate == _creditsTab) Press(plate, _credits.gameObject.activeSelf);
            if (!plate.Hers) continue;
            // A new one asks for attention: pressed in, twice.
            float age = Time.unscaledTime - plate.Born;
            bool lit = Juice.Motion > 0f && age < 1.2f && (int)(age / .3f) % 2 == 0;
            if (lit == plate.Lit && plate.Painted) continue;
            plate.Lit = lit;
            plate.Painted = true;
            Press(plate, lit);
        }
    }

    // ------------------------------------------------ menus that work

    private RectTransform _list, _word;

    private void Menu(RectTransform window, Pane pane, float w, float top)
    {
        UiKit.Box(window, "Menu", 0, top - 19, w - 18, 38, Paper);
        UiKit.Box(window, "Divider", 0, top - 39, w - 18, 2, new Color32(171, 180, 188, 255));
        float x = 14f - w / 2;
        void Word(string key, params (string Key, Action Act)[] rows)
        {
            var word = UiKit.Box(window, "Word", 0, top - 19, 10, 34, Color.clear);
            var label = UiKit.Label(word, _font, Localization.Get(key), 0, 0, 200, 34, 24, UiKit.Ink, TextAlignmentOptions.Center);
            float wide = label.GetPreferredValues(label.text).x + 26f;
            label.rectTransform.sizeDelta = new Vector2(wide, 34f);
            word.sizeDelta = new Vector2(wide, 34f);
            word.anchoredPosition = new Vector2(x + wide * .5f, top - 19f);
            x += wide;
            var row = word.gameObject.AddComponent<MenuRow>();
            row.Label = label;
            row.Act = () => List(word, rows);
        }
        Word("menu.file", ("menu.open", () => Show(_bin)), ("menu.close", () => Close(pane)));
        Word("menu.edit", ("menu.copy", pane.Copy == null ? null : () => Duplicate(pane)), ("menu.delete", () => Notice(pane.Title, "menu.inUse")));
        Word("menu.view", ("menu.big", () => Zoom(pane, _t.Large)), ("menu.small", () => Zoom(pane, _t.Small)), ("menu.full", () => Fullscreen(pane)));
        Word("menu.help", ("menu.how", Tutorial), ("menu.about", () => Notice(Localization.Get("menu.about"), "menu.about.text")));
    }

    private void List(RectTransform word, (string Key, Action Act)[] rows)
    {
        bool same = _list && _word == word;
        if (_list) Destroy(_list.gameObject);
        _list = null;
        if (same) return;
        _word = word;
        const float w = 260f, row = 32f;
        float h = rows.Length * row + 8f;
        Vector2 corner = _view.InverseTransformPoint(word.TransformPoint(new Vector3(-word.rect.width * .5f, -word.rect.height * .5f)));
        _list = UiKit.Box(_view, "Menu list", corner.x + w * .5f, corner.y - h * .5f, w, h, new Color32(122, 122, 116, 255));
        _list.GetComponent<Image>().raycastTarget = true;
        UiKit.Box(_list, "Paper", 0, 0, w - 2f, h - 2f, Color.white);
        for (int i = 0; i < rows.Length; i++)
        {
            var act = rows[i].Act;
            var line = UiKit.Box(_list, "Row", 0, h * .5f - 4f - row * (i + .5f), w - 8f, row, Color.clear);
            var item = line.gameObject.AddComponent<MenuRow>();
            item.Label = UiKit.Label(line, _font, Localization.Get(rows[i].Key), 0, 0, w - 40f, row, 24, act == null ? Faint : UiKit.Ink, TextAlignmentOptions.Left);
            item.Act = act == null ? null : () => { if (_list) Destroy(_list.gameObject); _list = null; act(); };
        }
    }

    private void Duplicate(Pane pane)
    {
        int count = 0;
        foreach (var other in _panes) if (other.Group == pane.Group && (other.Open || other.Kept)) count++;
        if (count > _t.Copies) { Notice(pane.Title, "menu.copied"); return; }
        var copy = pane.Copy(count);
        copy.Temp = true;
        copy.Group = pane.Group;
        copy.Id = pane.Id + "#" + count;
        Show(copy);
    }

    private void Zoom(Pane pane, float zoom)
    {
        if (pane.Full) pane.Home = pane.Before;
        pane.Full = false;
        // A second click on the same size is the way back.
        pane.Zoom = Mathf.Approximately(pane.Zoom, zoom) ? 1f : zoom;
    }

    private void Fullscreen(Pane pane)
    {
        if (pane.Full) { Zoom(pane, pane.Zoom); return; }
        Vector2 screen = ((RectTransform)transform).rect.size, size = pane.Body.sizeDelta;
        pane.Full = true;
        pane.Before = pane.Home;
        pane.Zoom = Mathf.Min(screen.x / size.x, (screen.y - 60f) / size.y);
        pane.Home = new Vector2(0f, 30f) - _view.anchoredPosition;
    }

    // A small box with one button.
    private void Notice(string title, string key)
    {
        for (int i = _panes.Count - 1; i >= 0; i--) if (_panes[i].Group == "notice" && _panes[i].Open) Close(_panes[i]);
        const float w = 520f, h = 250f;
        Pane pane = null;
        var window = Program("Notice", 700, 380, w, h, title, null, UiKit.Paper, null, () => Close(pane));
        pane = Hold(window, "notice", title, VirusArt.Get("uyari icon"), null);
        pane.Temp = true;
        UiKit.Picture(window, "Icon", -w / 2 + 66, 6, 72, 72, VirusArt.Get("uyari icon"));
        UiKit.Fit(UiKit.Label(window, _font, Localization.Get(key), 48, 6, w - 160, 100, 28, UiKit.Ink, TextAlignmentOptions.Left), 20f);
        UiKit.XpButton(window, _font, "OK", 0, -h / 2 + 42, 200, 50, Localization.Get("dialog.ok"), 24).onClick.AddListener(() => Close(pane));
        Show(pane);
        Sfx.Play(Sound.Message, .4f, .9f);
    }

    // ------------------------------------------------ documents, photo, recycle bin

    private void Documents()
    {
        for (int i = 0; i < _docs.Length; i++) _docs[i] = Document(i, 0);
        Bin();
    }

    private void Tutorial()
    {
        Show(_docs[1]);
        if (RunProgress.SessionLosses > 0) Say("say.tutorial", RunProgress.SessionLosses);
    }

    // 0 the letter, 1 the manual, 2 her diary.
    private Pane Document(int kind, int copy)
    {
        float w = kind == 0 ? 1080f : kind == 1 ? 940f : 720f, h = kind == 0 ? 770f : kind == 1 ? 780f : 380f;
        string title = Localization.Get(kind == 0 ? "desktop.readme" : kind == 1 ? "notepad.tutorial_title" : "notepad.logbook_title");
        var icon = Icon(kind == 0 ? ReadMeIcon : kind == 1 ? TutorialIcon : Icon(LogIcon) ? LogIcon : LogIcon2);
        var small = icon ? icon.GetComponent<Image>().sprite : null;
        Pane pane = null;
        var window = Program("Document " + kind, (kind == 2 ? 520 : 400) + copy * 44, (kind == 2 ? 240 : 96) + copy * 40, w, h, title, small, Color.white,
            () => Hide(pane), () => Close(pane), kind == 0 ? "literally bos frame" : "menu_frame");
        pane = Hold(window, "doc" + kind, title, small, icon);
        pane.Copy = n => Document(kind, n);
        float top = h / 2 - 60f;
        Menu(window, pane, w, top);
        top -= 40f;
        float floor = -h / 2 + 14f;
        if (kind == 0)
        {
            const float side = 300f;
            UiKit.Box(window, "Side", -w / 2 + 9 + side / 2, (top + floor) / 2, side, top - floor, new Color32(190, 214, 250, 255));
            var portrait = transform.Find("Desktop Level 1/Tabs/BeniOku.txt/Hansette") ?? _tabs.Find("BeniOku.txt/Hansette");
            var frame = Rect(window, "Portrait", -w / 2 + 9 + side / 2, (top + floor) / 2, side, top - floor);
            frame.gameObject.AddComponent<RectMask2D>();
            if (portrait) UiKit.Picture(frame, "Hansette", 0, 0, 570, 570, portrait.GetComponent<Image>().sprite);
            float room = w - side - 74f, x = side / 2 + 6f;
            UiKit.Fit(UiKit.Title(window, _font, Localization.Get("readme.title"), x, top - 40f, room, 52, 40, UiKit.Ink, TextAlignmentOptions.Left), 28f);
            Scroll(window, x, (top - 74f + floor) / 2, room, top - 74f - floor, Localization.Get("readme.body"), 24);
            return pane;
        }
        string entry = kind == 1 ? "tutorial.body" : _level switch { 1 => "logbook.start", 2 => "logbook.body", 3 => "logbook.second", 4 => "logbook.third", _ => "final.body" };
        Scroll(window, 0, (top - 12f + floor) / 2, w - 60f, top - 12f - floor, Localization.Get(entry), kind == 1 ? 24 : 28);
        return pane;
    }

    // Shrinks a little for a long translation, and scrolls when even that is not enough.
    private void Scroll(Transform window, float x, float y, float w, float h, string text, float size)
    {
        var view = Box(window, "Page", x, y, w, h, Color.clear);
        view.raycastTarget = true;
        view.gameObject.AddComponent<RectMask2D>();
        var label = UiKit.Label(view.transform, _font, text, 0, 0, w - 22f, h, size, UiKit.Ink, TextAlignmentOptions.TopLeft);
        float need = label.GetPreferredValues(text, w - 22f, 0f).y;
        while (need > h && size > 21f)
        {
            label.fontSize = size -= 1f;
            need = label.GetPreferredValues(text, w - 22f, 0f).y;
        }
        var page = label.rectTransform;
        page.anchorMin = page.anchorMax = page.pivot = new Vector2(0f, 1f);
        page.anchoredPosition = Vector2.zero;
        page.sizeDelta = new Vector2(w - 22f, Mathf.Max(need + 4f, h));
        if (need <= h) return;
        var scroll = view.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = view.rectTransform;
        scroll.content = page;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 40f;
        var track = UiKit.Round(window, "Track", x + w / 2 - 5, y, 14, h, 6, new Color32(225, 225, 215, 255));
        track.GetComponent<Image>().raycastTarget = true;
        var thumb = UiKit.Round(track, "Thumb", 0, 0, 0, 0, 6, new Color32(150, 175, 225, 255));
        thumb.GetComponent<Image>().raycastTarget = true;
        var bar = track.gameObject.AddComponent<Scrollbar>();
        bar.targetGraphic = thumb.GetComponent<Image>();
        bar.handleRect = thumb;
        bar.direction = Scrollbar.Direction.BottomToTop;
        scroll.verticalScrollbar = bar;
        scroll.verticalNormalizedPosition = 1f;
    }

    // The photo the player got back. The shoulder is empty now.
    private Pane Viewer(int copy)
    {
        const float w = 604f, h = 690f;
        string title = RunProgress.Copy || copy > 0 ? "IMG_0022 (2).jpg" : FileName;
        Pane pane = null;
        var window = Program("Photo viewer", 360 + copy * 44, 120 + copy * 40, w, h, title, null, Surface, () => Hide(pane), () => Close(pane));
        pane = Hold(window, "viewer", title, _art.Photo, _chatPhoto);
        pane.Copy = Viewer;
        if (copy == 0) _viewer = pane;
        Menu(window, pane, w, h / 2 - 60f);
        if (RunProgress.Copy) Print(window, -25, 0, 436).localRotation = Quaternion.Euler(0, 0, 6);
        var print = Print(window, RunProgress.Copy ? 19 : 0, -4, 436);
        if (!Escaped) UiKit.Picture(print, "Behind you", 0, 0, 436, 436, VirusArt.Get("photo_shadow_2"));
        float bottom = -h / 2 + 40f;
        Box(window, "Status", 0, bottom, w - 18, 56, Paper);
        Text(window, -w / 2 + 122, bottom, 200, 44, RunProgress.Copy ? "2 / 2" : "1 / 1", 25, Ink);
        Text(window, w / 2 - 150, bottom, 250, 44, Localization.Format("recovery.files", RunProgress.Files), 25, Ink, TextAlignmentOptions.Right);
        return pane;
    }

    private RectTransform Print(Transform parent, float x, float y, float size)
    {
        var paper = Rect(parent, "Print", x, y, size, size);
        Box(paper, "Shadow", 1, -4, size + 28, size + 28, new Color32(16, 28, 48, 55));
        Box(paper, "Margin", 0, 0, size + 20, size + 20, Color.white);
        Picture(paper, FileName, 0, 0, size, size, _art.Photo);
        return paper;
    }

    private RectTransform _files;
    private int _binSeen;
    private const int Jokes = 7;

    private void Bin()
    {
        const float w = 640f, h = 420f;
        string title = Localization.Get("desktop.recycle_bin");
        var icon = Icon(BinIcon);
        var small = icon ? icon.GetComponent<Image>().sprite : null;
        var window = Program("Recycle bin", 440, 250, w, h, title, small, Color.white, () => Hide(_bin), () => Close(_bin));
        _bin = Hold(window, "bin", title, small, icon);
        UiKit.Box(window, "Status", 0, -h / 2 + 40, w - 18, 60, Paper);
        UiKit.Fit(UiKit.Label(window, _font, Localization.Get("bin.hint"), -110, -h / 2 + 40, 372, 52, 24, UiKit.Ink, TextAlignmentOptions.Left), 18f);
        UiKit.XpButton(window, _font, "Empty", w / 2 - 128, -h / 2 + 40, 220, 46, Localization.Get("bin.empty"), 23).onClick.AddListener(() =>
        {
            PopupStorm.History.Clear();
            Fill();
            Notice(title, "bin.emptied");
        });
        _files = Rect(window, "Files", 0, 0, w, h);
        Fill();
    }

    // What the player closed last. An empty bin still holds two files nobody asked for.
    private void Fill()
    {
        foreach (Transform old in _files) Destroy(old.gameObject);
        int count = _storm ? PopupStorm.History.Count : 0;
        _binSeen = PopupStorm.History.Count;
        for (int i = 0; i < Mathf.Max(2, count); i++)
        {
            int index = i;
            if (i < count) File(i, PopupStorm.History[i].Name, () =>
            {
                Say("say.restore", null, true);
                _storm.Reopen(index);
                Fill();
            });
            else if (count == 0)
            {
                string joke = "bin." + (1 + (RunProgress.SessionLosses * 2 + i) % Jokes);
                File(i, Localization.Get(joke + ".name"), () => Notice(Localization.Get(joke + ".name"), joke + ".text"));
            }
        }
    }

    private void File(int row, string name, Action act)
    {
        var line = UiKit.Box(_files, "File", 0, 124 - row * 48, 604, 46, Color.clear);
        var mark = UiKit.Box(line, "Chosen", 0, 0, 604, 44, new Color32(196, 214, 246, 255)).GetComponent<Image>();
        mark.enabled = false;
        UiKit.Picture(line, "Icon", -274, 0, 36, 36, VirusArt.Get("uyari icon"));
        var label = UiKit.Fit(UiKit.Label(line, _font, name, 26, 0, 536, 42, 25, UiKit.Ink, TextAlignmentOptions.Left), 18f);
        label.textWrappingMode = TextWrappingModes.NoWrap;
        line.GetComponent<Image>().raycastTarget = true;
        var click = line.gameObject.AddComponent<DesktopIcon>();
        click.Mark = mark;
        click.Open = act;
    }

    // ------------------------------------------------ the game and the shop

    private RectTransform _photo, _play;
    private LauncherDemo _demo;

    // The one window that starts the game: the prize, the whole rule as a picture, and one green button.
    private void Launcher()
    {
        const float w = 868f, h = 704f;
        string title = Localization.Get("game.title") + ".exe";
        var window = Program("Launcher", 316, 56, w, h, title, VirusArt.Get("hans icon"), UiKit.Paper, () => Hide(_launcher), () => Close(_launcher));
        _launcher = Hold(window, "launcher", title, VirusArt.Get("hans icon"), Icon(GameIcon));
        Vector2 In(float x, float y, float pw, float ph) => new(x + pw / 2 - 750f, 408f - y - ph / 2);
        // The print lies on top of its own window, so it can leave it.
        var p = In(702, 141, 454, 334);
        Box(window, "Demo rim", p.x, p.y, 454, 334, Color.black);
        var stage = Rect(window, "Demo", p.x, p.y, 448, 328);
        stage.gameObject.AddComponent<RectMask2D>();
        _demo = stage.gameObject.AddComponent<LauncherDemo>();
        _demo.Build(_level);
        p = In(344, 141, 334, 334);
        Box(window, "Empty print", p.x, p.y, 334, 334, new Color32(214, 220, 226, 255));
        _photo = Rect(window, "Print", p.x, p.y, 334, 334);
        Box(_photo, "Rim", 0, 0, 334, 334, Line);
        Box(_photo, "Paper", 0, 0, 330, 330, Color.white);
        Picture(_photo, FileName, 0, 0, 310, 310, _art.Photo);
        if (_level == 1)
        {
            if (!Escaped) UiKit.Picture(_photo, "Behind you", 0, 0, 310, 310, VirusArt.Get("photo_shadow_2"));
            p = In(638, 406, 88, 100);
            Springy.Add(UiKit.Picture(window, "Lock", p.x, p.y, 88, 100, VirusArt.Get("badge_lock")), 0f, .02f);
        }
        p = In(344, 500, 812, 92);
        UiKit.Fit(UiKit.Label(window, _font, Localization.Get(_level == 1 ? "launcher.premise" : "launcher.premise" + _level), p.x, p.y, 812, 92, 32, Ink, TextAlignmentOptions.Left), 24f);
        p = In(344, 616, 268, 40);
        Text(window, p.x, p.y, 268, 40, Localization.Format("launcher.progress", Mathf.Min(_level, ScenesManager.LevelCount)), 28, Ink, TextAlignmentOptions.Left, true);
        for (int i = 1; i <= ScenesManager.LevelCount; i++)
        {
            p = In(344 + (i - 1) * 62, 666, 54, 30);
            var cell = Box(window, "Level", p.x, p.y, 54, 30, Ink);
            Box(cell.transform, "Fill", 0, 0, 48, 24, i < _level ? Lime : i == _level ? new Color32(240, 160, 40, 255) : (Color)Color.white);
            if (i == _level) Springy.Add(cell, 0f, .03f);
        }
        p = In(636, 604, 520, 120);
        string caption = _level > 1 ? Localization.Format("launcher.level", _level) : Localization.Get(RunProgress.LastLoss ? "launcher.again" : "recovery.play");
        var play = UiKit.PlateButton(window, _font, "Play", p.x, p.y, 520, 120, caption);
        _play = (RectTransform)play.transform;
        var text = play.GetComponentInChildren<TMP_Text>();
        text.fontSizeMax = 48;
        text.fontSizeMin = 34;
        play.onClick.AddListener(ScenesManager.Instance.LoadSavedLevel);
    }

    private bool _refused;

    private void Shop()
    {
        var sign = VirusArt.Get("upgrade hans");
        var window = Program("Shop", 1204, 56, 692, 704, "Upgrade.exe", sign, UiKit.Paper, () => Hide(_shop), () => Close(_shop));
        _shop = Hold(window, "shop", "Upgrade.exe", sign, Icon(ShopIcon) ?? Icon(ShopIcon2));
        int own = window.GetComponentsInChildren<Button>(true).Length;
        var shop = window.gameObject.AddComponent<ShopWindow>();
        shop.Build(_font);
        shop.Refused = () => _refused = true;
        shop.Bought = _ =>
        {
            Say("say.buy", null, true);
            if (_demo) _demo.Upgrade();
        };
        // One button per row, in the order of the data. The shop itself does not say which one was too expensive.
        var upgrades = Resources.Load<UpgradeData>("UpgradeData").Upgrades;
        var buttons = window.GetComponentsInChildren<Button>(true);
        if (buttons.Length - own != upgrades.Length) return;
        for (int i = 0; i < upgrades.Length; i++)
        {
            var upgrade = upgrades[i];
            buttons[own + i].onClick.AddListener(() =>
            {
                if (!_refused) return;
                _refused = false;
                if (upgrade.CurrentLevel < upgrade.MaxLevel) Say("say.poor", upgrade.Prices[upgrade.CurrentLevel] - GameDataManager.Instance.GetCoin(), true);
            });
        }
    }

    // ------------------------------------------------ her messages

    private RectTransform _toast;
    private TMP_Text _toastText;
    private Spring _toastIn;
    private bool _toastOpen, _muted;
    private float _toastAt, _toastUntil, _nextSay;
    private readonly HashSet<string> _said = new(StringComparer.Ordinal);

    // Hansette talks from the corner, in the same message window as in the levels.
    private void Toast()
    {
        var toast = _toast = UiKit.Box(_corner, "Hansette", 1500, 540 - 928, 560, 176, Color.white);
        var note = toast.GetComponent<Image>();
        note.sprite = UiKit.Sliced("msn notification", new Vector4(150, 60, 130, 130), .5f);
        note.type = Image.Type.Sliced;
        var face = UiKit.Picture(toast, "Face", -198, 8, 104, 104, VirusArt.Get(_level >= 3 ? "hansette_face_ds" : "hansette_face"));
        Springy.Add(face, 0f, .02f);
        UiKit.Title(toast, _font, "Hansette", 22, 46, 300, 34, 26, new Color32(15, 76, 191, 255), TextAlignmentOptions.Left);
        _toastText = UiKit.Fit(UiKit.Label(toast, _font, "", 58, -8, 372, 76, 27, Ink, TextAlignmentOptions.TopLeft), 21f);
        var close = Box(toast, "Close", 228, 46, 48, 48, Color.clear);
        Clickable(close).onClick.AddListener(() => _toastOpen = false);
        _toastIn = new Spring { Value = 1f };
        _toastOpen = false;
        StartCoroutine(MoveToast(toast));
        if (!_fresh || _first) return;
        int lost = 0;
        for (int cards = RunProgress.LostCards; cards != 0; cards &= cards - 1) lost++;
        if (!RunProgress.LastLoss) { if (_level > 1) Say("hans.pushed", null, true); }
        else if (lost > 1 && RunProgress.SessionLosses % 3 == 1) Say("say.cards", lost, true);
        else if (RunProgress.LastLevel > 1) Say(RunProgress.SessionLosses % 2 == 0 ? "hans.lostFar" : "hans.lostAt", RunProgress.LastLevel, true);
        else Say("hans.lost", null, true);
        _toastAt = Time.unscaledTime + 1f;
    }

    // One sentence at a time and long pauses. now: an answer to what the player just did, it does not wait.
    internal void Say(string key, object value = null, bool now = false)
    {
        if (!_toastText || _leaving || !_welcomed || !Localization.Has(key)) return;
        float time = Time.unscaledTime;
        if (!now && time < _nextSay) return;
        if (key is not ("say.poor" or "say.close6") && !_said.Add(key)) return;
        _nextSay = time + _t.SayGap;
        _toastText.text = Localization.Format(key, value);
        _toastOpen = true;
        _toastAt = time;
        _toastUntil = time + _t.SayTime;
        _toastIn.Speed -= .9f * Juice.Motion;
        Sfx.Play(Sound.Message, .35f, 1.1f);
    }

    private IEnumerator MoveToast(RectTransform toast)
    {
        while (toast)
        {
            if (!(_leaving && Portal.Open))
            {
                float now = Time.unscaledTime;
                if (now > _toastUntil) _toastOpen = false;
                bool open = _toastOpen && now >= _toastAt;
                float t = _toastIn.Step(open ? 0f : 1f, 2.8f, .55f, Mathf.Min(Time.unscaledDeltaTime, .034f));
                if (Juice.Motion <= 0f) t = _toastIn.Value = open ? 0f : 1f;
                toast.anchoredPosition = new Vector2(1630 - 960 + 640f * t, 540 - 928);
            }
            yield return null;
        }
    }

    // ------------------------------------------------ every frame

    private RectTransform _clock, _under, _screw, _patch;
    private Vector2? _clockHome;
    private Spring _clockTurn;

    // The clock end of the taskbar hangs by one screw after a loss. The next time it is taped back, nearly straight.
    private void Clock(float dt)
    {
        if (!_clock) _clock = (RectTransform)_desktop.Find("GadgetBar");
        if (_clockHome == null) _clockHome = _clock.localPosition;
        bool loose = RunProgress.LastLoss, taped = !loose && RunProgress.SessionLosses > 0;
        float goal = loose ? -5f : taped ? -2f : 0f;
        float age = Time.unscaledTime - _born;
        if (Juice.Motion <= 0f) _clockTurn.Value = goal;
        float turn = age < 1f && loose ? 0f : _clockTurn.Step(goal, 1.6f, .28f, dt);
        Vector2 pin = new(776f + Wide, -494f - Tall * .5f), arm = _clockHome.Value - pin;
        var rotation = Quaternion.Euler(0f, 0f, turn);
        _clock.localPosition = pin + (Vector2)(rotation * arm);
        _clock.localRotation = rotation;
        if ((loose || taped) && !_under)
        {
            _under = UiKit.Picture(_desktop, "Under", pin.x + 88f, pin.y - 8f, 196, 76, VirusArt.Get("taskbar_under")).rectTransform;
            _under.SetSiblingIndex(_clock.GetSiblingIndex());
            _under.gameObject.SetActive(loose);
            _screw = UiKit.Picture(_desktop, "Screw", pin.x + 1f, pin.y - 2f, 20, 20, VirusArt.Get("taskbar_screw")).rectTransform;
            _screw.SetSiblingIndex(_clock.GetSiblingIndex() + 1);
            if (taped)
            {
                _patch = UiKit.Picture(_desktop, "Patch", pin.x - 14f, pin.y - 20f, 84, 30, VirusArt.Get("taskbar_patch")).rectTransform;
                _patch.SetSiblingIndex(_clock.GetSiblingIndex() + 1);
                _patch.localRotation = Quaternion.Euler(0f, 0f, 3f);
            }
        }
    }

    private void Update()
    {
        if (!_view || Portal.Open && _leaving) return;
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
        // Enter always starts the game, whatever lies on top.
        if (!_intro && !RunProgress.Finished && !_leaving && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))) ScenesManager.Instance.LoadSavedLevel();
        if (_pushed)
        {
            if (_frozen && LauncherBody)
            {
                Vector2 m = LauncherBody.InverseTransformPoint(Input.mousePosition);
                _frozen = Mathf.Abs(m.x) < LauncherBody.rect.width * .5f + 60f && Mathf.Abs(m.y) < LauncherBody.rect.height * .5f + 60f;
            }
            if (!_frozen)
            {
                Push = new Vector2(_backX.Step(0f, 4f, .55f, dt), _backY.Step(0f, 4f, .55f, dt));
                PushTilt = _backTurn.Step(0f, 4f, .4f, dt);
            }
        }
        if (Input.GetMouseButtonDown(0))
        {
            DesktopIcon.Choose(null);
            // A click beside an open menu closes it.
            if (_list && !RectTransformUtility.RectangleContainsScreenPoint(_list, Input.mousePosition) && !(_word && RectTransformUtility.RectangleContainsScreenPoint(_word, Input.mousePosition)))
            {
                Destroy(_list.gameObject);
                _list = null;
            }
        }
        Tally(dt);
        Pops();
        Row(dt);
        for (int i = _panes.Count - 1; i >= 0; i--)
        {
            var pane = _panes[i];
            Move(pane, dt);
            if (!pane.Temp || pane.Open || pane.Kept || pane.T.Value > .04f) continue;
            Destroy(pane.Body.gameObject);
            _panes.RemoveAt(i);
        }
        Dialogs();
        if (_lockTipTime > 0f && (_lockTipTime -= dt) <= 0f && _lockTip) _lockTip.gameObject.SetActive(false);
        if (_storm && _bin.Open && _binSeen != PopupStorm.History.Count) Fill();
        if (RunProgress.Finished) return;
        Shell(_swarm.Old);
        Clock(dt);
        Watch(dt);
        if (AudioManager.IsMuted != _muted)
        {
            _muted = AudioManager.IsMuted;
            if (_muted && !_intro && _welcomed) Say("say.mute", null, true);
        }
        Nudge(dt);
    }

    // The scene's own boxes come to the front.
    private void Dialogs()
    {
        for (int i = 0; i < _tabOn.Length && i < _tabs.childCount; i++)
        {
            bool on = _tabs.GetChild(i).gameObject.activeSelf;
            if (on == _tabOn[i]) continue;
            _tabOn[i] = on;
            if (on) Front(false);
        }
    }

    // Nobody has opened the game yet: its icon jumps, and nothing else on the screen does.
    private void Nudge(float dt)
    {
        Mix(dt);
        if (_mixed) return;
        if (_welcomed && _level == 1 && RunProgress.LastLevel == 0 && !_launcher.Kept && (_nudge -= dt) <= 0f)
        {
            _nudge = _t.NudgeEvery;
            Hop();
        }
        if (_leaving || _hop.Speed == 0f && _hop.Value == 0f) return;
        float up = _hop.Step(0f, 2.6f, .3f, dt);
        if (Mathf.Abs(up) < .1f && Mathf.Abs(_hop.Speed) < 2f) { _hop = default; up = 0f; }
        var icon = Icon(GameIcon);
        if (icon) icon.position = _gameHome + Vector3.up * (Mathf.Max(0f, up) * transform.lossyScale.y);
    }

    // ------------------------------------------------ nobody touches anything

    private float _idle;
    private Vector3 _mouse;
    private bool _mixed, _stolen;
    // Whose place each icon stands on, and how far it still is from its own.
    private readonly int[] _cell = new int[IconNames.Length];
    private readonly Spring[] _mixX = new Spring[IconNames.Length], _mixY = new Spring[IconNames.Length];
    private int _carried = -1;
    private Vector2 _carriedAt;
    private RectTransform _fake;
    private Spring _fakeX, _fakeY;
    private float _fakeSize = 1f;

    internal bool Bored => _idle >= _t.MixAfter && !_leaving;
    internal bool Asleep => _idle >= _t.StealAfter;
    internal bool Stolen => _stolen;
    internal Transform BinAt => _icons[BinIcon];
    internal Transform IconAt(int i) => _icons[i];

    private void Watch(float dt)
    {
        var mouse = Input.mousePosition;
        bool touched = (mouse - _mouse).sqrMagnitude > 4f || Input.anyKey || Input.mouseScrollDelta.y != 0f;
        if (!touched && _welcomed && !_intro && !Portal.Open) { _idle += dt; return; }
        _mouse = mouse;
        if (_idle >= _t.MixAfter) TidyUp();
        _idle = 0f;
    }

    // Everything goes home on its springs.
    private void TidyUp()
    {
        for (int i = 0; i < _cell.Length; i++) _cell[i] = i;
        _carried = -1;
        if (!_stolen) return;
        _stolen = false;
        Sfx.Play(Sound.Swoosh, .25f, 1.4f);
    }

    // Two icons that are on the screen. The bin stays: she needs it.
    internal bool Pair(out int a, out int b)
    {
        a = b = -1;
        int from = Random.Range(0, _icons.Length);
        for (int k = 0; k < _icons.Length; k++)
        {
            int i = (from + k * 3) % _icons.Length;
            if (i == BinIcon || !_icons[i] || !_icons[i].gameObject.activeInHierarchy) continue;
            if (a < 0) a = i;
            else if (i != a) { b = i; return true; }
        }
        return false;
    }

    internal void Carry(int i, Vector3 world)
    {
        if (!_mixed)
        {
            _mixed = true;
            _hop = default;
            for (int k = 0; k < _cell.Length; k++) { _cell[k] = k; _mixX[k] = _mixY[k] = default; }
        }
        _carried = i;
        _carriedAt = transform.InverseTransformPoint(world);
    }

    internal void LetGo() => _carried = -1;

    internal void Swap(int a, int b)
    {
        (_cell[a], _cell[b]) = (_cell[b], _cell[a]);
        _carried = -1;
    }

    private void Mix(float dt)
    {
        if (!_mixed) return;
        bool home = _carried < 0;
        for (int i = 0; i < _icons.Length; i++)
        {
            if (!_icons[i]) continue;
            Vector2 own = Spot(i), goal = Spot(_cell[i]) - own;
            if (i == _carried)
            {
                goal = _carriedAt - own;
                _mixX[i] = new Spring { Value = goal.x };
                _mixY[i] = new Spring { Value = goal.y };
            }
            var at = new Vector2(_mixX[i].Step(goal.x, 3.6f, .55f, dt), _mixY[i].Step(goal.y, 3.6f, .55f, dt));
            _icons[i].position = transform.TransformPoint(own + at);
            home &= _cell[i] == i && at.sqrMagnitude < .1f && Mathf.Abs(_mixX[i].Speed) + Mathf.Abs(_mixY[i].Speed) < 2f;
        }
        if (!home) return;
        _mixed = false;
        for (int i = 0; i < _icons.Length; i++) if (_icons[i]) _icons[i].position = transform.TransformPoint(Spot(i));
    }

    internal void Steal()
    {
        if (!_pointer || !_pointer.sprite) return;
        if (!_fake) _fake = UiKit.Picture(transform, "Stolen pointer", 0, 0, PointerSize, PointerSize, _pointer.sprite).rectTransform;
        _fake.gameObject.SetActive(true);
        _fake.SetAsLastSibling();
        _stolen = true;
        CarryPointer(Input.mousePosition, 1f, true);
    }

    internal void CarryPointer(Vector3 at, float size, bool screen = false)
    {
        Vector2 to;
        if (screen) RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, at, null, out to);
        else to = transform.InverseTransformPoint(at);
        _fakeX = new Spring { Value = to.x };
        _fakeY = new Spring { Value = to.y };
        _fakeSize = size;
    }

    // Lies where she has put it. Once the player moves, it flies back into the real one, which is already there.
    private void FakePointer()
    {
        if (!_fake || !_fake.gameObject.activeSelf) return;
        if (!_stolen)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, Input.mousePosition, null, out var goal);
            float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
            _fakeX.Step(goal.x, 4.5f, .8f, dt);
            _fakeY.Step(goal.y, 4.5f, .8f, dt);
            _fakeSize = Mathf.MoveTowards(_fakeSize, 1f, dt * 2f);
            if ((goal - new Vector2(_fakeX.Value, _fakeY.Value)).sqrMagnitude < 64f) { _fake.gameObject.SetActive(false); return; }
        }
        _fake.anchoredPosition = new Vector2(_fakeX.Value, _fakeY.Value) + PointerTip * (PointerSize * _fakeSize);
        _fake.localScale = Vector3.one * _fakeSize;
    }

    // The player's own pointer: a plain arrow as large as the sword it will become.
    private void LateUpdate()
    {
        // Her message hangs like everything else, and is still there afterwards.
        if (_storm && _storm.Hangs) _toastUntil += Time.unscaledDeltaTime;
        if (!_pointer || Portal.Open) { if (_pointer) _pointer.enabled = false; return; }
        bool shown = _pointer.sprite && !_intro && !_stolen;
        FakePointer();
        _pointer.enabled = shown;
        Cursor.visible = !shown && !_intro && !_stolen;
        if (!shown) return;
        var rect = _pointer.rectTransform;
        if (rect.GetSiblingIndex() != transform.childCount - 1) rect.SetAsLastSibling();
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, Input.mousePosition, null, out var at);
        rect.anchoredPosition = at + PointerTip * PointerSize;
    }

    // Into the photo: everything on the desktop goes first, the bin last.
    internal void Enter(int level)
    {
        if (_leaving) return;
        _leaving = true;
        if (_block) Destroy(_block.gameObject);
        var things = new List<Transform>();
        if (_toast) things.Add(_toast);
        if (_list) Destroy(_list.gameObject);
        bool launcher = LauncherOpen;
        foreach (var pane in _panes) if (pane.Open && pane != _launcher) things.Add(pane.Body);
        if (launcher) things.Add(_launcher.Body);
        TidyUp();
        if (_fake) _fake.gameObject.SetActive(false);
        if (_critters) _critters.enabled = false;
        if (_storm) _storm.Give(things);
        things.Add(Icon(ReadMeIcon));
        things.Add(Icon(BinIcon));
        // It starts at the photo the player can see.
        Portal.Enter(level, launcher ? _photo : _chat != null && _chat.Open ? _chatPhoto : null, things);
    }

    // ------------------------------------------------ the last desktop

    private bool _told;
    private Plate _creditsTab;

    private void Ending()
    {
        var sky = _wallpaper.transform.Find("Clouds");
        if (!sky && Juice.Motion > 0f)
        {
            var node = Rect(_wallpaper.transform, "Clouds", 0, 0, 0, 0);
            node.anchorMin = Vector2.zero;
            node.anchorMax = Vector2.one;
            var clouds = node.gameObject.AddComponent<CloudLayer>();
            clouds.raycastTarget = false;
            clouds.Art = _wallpaper.sprite;
            clouds.Speed = _t.Ending.Clouds;
        }
        // The photo of the friend. Whoever stands behind him changes.
        const int w = 440, h = 460;
        const float size = 348f;
        var viewer = Rect(_view, "Photo viewer", -340, 20, w, h);
        Window(viewer, w, h, "IMG_0022", null, Surface);
        var print = Print(viewer, 0, -28, size);
        var inside = Rect(print, "Inside", 0, 0, size, size);
        inside.gameObject.AddComponent<RectMask2D>();
        var shadow = UiKit.Picture(inside, "Behind you", 0, 0, size, size, VirusArt.Get("photo_shadow_2"));
        EndDesktop.Attach(new EndDesktop.Cast
        {
            Root = (RectTransform)transform, View = _view, Viewer = viewer, Print = print, Inside = inside, Shadow = shadow.rectTransform, PrintSize = size,
            Font = _font, Avatar = _art.Avatar, HidePointer = on => _stolen = on
        }, _t.Ending, _told);
        _told = true;
        Plate credits = null;
        credits = Tab(Localization.Get("recovery.credits"), VirusArt.Get("notepad icon"), () => _credits.gameObject.SetActive(!_credits.gameObject.activeSelf));
        _creditsTab = credits;
    }

    private void Window(RectTransform window, int w, int h, string title, Sprite icon, Color face)
    {
        Box(window, "Shadow", 7, -12, w + 5, h - 6, new Color32(10, 22, 51, 75));
        Box(window, "Border", 0, -28, w, h - 56, Blue);
        Box(window, "Body", 0, -26, w - 16, h - 68, face);
        int y = h / 2 - 30;
        var header = Rect(window, "Title bar", 0, y, w, 60);
        header.gameObject.AddComponent<RectMask2D>();
        Picture(header, "Chrome", 0, -474, w, 1008, _art.Frame);
        if (icon) Picture(window, "Icon", -w / 2 + 36, y, 44, 44, icon);
        Text(window, icon ? -4 : -28, y, w - 146, 52, title, 32, Color.white, TextAlignmentOptions.Left, true);
    }

    // ------------------------------------------------ parts

    private static Image Picture(Transform parent, string id, float x, float y, float w, float h, Sprite sprite)
    {
        var image = Box(parent, id, x, y, w, h, Color.white);
        image.sprite = sprite;
        return image;
    }

    private static Button Clickable(Image image)
    {
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        var colors = button.colors;
        colors.highlightedColor = new Color32(200, 226, 255, 255);
        colors.selectedColor = Color.white;
        button.colors = colors;
        return button;
    }

    private static RectTransform Rect(Transform parent, string id, float x, float y, float w, float h)
    {
        var node = new GameObject(id, typeof(RectTransform)) { layer = parent.gameObject.layer };
        var rect = (RectTransform)node.transform;
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(w, h);
        rect.anchoredPosition = new Vector2(x, y);
        return rect;
    }

    private static Image Box(Transform parent, string id, float x, float y, float w, float h, Color color)
    {
        var image = Rect(parent, id, x, y, w, h).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private TMP_Text Text(Transform parent, float x, float y, float w, float h, string text, float size, Color color,
        TextAlignmentOptions align = TextAlignmentOptions.Left, bool title = false) =>
        UiKit.Fit(title ? UiKit.Title(parent, _font, text, x, y, w, h, size, color, align) : UiKit.Label(parent, _font, text, x, y, w, h, size, color, align), size * .75f);

    private Button Button(Transform parent, string id, float x, float y, float w, float h, string caption)
    {
        var face = Picture(parent, id, x, y, w, h, _art.Button);
        face.type = Image.Type.Sliced;
        var button = Clickable(face);
        button.transition = Selectable.Transition.SpriteSwap;
        button.spriteState = new SpriteState { highlightedSprite = _art.Hover, selectedSprite = _art.Hover, pressedSprite = _art.Pressed };
        Text(face.transform, 0, 0, w - 24, h - 8, caption, 32, Ink, TextAlignmentOptions.Center, true);
        return button;
    }
}

// One click chooses, two open. For icons and for the files in the bin.
public sealed class DesktopIcon : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    private const float Twice = .4f;
    private static DesktopIcon _chosen;
    internal Action Open;
    internal Action<bool> Over;
    internal Image Mark;
    private float _last = -9f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() => _chosen = null;

    public void OnPointerEnter(PointerEventData data) => Over?.Invoke(true);
    public void OnPointerExit(PointerEventData data) => Over?.Invoke(false);

    internal static void Choose(DesktopIcon icon)
    {
        if (_chosen && _chosen.Mark) _chosen.Mark.enabled = false;
        _chosen = icon;
        if (icon && icon.Mark) icon.Mark.enabled = true;
    }

    public void OnPointerClick(PointerEventData data)
    {
        if (data.button != PointerEventData.InputButton.Left) return;
        Choose(this);
        bool twice = Time.unscaledTime - _last < Twice;
        _last = twice ? -9f : Time.unscaledTime;
        if (twice) Open?.Invoke();
    }
}

// A word of a menu bar or a row of an open menu: blue under the pointer.
public sealed class MenuRow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    internal TMP_Text Label;
    internal Action Act;
    private Image _back;

    private void Awake()
    {
        _back = GetComponent<Image>();
        _back.raycastTarget = true;
    }

    private void Paint(bool lit)
    {
        if (Act == null) return;
        _back.color = lit ? new Color32(49, 106, 197, 255) : new Color32(0, 0, 0, 0);
        if (Label) Label.color = lit ? Color.white : UiKit.Ink;
    }

    public void OnPointerEnter(PointerEventData data) => Paint(true);
    public void OnPointerExit(PointerEventData data) => Paint(false);
    private void OnDisable() => Paint(false);

    public void OnPointerClick(PointerEventData data)
    {
        if (data.button == PointerEventData.InputButton.Left) Act?.Invoke();
    }
}

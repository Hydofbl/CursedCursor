using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Keep the desktop's own wallpaper, taskbar, shortcut buttons and document windows.
// ScreensManager chooses the wallpaper and loads the save in its Start.
[DefaultExecutionOrder(100)]
public sealed class RecoveryDesktop : MonoBehaviour
{
    private static readonly Color32 Ink = new Color32(19, 38, 78, 255);
    private static readonly Color32 Blue = new Color32(16, 68, 179, 255);
    private static readonly Color32 Green = new Color32(20, 111, 66, 255);
    private static readonly Color32 Paper = new Color32(242, 242, 230, 255);
    private TMP_FontAsset _font;
    private Transform _desktop;
    private RectTransform _view;
    private int _level;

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

    private static readonly Color32 Ice = new(214, 228, 254, 255);
    private static readonly Color32 Line = new(81, 121, 175, 255);
    private static readonly Color32 Surface = new(221, 228, 234, 255);
    private static readonly Color32 Lime = new(146, 216, 37, 255);
    private RecoveryArt _art;
    private Image _wallpaper;
    private RectTransform _taskbar;
    private RectTransform _tasks;
    private Transform _tabs;
    private Transform _credits;
    private TMP_Text _journal;
    private float _nextTask;
    private bool _arrived;
    private const string FileName = "IMG_0022.jpg";
    private bool Opening => _level == 1;

    private void Start()
    {
        _level = GameDataManager.Instance.GetLevel();
        _desktop = transform.Find(RunProgress.Finished ? "Desktop Final" : "Desktop Level " + Mathf.Clamp(_level, 1, 3));
        _font = GetComponentInChildren<TextMeshProUGUI>(true).font;
        // Nothing shrinks on other screens, there is only more desktop.
        GetComponent<CanvasScaler>().screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        _fresh = true;
        _born = Time.unscaledTime;
        _art = Resources.Load<RecoveryArt>("RecoveryArt");
        PrepareShell();
        Localization.LanguageChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        Localization.LanguageChanged -= Refresh;
    }

    private void PrepareShell()
    {
        var original = transform.Find("Desktop Level 1");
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
            heart.position = shortcuts.Find("Upgrade.exe").position;
            for (int i = original.childCount - 1; i > 0; --i)
            {
                var item = original.GetChild(i);
                item.SetParent(_desktop, false);
                item.SetSiblingIndex(1);
            }
            _tabs = _desktop.Find("Tabs");
            ending.SetAsLastSibling();
        }
        else _tabs = _desktop.Find(Opening ? "Tabs" : "Tabs Distorted");

        foreach (string path in new[] { "Backgrounds", "Taskbar", "StartMenu", "StartMenu(Opened)", "GadgetBar" })
        {
            Image image = _desktop.Find(path).GetComponent<Image>();
            var clean = original.Find(path);
            // At level 4 the artist's own broken desktop stays.
            if (clean && (_level < 4 || RunProgress.Finished)) image.sprite = clean.GetComponent<Image>().sprite;
            image.color = Color.white;
        }
        _wallpaper = _desktop.Find("Backgrounds").GetComponent<Image>();
        _taskbar = (RectTransform)_desktop.Find("Taskbar");

        var shop = _desktop.Find("Icons/Upgrade.exe") ?? _desktop.Find("Icons/Upgrade.exe (Unleashed)");
        if (shop)
        {
            shop.gameObject.SetActive(false);
            var secret = _desktop.Find("Icons/Heart of Null");
        }
        var shopWindow = _tabs.Find("Upgrade");
        if (shopWindow) shopWindow.gameObject.SetActive(false);

        // This document is normally inactive, so its original OnEnable would overwrite the entry.
        var body = _tabs.Find("Logbook/İç yazı");
        if (body)
        {
            body.GetComponent<LocalizedText>().enabled = false;
            _journal = body.GetComponent<TMP_Text>();
        }
        FitDesktop();
    }

    private void OnRectTransformDimensionsChange()
    {
        if (_taskbar) FitDesktop();
    }

    private readonly System.Collections.Generic.Dictionary<string, Vector2> _homes = new();

    // d: extra width on each side, b: extra height below the authored 1920 x 1080.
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
        foreach (var path in new[] { "StartMenu", "StartMenu(Opened)", "GadgetBar" })
        {
            var item = (RectTransform)_desktop.Find(path);
            if (!_homes.TryGetValue(path, out var home)) _homes[path] = home = item.localPosition;
            item.localPosition = new Vector3(home.x + (path == "GadgetBar" ? d : -d), -509.45f - inset);
        }
        _tabs.Find("Start Tab").localPosition = new Vector3(-d, -inset);
        if (_view) _view.anchoredPosition = new Vector2(0f, Tall * .15f);
        if (_corner) _corner.anchoredPosition = new Vector2(d, -inset);
        if (_storm)
        {
            var storm = (RectTransform)_storm.transform;
            storm.anchoredPosition = Vector2.zero;
            storm.sizeDelta = new Vector2(1920f + d * 2f, 1080f + inset * 2f);
            ((RectTransform)_critters.transform).sizeDelta = storm.sizeDelta;
        }
        if (_tasks) _tasks.anchoredPosition = new Vector2(-22.6f - d, 2f);
        if (_swarm)
        {
            ((RectTransform)_swarm.transform).anchoredPosition = new Vector2(d, -inset);
            _swarm.Widen(d);
        }
        if (_traces) ((RectTransform)_traces.transform).anchoredPosition = new Vector2(0f, -inset);
        Shortcuts();
        _clockHome = null;
    }

    private RectTransform _corner;
    private DesktopTraces _traces;
    private bool _fresh;
    private float _born;
    internal DesktopTraces Traces => _traces;

    private void Refresh()
    {
        if (_view)
        {
            _view.gameObject.SetActive(false);
            _tasks.gameObject.SetActive(false);
            Destroy(_view.gameObject);
            Destroy(_tasks.gameObject);
            if (_corner) Destroy(_corner.gameObject);
            _panes.Clear();
        }

        if (_journal)
        {
            string entry = _level switch
            {
                1 => "logbook.start", 2 => "logbook.body", 3 => "logbook.second",
                4 => "logbook.third", _ => "final.body"
            };
            _journal.text = Localization.Get(entry);
        }

        _view = Rect(_desktop, "Recovery", 0, 0, 1920, 1080);
        _view.SetSiblingIndex(2);
        _tasks = Rect(_taskbar, "Running", -22.6f, 2, 0, 0);
        _nextTask = -764;
        if (RunProgress.Finished)
        {
            FitDesktop();
            Ending();
            StartCoroutine(Plates());
            return;
        }

        if (!_swarm)
        {
            var layer = Rect(_desktop, "Swarm", 0, 0, 1920, 1080);
            _swarm = layer.gameObject.AddComponent<DesktopSwarm>();
            _traces = Rect(_desktop, "Traces", 0, 0, 1920, 1080).gameObject.AddComponent<DesktopTraces>();
        }
        _corner = Rect(_desktop, "Corner", 0, 0, 1920, 1080);
        _swarm.transform.SetSiblingIndex(1);
        _traces.transform.SetSiblingIndex(2);
        _view.SetSiblingIndex(4);
        // Lost ground stays lost: the hedge of the furthest level until the player gets past it.
        int stage = RunProgress.LastLoss ? Mathf.Max(_level, RunProgress.LastLevel) : _level;
        // Her windows lie on top of everything except her own message.
        if (!_storm)
        {
            var storm = Rect(_desktop, "Storm", 0, 0, 0, 0);
            _storm = storm.gameObject.AddComponent<PopupStorm>();
            _critters = Rect(_desktop, "Critters", 0, 0, 0, 0).gameObject.AddComponent<DesktopCritters>();
            _critters.Build(_font, _storm, AnyIcon);
            _critters.StartButton = _desktop.Find("StartMenu");
            _storm.Avoid = () => _shop != null && _shop.Open ? _shop.Body : null;
            _storm.Build(_font, stage, RunProgress.LastLoss, Say, () => LauncherOpen ? _play : null, () => _hand && _hand.Showing);
        }
        _critters.transform.SetAsLastSibling();
        _storm.transform.SetAsLastSibling();
        _corner.SetAsLastSibling();
        int head = RunProgress.KillerHead, last = RunProgress.Album.Count;
        // One big trace at a time: prints after a loss, error windows otherwise. Three times the same head earns a victory lap.
        bool lap = head >= 0 && last >= 3 && RunProgress.Album[last - 1].Head == head && RunProgress.Album[last - 2].Head == head && RunProgress.Album[last - 3].Head == head;
        _swarm.Set(stage, false, lap && RunProgress.LastLoss && VirusArt.I ? VirusArt.I.Heads[head].Clean : null, _font);
        _traces.Build(_font, _fresh && RunProgress.LastLoss);
        FitDesktop();
        Names();
        Viewer();
        Messenger();
        if (Resources.Load<UpgradeData>("UpgradeData")) Shop();
        Launcher();
        Toast();
        StartCoroutine(Plates());
        if (_fresh && Juice.Motion > 0f) _storm.Hand = _hand = DesktopHand.Come(this, _corner, _font);
        _fresh = false;
        if (RunProgress.Shield) Task("Hansette.exe");
        if (RunProgress.Quarantine) Task(Localization.Get("recovery.folder"));
        if (RunProgress.Fork) Task(Localization.Get("recovery.fork"));
    }

    private void Viewer()
    {
        int w = Opening ? 752 : 604;
        int h = Opening ? 810 : 636;
        var viewer = _viewer = Rect(_view, "Photo viewer", Opening ? -229 : -302, Opening ? 25 : -22, w, h);
        if (RunProgress.Copy)
        {
            for (int i = 3; i > 0; --i)
            {
                var trace = Rect(viewer, "Copy " + i, i * 37, i * 47, w - 42, h);
                Box(trace, "Underprint", 0, -26, w - 42, h - 52, Blue);
                Box(trace, "Paper", 0, -26, w - 56, h - 68, Ice);
                Header(trace, w - 42, h, FileName, null);
            }
        }
        string title = RunProgress.Copy ? "IMG_0022 (2).jpg" : FileName;
        Window(viewer, w, h, title, null, Surface);
        Hold(viewer, title, _art.Photo, false);
        if (Opening) Menu(viewer, w, h, "recovery.viewerMenu");
        int size = Opening ? 568 : 436;
        int y = Opening ? -18 : 7;
        if (RunProgress.Copy)
        {
            var copy = Print(viewer, -25, y + 5, size);
            copy.localRotation = Quaternion.Euler(0, 0, 6);
        }
        Print(viewer, RunProgress.Copy ? 19 : 0, y, size);
        int bottom = -h / 2 + 38;
        Box(viewer, "Status", 0, bottom, w - 16, 60, Paper);
        Label(viewer, -w / 2 + 122, bottom, 200, 45, RunProgress.Copy ? "2 / 2" : "1 / 1", 26, Ink);
        Label(viewer, 0, bottom, 136, 46, "100%", 25, Ink, TextAlignmentOptions.Center);
        string status = Opening ? Localization.Get("recovery.readOnly") : Localization.Format("recovery.files", RunProgress.Files);
        Label(viewer, w / 2 - 117, bottom, 186, 45, status, 26, Ink, TextAlignmentOptions.Right);
    }

    private RectTransform Print(Transform parent, int x, int y, int size)
    {
        var paper = Rect(parent, "Print", x, y, size, size);
        Box(paper, "Shadow", 1, -4, size + 32, size + 32, new Color32(16, 28, 48, 55));
        Box(paper, "Margin", 0, 0, size + 24, size + 24, Color.white);
        Picture(paper, FileName, 0, 0, size, size, _art.Photo);
        return paper;
    }

    private void Messenger()
    {
        string contact = Localization.Get("recovery.contact");
        string sender = Opening ? "Messenger" : _level == 2 ? contact : "Hansette";
        int w = Opening ? 600 : 768;
        int h = Opening ? 606 : 686;
        var chat = _chat = Rect(_view, "Messenger", 810 - w / 2, -270 + h / 2, w, h);
        Window(chat, w, h, sender, _art.Messenger, Ice);
        Hold(chat, sender, _art.Messenger, false);
        if (Opening)
        {
            Box(chat, "Profile", 0, 157, w - 16, 156, Ice);
            Box(chat, "Portrait rim", -204, 161, 123, 123, Line);
            Box(chat, "Portrait border", -204, 161, 117, 117, Color.white);
            Picture(chat, "Portrait", -204, 161, 108, 108, _art.Avatar);
            Label(chat, 64, 184, 356, 52, contact, 36, Ink);
            Online(chat, -100, 134, Localization.Get("recovery.online"), true);
            Box(chat, "Contacts", 0, -25, w - 16, 208, Color.white);
            Label(chat, -33, 40, 442, 48, "<b>" + Localization.Get("recovery.friends") + "</b>", 31, Ink);
            Online(chat, -235, -20, "Hansette", true);
            Online(chat, -235, -77, Localization.Get("final.title"), false);
            Box(chat, "Status", 0, -212, w - 16, 166, Paper);
            if (RunProgress.Files > 0) StarterShield(chat);
            else Label(chat, 0, -164, 526, 62, Localization.Get("recovery.guide"), 26, Ink);
            Label(chat, -138, -241, 242, 64, Localization.Format("recovery.files", RunProgress.Files), 29, Ink);
        }
        else
        {
            Menu(chat, w, h, "recovery.chatMenu");
            Online(chat, -328, 182, sender, true);
            Box(chat, "History rim", -126, -39, 454, 342, Line);
            Box(chat, "History", -126, -39, 448, 336, Color.white);
            Label(chat, -128, 88, 402, 43, Localization.Format("recovery.says", sender), 26, Blue);
            string message = _level == 2 ? "recovery.reply" : _level == 3 ? "recovery.hijack" : "recovery.last";
            Label(chat, -128, 18, 402, 92, Localization.Get(message), 34, Ink);
            Box(chat, "Attachment rim", -253, -111, 142, 142, Line);
            Box(chat, "Attachment paper", -253, -111, 136, 136, Color.white);
            Picture(chat, "Attachment", -253, -111, 126, 126, _art.Photo);
            Label(chat, -51, -112, 214, 66, FileName, 24, Ink);

            Box(chat, "Avatar rim", 236, 14, 226, 236, Line);
            Box(chat, "Avatar margin", 236, 14, 220, 230, Color.white);
            Picture(chat, "Avatar sky", 236, 14, 208, 218, _wallpaper.sprite);
            int extent = _level == 2 ? 206 : _level == 3 ? 251 : 310;
            var shadow = Picture(chat, "Escaped shadow", 236, 13, extent, extent, ShadowArt.Sprite);
            if (_level == 2 && !_arrived && GameFeel.IsScreenShakeOn)
            {
                _arrived = true;
                StartCoroutine(SettleIntoAvatar(shadow.rectTransform));
            }
            Fracture(319, -4, 196 + (_level - 2) * 86, 77, chat);
            if (_level >= 3) Fracture(240, 93, 252, 44, chat);
            Label(chat, -124, -272, 444, 48, Localization.Format("recovery.access", RunProgress.Corruption),
                27, Ink);
            Label(chat, -124, -311, 444, 42, Localization.Get("recovery.cost"), 24, Ink);
        }
        var launch = Button(chat, "Launch", w / 2 - 155, 62 - h / 2, 248, 76, Opening
            ? Localization.Get("recovery.play") : Localization.Format("recovery.continue", _level));
        launch.onClick.AddListener(ScenesManager.Instance.LoadSavedLevel);
    }

    private DesktopSwarm _swarm;
    private RectTransform _viewer, _chat;

    // Places a rectangle given in pixels from the top left corner of the 1920 x 1080 desktop.
    private RectTransform At(string id, float x, float y, float w, float h) => Rect(_view, id, x + w / 2 - 960, 540 - y - h / 2, w, h);

    private static readonly string[] IconNames = { "ReadMe.txt", "Tutorial.txt", "LogBook.txt", "LogBook.txt (Unleashed)", "CurseOfTheCursor", "Heart of Null", "../Geri Dönüşüm Kutusu" };
    private static readonly Vector2[] IconCells = { new(86, 264), new(232, 78), new(86, 450), new(86, 450), new(232, 264), new(232, 450), new(86, 78) };

    private Transform Icon(int i) => IconNames[i][0] == '.' ? _desktop.Find(IconNames[i].Substring(3)) : _desktop.Find("Icons/" + IconNames[i]) ?? _desktop.Find("Icons/" + IconNames[i] + " (1)");

    // Two clean icon columns in the upper left corner, on every screen shape.
    private void Shortcuts()
    {
        for (int i = 0; i < IconNames.Length; i++)
        {
            var icon = Icon(i);
            if (!icon) continue;
            icon.position = transform.TransformPoint(new Vector3(IconCells[i].x - 960 - Wide, 540 - IconCells[i].y + Tall * .5f));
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

    // She renames what she owns: the file nobody read, and at last the Start button.
    private void Names()
    {
        Rename("Icons/ReadMe.txt", RunProgress.SessionLosses >= 4 ? "desktop.readme.late" : null);
        Rename("StartMenu", RunProgress.SessionLosses >= 7 ? "hans.name" : null);
    }

    private void Rename(string path, string key)
    {
        var target = _desktop.Find(path);
        var label = target ? target.GetComponentInChildren<TMP_Text>(true) : null;
        if (!label || key == null) return;
        if (label.TryGetComponent<LocalizedText>(out var text)) text.enabled = false;
        label.text = Localization.Get(key);
    }

    // A dark plate behind each icon name: the names have to read on clouds, on hedges and on nothing.
    private IEnumerator Plates()
    {
        yield return null;
        for (int i = 0; i < IconNames.Length; i++)
        {
            var icon = Icon(i);
            var label = icon ? icon.GetComponentInChildren<TextMeshProUGUI>(true) : null;
            if (!label) continue;
            // Neighbours must not touch.
            if (label.rectTransform.rect.width > 134f) label.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 134f);
            label.ForceMeshUpdate();
            var bounds = label.textBounds;
            var old = icon.Find("Plate");
            var plate = old ? (RectTransform)old : UiKit.Round(icon, "Plate", 0, 0, 10, 10, 5, new Color32(10, 0, 20, 217));
            plate.SetSiblingIndex(0);
            plate.localPosition = label.transform.localPosition + bounds.center;
            plate.sizeDelta = new Vector2(bounds.size.x + 14f, bounds.size.y + 8f);
        }
    }

    // ------------------------------------------------ windows

    private sealed class Pane
    {
        public RectTransform Body, Tab;
        public Image Face, Edge;
        public Vector2 Home;
        public bool Open;
        public float Wait;
        public Spring T;
    }

    private readonly System.Collections.Generic.List<Pane> _panes = new();
    private Pane _launcher, _shop;
    // Where the hand has carried the launcher.
    internal Vector2 Push;
    internal float PushTilt;
    private Spring _backX, _backY, _backTurn;
    private bool _pushed, _frozen;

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

    private Pane Hold(RectTransform window, string title, Sprite icon, bool open)
    {
        var pane = new Pane { Body = window, Home = window.anchoredPosition, Open = open };
        pane.Wait = _fresh ? .05f + .07f * _panes.Count : 0f;
        pane.T.Value = open && (!_fresh || Juice.Motion <= 0f) ? 1f : 0f;
        _panes.Add(pane);
        Task(title, pane, icon);
        Move(pane, 0f);
        return pane;
    }

    private void Flip(Pane pane)
    {
        pane.Open = !pane.Open;
        if (Juice.Motion <= 0f) pane.T.Value = pane.Open ? 1f : 0f;
        pane.T.Speed = pane.Open ? 0f : 1.6f;
        if (pane.Open) pane.Body.SetAsLastSibling();
        pane.Tab.GetComponent<Springy>().Knock(pane.Open ? 1.6f : -1.6f);
    }

    // Down into the tab and up again: one spring for both ways, so a window never just appears.
    private void Move(Pane pane, float dt)
    {
        if (pane.Wait > 0f) pane.Wait -= dt;
        float t = pane.Wait > 0f ? pane.T.Value : pane.T.Step(pane.Open ? 1f : 0f, pane.Open ? 3.6f : 5.5f, pane.Open ? .78f : .95f, dt);
        bool shown = pane.Open || t > .04f;
        if (pane.Body.gameObject.activeSelf != shown) pane.Body.gameObject.SetActive(shown);
        pane.Face.color = pane.Open ? new Color32(18, 53, 127, 255) : new Color32(29, 79, 196, 255);
        pane.Edge.color = pane.Open ? new Color32(11, 42, 115, 255) : new Color32(44, 98, 214, 255);
        if (!shown) return;
        Vector2 tab = pane.Body.parent.InverseTransformPoint(pane.Tab.position);
        Vector2 at = Vector2.LerpUnclamped(tab, pane.Home, t);
        float turn = 0f;
        if (pane == _launcher) { at += Push; turn = PushTilt; }
        pane.Body.anchoredPosition = at;
        // The width arrives a little before the height.
        float w = Mathf.LerpUnclamped(.25f, 1f, t), h = Mathf.LerpUnclamped(.04f, 1f, t);
        pane.Body.localScale = new Vector3(Mathf.Max(.02f, w), Mathf.Max(.02f, h), 1f);
        pane.Body.localRotation = Quaternion.Euler(0f, 0f, turn);
    }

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
        if (!RunProgress.Finished && !_leaving && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))) ScenesManager.Instance.LoadSavedLevel();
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
        foreach (var pane in _panes) Move(pane, dt);
        if (!RunProgress.Finished) Clock(dt);
    }

    private bool _leaving;
    private RectTransform _photo, _play;
    private PopupStorm _storm;
    private DesktopCritters _critters;
    private DesktopHand _hand;

    // Into the photo: everything on the desktop goes first, the bin last.
    internal void Enter(int level)
    {
        if (_leaving) return;
        _leaving = true;
        var things = new System.Collections.Generic.List<Transform>();
        if (_toast) things.Add(_toast);
        if (_shop != null && _shop.Open) things.Add(_shop.Body);
        if (_launcher != null && _launcher.Open) things.Add(_launcher.Body);
        _critters.enabled = false;
        _storm.Give(things);
        things.Add(Icon(0));
        things.Add(Icon(6));
        Portal.Enter(level, LauncherOpen ? _photo : null, things);
    }

    private RectTransform Program(string id, float x, float y, float w, float h, string title, Sprite icon, out Pane pane)
    {
        var window = At(id, x, y, w, h);
        UiKit.Window(window, "Window", 0, 0, w, h, "literally bos frame", .5f, UiKit.Paper);
        UiKit.Picture(window, "Icon", -w / 2 + 42, h / 2 - 30, 42, 42, icon);
        UiKit.Label(window, _font, "<b>" + title + "</b>", 0, h / 2 - 28, w - 150, 44, 34, Color.white, TextAlignmentOptions.Left);
        var close = Picture(window, "Close", w / 2 - 32, h / 2 - 30, 42, 42, VirusArt.Get("X BUT"));
        var made = pane = Hold(window, title, icon, true);
        Clickable(close).onClick.AddListener(() => Flip(made));
        Springy.Add(close, .1f);
        return window;
    }

    // The one window that starts the game: the prize, the whole rule as a picture, and one green button.
    private void Launcher()
    {
        const float w = 868f, h = 704f;
        var window = Program("Launcher", 316, 56, w, h, Localization.Get("game.title") + ".exe", VirusArt.Get("hans icon"), out _launcher);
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
            p = In(638, 406, 88, 100);
            Springy.Add(UiKit.Picture(window, "Lock", p.x, p.y, 88, 100, VirusArt.Get("badge_lock")), 0f, .02f);
        }
        p = In(344, 500, 812, 92);
        UiKit.Label(window, _font, Localization.Get(_level == 1 ? "launcher.premise" : "launcher.premise" + _level), p.x, p.y, 812, 92, 34, Ink, TextAlignmentOptions.Left);
        p = In(344, 616, 268, 40);
        UiKit.Label(window, _font, "<b>" + Localization.Format("launcher.progress", Mathf.Min(_level, ScenesManager.LevelCount)) + "</b>", p.x, p.y, 268, 40, 28, Ink, TextAlignmentOptions.Left);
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
        play.Select();
    }

    private LauncherDemo _demo;

    private void Shop()
    {
        var window = Program("Shop", 1204, 56, 692, 704, "Upgrade.exe", VirusArt.Get("upgrade hans"), out _shop);
        var shop = window.gameObject.AddComponent<ShopWindow>();
        shop.Build(_font);
        shop.Refused = () => _storm.Nag("poor", true);
        shop.Bought = _ =>
        {
            if (_hand) _hand.Wait(.5f);
            // What the player buys is ground Hansette loses.
            _storm.Scare(3);
            _storm.Nag("buy", true);
            if (_demo) _demo.Upgrade();
        };
    }

    private RectTransform _toast;
    private TMP_Text _toastText;
    private Spring _toastIn, _toastHop;
    private bool _toastOpen;
    private float _toastAt;

    // Hansette talks from the corner, in the same message window as in the levels.
    private void Toast()
    {
        string key = RunProgress.LastLoss ? _traces.AlbumFull ? "hans.album" : RunProgress.LastLevel > 1 ? (RunProgress.SessionLosses % 2 == 0 ? "hans.lostFar" : "hans.lostAt") : "hans.lost" :
            _level == 1 ? "hans.first" : RunProgress.PushedBack ? "hans.pushed" : "hans.level" + _level;
        var toast = _toast = UiKit.Box(_corner, "Hansette", 1630 - 960, 540 - 928, 560, 176, Color.white);
        var note = toast.GetComponent<Image>();
        note.sprite = UiKit.Sliced("msn notification", new Vector4(150, 60, 130, 130), .5f);
        note.type = Image.Type.Sliced;
        var face = UiKit.Picture(toast, "Face", -198, 8, 104, 104, VirusArt.Get(_level >= 3 ? "hansette_face_ds" : "hansette_face"));
        Springy.Add(face, 0f, .02f);
        UiKit.Label(toast, _font, "Hansette", 22, 46, 300, 34, 26, new Color32(15, 76, 191, 255), TextAlignmentOptions.Left);
        _toastText = UiKit.Label(toast, _font, "", 58, -8, 372, 76, 28, Ink, TextAlignmentOptions.TopLeft);
        var close = Box(toast, "Close", 228, 46, 48, 48, Color.clear);
        Clickable(close).onClick.AddListener(() => _toastOpen = false);
        _toastIn.Value = Juice.Motion > 0f ? 1f : 0f;
        _toastText.text = Localization.Format(key, RunProgress.LastLevel);
        _toastOpen = true;
        _toastAt = Time.unscaledTime + (_fresh ? 1f : 0f);
        toast.anchoredPosition = new Vector2(1500, 540 - 928);
        StartCoroutine(MoveToast(toast));
    }

    internal void Say(string key)
    {
        if (!_toastText) return;
        _toastText.text = Localization.Get(key);
        _toastOpen = true;
        _toastIn.Speed -= .9f * Juice.Motion;
    }

    private IEnumerator MoveToast(RectTransform toast)
    {
        bool under = false;
        while (toast)
        {
            if (!(_leaving && Portal.Open))
            {
                bool open = _toastOpen && Time.unscaledTime > _toastAt;
                float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
                float t = _toastIn.Step(open ? 0f : 1f, 2.8f, .55f, dt);
                // The truck drives into it.
                bool hit = _critters && _critters.Front > toast.TransformPoint(toast.rect.min).x;
                if (hit && !under) _toastHop.Speed = 600f * Juice.Motion;
                under = hit;
                toast.anchoredPosition = new Vector2(1630 - 960 + 640f * t, 540 - 928 + _toastHop.Step(0f, 5f, .35f, dt));
            }
            yield return null;
        }
    }

    private static IEnumerator SettleIntoAvatar(RectTransform shadow)
    {
        Vector2 home = shadow.anchoredPosition;
        for (float elapsed = 0; shadow && elapsed < .42f; elapsed += Time.unscaledDeltaTime)
        {
            float t = Mathf.Clamp01((elapsed - .18f) / .24f);
            float remaining = 1 - t;
            float offset = remaining * remaining * (1 - 2.3f * t);
            shadow.anchoredPosition = home + new Vector2(-38, 12) * offset;
            shadow.localScale = Vector3.one * (1 + .12f * offset);
            yield return null;
        }
        if (!shadow) yield break;
        shadow.anchoredPosition = home;
        shadow.localScale = Vector3.one;
    }

    private void Online(Transform parent, int x, int y, string name, bool online)
    {
        var light = Box(parent, "Presence", x, y, 23, 23, online ? Green : Line);
        Box(light.transform, "Light", 0, 0, 17, 17, online ? Lime : Color.white);
        Box(light.transform, "Shine", -4, 4, 5, 5, Color.white);
        Label(parent, x + 182, y, 308, 46, name, 30, Ink);
    }

    private void StarterShield(Transform chat)
    {
        var strip = Box(chat, "Starter shield", 0, -164, 554, 56, Paper);
        var shield = Clickable(strip);
        Box(strip.transform, "Outline", -242, 0, 32, 32, Ink);
        Box(strip.transform, "Checkbox", -242, 0, 26, 26, Color.white);
        var tick = Rect(strip.transform, "Check", -242, 0, 30, 30);
        Box(tick, "Short", -6, -2, 13, 6, Green).transform.localRotation = Quaternion.Euler(0, 0, -45);
        Box(tick, "Long", 4, 1, 22, 6, Green).transform.localRotation = Quaternion.Euler(0, 0, 52);
        tick.gameObject.SetActive(RunProgress.StartShield);
        Label(strip.transform, 26, 0, 472, 42, Localization.Get("recovery.shield"), 27, Ink);
        shield.onClick.AddListener(() =>
        {
            RunProgress.StartShield = !RunProgress.StartShield;
            tick.gameObject.SetActive(RunProgress.StartShield);
        });
    }

    private void Ending()
    {
        // The same hill and clock remain visible through the opening in the silhouette.
        Crack(new(-136, 250), new(-348, 378), new(-445, 393), new(-588, 540));
        Crack(new(-160, 144), new(-480, 82), new(-567, 143), new(-960, 189));
        Crack(new(238, 246), new(447, 338), new(530, 365), new(706, 540));
        Crack(new(312, 62), new(561, 158), new(658, 147), new(960, 276));
        Crack(new(269, -39), new(625, -67), new(760, -21), new(960, -85));
        Crack(new(-176, -189), new(-349, -310), new(-510, -358), new(-686, -478));
        Crack(new(-6, -280), new(-54, -364), new(-59, -401), new(-123, -478));
        var voidImage = Picture(_view, "Sky opening", 66, 46, 856, 922, ShadowArt.Sprite);
        voidImage.gameObject.AddComponent<Mask>().showMaskGraphic = true;
        var tunnel = Rect(voidImage.transform, "Receding titles", -34, -4, 0, 0);
        EndDesktop.Attach(_view, tunnel, 606f);
        Fracture(-213, 208, 495, 158);
        Fracture(336, 375, 770, 120);
        Fracture(254, -284, 488, 123);
        Fracture(-572, -317, 744, 128);
        var viewer = Rect(_view, "Photo viewer", -464, -109, 364, 380);
        viewer.localRotation = Quaternion.Euler(0, 0, 6);
        Window(viewer, 364, 380, "IMG_0022", null, Surface, false);
        Print(viewer, 0, -26, 269);
        string title = Localization.Get("final.title");
        var chat = Rect(_view, "Messenger", 554, -235, 594, 316);
        Window(chat, 594, 316, title, _art.Messenger, Ice, false);
        Box(chat, "Message rim", 0, 23, 542, 106, Line);
        Box(chat, "Message", 0, 23, 536, 100, Color.white);
        Label(chat, 0, 23, 488, 86, Localization.Get("final.body"), 38, Ink);
        var restart = Button(chat, "Restart", 120, -89, 296, 78, Localization.Get("recovery.restart"));
        restart.onClick.AddListener(RunProgress.NewRun);
        restart.Select();
        Hold(chat, title, _art.Messenger, true);
        CreditsTab();
    }

    private void CreditsTab()
    {
        Task(Localization.Get("recovery.credits"));
        var tab = _tasks.GetChild(_tasks.childCount - 1);
        Clickable(tab.GetComponent<Image>()).onClick.AddListener(() => _credits.gameObject.SetActive(!_credits.gameObject.activeSelf));
        Springy.Add(tab, .03f);
    }

    private void Crack(params Vector2[] path)
    {
        for (int i = 1; i < path.Length; ++i)
        {
            Vector2 delta = path[i] - path[i - 1];
            Vector2 midpoint = (path[i] + path[i - 1]) * .5f;
            var segment = Rect(_view, "Crack", midpoint.x, midpoint.y, delta.magnitude, 3);
            segment.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            Box(segment, "Edge", 0, -2, delta.magnitude + 2, 5, new Color32(6, 21, 65, 125));
            Box(segment, "Light", 0, 0, delta.magnitude + 2, 3, Color.white);
        }
    }

    private void Fracture(int x, int y, int w, int h, Transform parent = null)
    {
        var group = Rect(parent ? parent : _view, "Signal loss", x, y, w, h);
        for (int i = 0; i < 13; ++i)
        {
            float left = w * ((i * 13 % 23) / 23f - .5f) * .66f;
            float top = h * ((i * 19 % 17) / 17f - .5f);
            float width = w * (.1f + .02f * (i * 3 % 16));
            var band = Box(group, "Scan", left, top, width, 2 + i % 4, new Color32(7, 5, 23, 239));
            if (i % 3 != 0) continue;
            Box(band.transform, "Cyan", width * .21f, 2, width * .5f, 3, new Color32(149, 232, 230, 235));
            Box(band.transform, "Magenta", width * .45f, -3, width * .1f, 2, new Color32(162, 74, 244, 215));
        }
    }

    private void Window(RectTransform window, int w, int h, string title, Sprite icon, Color face, bool canHide = true)
    {
        Box(window, "Shadow", 7, -12, w + 5, h - 6, new Color32(10, 22, 51, 75));
        Box(window, "Border", 0, -28, w, h - 56, Blue);
        Box(window, "Body", 0, -26, w - 16, h - 68, face);
        Header(window, w, h, title, icon);
        if (!canHide) return;
        var close = Picture(window, "Close", w / 2 - 36, h / 2 - 30, 43, 43, _art.Close);
        Clickable(close).onClick.AddListener(() => { var pane = _panes.Find(p => p.Body == window); if (pane != null) Flip(pane); });
    }

    private void Header(RectTransform window, int w, int h, string title, Sprite icon)
    {
        int y = h / 2 - 30;
        var header = Rect(window, "Title bar", 0, y, w, 60);
        header.gameObject.AddComponent<RectMask2D>();
        Picture(header, "Chrome", 0, -474, w, 1008, _art.Frame);
        if (icon) Picture(window, "Icon", -w / 2 + 36, y, 44, 44, icon);
        Label(window, icon ? -4 : -28, y, w - 146, 52, "<b>" + title + "</b>", 32, Color.white);
    }

    private void Menu(Transform window, int w, int h, string key)
    {
        int y = h / 2 - 86;
        Box(window, "Divider", 0, y - 26, w - 16, 4, new Color32(171, 180, 188, 255));
        Box(window, "Menu", 0, y, w - 16, 52, Paper);
        Label(window, 0, y, w - 54, 44, Localization.Get(key), 25, Ink);
    }

    private void Task(string name, Pane pane = null, Sprite icon = null)
    {
        const int width = 284;
        // Never under the clock.
        if (_nextTask + width > 712 + Wide * 2f) return;
        var tab = Box(_tasks, "Task " + name, _nextTask + width / 2, 0, width, 50, Color.clear);
        var edge = UiKit.Round(tab.transform, "Edge", 0, 0, width, 50, 6, new Color32(11, 42, 115, 255));
        var face = UiKit.Round(tab.transform, "Face", 0, 0, width - 4, 46, 5, new Color32(18, 53, 127, 255));
        _nextTask += width + 8;
        if (pane != null)
        {
            Picture(tab.transform, "Icon", -115, 0, 36, 36, icon);
            pane.Tab = tab.rectTransform;
            pane.Face = face.GetComponent<Image>();
            pane.Edge = edge.GetComponent<Image>();
            Clickable(tab).onClick.AddListener(() => Flip(pane));
            Springy.Add(tab, .03f);
        }
        Label(tab.transform, icon ? 22 : 0, 0, width - (icon ? 68 : 20), 43, name, name.Length > 16 ? 23 : 25, Color.white, TextAlignmentOptions.Center);
    }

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
        var colors = button.colors;
        colors.highlightedColor = new Color32(200, 226, 255, 255);
        colors.selectedColor = new Color32(209, 218, 242, 255);
        button.colors = colors;
        return button;
    }

    private static RectTransform Rect(Transform parent, string id, float x, float y, float w, float h)
    {
        var node = new GameObject(id, typeof(RectTransform));
        node.layer = parent.gameObject.layer;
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

    private void Label(Transform parent, float x, float y, float w, float h, string text, float size,
        Color color, TextAlignmentOptions align = TextAlignmentOptions.Left)
    {
        var label = Rect(parent, "Caption", x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = _font;
        label.fontSize = label.fontSizeMax = size;
        label.fontSizeMin = size * 0.75f;
        label.enableAutoSizing = true;
        label.alignment = align;
        label.color = color;
        label.raycastTarget = false;
        label.text = text;
    }

    private Button Button(Transform parent, string id, int x, int y, int w, int h, string caption)
    {
        var face = Picture(parent, id, x, y, w, h, _art.Button);
        face.type = Image.Type.Sliced;
        var button = Clickable(face);
        button.transition = Selectable.Transition.SpriteSwap;
        button.spriteState = new SpriteState
        {
            highlightedSprite = _art.Hover, selectedSprite = _art.Hover, pressedSprite = _art.Pressed
        };
        Label(face.transform, 0, 0, w - 24, h - 8, "<b>" + caption + "</b>", 32, Ink, TextAlignmentOptions.Center);
        return button;
    }
}

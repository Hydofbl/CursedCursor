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
    private Material _signal;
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
        _art = Resources.Load<RecoveryArt>("RecoveryArt");
        if (_level >= 3)
        {
            var shader = Resources.Load<Shader>("RecoverySignal");
            if (shader && shader.isSupported)
            {
                _signal = new Material(shader);
                _signal.SetFloat("_Shift", _level == 3 ? .004f : .009f);
            }
        }
        PrepareShell();
        Localization.LanguageChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        Localization.LanguageChanged -= Refresh;
        if (_signal) Destroy(_signal);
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
            if (clean) image.sprite = clean.GetComponent<Image>().sprite;
            image.color = Color.white;
        }
        _wallpaper = _desktop.Find("Backgrounds").GetComponent<Image>();
        _taskbar = (RectTransform)_desktop.Find("Taskbar");

        var shop = _desktop.Find("Icons/Upgrade.exe") ?? _desktop.Find("Icons/Upgrade.exe (Unleashed)");
        if (shop)
        {
            shop.gameObject.SetActive(false);
            var secret = _desktop.Find("Icons/Heart of Null");
            if (secret && secret.gameObject.activeSelf) secret.position = shop.position;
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

    private void FitDesktop()
    {
        // The authored desktop is a 100 x 100 pivot on a width-matched 1920 canvas.
        float height = ((RectTransform)transform).rect.height;
        if (height <= 0) return;
        float inset = (height - 1080) / 2;
        _wallpaper.rectTransform.sizeDelta = new Vector2(1920, height);
        _taskbar.anchoredPosition = new Vector2(22.6f, -511.94f - inset);
        foreach (var path in new[] { "StartMenu", "StartMenu(Opened)", "GadgetBar" })
        {
            var item = (RectTransform)_desktop.Find(path);
            item.localPosition = new Vector3(item.localPosition.x, -509.45f - inset);
        }
        _tabs.Find("Start Tab").localPosition = Vector3.down * inset;
        if (_view) _view.localScale = Vector3.one * Mathf.Clamp01((height - 100) / 900);
    }

    private void Refresh()
    {
        if (_view)
        {
            _view.gameObject.SetActive(false);
            _tasks.gameObject.SetActive(false);
            Destroy(_view.gameObject);
            Destroy(_tasks.gameObject);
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
        FitDesktop();
        if (RunProgress.Finished)
        {
            Ending();
            return;
        }

        if (_level >= 3)
        {
            Fracture(-537, 323, 390, 68);
            Fracture(735, -276, 365, 72);
            if (_level >= 4)
            {
                Fracture(326, 366, 705, 88);
                Fracture(-80, -350, 614, 67);
            }
        }
        Viewer();
        Messenger();
        if (RunProgress.Shield) Task("Hansette.exe");
        if (RunProgress.Quarantine) Task(Localization.Get("recovery.folder"));
        if (RunProgress.Fork) Task(Localization.Get("recovery.fork"));
    }

    private void Viewer()
    {
        int w = Opening ? 752 : 604;
        int h = Opening ? 810 : 636;
        var viewer = Rect(_view, "Photo viewer", Opening ? -229 : -302, Opening ? 25 : -22, w, h);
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
        Task(title, viewer, _art.Photo);
        if (Opening) Menu(viewer, w, h, "recovery.viewerMenu");
        int size = Opening ? 568 : 436;
        int y = Opening ? -18 : 7;
        if (RunProgress.Copy)
        {
            var copy = Print(viewer, -25, y + 5, size, false);
            copy.localRotation = Quaternion.Euler(0, 0, 6);
        }
        var photo = Print(viewer, RunProgress.Copy ? 19 : 0, y, size, Opening);
        if (_level >= 3) Fracture(0, -125, size - 12, _level >= 4 ? 80 : 32, photo);
        int bottom = -h / 2 + 38;
        Box(viewer, "Status", 0, bottom, w - 16, 60, Paper);
        Label(viewer, -w / 2 + 122, bottom, 200, 45, RunProgress.Copy ? "2 / 2" : "1 / 1", 26, Ink);
        Label(viewer, 0, bottom, 136, 46, "100%", 25, Ink, TextAlignmentOptions.Center);
        string status = Opening ? Localization.Get("recovery.readOnly") : Localization.Format("recovery.files", RunProgress.Files);
        Label(viewer, w / 2 - 117, bottom, 186, 45, status, 26, Ink, TextAlignmentOptions.Right);
    }

    private RectTransform Print(Transform parent, int x, int y, int size, bool haunted)
    {
        var paper = Rect(parent, "Print", x, y, size, size);
        Box(paper, "Shadow", 1, -4, size + 32, size + 32, new Color32(16, 28, 48, 55));
        Box(paper, "Margin", 0, 0, size + 24, size + 24, Color.white);
        var image = Picture(paper, FileName, 0, 0, size, size, _art.Photo);
        if (_signal) image.material = _signal;
        if (haunted)
            Picture(paper, "Behind the shoulder", -.262f * size, .194f * size,
                .304f * size, .427f * size, ShadowArt.Sprite);
        return paper;
    }

    private void Messenger()
    {
        string contact = Localization.Get("recovery.contact");
        string sender = Opening ? "Messenger" : _level == 2 ? contact : "Hansette";
        int w = Opening ? 600 : 768;
        int h = Opening ? 606 : 686;
        var chat = Rect(_view, "Messenger", 810 - w / 2, -270 + h / 2, w, h);
        Window(chat, w, h, sender, _art.Messenger, Ice);
        Task(sender, chat, _art.Messenger);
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
        launch.Select();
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
        float width = 606;
        for (int i = 0; i < 8; i++)
        {
            float height = width * .82f;
            Box(tunnel, "Rim", 0, 0, width, height, new Color32(167, 193, 240, 255));
            Box(tunnel, "Void", 0, 0, width * .954f, height * .925f, new Color32(3, 4, 23, 255));
            Box(tunnel, "Title", 0, height * .43f, width, height * .14f,
                Color32.Lerp(new Color32(24, 143, 255, 255), new Color32(8, 8, 108, 255), i / 7f));
            width *= .78f;
        }
        var eye = Rect(tunnel, "Eye", -11, 5, 0, 0);
        eye.localRotation = Quaternion.Euler(0, 0, 11);
        Box(eye, "Red", 0, 5, 168, 25, new Color32(255, 0, 135, 255));
        Box(eye, "Blue", 0, -5, 168, 25, new Color32(0, 239, 255, 255));
        Box(eye, "White", 0, 0, 168, 22, Color.white);
        Fracture(-213, 208, 495, 158);
        Fracture(336, 375, 770, 120);
        Fracture(254, -284, 488, 123);
        Fracture(-572, -317, 744, 128);
        var viewer = Rect(_view, "Photo viewer", -464, -109, 364, 380);
        viewer.localRotation = Quaternion.Euler(0, 0, 6);
        Window(viewer, 364, 380, "IMG_0022", null, Surface, false);
        Print(viewer, 0, -26, 269, false);
        string title = Localization.Get("final.title");
        var chat = Rect(_view, "Messenger", 554, -235, 594, 316);
        Window(chat, 594, 316, title, _art.Messenger, Ice, false);
        Box(chat, "Message rim", 0, 23, 542, 106, Line);
        Box(chat, "Message", 0, 23, 536, 100, Color.white);
        Label(chat, 0, 23, 488, 86, Localization.Get("final.body"), 38, Ink);
        var restart = Button(chat, "Restart", 120, -89, 296, 78, Localization.Get("recovery.restart"));
        restart.onClick.AddListener(RunProgress.NewRun);
        restart.Select();
        Task(title, chat, _art.Messenger);
        Task(Localization.Get("recovery.credits"), _credits, _art.Avatar);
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
            Box(band.transform, "Cyan", width * .21f, 2, width * .5f, 3, new Color32(0, 239, 255, 235));
            Box(band.transform, "Magenta", width * .45f, -3, width * .1f, 2, new Color32(255, 0, 135, 215));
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
        Clickable(close).onClick.AddListener(() => window.gameObject.SetActive(false));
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

    private void Task(string name, Transform target = null, Sprite icon = null)
    {
        int width = target ? 284 : 262;
        var tab = Picture(_tasks, "Task " + name, _nextTask + width / 2, 0, width, 50, _art.Tab);
        _nextTask += width + 8;
        if (target)
        {
            Picture(tab.transform, "Icon", -109, 0, 36, 36, icon);
            Clickable(tab).onClick.AddListener(() => target.gameObject.SetActive(!target.gameObject.activeSelf));
        }
        else tab.color = new Color32(255, 149, 173, 255);
        Label(tab.transform, icon ? 24 : 0, 0, width - (icon ? 64 : 20), 43, name, 25, Color.white,
            TextAlignmentOptions.Center);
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

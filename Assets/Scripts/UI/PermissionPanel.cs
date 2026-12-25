using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Permission = RunProgress.Permission;

// One overlay per level. All interaction stays inside the game's desktop.
public sealed class PermissionPanel : MonoBehaviour
{
    private static PermissionPanel _instance;
    private TMP_FontAsset _font;
    private RectTransform _modal;
    private TMP_Text _hint;
    private float _noticeUntil;
    private Room _lastRoom;
    private int _lastCount = -1;
    private bool _lastKey;

    internal static void Attach()
    {
        var go = new GameObject("Access", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 150;
        var scale = go.GetComponent<CanvasScaler>();
        scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution = new Vector2(1920, 1080);
        scale.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        _instance = go.AddComponent<PermissionPanel>();
        _instance._font = IngameUIManager.Instance.HudFont;
        _instance.BuildStrip(go.transform);
    }

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }

    // Two lines in the frame of the level: the goal of the run, and what to do right now.
    private void BuildStrip(Transform canvas)
    {
        _strip = Box(canvas, "Objective", 0, -54, 780, 96, Color.clear);
        _strip.anchorMin = _strip.anchorMax = new Vector2(.5f, 1f);
        UiKit.Window(_strip, "Window", 0, 0, 780, 96, UiKit.LevelFrame, .36f, UiKit.Paper);
        _goal = UiKit.Label(_strip, _font, "", -110, 26, 524, 38, 26, UiKit.LevelTitle, TextAlignmentOptions.Left);
        _rooms = UiKit.Label(_strip, _font, "", 262, 26, 220, 38, 26, UiKit.LevelTitle, TextAlignmentOptions.Right);
        _hint = Label(_strip, "", VirusTuning.LevelIndex == 3 ? -8 : 0, -21, 700, 44, 30, UiKit.Ink);
        _stripItem = Juice.Add(_hint.transform, 0f, 0f);
    }

    private RectTransform _strip;
    private TMP_Text _goal, _rooms;
    private Juice.Item _stripItem;
    private Language _lastLanguage;

    internal static void Notify(string key)
    {
        if (!_instance) return;
        _instance.Show(Localization.Get(key));
        _instance._noticeUntil = Time.unscaledTime + 2.6f;
        _instance._lastCount = -1;
    }

    private void Show(string text)
    {
        if (_hint.text == text) return;
        _hint.text = text;
        _stripItem.Punch(2.5f);
    }

    private void Update()
    {
        var dc = DungeonController.Instance;
        bool active = dc && dc.CurrentRoom && GameManager.Instance.CurrentState == GameState.Gameplay && !RunProgress.Choosing && !BossEnemy.Current;
        if (_strip.gameObject.activeSelf != active) _strip.gameObject.SetActive(active);
        if (!active) return;
        Room room = dc.CurrentRoom;
        int left = room.EnemiesLeft;
        bool notice = Time.unscaledTime < _noticeUntil;
        if (_lastRoom == room && _lastCount == left && _lastKey == dc.HasKey && _lastLanguage == Localization.Language) return;
        _goal.text = "<b>" + Localization.Get(dc.HasKey ? "goal.guardian" : "goal.key") + "</b>";
        _rooms.text = string.Format(Localization.Get("goal.rooms"), Mathf.Max(1, RunHud.RoomsEntered), dc.LoadedRooms.Count);
        if (notice) return;
        _lastRoom = room;
        _lastCount = left;
        _lastKey = dc.HasKey;
        _lastLanguage = Localization.Language;
        if (left > 0)
            Show(Localization.Format(room.Role switch
            {
                RoomRole.Start => "now.start", RoomRole.Key => "now.key", RoomRole.Risk => "now.risk", RoomRole.File => "now.file", _ => "now.fight"
            }, left));
        else Show(Localization.Get(dc.HasKey ? "now.exit" : "now.pick"));
    }

    internal static void Open() => _instance.Build();

    internal static void Close()
    {
        if (!_instance || !_instance._modal) return;
        _instance.StopAllCoroutines();
        _instance._modal.gameObject.SetActive(false);
        Destroy(_instance._modal.gameObject);
    }

    private void Build()
    {
        var cards = RunProgress.Offer;
        _opened = Time.unscaledTime;
        _taken = false;
        _faces.Clear();
        _icons.Clear();
        _modal = Box(transform, "Permissions", 0, 0, 0, 0, new Color32(4, 10, 38, 184));
        _modal.anchorMin = Vector2.zero;
        _modal.anchorMax = Vector2.one;
        _modal.GetComponent<Image>().raycastTarget = true;
        // One card gets the same window as three: the title and the price line need the room.
        float width = Mathf.Max(3, cards.Count) * 444 + 48;
        var frame = (RectTransform)UiKit.Window(_modal, "Dialog", 0, 3, width, 930, "literally bos frame", .5f, UiKit.Paper).transform.parent;
        float left = -width / 2;
        UiKit.Picture(frame, "Messenger", left + 48, 435, 42, 42, VirusArt.Get("msn icon"));
        var bar = UiKit.Label(frame, _font, Localization.Get("card.window"), left + 84 + 400, 436, 800, 48, 32, Color.white, TextAlignmentOptions.Left);
        UiKit.Label(frame, _font, Localization.Get("card.choose"), left + 36 + 425, 362, 850, 56, 40, UiKit.Ink, TextAlignmentOptions.Left);
        _virus = UiKit.Label(frame, _font, "", -left - 36 - 220, 362, 440, 48, 30, UiKit.Price, TextAlignmentOptions.Right);
        ShowVirus(false);
        Button first = null;
        for (int i = 0; i < cards.Count; i++)
        {
            var button = MakeCard(frame, cards[i], (i - (cards.Count - 1) * .5f) * 444);
            StartCoroutine(Deal((RectTransform)button.transform, i));
            if (!first) first = button;
        }
        var pass = UiKit.XpButton(frame, _font, "Skip", left + 36 + 150, -401, 300, 68, Localization.Get("card.skip"));
        pass.onClick.AddListener(() => { if (Ready) RunProgress.Choose(null); });
        if (RunProgress.Rerolls > 0)
        {
            var again = UiKit.XpButton(frame, _font, "Reroll", -left - 36 - 190, -401, 380, 68, Localization.Format("card.reroll", RunProgress.Rerolls));
            again.onClick.AddListener(() => { if (Ready) RunProgress.Reroll(); });
        }
        if (EventSystem.current) EventSystem.current.SetSelectedGameObject(first.gameObject);
        StartCoroutine(Reveal(frame));
        StartCoroutine(Fidget());
        StartCoroutine(RunWindow.Whisper(bar, "card"));
    }

    // The price of any card, shown at the moment of choice.
    private void ShowVirus(bool next)
    {
        string share = Localization.Format("hud.percent", RunProgress.VirusShare());
        _virus.text = Localization.Get("card.share") + " " + share + (next ? "  >  " + Localization.Format("hud.percent", RunProgress.VirusShare(1)) : "");
    }

    private TMP_Text _virus;
    private bool _taken;
    private float _opened;
    // A swipe that ends on a card must not pick it.
    private bool Ready => !_taken && Time.unscaledTime - _opened > .45f;

    // Cards land one after the other, overshoot a little and settle.
    private static IEnumerator Deal(RectTransform card, int index)
    {
        Vector2 home = card.anchoredPosition;
        bool dealt = false;
        for (float t = -index * .35f; card && t < 1f; t += Time.unscaledDeltaTime / .24f)
        {
            if (!dealt && t >= 0f) { dealt = true; Sfx.Play(Sound.Pop, .25f, 1.5f + .1f * index); }
            float p = Mathf.Clamp01(t), left = 1f - p;
            float offset = left * left * (1f - 2.7f * p);
            card.anchoredPosition = home + Vector2.down * (900f * offset);
            card.localRotation = Quaternion.Euler(0, 0, (index - 1) * -7f * offset - 5f * offset);
            yield return null;
        }
        if (!card) yield break;
        card.anchoredPosition = home;
        card.localRotation = Quaternion.identity;
    }

    private static IEnumerator Reveal(RectTransform panel)
    {
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime / .18f)
        {
            float left = 1 - t;
            panel.localScale = Vector3.one * (1 - .09f * left * left * Mathf.Cos(4 * t));
            yield return null;
        }
        panel.localScale = Vector3.one;
    }

    // One card is one small window: the power on white, Hansette's price on purple. Both always visible.
    private Button MakeCard(RectTransform body, Permission p, float x)
    {
        string key = "card." + p;
        var root = Box(body, p.ToString(), x, -13, 420, 660, Color.clear);
        root.GetComponent<Image>().raycastTarget = true;
        var card = Box(root, "Card", 0, 0, 420, 660, Color.clear);
        var ring = UiKit.Round(card, "Ring", 0, 0, 438, 678, 44, UiKit.Ink);
        UiKit.Round(ring, "Ring", 0, 0, 432, 672, 41, UiKit.Ring);
        ring.gameObject.SetActive(false);
        var chrome = UiKit.Window(card, "Window", 0, 0, 420, 660, "mini frame", .5f, Color.white);
        chrome.transform.parent.name = "Window";
        var window = chrome.transform.parent;
        UiKit.Label(window, _font, Localization.Get(key), 0, 300, 372, 48, 32, Color.white, TextAlignmentOptions.Left);
        _icons.Add((UiKit.Picture(window, "Icon", 0, 170, 160, 160, VirusArt.Get("card_" + p)).rectTransform, p, ring));
        UiKit.Label(window, _font, Localization.Get(key + ".effect"), 0, -12, 372, 160, 30, UiKit.Ink, TextAlignmentOptions.TopLeft);
        UiKit.Round(window, "Price", 0, -212, 400, 206, 12, UiKit.PriceBack);
        var face = UiKit.Picture(window, "Face", -162, -148, 52, 52, VirusArt.Get(VirusTuning.LevelIndex >= 2 ? "hansette_face_ds" : "hansette_face"));
        UiKit.Label(window, _font, Localization.Get("card.price"), 28, -148, 312, 40, 26, UiKit.Price, TextAlignmentOptions.Left);
        UiKit.Label(window, _font, Localization.Get(key + ".access"), 0, -238, 372, 120, 28, UiKit.Price, TextAlignmentOptions.TopLeft);

        var button = root.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        var hover = root.gameObject.AddComponent<CardHover>();
        hover.Body = card;
        hover.Ring = ring;
        _faces.Add((x, face.rectTransform));
        hover.Changed = on => { ShowVirus(on); if (on && !_taken) StartCoroutine(Look(x)); };
        button.onClick.AddListener(() => { if (Ready) StartCoroutine(Take(p, root, chrome, face.rectTransform)); });
        return button;
    }

    private readonly System.Collections.Generic.List<(float X, RectTransform Face)> _faces = new();

    private readonly System.Collections.Generic.List<(RectTransform Icon, Permission Card, RectTransform Ring)> _icons = new();

    // One waiting card after the other does its job for a moment, in four poses. The card being read keeps still.
    private IEnumerator Fidget()
    {
        if (Juice.Motion <= 0f) yield break;
        yield return new WaitForSecondsRealtime(1.4f);
        for (int turn = 0; ; turn++)
        {
            var (icon, card, ring) = _icons[turn % _icons.Count];
            Vector2 home = new(0f, 170f);
            for (int i = 1; i <= 4 && icon && !_taken; i++)
            {
                if (ring.gameObject.activeSelf) break;
                float side = i % 2 == 0 ? -1f : 1f;
                bool rest = i == 4;
                Vector2 move = card switch
                {
                    Permission.Drag or Permission.Track => new Vector2(14f * side, 0f),
                    Permission.Fork or Permission.Shield => new Vector2(0f, 12f * side),
                    Permission.Autosave or Permission.Clipboard or Permission.Copy => new Vector2(0f, i < 3 ? -10f : 4f),
                    _ => Vector2.zero
                };
                float tilt = move == Vector2.zero ? 9f * side : 0f;
                icon.anchoredPosition = rest ? home : home + move;
                icon.localRotation = Quaternion.Euler(0f, 0f, rest ? 0f : tilt);
                yield return new WaitForSecondsRealtime(.119f);
            }
            if (!icon) yield break;
            icon.anchoredPosition = home;
            icon.localRotation = Quaternion.identity;
            yield return new WaitForSecondsRealtime(1.424f);
        }
    }

    // The faces on the other cards turn to the one that is being read, one after the other.
    private IEnumerator Look(float at)
    {
        for (int ring = 1; ring < 3; ring++)
        {
            yield return new WaitForSecondsRealtime(.119f);
            foreach (var (x, face) in _faces)
                if (face && Mathf.RoundToInt(Mathf.Abs(x - at) / 444f) == ring) face.localScale = new Vector3(x < at ? -1f : 1f, 1f, 1f);
        }
    }

    // She takes the window: its frame turns purple, her face hops, the other cards drop away.
    private IEnumerator Take(Permission p, RectTransform card, Image chrome, RectTransform face)
    {
        _taken = true;
        Sfx.Play(Sound.Swoosh, .5f, .6f);
        // From the title bar down, in three jerks: this window belongs to somebody else now.
        var shade = Box(chrome.transform.parent, "Taken", 0, 330, 440, 0, Color.clear);
        shade.pivot = new Vector2(.5f, 1f);
        shade.gameObject.AddComponent<RectMask2D>();
        var frame = Box(shade, "Frame", 0, -330, 420, 660, Color.white);
        frame.anchorMin = frame.anchorMax = new Vector2(.5f, 1f);
        var image = frame.GetComponent<Image>();
        image.sprite = UiKit.Sliced("ds_mini frame", UiKit.FrameBorder, .5f);
        image.type = Image.Type.Sliced;
        image.fillCenter = false;
        int shown = 0;
        Vector2 home = face.anchoredPosition;
        var others = new System.Collections.Generic.List<RectTransform>();
        foreach (Transform child in card.parent)
            if (child != card && child.GetComponent<CardHover>()) others.Add((RectTransform)child);
        for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / .38f)
        {
            int step = Mathf.Min(3, 1 + (int)(t * 3f));
            if (step != shown) { shown = step; shade.sizeDelta = new Vector2(440f, 670f * step / 3f); Sfx.Play(Sound.Tick, .3f, .7f + step * .1f); }
            float bump = Mathf.Sin(t * Mathf.PI * 3f) * (1f - t);
            card.localScale = new Vector3(1f + bump * .05f, 1f - bump * .05f, 1f);
            face.anchoredPosition = home + Vector2.up * Mathf.Abs(Mathf.Sin(t * Mathf.PI * 3f)) * 12f * (1f - t);
            foreach (var other in others) other.anchoredPosition += Vector2.down * (3600f * t * Time.unscaledDeltaTime);
            yield return null;
        }
        var icon = card.GetComponentInChildren<CardHover>().Body.Find("Window/Icon");
        Vector2 from = RectTransformUtility.WorldToScreenPoint(null, icon ? icon.position : card.position);
        RunProgress.Choose(p);
        RunHud.CardTaken(p, from);
    }

    private static RectTransform Box(Transform parent, string name, float x, float y, float w, float h, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(w, h);
        rect.anchoredPosition = new Vector2(x, y);
        var image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return rect;
    }

    private TMP_Text Label(Transform parent, string text, float x, float y, float w, float h, float size, Color color)
    {
        var label = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        label.rectTransform.SetParent(parent, false);
        label.rectTransform.anchoredPosition = new Vector2(x, y);
        label.rectTransform.sizeDelta = new Vector2(w, h);
        label.font = _font;
        label.alignment = TextAlignmentOptions.Center;
        label.color = color;
        label.fontSize = label.fontSizeMax = size;
        label.enableAutoSizing = true;
        label.fontSizeMin = size * .78f;
        label.raycastTarget = false;
        label.text = text;
        return label;
    }
}

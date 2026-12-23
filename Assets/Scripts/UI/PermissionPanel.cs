using System.Collections;
using System.Collections.Generic;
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
    private bool _lastKey, _lastShield;
    private static readonly Color Ink = new Color32(15, 35, 81, 255);
    private static readonly Color Blue = new Color32(15, 76, 191, 255);
    private static readonly Color Paper = new Color32(242, 241, 228, 255);
    private static readonly Color Red = new Color32(151, 35, 53, 255);

    internal static void Attach()
    {
        var go = new GameObject("Access", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 150;
        var scale = go.GetComponent<CanvasScaler>();
        scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution = new Vector2(1280, 720);
        scale.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        _instance = go.AddComponent<PermissionPanel>();
        _instance._font = IngameUIManager.Instance.HudFont;
        var hint = Box(go.transform, "Objective", 0, -12, 510, 39, new Color32(8, 22, 57, 237));
        hint.anchorMin = hint.anchorMax = hint.pivot = new Vector2(.5f, 1);
        _instance._hint = _instance.Label(hint, "", 0, 0, 494, 34, 19, Color.white);
    }

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }

    internal static void Notify(string key)
    {
        if (!_instance) return;
        _instance._hint.text = Localization.Get(key);
        _instance._noticeUntil = Time.unscaledTime + 2.2f;
        _instance._lastCount = -1;
    }

    private void Update()
    {
        var dc = DungeonController.Instance;
        bool active = dc && dc.CurrentRoom && GameManager.Instance.CurrentState == GameState.Gameplay && !RunProgress.Choosing;
        if (_hint.transform.parent.gameObject.activeSelf != active) _hint.transform.parent.gameObject.SetActive(active);
        if (!active || Time.unscaledTime < _noticeUntil) return;
        Room room = dc.CurrentRoom;
        if (_lastRoom == room && _lastCount == room.SpawnedEnemyCount &&
            _lastKey == dc.HasKey && _lastShield == RunProgress.ShieldReady) return;
        _lastRoom = room;
        _lastCount = room.SpawnedEnemyCount;
        _lastKey = dc.HasKey;
        _lastShield = RunProgress.ShieldReady;
        string key = room.Role == RoomRole.Guardian ? "run.guardian" :
            room.Role == RoomRole.Start && room.Status != RoomStatus.cleared ? "run.swipe" :
            room.Role == RoomRole.File && _lastCount > 0 ? "run.recover" :
            _lastKey ? "run.exit" : "run.key";
        _hint.text = _lastShield ? Localization.Format("run.protected", Localization.Get(key)) : Localization.Get(key);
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
        var cards = new List<Permission>(4);
        foreach (Permission p in System.Enum.GetValues(typeof(Permission)))
            if (!RunProgress.Has(p) && (p != Permission.Fork || RunProgress.Files >= 2)) cards.Add(p);
        if (cards.Count > 3) cards.RemoveAt(Random.Range(0, cards.Count));
        _modal = Box(transform, "Permissions", 0, 0, 0, 0, new Color32(4, 10, 38, 184));
        _modal.anchorMin = Vector2.zero;
        _modal.anchorMax = Vector2.one;
        _modal.GetComponent<Image>().raycastTarget = true;
        float width = 328 * cards.Count + 48;
        var frame = Box(_modal, "Dialog", 0, 0, width, 516, Blue);
        Box(frame, "Highlight", 0, 255, width - 8, 2, new Color32(101, 185, 255, 255));
        Label(frame, Localization.Get("card.window"), 0, 232, width - 25, 38, 19, Color.white);
        var paper = Box(frame, "Body", 0, -20, width - 10, 464, Paper);
        Label(paper, Localization.Get("card.choose"), 0, 192, width - 28, 56, 30, Ink);
        Button first = null;
        for (int i = 0; i < cards.Count; i++)
        {
            var p = cards[i];
            var button = MakeCard(paper, p, (i - (cards.Count - 1) * .5f) * 328);
            button.onClick.AddListener(() => RunProgress.Choose(p));
            if (!first) first = button;
        }
        var skip = Box(paper, "Skip", 0, -188, 262, 46, Ink);
        var pass = Clickable(skip);
        pass.onClick.AddListener(() => RunProgress.Choose(null));
        Label(skip, Localization.Get("card.skip"), 0, 0, 248, 36, 19, Color.white);
        if (EventSystem.current) EventSystem.current.SetSelectedGameObject(first.gameObject);
        StartCoroutine(Reveal(frame));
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

    private Button MakeCard(RectTransform body, Permission p, float x)
    {
        string key = "card." + p;
        var card = Box(body, p.ToString(), x, 8, 308, 298, new Color32(114, 132, 155, 255));
        Button button = Clickable(card);
        Box(card, "Face", 0, 0, 298, 288, Color.white);
        DrawIcon(card, p);
        Label(card, Localization.Get(key), 0, 26, 272, 42, 26, Ink);
        Label(card, Localization.Get(key + ".effect"), 0, -27, 264, 68, 19, Ink);
        Box(card, "Warning", 0, -104, 298, 80, new Color32(255, 236, 230, 255));
        Label(card, Localization.Get(key + ".access"), 0, -103, 270, 70, 18, Red);
        return button;
    }

    private static Button Clickable(RectTransform target)
    {
        var graphic = target.GetComponent<Image>();
        graphic.raycastTarget = true;
        var button = target.gameObject.AddComponent<Button>();
        button.targetGraphic = graphic;
        var colors = button.colors;
        colors.normalColor = graphic.color;
        colors.highlightedColor = new Color32(0, 114, 244, 255);
        colors.selectedColor = Blue;
        colors.pressedColor = new Color32(243, 155, 12, 255);
        colors.fadeDuration = .075f;
        graphic.color = Color.white;
        button.colors = colors;
        return button;
    }

    private static void DrawIcon(RectTransform card, Permission p)
    {
        // Small desktop glyphs share a navy keyline and a single highlight.
        var root = Box(card, "Icon", 0, 92, 0, 0, Color.clear);
        if (p == Permission.Copy)
        {
            for (int i = -1; i <= 1; i += 2)
            {
                var sheet = Box(root, "Sheet", i * 10, -i * 6, 43, 54, Ink);
                Box(sheet, "Page", 0, 0, 37, 48, i == 1 ? Color.white : Color.cyan);
                for (int line = 0; line < 3; line++) Box(sheet, "Text", 0, 10 - line * 9, 23, 4, Blue);
            }
        }
        else if (p == Permission.Quarantine)
        {
            Box(root, "Handle", 0, 15, 40, 38, Ink);
            Box(root, "Hole", 0, 15, 24, 24, Color.white);
            Box(root, "Lock", 0, -9, 62, 46, Ink);
            Box(root, "Brass", 0, -9, 54, 38, new Color32(255, 192, 37, 255));
            Box(root, "Keyhole", 0, -9, 8, 17, Ink);
        }
        else if (p == Permission.Shield)
        {
            for (int i = 0; i < 5; i++)
            {
                float w = 62 - i * (i + 1) * 2;
                Box(root, "Edge", 0, 25 - 13 * i, w, 14, Ink);
                Box(root, "Shield", 0, 24 - 13 * i, w - 8, 12, new Color32(34, 188, 157, 255));
            }
            Box(root, "Cross", 0, 5, 27, 7, Color.white);
            Box(root, "Cross", 0, 5, 7, 27, Color.white);
        }
        else
        {
            for (int i = -1; i <= 1; i += 2)
                Box(root, "Blade", 12 * i, 0, 14, 66, Blue).localRotation = Quaternion.Euler(0, 0, -25);
        }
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

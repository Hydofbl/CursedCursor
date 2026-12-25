using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Permission = RunProgress.Permission;

// Pause, result and game over: one window in three states, in the frame of the current level.
// Built each time it opens, so the numbers and the language are always the current ones.
public sealed class RunWindow : MonoBehaviour
{
    private enum Kind { Pause, Result, GameOver }

    private static readonly Color32 Rim = new(81, 121, 175, 255), Green = new(20, 111, 66, 255), Empty = new(226, 224, 207, 255),
        Lime = new(146, 216, 37, 255), Dim = new(4, 10, 38, 176);
    private Kind _kind;
    private TMP_FontAsset _font;
    private RectTransform _root;
    private bool _leaving;

    // Takes the place of the three small windows in the Canvas prefab.
    internal static void Attach()
    {
        var go = new GameObject("Run windows", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 160;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        var game = GameManager.Instance;
        game.PauseScreen = Make(go.transform, Kind.Pause);
        game.ResultScreen = Make(go.transform, Kind.Result);
        game.GameOverScreen = Make(go.transform, Kind.GameOver);
    }

    private static GameObject Make(Transform parent, Kind kind)
    {
        var rect = UiKit.Box(parent, kind.ToString(), 0, 0, 0, 0, Dim);
        rect.gameObject.SetActive(false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.GetComponent<Image>().raycastTarget = true;
        var window = rect.gameObject.AddComponent<RunWindow>();
        window._kind = kind;
        window._font = IngameUIManager.Instance.HudFont;
        return rect.gameObject;
    }

    private void OnEnable() => Build(true);

    private void Build(bool opening)
    {
        if (_root) { _root.gameObject.SetActive(false); Destroy(_root.gameObject); }
        _leaving = false;
        bool pause = _kind == Kind.Pause;
        float top = pause ? 131 : 166, height = pause ? 760 : 690;
        _root = UiKit.Box(transform, "Root", 0, 0, 1920, 1080, Color.clear);
        var middle = new Vector2(0, 540 - top - height / 2);
        UiKit.Window(_root, "Window", middle.x, middle.y, 1080, height, UiKit.LevelFrame, .5f, UiKit.Paper);
        string icon = _kind == Kind.GameOver ? "uyari icon" : "hans icon";
        UiKit.Picture(_root, "Icon", 453 - 960, 540 - top - 30, 42, 42, VirusArt.Get(icon));
        string title = pause ? "pause.title" : _kind == Kind.Result ? "result.title" : "gameover.title";
        var bar = Text("<b>" + Localization.Get(title) + "</b>", 488, top + 6, 960, 48, 32, UiKit.LevelTitle);
        // She reads along, and after a while the title bar is hers. Not after the end: there she has nothing left to say.
        if (_kind != Kind.GameOver && (pause || VirusTuning.LevelIndex + 1 < ScenesManager.LevelCount)) StartCoroutine(Whisper(bar, pause ? "pause" : "win"));
        if (pause) Pause();
        else if (_kind == Kind.Result) Result();
        else GameOver();
        if (opening) StartCoroutine(Open(_root));
    }

    internal static IEnumerator Whisper(TMP_Text bar, string group)
    {
        yield return new WaitForSecondsRealtime(3f);
        string key = PopupStorm.Line(group);
        if (!bar || key == null) yield break;
        string line = Localization.Get(key);
        for (int i = 1; bar && i <= line.Length; i++)
        {
            bar.text = "<b>Hansette: " + line.Substring(0, i) + "</b>";
            if (i % 3 == 0) Sfx.Play(Sound.Tick, .15f, 1.3f, 0f, true);
            yield return new WaitForSecondsRealtime(.06f);
        }
    }

    private void Result()
    {
        int level = VirusTuning.LevelIndex + 1;
        bool last = level >= ScenesManager.LevelCount;
        Panel("Photo", 456, 258, 330, 330, Color.white, Rim);
        var face = UiKit.Picture(_root, "Face", 621 - 960, 540 - 423, 310, 310, VirusArt.Get(level >= 3 ? "hansette_face_ds" : "hansette_face"));
        if (!last) Juice.Add(face.transform, 3f, .012f);
        Text("<b>" + Localization.Format("result.clean", level) + "</b>", 820, last ? 282 : 250, 640, 60, 44, UiKit.Ink);
        if (!last) Text(Localization.Format("result.next", level + 1), 820, 312, 640, 42, 28, UiKit.Ink);
        int earned = GameManager.Instance.EarnedCoin, total = GameDataManager.Instance.GetCoin();
        var count = Row(0, "result.earned", "+0");
        Row(1, "result.total", total.ToString());
        Row(2, "result.files", RunProgress.Files + " / " + ScenesManager.LevelCount);
        StartCoroutine(CountUp(count, earned));
        if (last)
        {
            var line = Text(Localization.Get("result.deleting"), 456, 604, 700, 40, 28, UiKit.Ink);
            var percent = Text("", 1260, 604, 204, 40, 28, UiKit.Ink, TextAlignmentOptions.Right);
            Panel("Progress", 456, 652, 1008, 48, Color.white, Rim);
            var bar = UiKit.Box(_root, "Fill", 462 - 960, 540 - 676, 996, 36, Lime);
            bar.pivot = new Vector2(0f, .5f);
            EndActs.On(_root).Leave(face.rectTransform, new Vector2(621 - 960, 540 - 423), bar, percent, line);
            Plate(Localization.Get("result.home"), 1040, 732, 424, 96, () => Leave(ScenesManager.Instance.LoadMainMenu));
            return;
        }
        if (RunProgress.CardMask != 0) Text("<b>" + Localization.Get("result.cards") + "</b>", 456, 610, 640, 40, 28, UiKit.Ink);
        Cards(RunProgress.CardMask, 456, 656, 72, 80, 11, false);
        White(Localization.Get("result.desktop"), 456, 754, 440, () => Leave(ScenesManager.Instance.LoadMainMenu));
        Plate(Localization.Format("launcher.level", level + 1), 1040, 732, 424, 96, () => Play());
    }

    private TMP_Text Row(int index, string key, string value)
    {
        float y = 380 + index * 62;
        Panel("Row", 820, y, 640, 56, Color.white, Rim);
        Text(Localization.Get(key), 838, y + 5, 440, 46, 28, UiKit.Ink);
        return Text("<b>" + value + "</b>", 1260, y + 5, 184, 46, 32, UiKit.Ink, TextAlignmentOptions.Right);
    }

    private static IEnumerator CountUp(TMP_Text label, int amount)
    {
        var item = Juice.Add(label.transform, 0f, 0f);
        int shown = -1;
        for (float t = -.2f; label && t < .357f && !Input.GetMouseButtonDown(0); t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            int step = Mathf.Clamp((int)(t / .119f), 0, 3);
            if (step != shown && t >= 0f)
            {
                shown = step;
                label.text = "<b>+" + Mathf.RoundToInt(amount * ShopWindow.Jumps[step]) + "</b>";
                item.Punch(2f);
                Sfx.Play(Sound.Tick, .3f, 1f + step * .15f);
            }
            yield return null;
        }
        if (!label) yield break;
        label.text = "<b>+" + amount + "</b>";
        item.Punch(5f);
        Sfx.Play(Sound.Bought, .35f, 1.2f);
    }

    // Says plainly what stays and what is gone.
    private void GameOver()
    {
        Text("<b>" + Localization.Get("gameover.head") + "</b>", 456, 248, 1000, 60, 44, UiKit.Ink);
        Text(Localization.Get("gameover.line"), 456, 306, 1000, 42, 28, UiKit.Ink);
        Panel("Kept", 456, 366, 496, 300, Color.white, Rim);
        Text("<b>" + Localization.Get("gameover.kept") + "</b>", 478, 378, 450, 44, 30, Green);
        int coins = GameDataManager.Instance.GetCoin();
        UiKit.Picture(_root, "Coin", 510 - 960, 540 - 470, 64, 64, VirusArt.Get("shop_coin"));
        Text("<b>" + Localization.Format("gameover.coins", coins) + "</b>", 560, 432, 380, 44, 32, UiKit.Ink);
        Text(Localization.Format("gameover.earned", RunProgress.LastEarned), 560, 472, 380, 38, 26, UiKit.Ink);
        UiKit.Picture(_root, "File", 510 - 960, 540 - 576, 64, 64, VirusArt.Get("card_Copy"));
        Text("<b>" + Localization.Format("gameover.files", RunProgress.Files) + "</b>", 560, 538, 380, 44, 32, UiKit.Ink);
        Text(Localization.Get("gameover.upgrades"), 560, 578, 380, 38, 26, UiKit.Ink);

        Panel("Taken", 968, 366, 496, 300, UiKit.PriceBack, UiKit.Price);
        Text("<b>" + Localization.Get("gameover.taken") + "</b>", 990, 378, 450, 44, 30, UiKit.Price);
        int lost = RunProgress.LostCards, count = 0;
        for (int mask = lost; mask != 0; mask &= mask - 1) count++;
        bool two = count > 5;
        var taken = Cards(lost, 990, 434, two ? 58 : 72, two ? 66 : 80, two ? 7 : 5, false);
        var number = Text("<b>" + Localization.Format("gameover.cards", count) + "</b>", 990, two ? 566 : 512, 450, 44, 30, UiKit.Price);
        Text("<b>" + Localization.Format("gameover.place", RunProgress.LastLevel) + "</b>", 990, two ? 608 : 562, 450, 44, 30, UiKit.Price);

        White(Localization.Format("gameover.upgrade", coins), 456, 754, 440, () => Leave(ScenesManager.Instance.LoadMainMenu));
        Plate(Localization.Get("gameover.retry"), 1080, 732, 384, 96, () => Play());
        EndActs.On(_root).Take(taken, new Vector2(716 - 960, 540 - 402), new Vector2(510 - 960, 540 - 470), number);
    }

    private TMP_Text _cardName, _cardEffect, _cardPrice;

    private void Pause()
    {
        Text("<b>" + Localization.Get("pause.cards") + "</b>", 456, 206, 496, 46, 32, UiKit.Ink);
        Panel("Detail", 456, 441, 496, 300, Color.white, Rim);
        UiKit.Box(_root, "Price", 704 - 960, 540 - 678, 492, 122, UiKit.PriceBack);
        _cardName = Text("", 476, 450, 456, 46, 32, UiKit.Ink);
        _cardEffect = Text("", 476, 498, 456, 116, 28, UiKit.Ink, TextAlignmentOptions.TopLeft);
        _cardPrice = Text("", 476, 624, 456, 110, 26, UiKit.Price, TextAlignmentOptions.TopLeft);
        if (RunProgress.CardMask == 0) _cardEffect.text = Localization.Get("pause.noCards");
        Cards(RunProgress.CardMask, 456, 259, 76, 84, 6, true);

        Text("<b>" + Localization.Get("pause.settings") + "</b>", 996, 206, 460, 46, 32, UiKit.Ink);
        Text(Localization.Get("desktop.volume"), 996, 262, 150, 48, 28, UiKit.Ink);
        Volume();
        Check(Localization.Get("pause.shake"), 330, GameFeel.IsScreenShakeOn, on => GameFeel.IsScreenShakeOn = on);
        Check(Localization.Get("pause.glitch"), 390, Glitch.IsOn, on => Glitch.IsOn = on);
        Text(Localization.Get("pause.language"), 996, 462, 150, 48, 28, UiKit.Ink);
        var language = UiKit.XpButton(_root, _font, "Language", 1306 - 960, 540 - 487, 300, 58, Localization.Language == Language.Turkish ? "Türkçe" : "English");
        language.onClick.AddListener(() =>
        {
            Localization.Language = Localization.Language == Language.Turkish ? Language.English : Language.Turkish;
            Build(false);
        });
        Text(Localization.Get("pause.leave"), 996, 558, 460, 120, 26, UiKit.Ink, TextAlignmentOptions.TopLeft);
        White(Localization.Get("pause.exit"), 456, 785, 440, () => Leave(ScenesManager.Instance.LoadMainMenu));
        Plate(Localization.Get("pause.resume"), 1080, 763, 384, 96, GameManager.Instance.ResumeGame);
    }

    private void Volume()
    {
        var track = UiKit.Box(_root, "Volume", 1306 - 960, 540 - 287, 300, 44, Color.clear);
        track.GetComponent<Image>().raycastTarget = true;
        UiKit.Box(track, "Line", 0, 0, 300, 12, Rim);
        var area = UiKit.Box(track, "Fill area", 0, 0, 300, 12, Color.clear);
        var fill = UiKit.Box(area, "Fill", 0, 0, 0, 0, Lime);
        var knob = UiKit.Round(track, "Knob", 0, 0, 26, 46, 6, UiKit.Ink);
        UiKit.Round(knob, "Face", 0, 0, 20, 40, 4, Color.white);
        var slider = track.gameObject.AddComponent<Slider>();
        slider.fillRect = fill;
        slider.handleRect = knob;
        slider.targetGraphic = knob.GetComponent<Image>();
        slider.value = AudioManager.IsMuted ? 0f : AudioManager.Volume;
        fill.sizeDelta = Vector2.zero;
        knob.sizeDelta = new Vector2(26, 2);
        slider.onValueChanged.AddListener(value =>
        {
            if (AudioManager.IsMuted && value > 0f) AudioManager.IsMuted = false;
            AudioManager.Volume = value;
        });
    }

    private void Check(string caption, float y, bool on, System.Action<bool> changed)
    {
        var row = UiKit.Box(_root, "Check", 1226 - 960, 540 - y - 24, 460, 52, Color.clear);
        row.GetComponent<Image>().raycastTarget = true;
        UiKit.Box(row, "Rim", -213, 0, 34, 34, UiKit.Ink);
        UiKit.Box(row, "Paper", -213, 0, 28, 28, Color.white);
        var tick = UiKit.Box(row, "Tick", -213, 0, 0, 0, Color.clear);
        UiKit.Box(tick, "Short", -6, -3, 13, 6, Green).localRotation = Quaternion.Euler(0, 0, -45);
        UiKit.Box(tick, "Long", 4, 1, 22, 6, Green).localRotation = Quaternion.Euler(0, 0, 52);
        tick.gameObject.SetActive(on);
        UiKit.Label(row, _font, caption, 25, 0, 410, 48, 28, UiKit.Ink, TextAlignmentOptions.Left);
        var button = row.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(() =>
        {
            tick.gameObject.SetActive(!tick.gameObject.activeSelf);
            changed(tick.gameObject.activeSelf);
        });
    }

    private System.Collections.Generic.List<RectTransform> Cards(int mask, float x, float y, float size, float step, int perRow, bool details)
    {
        int slot = 0;
        var cells = new System.Collections.Generic.List<RectTransform>();
        foreach (Permission card in System.Enum.GetValues(typeof(Permission)))
        {
            if ((mask & (1 << (int)card)) == 0) continue;
            var cell = Slot(slot++, x, y, size, step, perRow, Color.white);
            cells.Add(cell);
            var icon = UiKit.Picture(cell, "Icon", 0, 0, size - 8, size - 8, VirusArt.Get("card_" + card));
            if (!details) continue;
            icon.raycastTarget = true;
            var ring = UiKit.Round(cell, "Ring", 0, 0, size + 8, size + 8, 11, UiKit.Ring);
            ring.SetAsFirstSibling();
            ring.gameObject.SetActive(false);
            var button = cell.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            var hover = cell.gameObject.AddComponent<CardHover>();
            hover.Body = icon.rectTransform;
            hover.Ring = ring;
            hover.Changed = on => { if (on) Describe(card); };
            if (slot == 1) Describe(card);
        }
        if (!details) return cells;
        for (; slot < 11; slot++) Slot(slot, x, y, size, step, perRow, Empty);
        return cells;
    }

    private RectTransform Slot(int index, float x, float y, float size, float step, int perRow, Color color)
    {
        float left = x + index % perRow * step, top = y + index / perRow * step;
        var rim = UiKit.Round(_root, "Slot", left + size / 2 - 960, 540 - top - size / 2, size, size, 8, Rim);
        UiKit.Round(rim, "Paper", 0, 0, size - 4, size - 4, 7, color);
        return rim;
    }

    private void Describe(Permission card)
    {
        _cardName.text = "<b>" + Localization.Get("card." + card) + "</b>";
        _cardEffect.text = Localization.Get("card." + card + ".effect");
        _cardPrice.text = "<b>" + Localization.Get("card.price") + "</b>\n" + Localization.Get("card." + card + ".access");
    }

    private void Panel(string name, float x, float y, float w, float h, Color color, Color rim)
    {
        UiKit.Box(_root, name + " rim", x + w / 2 - 960, 540 - y - h / 2, w, h, rim);
        UiKit.Box(_root, name, x + w / 2 - 960, 540 - y - h / 2, w - 4, h - 4, color);
    }

    // x and y from the top left of the 1920 x 1080 canvas
    private TMP_Text Text(string text, float x, float y, float w, float h, float size, Color color, TextAlignmentOptions align = TextAlignmentOptions.Left)
    {
        var label = UiKit.Label(_root, _font, text, x + w / 2 - 960, 540 - y - h / 2, w, h, size, color, align);
        label.enableAutoSizing = true;
        label.fontSizeMax = size;
        label.fontSizeMin = size * .8f;
        return label;
    }

    private void White(string caption, float x, float y, float w, UnityEngine.Events.UnityAction action) =>
        UiKit.XpButton(_root, _font, "Second", x + w / 2 - 960, 540 - y - 34, w, 68, caption).onClick.AddListener(action);

    private void Plate(string caption, float x, float y, float w, float h, UnityEngine.Events.UnityAction action)
    {
        var button = UiKit.PlateButton(_root, _font, "Main", x + w / 2 - 960, 540 - y - h / 2, w, h, caption);
        button.onClick.AddListener(action);
        if (EventSystem.current) EventSystem.current.SetSelectedGameObject(button.gameObject);
    }

    private void Play()
    {
        if (_leaving) return;
        _leaving = true;
        ScenesManager.Instance.LoadSavedLevel();
    }

    private void Leave(System.Action go)
    {
        if (_leaving) return;
        _leaving = true;
        go();
    }

    private static IEnumerator Open(RectTransform root)
    {
        var spring = new Spring { Value = .85f };
        for (float t = 0f; root && t < .6f; t += Time.unscaledDeltaTime)
        {
            root.localScale = Vector3.one * (Juice.Motion > 0f ? spring.Step(1f, 5f, .5f, Time.unscaledDeltaTime) : 1f);
            yield return null;
        }
        if (root) root.localScale = Vector3.one;
    }
}

using System.Collections;
using System.Collections.Generic;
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

    private static readonly Color32 Rim = UiKit.Edge, Green = new(20, 111, 66, 255),
        Lime = new(146, 216, 37, 255), Dim = new(4, 10, 38, 176);
    private Kind _kind;
    private TMP_FontAsset _font;
    // Panels and texts are written into the host: the window itself, or a part of it that arrives on its own.
    private RectTransform _root, _host, _sheet;
    private Spring _sheetY;
    private int _picked = -1;
    private static RunHud.Tuning T => VirusTuning.I.Hud;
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
        float top = pause ? 131 : 166, height = pause ? 760 : 690 + (_kind == Kind.Result ? CardRows * CardLine - CardLine : 0f);
        _root = _host = UiKit.Box(transform, "Root", 0, 0, 1920, 1080, Color.clear);
        _sheet = null;
        _picked = -1;
        var middle = new Vector2(0, 540 - top - height / 2);
        UiKit.Window(_root, "Window", middle.x, middle.y, 1080, height, UiKit.LevelFrame, .5f, UiKit.Paper);
        string icon = _kind == Kind.GameOver ? "uyari icon" : "hans icon";
        UiKit.Picture(_root, "Icon", 453 - 960, 540 - top - 30, 42, 42, VirusArt.Get(icon));
        string title = pause ? "pause.title" : _kind == Kind.Result ? "result.title" : "gameover.title";
        Head(Localization.Get(title), 488, top + 6, 960, 48, 32, UiKit.LevelTitle);
        if (pause) Pause();
        else if (_kind == Kind.Result) Result();
        else GameOver();
        if (opening) StartCoroutine(Open(_root));
    }

    private const float CardLine = 78f;
    private static bool LastLevel => VirusTuning.LevelIndex + 1 >= ScenesManager.LevelCount;
    private static int CardColumns => Count(RunProgress.CardMask) > 8 ? 5 : 4;
    private static int CardRows => LastLevel ? 1 : Mathf.Max(1, (Count(RunProgress.CardMask) + CardColumns - 1) / CardColumns);

    private static int Count(int mask)
    {
        int count = 0;
        for (; mask != 0; mask &= mask - 1) count++;
        return count;
    }

    private void Result()
    {
        int level = VirusTuning.LevelIndex + 1;
        bool last = LastLevel;
        // The frame of a user picture on the old welcome screen
        UiKit.Round(_root, "Portrait rim", 621 - 960, 540 - 423, 330, 330, 16, XpRim);
        UiKit.Round(_root, "Portrait", 621 - 960, 540 - 423, 322, 322, 13, Color.white);
        UiKit.Round(_root, "Sky", 621 - 960, 540 - 423, 306, 306, 8, Sky);
        var art = VirusArt.Get("pop_flag");
        var face = UiKit.Picture(_root, "Face", 621 - 960, 540 - 423, 296, 296, art ? art : VirusArt.Get("hansette_face"));
        if (!last) Juice.Add(face.transform, 3f, .012f);
        var clean = Head(Localization.Format("result.clean", level), 820, last ? 276 : 248, 640, 60, 44, UiKit.Ink);
        if (!last) Text(Localization.Format("result.next", level + 1), 820, 306, 640, 42, 28, UiKit.Ink);
        int earned = GameManager.Instance.EarnedCoin, total = GameDataManager.Instance.GetCoin();
        var parts = new List<Arrival>();
        var count = Row(parts, 354, 76, 56, "result.earned", "+0");
        parts[0].Landed = () => StartCoroutine(CountUp(count, earned));
        Row(parts, 436, 46, 30, "result.total", total.ToString());
        Row(parts, 489, 46, 30, "result.files", RunProgress.Files + " / " + ScenesManager.LevelCount);
        Row(parts, 542, 46, 30, "result.windows.row", WindowTally.Run.ToString());
        if (last)
        {
            var line = Text(Localization.Get("result.deleting"), 456, 604, 700, 40, 28, UiKit.Ink);
            var percent = Text("", 1260, 604, 204, 40, 28, UiKit.Ink, TextAlignmentOptions.Right);
            Panel("Progress", 456, 652, 1008, 48, Color.white, Rim);
            var bar = UiKit.Box(_root, "Fill", 462 - 960, 540 - 676, 996, 36, Lime);
            bar.pivot = new Vector2(0f, .5f);
            StartCoroutine(Arrive(parts, face.rectTransform));
            EndActs.On(_root).Leave(face.rectTransform, new Vector2(621 - 960, 540 - 423), bar, percent, line);
            StartCoroutine(PhotoBack(clean));
            Plate(Localization.Get("result.home"), 1040, 732, 424, 96, () => Leave(ScenesManager.Instance.LoadMainMenu));
            return;
        }
        if (RunProgress.CardMask != 0) Head(Localization.Get("result.cards"), 456, 604, 900, 40, 28, UiKit.Ink);
        int slot = 0, columns = CardColumns;
        float step = 1008f / columns, low = (CardRows - 1) * CardLine;
        foreach (Permission card in System.Enum.GetValues(typeof(Permission)))
        {
            if (!RunProgress.Has(card)) continue;
            float x = 456 + slot % columns * step, y = 650 + slot / columns * CardLine;
            slot++;
            Part(parts, new Vector2(0f, 60f));
            CardAt(card, x, y, 72);
            Head(Localization.Get("card." + card), x + 82, y, step - 90, 72, 24, UiKit.Ink).fontSizeMin = 17f;
            _host = _root;
        }
        StartCoroutine(Arrive(parts, face.rectTransform));
        White(Localization.Get("result.desktop"), 456, 754 + low, 440, () => Leave(ScenesManager.Instance.LoadMainMenu));
        Plate(Localization.Format("launcher.level", level + 1), 1040, 732 + low, 424, 96, () => Play());
    }

    private static readonly Color32 XpRim = new(0, 60, 116, 255), Sky = new(196, 220, 250, 255);

    // ------------------------------------------------ parts of a window that come in one after the other

    private sealed class Arrival
    {
        public RectTransform Body;
        public Vector2 From;
        public Spring Way;
        public System.Action Landed;
        public bool Here;
    }

    // Everything written until the host is the window again belongs to this part.
    private void Part(List<Arrival> parts, Vector2 from)
    {
        _host = UiKit.Box(_root, "Part", 0, 0, 0, 0, Color.clear);
        parts.Add(new Arrival { Body = _host, From = from, Way = new Spring { Value = 1f } });
    }

    private const float ArriveAfter = .15f, ArriveTime = .14f;

    private static IEnumerator Arrive(List<Arrival> parts, RectTransform portrait)
    {
        Vector2 home = portrait.anchoredPosition;
        var hop = new Spring();
        bool move = Juice.Motion > 0f;
        if (move) foreach (var part in parts) part.Body.gameObject.SetActive(false);
        float end = ArriveAfter + parts.Count * T.RowEvery + .6f;
        for (float t = 0f; move && portrait && t < end && !Input.GetMouseButtonDown(0); t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            float dt = Time.unscaledDeltaTime;
            for (int i = 0; i < parts.Count; i++)
            {
                var part = parts[i];
                float age = t - ArriveAfter - i * T.RowEvery;
                if (age < 0f) break;
                if (!part.Body.gameObject.activeSelf) part.Body.gameObject.SetActive(true);
                part.Body.anchoredPosition = part.From * part.Way.Step(0f, 5f, .55f, dt);
                if (part.Here || age < ArriveTime) continue;
                part.Here = true;
                part.Landed?.Invoke();
                Sfx.Play(Sound.Tick, .25f, 1f + .07f * i, 0f, true);
                hop.Speed = RunHud.Kick(T.PortraitJump, 5f, .35f);
            }
            portrait.anchoredPosition = home + Vector2.up * hop.Step(0f, 5f, .35f, dt);
            yield return null;
        }
        if (!portrait) yield break;
        portrait.anchoredPosition = home;
        foreach (var part in parts)
        {
            part.Body.gameObject.SetActive(true);
            part.Body.anchoredPosition = Vector2.zero;
            if (!part.Here) part.Landed?.Invoke();
        }
    }

    // The headline changes when the player's own picture has fallen into the frame. EndActs drops it as "Photo".
    private IEnumerator PhotoBack(TMP_Text title)
    {
        var look = new WaitForSecondsRealtime(.05f);
        Transform photo = null;
        while (title && !photo)
        {
            yield return look;
            photo = _root.Find("Photo");
        }
        while (photo && photo.localScale.x > 1.01f) yield return null;
        if (!title || !Localization.Has("result.photoBack")) yield break;
        title.text = Localization.Get("result.photoBack");
        Juice.Add(title.transform, 0f, 0f).Punch(2.5f);
    }

    private TMP_Text Row(List<Arrival> parts, float y, float h, float size, string key, string value)
    {
        Part(parts, new Vector2(80f, 0f));
        Panel("Row", 820, y, 640, h, Color.white, Rim);
        Text(Localization.Get(key), 838, y + 2, 360, h - 4, 28, UiKit.Ink);
        var label = Head(value, 1200, y + 2, 244, h - 4, size, UiKit.Ink, TextAlignmentOptions.Right);
        _host = _root;
        return label;
    }

    private static IEnumerator CountUp(TMP_Text label, int amount)
    {
        var item = Juice.Add(label.transform, 0f, 0f);
        int shown = -1;
        for (float t = 0f; label && t < T.CountTime && !Input.GetMouseButtonDown(0); t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            int step = Mathf.Clamp((int)(t / T.CountTime * 4f), 0, 3);
            if (step != shown)
            {
                shown = step;
                label.text = "+" + Mathf.RoundToInt(amount * ShopWindow.Jumps[step]);
                item.Punch(2f);
                Sfx.Play(Sound.Tick, .3f, 1f + step * .15f);
            }
            yield return null;
        }
        if (!label) yield break;
        label.text = "+" + amount;
        item.Punch(5f);
        Sfx.Play(Sound.Bought, .35f, 1.2f);
    }

    // Says plainly what stays and what is gone.
    private void GameOver()
    {
        // Kinds of enemies and attacks, never the name of a person.
        bool known = !string.IsNullOrEmpty(RunProgress.KilledBy);
        float d = known ? 40f : 0f;
        var art = known ? RunProgress.KillerArt : null;
        float x = art ? 456 + 128 + 20 : 456, wide = 1460 - x;
        if (art) UiKit.Picture(_root, "Killer", 456 + 64 - 960, 540 - 310, 128, 128, art);
        Head(Localization.Get("gameover.head"), x, 242, wide, 60, 44, UiKit.Ink);
        if (known) Head(Localization.Format("gameover.by", Localization.Get(RunProgress.KilledBy)), x, 302, wide, 42, 30, UiKit.Ink);
        Text(Localization.Get("gameover.line"), x, 306 + d - (known ? 2 : 0), wide, 42, 28, UiKit.Ink);
        Panel("Kept", 456, 366 + d, 496, 300, Color.white, Rim);
        Head(Localization.Get("gameover.kept"), 478, 376 + d, 450, 44, 30, Green);
        int coins = GameDataManager.Instance.GetCoin(), closed = RunProgress.LostWindows;
        // Without a third line the first two take its room.
        float air = closed > 0 ? 0f : 18f;
        UiKit.Picture(_root, "Coin", 510 - 960, 540 - 460 - d - air, 64, 64, VirusArt.Get("shop_coin"));
        bool earned = RunProgress.LastEarned > 0;
        Head(Localization.Format("gameover.coins", coins), 560, (earned ? 422 : 438) + d + air, 380, 44, 32, UiKit.Ink);
        if (earned) Text(Localization.Format("gameover.earned", RunProgress.LastEarned), 560, 460 + d + air, 380, 38, 26, UiKit.Ink);
        UiKit.Picture(_root, "File", 510 - 960, 540 - 548 - d - air * 2f, 64, 64, VirusArt.Get("card_Copy"));
        Head(Localization.Format("gameover.files", RunProgress.Files), 560, 510 + d + air * 2f, 380, 44, 32, UiKit.Ink);
        Text(Localization.Get("gameover.upgrades"), 560, 548 + d + air * 2f, 380, 38, 26, UiKit.Ink);
        if (closed > 0)
        {
            UiKit.Picture(_root, "Windows", 510 - 960, 540 - 626 - d, 60, 60, VirusArt.Get("pop_nudge"));
            Text(Localization.Format("result.windows", closed), 560, 604 + d, 380, 44, 28, UiKit.Ink);
        }

        Panel("Taken", 968, 366 + d, 496, 300, UiKit.CurseBack, UiKit.Virus);
        Head(Localization.Get("gameover.taken"), 990, 376 + d, 450, 44, 30, UiKit.CurseInk);
        // She holds what she took, or shows her empty hands.
        var hug = VirusArt.Get(RunProgress.LostCards != 0 ? "hans_hug" : "hans_empty");
        var she = UiKit.Picture(_root, "Hansette", 1360 - 960, 540 - 520 - d, 196, 196, hug ? hug : VirusArt.Get("pop_flag"));
        int count = Count(RunProgress.LostCards), row = count > 8 ? 6 : 4, slot = 0;
        float size = count > 8 ? 40 : 58, step = size + 4;
        var taken = new List<RectTransform>();
        foreach (Permission card in System.Enum.GetValues(typeof(Permission)))
            if ((RunProgress.LostCards & (1 << (int)card)) != 0)
            {
                taken.Add(CardAt(card, 990 + slot % row * step, 428 + d + slot / row * step, size));
                slot++;
            }
        if (count > 0) Text(Localization.Format("gameover.cards", count), 990, 556 + d, 256, 44, 28, Color.white);
        else Text(Localization.Get("gameover.noCards"), 990, 430 + d, 256, 130, 28, Color.white, TextAlignmentOptions.TopLeft);
        Head(Localization.Format("gameover.place", RunProgress.LastLevel), 990, 614 + d, 450, 44, 28, Color.white);

        White(Localization.Format("gameover.upgrade", coins), 456, 758, 440, () => Leave(ScenesManager.Instance.LoadMainMenu));
        Plate(Localization.Get("gameover.retry"), 1080, 740, 384, 96, () => Play());
        StartCoroutine(Lost(taken, she.rectTransform, new Vector2(510 - 960, 540 - 460 - d - air)));
    }

    // One green arm of hers. Its outline and its stripe stretch with it.
    private sealed class Arm
    {
        public RectTransform Body, Hand;
        public Spring X, Y;

        public Arm(Transform parent, Vector2 shoulder)
        {
            X.Value = shoulder.x;
            Y.Value = shoulder.y;
            Body = UiKit.Box(parent, "Arm", shoulder.x, shoulder.y, 0, 34, Color.clear);
            Body.pivot = new Vector2(0f, .5f);
            Stretch(UiKit.Round(Body, "Rim", 0, 0, 0, 0, 17, UiKit.Ink), 0f);
            Stretch(UiKit.Round(Body, "Skin", 0, 0, 0, 0, 13, Skin), 4f);
            Stretch(UiKit.Round(Body, "Stripe", 0, 0, 0, 0, 3, Stripe), 14f);
            Hand = UiKit.Round(parent, "Hand", 0, 0, 46, 42, 18, UiKit.Ink);
            UiKit.Round(Hand, "Skin", 0, 0, 38, 34, 14, Skin);
            for (int i = -1; i <= 1; i++) UiKit.Box(Hand, "Finger", i * 9, 8, 3, 14, UiKit.Ink);
        }

        private static void Stretch(RectTransform part, float inset)
        {
            part.anchorMin = Vector2.zero;
            part.anchorMax = Vector2.one;
            part.sizeDelta = Vector2.one * (-2f * inset);
        }

        public Vector2 Reach(Vector2 goal, float dt)
        {
            var at = new Vector2(X.Step(goal.x, 6f, .75f, dt), Y.Step(goal.y, 6f, .75f, dt));
            Vector2 way = at - Body.anchoredPosition;
            Body.sizeDelta = new Vector2(way.magnitude + 17f, 34f);
            Body.localRotation = Hand.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
            Hand.localRotation *= Quaternion.Euler(0f, 0f, -90f);
            Hand.anchoredPosition = at;
            return at;
        }

        public void Show(bool on) { Body.gameObject.SetActive(on); Hand.gameObject.SetActive(on); }
    }

    private static readonly Color32 Skin = new(165, 225, 125, 255), Stripe = new(30, 70, 50, 255);
    private const float PullAfter = .55f, ReachTime = .16f;

    // The cards still lie outside her box. She pulls them in one after the other, then she tries to get the coins as well.
    private IEnumerator Lost(List<RectTransform> cards, RectTransform she, Vector2 coin)
    {
        var root = _root;
        var knock = Juice.Add(she, 3f, .012f);
        if (Juice.Motion > 0f && cards.Count > 0)
        {
            var shoulder = she.anchoredPosition + new Vector2(-10f, -30f);
            int most = cards.Count;
            var homes = new Vector2[most];
            var outside = new Vector2[most];
            var arms = new Arm[most];
            var home = new bool[most];
            float step = cards[0].sizeDelta.x + 4f, first = 1456 - 960 - step * (most - .5f);
            for (int i = 0; i < most; i++)
            {
                homes[i] = cards[i].anchoredPosition;
                cards[i].anchoredPosition = outside[i] = new Vector2(first + i * step, 540 - 272);
                arms[i] = new Arm(root, shoulder);
                arms[i].Show(false);
            }
            float all = PullAfter + most * T.PullEvery + T.PullTime + ReachTime * 2f;
            for (float t = 0f; root && t < all; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
            {
                float dt = Time.unscaledDeltaTime;
                for (int i = 0; i < most; i++)
                {
                    float age = t - PullAfter - i * T.PullEvery;
                    if (age < 0f) break;
                    var arm = arms[i];
                    if (age < ReachTime) { arm.Show(true); arm.Reach(outside[i], dt); continue; }
                    if (age < ReachTime + T.PullTime)
                    {
                        // The card hangs on the hand.
                        cards[i].anchoredPosition = arm.Reach(homes[i], dt);
                        cards[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Clamp(arm.X.Speed * .01f, -14f, 14f));
                        continue;
                    }
                    if (!home[i])
                    {
                        home[i] = true;
                        cards[i].anchoredPosition = homes[i];
                        cards[i].localRotation = Quaternion.identity;
                        knock.Punch(3f);
                        Sfx.Play(Sound.Tick, .3f, 1.3f - .06f * i, .06f, true);
                    }
                    if (age < ReachTime * 2f + T.PullTime) arm.Reach(shoulder, dt);
                    else arm.Show(false);
                }
                yield return null;
            }
            for (int i = 0; root && i < most; i++)
            {
                cards[i].anchoredPosition = homes[i];
                cards[i].localRotation = Quaternion.identity;
                Destroy(arms[i].Body.gameObject);
                Destroy(arms[i].Hand.gameObject);
            }
        }
        if (!root) yield break;
        // Her act counts cards into a label. There is nothing left to count here.
        var none = UiKit.Label(root, _font, "", 0, 0, 0, 0, 20, Color.clear, TextAlignmentOptions.Left);
        none.gameObject.SetActive(false);
        EndActs.On(root).Take(new List<RectTransform>(), default, coin, none);
    }

    private TMP_Text _cardName, _cardEffect, _cardCurse, _cardPrice;
    private Image _cardFace;

    private void Pause()
    {
        Head(Localization.Get("pause.cards"), 456, 206, 496, 46, 32, UiKit.Ink);
        int count = Count(RunProgress.CardMask);
        if (count == 0)
        {
            Text(Localization.Get(Localization.Has("pause.cards.none") ? "pause.cards.none" : "pause.noCards"), 456, 262, 496, 84, 28, UiKit.Ink, TextAlignmentOptions.TopLeft);
            UiKit.Picture(_root, "Hansette", 704 - 960, 540 - 560, 300, 300, VirusArt.Get("pop_count"));
        }
        else Owned(count);

        Head(Localization.Get("pause.settings"), 996, 206, 460, 46, 32, UiKit.Ink);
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

    // Only the cards the player has, and the whole rule of the chosen one: the power on white, the curse on purple.
    private void Owned(int count)
    {
        // Eleven cards still fit in two rows.
        int columns = count > 10 ? 6 : 5;
        float size = count > 10 ? 80 : 96, step = count > 10 ? 83 : 100;
        float top = 259 + (count + columns - 1) / columns * step + 6, height = 747 - top, half = Mathf.Floor(height * .5f);
        Panel("Detail", 456, top, 496, height, Color.white, Rim);
        _cardName = Head("", 476, top + 6, 456, 44, 34, UiKit.Ink);
        _cardEffect = Text("", 476, top + 50, 456, half - 56, 30, UiKit.Ink, TextAlignmentOptions.TopLeft);
        // The purple half slides in its own frame. It is longer than the frame, so no gap opens when it swings too far.
        float low = height - half - 2f;
        var frame = UiKit.Box(_root, "Curse frame", 704 - 960, 540 - top - half - low * .5f, 492, low, Color.clear);
        frame.gameObject.AddComponent<RectMask2D>();
        _sheet = UiKit.Box(frame, "Curse", 0, 0, 0, 0, Color.clear);
        UiKit.Box(_sheet, "Paper", 0, -40, 492, low + 80, UiKit.CurseBack);
        _cardCurse = UiKit.Title(_sheet, _font, "", -58, low * .5f - 24, 340, 34, 26, UiKit.CurseInk, TextAlignmentOptions.Left);
        _cardPrice = UiKit.Fit(UiKit.Label(_sheet, _font, "", -48, -20, 360, low - 50, 28, Color.white, TextAlignmentOptions.TopLeft), 21);
        _cardFace = UiKit.Picture(_sheet, "Curse picture", 186, 0, 100, 100, null);
        _sheetLow = low;

        int slot = 0;
        var rings = new RectTransform[32];
        foreach (Permission card in System.Enum.GetValues(typeof(Permission)))
        {
            if (!RunProgress.Has(card)) continue;
            var cell = CardAt(card, 456 + slot % columns * step, 259 + slot / columns * step, size);
            slot++;
            var ring = rings[(int)card] = UiKit.Round(cell, "Ring", 0, 0, size + 6, size + 6, 14, UiKit.Ring);
            ring.SetAsFirstSibling();
            ring.gameObject.SetActive(false);
            cell.GetComponent<Image>().raycastTarget = true;
            var button = cell.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            var hover = cell.gameObject.AddComponent<CardHover>();
            hover.Body = (RectTransform)cell.Find("Body");
            hover.Ring = ring;
            hover.Changed = on =>
            {
                if (on) Describe(card);
                // The card that is explained below keeps its ring.
                for (int i = 0; i < rings.Length; i++) if (rings[i]) rings[i].gameObject.SetActive(i == _picked);
            };
            if (_picked >= 0) continue;
            Describe(card);
            ring.gameObject.SetActive(true);
        }
    }

    private float _sheetLow;

    private void Update()
    {
        if (_sheet) _sheet.anchoredPosition = Vector2.up * _sheetY.Step(0f, T.SheetHertz, T.SheetDamping, Time.unscaledDeltaTime);
    }

    private void Volume()
    {
        var track = UiKit.Box(_root, "Volume", 1306 - 960, 540 - 287, 300, 44, Color.clear);
        track.GetComponent<Image>().raycastTarget = true;
        // A thin groove and the artist's button as its handle.
        UiKit.Box(track, "Line", 0, 0, 300, 6, UiKit.Edge);
        var area = UiKit.Box(track, "Fill area", 0, 0, 300, 6, Color.clear);
        var fill = UiKit.Box(area, "Fill", 0, 0, 0, 0, UiKit.Edge);
        var knob = UiKit.Box(track, "Knob", 0, 0, 22, 40, Color.white);
        var face = knob.GetComponent<Image>();
        face.sprite = UiKit.Sliced("xp button", Vector4.one * 10f, 1f);
        face.type = Image.Type.Sliced;
        var slider = track.gameObject.AddComponent<Slider>();
        slider.fillRect = fill;
        slider.handleRect = knob;
        slider.targetGraphic = knob.GetComponent<Image>();
        slider.value = AudioManager.IsMuted ? 0f : AudioManager.Volume;
        fill.sizeDelta = Vector2.zero;
        knob.sizeDelta = new Vector2(22, -4);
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
        // The same box as on the cards.
        UiKit.Picture(row, "Box", -213, 0, 34, 34, VirusArt.Get("checkbox"));
        var tick = UiKit.Picture(row, "Tick", -213, 0, 34, 34, VirusArt.Get("checkbox check")).rectTransform;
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

    // x and y: upper left corner, from the top left of the canvas
    private RectTransform CardAt(Permission card, float x, float y, float size) =>
        RunHud.CardSlot(_host, x + size / 2 - 960, 540 - y - size / 2, size, VirusArt.Get("card_" + card), out _, out _);

    private void Describe(Permission card)
    {
        if (_picked == (int)card) return;
        _picked = (int)card;
        // The curse comes up from below.
        _sheetY = new Spring { Value = -_sheetLow * Juice.Motion };
        _sheet.anchoredPosition = Vector2.up * _sheetY.Value;
        _cardName.text = Localization.Get("card." + card);
        _cardEffect.text = PermissionPanel.Rule(card, false, true);
        _cardPrice.text = PermissionPanel.Rule(card, true, true);
        _cardCurse.text = Localization.Get("card.curse");
        _cardFace.sprite = PermissionPanel.CurseArt(card);
        _cardFace.enabled = _cardFace.sprite;
    }

    private void Panel(string name, float x, float y, float w, float h, Color color, Color rim)
    {
        UiKit.Box(_host, name + " rim", x + w / 2 - 960, 540 - y - h / 2, w, h, rim);
        UiKit.Box(_host, name, x + w / 2 - 960, 540 - y - h / 2, w - 4, h - 4, color);
    }

    // x and y from the top left of the 1920 x 1080 canvas
    private TMP_Text Text(string text, float x, float y, float w, float h, float size, Color color, TextAlignmentOptions align = TextAlignmentOptions.Left)
        => UiKit.Fit(UiKit.Label(_host, _font, text, x + w / 2 - 960, 540 - y - h / 2, w, h, size, color, align), size * .8f);

    private TMP_Text Head(string text, float x, float y, float w, float h, float size, Color color, TextAlignmentOptions align = TextAlignmentOptions.Left)
        => UiKit.Fit(UiKit.Title(_host, _font, text, x + w / 2 - 960, 540 - y - h / 2, w, h, size, color, align), size * .8f);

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
        StartCoroutine(Again());
    }

    private const float WipeEvery = .045f, WipeMost = .3f;

    // The frozen copies of the sword go first, from the lowest to the highest: the death backwards.
    private static IEnumerator Again()
    {
        if (Juice.Motion > 0f)
        {
            var prints = new List<SpriteRenderer>();
            foreach (var view in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
                if (string.Equals(view.name, "Print", System.StringComparison.Ordinal)) prints.Add(view);
            prints.Sort((a, b) => a.transform.position.y.CompareTo(b.transform.position.y));
            float every = Mathf.Min(WipeEvery, WipeMost / Mathf.Max(1, prints.Count)), age = 0f;
            for (int gone = 0; gone < prints.Count; age += Time.unscaledDeltaTime)
            {
                // By the clock and not by the frame, so a slow computer does not wait longer.
                for (; gone < prints.Count && age >= gone * every; gone++)
                {
                    if (prints[gone]) prints[gone].enabled = false;
                    Sfx.Play(Sound.Tick, .3f, .8f + .06f * gone, 0f, true);
                }
                yield return null;
            }
        }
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

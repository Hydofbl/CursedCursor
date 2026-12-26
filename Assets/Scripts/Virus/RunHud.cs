using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shield, key and chosen cards in the bar at the bottom, the boss bar and Hansette's remarks during a run.
public sealed class RunHud : MonoBehaviour
{
    private static RunHud _instance;
    private readonly List<Image> _cards = new();
    private readonly RectTransform[] _bossFill = new RectTransform[3], _bossGhost = new RectTransform[3];
    private RectTransform _boss, _line;
    private TMP_Text _bossName, _lineText;
    private Image _face;
    private float _lineUntil, _lineAge;
    private int _shown = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() => _nextSay = 0f;

    internal static void Attach()
    {
        var go = new GameObject("Run HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 140;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        // Grows into the strips beside or above the arena, never over the room.
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        _instance = go.AddComponent<RunHud>();
        _instance.Build();
    }

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }

    [System.Serializable]
    public class Tuning
    {
        [Header("Balloon over a card: the name of its curse, or of a new card")] public float TagTime = 1.6f;
        [Tooltip("The same curse says its name again after this many seconds")] public float TagEvery = 5f;
        [Tooltip("Seconds a new card shows its name")] public float NameTime = 2f;
        [Tooltip("How far it jumps out of the card")] public float TagJump = 24f;
        public float TagHertz = 5f, TagDamping = .4f;
        [Header("A card beats when its power works")] public float PowerBeat = 1.18f;
        public float PowerHertz = 6f, PowerDamping = .35f;
        [Header("A new card: the window shrinks into the bar, then Hansette drags hers after it")] public float FlyTime = .24f;
        public int FlyCopies = 5;
        public float CopyStay = .06f, CurseDrop = 10f, GrabAt = .2f, CurseGoes = .26f, CurseTime = .22f;
        [Tooltip("Points the card sinks when the curse sticks to it")] public float Sink = 4f;
        [Header("Boss bar")] [Tooltip("Points it jumps when a third is gone")] public float BossJump = 16f;
        [Header("Result")] public float CountTime = .4f;
        [Tooltip("Seconds between two rows or cards")] public float RowEvery = .07f;
        [Tooltip("Points the portrait jumps when a row lands")] public float PortraitJump = 6f;
        [Header("Pause: the curse comes from below")] public float SheetHertz = 5f;
        public float SheetDamping = .6f;
        [Header("Loss: she pulls the cards to herself")] public float PullEvery = .09f;
        public float PullTime = .3f;
    }

    private static Tuning T => VirusTuning.I.Hud;

    // Speed that carries a spring this far before it turns back
    internal static float Kick(float far, float hertz, float damping)
    {
        float root = Mathf.Sqrt(1f - damping * damping);
        return far * hertz * Mathf.PI * 2f * Mathf.Exp(damping / root * Mathf.Atan2(root, damping));
    }

    // Too long for a fight. She says it as soon as the room is quiet.
    private static string _after;
    internal static void After(string key) => _after = key;

    private void SayAfter()
    {
        if (_after == null || !RoomDone || RunProgress.Choosing || _line.gameObject.activeSelf) return;
        _lineText.text = Localization.Get(_after);
        _after = null;
        _lineUntil = Time.unscaledTime + 5f;
        _lineAge = 0f;
        _line.gameObject.SetActive(true);
    }

    private const float SayEvery = 25f;
    private const int LongestLine = 28;
    private static float _nextSay;
    private Room _spokeIn;

    // In a fight she speaks once per room at most, and only about the things that matter.
    internal static void Say(string moment)
    {
        if (!_instance || GameFeel.BossAlone || Time.unscaledTime < _nextSay) return;
        bool worth = moment is "low" or "boss" or "bossHalf" or "bossLast" or "install.won" or "install.done" or "three" or "coin" or "pop" or "key" or "shield"
            || moment == "yes" && RunProgress.Corruption == 1;
        var room = DungeonController.Instance ? DungeonController.Instance.CurrentRoom : null;
        if (!worth || !room || room == _instance._spokeIn) return;
        string key = "hans." + moment, own = key + "." + (VirusTuning.LevelIndex + 1);
        // Every guardian gets words of its own. The first one has the plain key.
        string text = Localization.Get(moment.StartsWith("boss", System.StringComparison.Ordinal) && Localization.Has(own) ? own : key);
        if (text.Length > LongestLine)
        {
            Debug.LogWarning($"hans.{moment} has {text.Length} letters, a fight has room for {LongestLine}.");
            return;
        }
        _instance._spokeIn = room;
        _nextSay = Time.unscaledTime + SayEvery;
        _instance._lineText.text = text;
        _instance._lineUntil = Time.unscaledTime + 4f;
        _instance._lineAge = 0f;
        _instance._line.gameObject.SetActive(true);
    }

    private void Build()
    {
        var font = IngameUIManager.Instance.HudFont;
        var strip = UiKit.Box(transform, "Cards", 0, 0, 0, 0, Color.clear);
        strip.anchorMin = strip.anchorMax = strip.pivot = Vector2.zero;
        _shieldWell = Well(strip, "Shield", 388, 196, "hud.shield", out _shieldState);
        _shield = UiKit.Box(_shieldWell, "Icon", -60, 0, 60, 60, Color.clear);
        _bodies[ShieldSlot] = UiKit.Box(_shield, "Body", 0, 0, 0, 0, Color.clear);
        _shieldIcon = UiKit.Picture(_bodies[ShieldSlot], "Shield", 0, 0, 54, 54, VirusArt.Get("card_Shield"));
        for (int i = 0; i < 2; i++) _halves[i] = UiKit.Picture(_bodies[ShieldSlot], "Half", 0, 0, 54, 54, VirusArt.Get(i == 0 ? "shield_half_l" : "shield_half_r"));
        _strips[ShieldSlot] = UiKit.Box(_bodies[ShieldSlot], "Curse", 0, -29, 54, 8, UiKit.Virus);
        _keyWell = Well(strip, "Key", 592, 196, "hud.key", out _keyState);
        _key = UiKit.Box(_keyWell, "Icon", -60, 0, 60, 60, Color.clear);
        _keyIcon = UiKit.Picture(_key, "Key", 0, 0, 60, 60, VirusArt.Get("key"));
        _noKey = NoKey(_key);
        _cardsWell = UiKit.Box(strip, "Cards", 0, IngameUIManager.BarHeight * .5f, 880, IngameUIManager.WellHeight, Color.clear);
        for (int i = 0; i < ShieldSlot; i++)
        {
            var slot = CardSlot(_cardsWell, 0, 0, SlotSize, null, out var icon, out _strips[i]);
            _bodies[i] = (RectTransform)slot.GetChild(0);
            _slots.Add(slot);
            _slotItems.Add(Juice.Add(slot, 0f, 0f));
            _cards.Add(icon);
        }
        _noCards = UiKit.Fit(UiKit.Label(_cardsWell, font, "", 0, 0, 640, 44, 26, Color.white, TextAlignmentOptions.Left), 20);
        PlaceCards();
        (_her, _herHands) = UiKit.Holder(IngameUIManager.Instance.BarRoot, strip, HerSize);
        _her.SetAsFirstSibling();
        _her.anchorMin = _her.anchorMax = _herHands.anchorMin = _herHands.anchorMax = Vector2.zero;
        _her.gameObject.SetActive(false);
        _herHands.gameObject.SetActive(false);
        for (int i = 0; i < _tags.Length; i++) _tags[i] = MakeTag(strip, font);

        // The drawn map replaces the second camera.
        var old = IngameUIManager.Instance.Canvas.Find("Minimap");
        if (old) old.gameObject.SetActive(false);
        foreach (var camera in Camera.allCameras) if (camera.targetTexture) camera.enabled = false;
        _map = RoomMap.Attach(transform, font);

        int level = VirusTuning.LevelIndex;
        _boss = UiKit.Box(transform, "Boss", 0, -54, 960, 92, Color.clear);
        _boss.anchorMin = _boss.anchorMax = new Vector2(.5f, 1f);
        UiKit.Window(_boss, "Window", 0, 0, 960, 92, UiKit.LevelFrame, .36f, UiKit.Dark);
        Color ink = level == 1 ? UiKit.Dark : Color.white;
        _bossName = UiKit.Fit(UiKit.Title(_boss, font, "", -285, 25, 350, 40, 28, ink, TextAlignmentOptions.Left), 22);
        _bossGoal = UiKit.Fit(UiKit.Title(_boss, font, "", 182, 25, 556, 40, 28, ink, TextAlignmentOptions.Right), 22);
        for (int i = 0; i < 3; i++)
        {
            float left = -464 + i * 311;
            UiKit.Box(_boss, "Empty", left + 153, -18, 306, 30, new Color32(42, 20, 64, 255));
            _bossGhost[i] = UiKit.Box(_boss, "Ghost", left, -18, 306, 30, Color.white);
            _bossFill[i] = UiKit.Box(_boss, "Fill", left, -18, 306, 30, UiKit.Virus);
            _bossGhost[i].pivot = _bossFill[i].pivot = new Vector2(0, .5f);
        }
        _boss.gameObject.SetActive(false);
        _keyItem = Juice.Add(_key, 0f, 0f);
        _shieldItem = Juice.Add(_shield, 0f, 0f);

        // A message from the tray corner, like the ones Messenger used to send.
        _line = UiKit.Box(transform, "Hansette", Home.x, Home.y, 560, 176, Color.white);
        _line.anchorMin = _line.anchorMax = new Vector2(1f, 0f);
        var note = _line.GetComponent<Image>();
        note.sprite = UiKit.Sliced("msn notification", new Vector4(150, 60, 130, 130), .5f);
        note.type = Image.Type.Sliced;
        _face = UiKit.Picture(_line, "Face", -198, 8, 104, 104, VirusArt.Get(level >= 2 ? "hansette_face_ds" : "hansette_face"));
        UiKit.Title(_line, font, Localization.Get("hans.name"), 22, 46, 300, 34, 26, UiKit.Ink, TextAlignmentOptions.Left);
        _lineText = UiKit.Label(_line, font, "", 58, -8, 372, 76, 28, UiKit.Ink, TextAlignmentOptions.TopLeft);
        UiKit.Fit(_lineText, 24);
        _lineFade = _line.gameObject.AddComponent<CanvasGroup>();
        _line.gameObject.SetActive(false);
    }

    // ------------------------------------------------ the boss bar has weight

    private Spring _barY, _barKick, _fillSpring, _ghostSpring;
    private float _barAge, _hitAt, _nextJolt, _shownHealth = 1f, _bossLeft;
    private RectTransform _broken;
    private float _brokenAge = 9f;
    private int _whole = 3, _bossStage = -1;

    private void MoveBoss(BossEnemy boss, bool playing)
    {
        float dt = Time.unscaledDeltaTime;
        bool on = boss && playing;
        if (on && !_boss.gameObject.activeSelf)
        {
            _boss.gameObject.SetActive(true);
            _bossStage = -1;
            _shownHealth = boss.Health01;
            _fillSpring = _ghostSpring = new Spring { Value = boss.Health01 };
            _whole = Mathf.CeilToInt(boss.Health01 * 3f);
            _barY = new Spring { Value = Juice.Motion > 0f ? 160f : 0f };
            _barAge = 0f;
        }
        if (!_boss.gameObject.activeSelf) return;
        if (boss && _bossStage != boss.Stage)
        {
            _bossStage = boss.Stage;
            string goal = boss.NameKey + ".goal", own = goal + "." + (_bossStage + 1);
            _bossName.text = Localization.Get(boss.NameKey) + "  " + (_bossStage + 1) + "/3";
            _bossGoal.text = Localization.Get(Localization.Has(own) ? own : goal);
        }
        _barAge += dt;
        _bossLeft = on ? 0f : _bossLeft + dt;
        // Leaves upward once the boss is gone, at once when a window opens.
        if (!on && (boss || _bossLeft > .35f)) { _boss.gameObject.SetActive(false); return; }
        float y = _barY.Step(on ? 0f : 190f, on ? 4.5f : 2.4f, on ? .5f : 1f, dt), kick = _barKick.Step(0f, 7f, .3f, dt);
        _boss.anchoredPosition = new Vector2(kick, -54f + y);
        if (!boss) return;
        float health = boss.Health01;
        if (health < _shownHealth - .0001f)
        {
            _hitAt = Time.unscaledTime;
            if (Time.unscaledTime > _nextJolt)
            {
                _barKick.Speed += 340f * (Random.value < .5f ? -1f : 1f) * Juice.Motion;
                _nextJolt = Time.unscaledTime + .17f;
            }
        }
        _shownHealth = health;
        float fill = _fillSpring.Step(health, 8f, .7f, dt);
        // White waits a moment, so the eye can read how much one cut took.
        float ghost = Time.unscaledTime < _hitAt + .35f ? _ghostSpring.Value : _ghostSpring.Step(health, 2f, 1f, dt);
        for (int i = 0; i < 3; i++)
        {
            float arrive = Juice.Motion > 0f ? Mathf.Clamp01((_barAge - .25f - i * .12f) / .18f) : 1f;
            _bossFill[i].sizeDelta = new Vector2(306 * Mathf.Clamp01(fill * 3f - i) * arrive, 30);
            _bossGhost[i].sizeDelta = new Vector2(306 * Mathf.Clamp01(Mathf.Max(ghost, fill) * 3f - i) * arrive, 30);
        }
        int whole = Mathf.CeilToInt(health * 3f - .0001f);
        if (whole < _whole && whole >= 0)
        {
            // The broken part of the bar falls off.
            _brokenAge = 0f;
            if (!_broken) _broken = UiKit.Box(_boss, "Broken", 0, 0, 306, 30, Color.white);
            _broken.anchoredPosition = new Vector2(-311 + whole * 311, -18);
            _whole = whole;
            // The whole bar jumps once with every new form.
            _barY.Speed -= Kick(T.BossJump, 4.5f, .5f) * Juice.Motion;
        }
        if (!_broken) return;
        _brokenAge += dt;
        // Falls through the whole picture, hits the bar at the bottom, jumps once and is gone.
        float high = ((RectTransform)transform).rect.height - 54f - IngameUIManager.BarHeight - 32f, down = Mathf.Sqrt(2f * high / 3400f), after = _brokenAge - down;
        float y_ = after < 0f ? high - 1700f * _brokenAge * _brokenAge : Mathf.Max(-200f, 620f * after - 1700f * after * after);
        _broken.gameObject.SetActive(_brokenAge < down + .75f && Juice.Motion > 0f);
        _broken.anchoredPosition = new Vector2(_broken.anchoredPosition.x, -18f - high + y_);
        _broken.localRotation = Quaternion.Euler(0f, 0f, after < 0f ? 26f * _brokenAge / down : 26f - 90f * after);
        if (after >= 0f && after - dt < 0f)
        {
            BarBody.Hit(_broken.position.x / Mathf.Max(.01f, transform.lossyScale.x), 22f);
            Sfx.Play(Sound.Thud, .6f, .9f);
        }
        _broken.GetComponent<Image>().color = Color.white;
    }

    // ------------------------------------------------ the parts of the bar

    private const float SlotSize = 68f, SlotStep = 73f, CardsLeft = 796f;
    private const int ShieldSlot = 10;
    private static readonly Color32 SlotOn = new(236, 233, 216, 255), Faint = new(154, 143, 184, 255);
    private readonly List<(TMP_Text Label, string Key)> _names = new();
    private readonly List<RectTransform> _slots = new();
    private readonly List<Juice.Item> _slotItems = new();
    // The purple edge of a card is its curse. Ten cards, then the shield.
    private readonly RectTransform[] _strips = new RectTransform[ShieldSlot + 1];
    private readonly RectTransform[] _bodies = new RectTransform[ShieldSlot + 1];
    private readonly Spring[] _beats = new Spring[ShieldSlot + 1], _sinks = new Spring[ShieldSlot + 1];
    private readonly Spring[] _hops = new Spring[ShieldSlot + 1];
    private readonly float[] _hopAt = new float[ShieldSlot + 1];
    private readonly int[] _slotOf = new int[ShieldSlot + 1];
    private RectTransform _shieldWell, _keyWell, _cardsWell, _shield, _key, _noKey, _fly;
    private Image _shieldIcon, _keyIcon;
    private TMP_Text _shieldState, _keyState, _noCards;
    private RoomMap _map;
    private Juice.Item _keyItem, _shieldItem;
    private Vector2 _flyFrom;
    private float _flyAge, _canvasWidth;
    private bool _hadKey, _hadShield;
    private Language _spoken;

    internal static int RoomsEntered => _instance ? _instance._map.Entered : 0;

    // left: on the 1920 wide canvas. Name above, state below, both beside the picture.
    private RectTransform Well(Transform strip, string name, float left, float width, string key, out TMP_Text state)
    {
        var font = IngameUIManager.Instance.HudFont;
        var well = UiKit.Box(strip, name, left + width * .5f, IngameUIManager.BarHeight * .5f, width, IngameUIManager.WellHeight, Color.clear);
        // Up while there is something in it, pressed in while it is empty.
        var plate = UiKit.Part(well, "Plate", 0, 0, width, IngameUIManager.WellHeight, "bar_down");
        _buttons.Add(new Button { Well = well, Plate = plate, X = left + width * .5f });
        var label = UiKit.Title(well, font, "", 36, IngameUIManager.NameY, 118, 32, IngameUIManager.NameSize, Color.white, TextAlignmentOptions.Left);
        _names.Add((UiKit.Fit(label, 20), key));
        state = UiKit.Fit(UiKit.Label(well, font, "", 36, IngameUIManager.StateY, 118, 34, 26, Color.white, TextAlignmentOptions.Left), 20);
        return well;
    }

    // A small XP window with the picture of the card. The purple edge below is its curse.
    // Its only child carries everything, so a beat of the card and a knock on the slot never fight over one scale.
    internal static RectTransform CardSlot(Transform parent, float x, float y, float size, Sprite art, out Image icon, out RectTransform curse)
    {
        var slot = UiKit.Box(parent, "Card", x, y, size, size, Color.clear);
        var body = UiKit.Box(slot, "Body", 0, 0, 0, 0, Color.clear);
        float k = size / SlotSize;
        UiKit.Picture(body, "Window", 0, 0, size, size, VirusArt.Get("card_tile"));
        curse = UiKit.Picture(body, "Curse", 0, -24.5f * k, 58f * k, 9f * k, VirusArt.Get("card_curse_strip")).rectTransform;
        icon = UiKit.Picture(body, "Icon", 0, IconY * k, 44f * k, 44f * k, art);
        return slot;
    }

    // The outline of the missing key
    private sealed class Button
    {
        public RectTransform Well;
        public Image Plate;
        public float X;
        public bool Up;
        public Spring Rise;
    }

    private const float Pressed = -2f, HerSize = 170f;
    private readonly List<Button> _buttons = new(2);
    private readonly Image[] _halves = new Image[2];
    private RectTransform _her, _herHands;
    private Spring _split, _peek;
    private float _peekUntil, _peekNext, _cardsX;
    private Room _peeked;

    private void MoveBar()
    {
        float dt = Time.unscaledDeltaTime, middle = IngameUIManager.BarHeight * .5f;
        var loose = BarBody.Spring;
        for (int i = 0; i < _buttons.Count; i++)
        {
            var button = _buttons[i];
            bool up = i == 0 ? _hadShield : _hadKey;
            if (up != button.Up)
            {
                button.Up = up;
                UiKit.Dress(button.Plate, up ? "bar_up" : "bar_down");
                BarBody.Hit(button.X, up ? 8f : 5f);
            }
            const float in_ = Pressed;
            float y = Juice.Motion > 0f ? button.Rise.Step(up ? 0f : in_, up ? loose.x : 9f, up ? loose.y : .8f, dt) : up ? 0f : in_;
            button.Well.anchoredPosition = new Vector2(button.X, middle + y - BarBody.At(button.X));
        }
        _cardsWell.anchoredPosition = new Vector2(_cardsX, middle);
        for (int i = 0; i < _slots.Count; i++)
        {
            float x = _slots[i].anchoredPosition.x, low = -BarBody.At(_cardsX + x);
            _slots[i].anchoredPosition = new Vector2(x, low);
        }
        // The shield that was used up stays there in two pieces.
        bool broken = !_hadShield && _shieldGone;
        if (_halves[0].gameObject.activeSelf != broken) { foreach (var half in _halves) half.gameObject.SetActive(broken); _split = new Spring { Speed = broken ? 26f * Juice.Motion : 0f }; }
        _shieldIcon.enabled = !broken;
        if (broken)
        {
            float gap = _split.Step(1f, 4f, .35f, dt);
            _halves[0].rectTransform.anchoredPosition = new Vector2(-3f * gap, 1f * gap);
            _halves[1].rectTransform.anchoredPosition = new Vector2(4f * gap, -4f * gap);
            _halves[0].rectTransform.localRotation = Quaternion.Euler(0f, 0f, 7f * gap);
            _halves[1].rectTransform.localRotation = Quaternion.Euler(0f, 0f, -11f * gap);
        }
        Peek(dt);
    }

    // She has the computer now: both hands on the edge, and the bar gives way.
    internal static void Grab()
    {
        if (!_instance || Juice.Motion <= 0f) return;
        _instance._peek = new Spring { Value = -1f };
        _instance._peekUntil = Time.unscaledTime + 1.6f;
        _instance._grabs = Time.unscaledTime + 1.6f;
    }
    private float _grabs;

    // Everything on the screen feels a guardian. The windows tip outwards and swing back.
    private Spring _tip;
    internal static void Tip(float degrees) { if (_instance) _instance._tip.Speed += Kick(degrees, 2.4f, .35f) * Juice.Motion; }
    private void MoveTip()
    {
        float tip = Mathf.Clamp(_tip.Step(0f, 2.4f, .35f, Time.unscaledDeltaTime), -6f, 6f);
        _map.transform.localRotation = Quaternion.Euler(0f, 0f, -tip);
        _boss.localRotation = Quaternion.Euler(0f, 0f, tip * .35f);
    }

    // Once a room is quiet she looks over the edge of the bar. Never in a fight, never over the health or the shield.
    private void Peek(float dt)
    {
        var room = DungeonController.Instance ? DungeonController.Instance.CurrentRoom : null;
        bool quiet = RoomDone && !RunProgress.Choosing && _flight == null && Bullets.I.Count == 0 && Juice.Motion > 0f;
        if (quiet && room != _peeked && RunProgress.Corruption > 0)
        {
            if (_peekNext <= 0f) _peekNext = Time.unscaledTime + 1.6f;
            if (Time.unscaledTime >= _peekNext) { _peeked = room; _peekNext = 0f; _peekUntil = Time.unscaledTime + 2.2f; _peek = new Spring { Value = -1f }; }
        }
        else if (!quiet && Time.unscaledTime > _grabs) { _peekNext = 0f; _peekUntil = Mathf.Min(_peekUntil, Time.unscaledTime); }
        bool up = Time.unscaledTime < _peekUntil, seen = up || _peek.Value > -.95f && _her.gameObject.activeSelf;
        if (_her.gameObject.activeSelf != seen) _her.gameObject.SetActive(seen);
        if (!seen) { if (_herHands.gameObject.activeSelf) _herHands.gameObject.SetActive(false); return; }
        float at = _peek.Step(up ? 0f : -1f, up ? 2.6f : 4f, up ? .45f : .9f, dt), x = _cardsX + 120f, edge = IngameUIManager.BarHeight - BarBody.At(x);
        _her.anchoredPosition = new Vector2(x, edge + HerSize * (UiKit.HoldEdge + at));
        bool hands = at > -.7f;
        if (hands && !_herHands.gameObject.activeSelf && up) BarBody.Hit(x, 7f);
        _herHands.gameObject.SetActive(hands);
        _herHands.anchoredPosition = new Vector2(x, edge + HerSize * (UiKit.HoldEdge + Mathf.Max(0f, at)));
    }

    private bool _shieldGone;

    private static RectTransform NoKey(Transform parent)
    {
        var key = UiKit.Box(parent, "No key", 0, 0, 0, 0, Color.clear);
        UiKit.Picture(key, "Outline", 0, 0, 62, 62, VirusArt.Get("key_hollow"));
        return key;
    }

    // The cards take what a wide screen has to give, the coins stay at its right end.
    private void PlaceCards()
    {
        float canvas = ((RectTransform)transform).rect.width;
        if (canvas == _canvasWidth) return;
        _canvasWidth = canvas;
        float width = Mathf.Max(SlotStep * ShieldSlot + 8f, canvas - CardsLeft - IngameUIManager.CoinWidth - IngameUIManager.Gap * 2f);
        _cardsWell.sizeDelta = new Vector2(width, IngameUIManager.WellHeight);
        _cardsX = CardsLeft + width * .5f;
        _cardsWell.anchoredPosition = new Vector2(_cardsX, IngameUIManager.BarHeight * .5f);
        for (int i = 0; i < _slots.Count; i++) _slots[i].anchoredPosition = new Vector2(-width * .5f + 32f + SlotSize * .5f + SlotStep * i, 0f);
        _noCards.rectTransform.anchoredPosition = new Vector2(-width * .5f + 32f + 334f, 0f);
    }

    // Middle of a slot, from the lower left corner of the canvas
    private static Vector2 At(RectTransform slot) => ((RectTransform)slot.parent).anchoredPosition + slot.anchoredPosition;

    private void ShowCards()
    {
        _shown = RunProgress.CardMask;
        _spoken = Localization.Language;
        int slot = 0;
        for (int i = 0; i < _slotOf.Length; i++) _slotOf[i] = -1;
        foreach (RunProgress.Permission card in System.Enum.GetValues(typeof(RunProgress.Permission)))
        {
            if (!RunProgress.Has(card) || card == RunProgress.Permission.Shield) continue;
            _slotOf[(int)card] = slot;
            _cards[slot].sprite = VirusArt.Get("card_" + card);
            _cards[slot].enabled = _cards[slot].sprite;
            _strips[slot].gameObject.SetActive(true);
            _slots[slot++].gameObject.SetActive(true);
        }
        if (RunProgress.Shield) _slotOf[(int)RunProgress.Permission.Shield] = ShieldSlot;
        _strips[ShieldSlot].gameObject.SetActive(RunProgress.Shield);
        // After a loss the window tells where they went.
        _noCards.gameObject.SetActive(slot == 0 && !RunProgress.Shield && !RunProgress.LastLoss);
        for (; slot < _slots.Count; slot++) _slots[slot].gameObject.SetActive(false);
        foreach (var (label, key) in _names) label.text = Localization.Get(key);
        _noCards.text = Localization.Get("pause.noCards");
        ShowStates();
        _map.Relabel();
    }

    private void ShowStates()
    {
        bool owned = RunProgress.Shield || RunProgress.StartShield && RunProgress.Files > 0;
        _shieldGone = owned;
        _shieldState.text = Localization.Get(_hadShield ? "hud.shield.ready" : owned ? "hud.shield.used" : "hud.key.none");
        _keyState.text = Localization.Get(_hadKey ? "hud.key.have" : "hud.key.none");
    }

    // The curse of this card did something just now: its picture jumps, the purple edge below it turns white
    // and the name of the curse stands over it.
    internal static void CurseHit(RunProgress.Permission permission)
    {
        if (!_instance || !RunProgress.Has(permission)) return;
        int slot = _instance._slotOf[(int)permission];
        // Some curses work on every bullet. One jump has to be over before the next.
        if (slot < 0) return;
        if (Time.unscaledTime >= _instance._hopAt[slot] + .5f) _instance.Hop(slot);
        // Nothing is said about a room that is done.
        if (Time.unscaledTime < _instance._tagAt[slot] || RoomDone) return;
        if (_instance.Say(slot, "curse." + permission, T.TagTime, true)) _instance._tagAt[slot] = Time.unscaledTime + T.TagEvery;
    }

    // The power of this card did something just now.
    internal static void PowerHit(RunProgress.Permission permission)
    {
        if (!_instance || !RunProgress.Has(permission)) return;
        int slot = _instance._slotOf[(int)permission];
        if (slot < 0) return;
        ref var beat = ref _instance._beats[slot];
        // Powers that work many times a second beat again once the last beat is over.
        if (Mathf.Abs(beat.Value) + Mathf.Abs(beat.Speed) * .02f < .02f) beat.Speed = Kick(T.PowerBeat - 1f, T.PowerHertz, T.PowerDamping) * Juice.Motion;
    }

    private void MoveBeats()
    {
        for (int i = 0; i < _beats.Length; i++)
        {
            if (Rest(ref _beats[i], .002f, out float size)) _bodies[i].localScale = Vector3.one * (1f + size);
            if (Rest(ref _sinks[i], .1f, out float y)) _bodies[i].anchoredPosition = Vector2.up * y;
        }
    }

    // One step back to zero. False while there is nothing to move.
    private static bool Rest(ref Spring spring, float still, out float value)
    {
        value = 0f;
        if (spring.Value == 0f && spring.Speed == 0f) return false;
        value = spring.Step(0f, T.PowerHertz, T.PowerDamping, Time.unscaledDeltaTime);
        if (Mathf.Abs(value) + Mathf.Abs(spring.Speed) * .02f < still) { spring = default; value = 0f; }
        return true;
    }

    // ------------------------------------------------ a balloon like the ones of the old tray, its tip on the card

    private sealed class Tag
    {
        public RectTransform Root, Rim, Plate;
        public TMP_Text Label;
        public Spring Pop;
        public float Age, Time, Half;
        public int Slot, Row;
        public bool Curse;
    }

    private const float TagHeight = 40f, TagRim = 2f, TagMiddle = 30f, TagRow = 62f;
    private readonly Tag[] _tags = new Tag[2];
    private readonly float[] _tagAt = new float[ShieldSlot + 1];

    private static bool RoomDone => DungeonController.Instance && DungeonController.Instance.CurrentRoom
        && DungeonController.Instance.CurrentRoom.Status == RoomStatus.cleared;

    // The root is the tip of the balloon, so it grows out of the card and goes back into it.
    private static Tag MakeTag(Transform strip, TMP_FontAsset font)
    {
        var root = UiKit.Box(strip, "Balloon", 0, 0, 0, 0, Color.clear);
        var tag = new Tag { Root = root, Rim = UiKit.Box(root, "Rim", 0, TagMiddle, 100, TagHeight + TagRim * 2f, UiKit.Ink) };
        tag.Plate = UiKit.Box(root, "Plate", 0, TagMiddle, 100, TagHeight, UiKit.Hint);
        tag.Label = UiKit.Title(root, font, "", 0, TagMiddle, 480, TagHeight, 26, UiKit.Ink, TextAlignmentOptions.Center);
        tag.Label.textWrappingMode = TextWrappingModes.NoWrap;
        root.gameObject.SetActive(false);
        return tag;
    }

    // Two balloons at once are enough. The next one gets its turn at the next hit.
    private bool Say(int slot, string key, float time, bool curse)
    {
        Tag free = null, other = null;
        foreach (var tag in _tags)
            if (tag.Root.gameObject.activeSelf) other = tag;
            else free ??= tag;
        if (free == null) return false;
        free.Slot = slot;
        free.Time = time;
        free.Curse = curse;
        free.Age = 0f;
        free.Root.gameObject.SetActive(true);
        free.Label.text = Localization.Get(key);
        float width = free.Label.preferredWidth + 40f;
        free.Half = width * .5f + TagRim;
        free.Plate.sizeDelta = new Vector2(width, TagHeight);
        free.Rim.sizeDelta = new Vector2(width + TagRim * 2f, TagHeight + TagRim * 2f);
        // Only a neighbour that would be covered sends it one row up.
        free.Row = other != null && other.Row == 0 && Mathf.Abs(SlotX(slot) - SlotX(other.Slot)) < free.Half + other.Half + 8f ? 1 : 0;
        free.Pop = new Spring { Value = Juice.Motion > 0f ? 0f : 1f };
        MoveTag(free, 0f);
        return true;
    }

    private float SlotX(int slot) => At(slot == ShieldSlot ? _shield : _slots[slot]).x;

    private void MoveTags()
    {
        bool done = RoomDone;
        foreach (var tag in _tags)
        {
            if (!tag.Root.gameObject.activeSelf) continue;
            if (done && tag.Curse) tag.Age = Mathf.Max(tag.Age, tag.Time);
            MoveTag(tag, Time.unscaledDeltaTime);
        }
    }

    private static readonly float SlotTop = IngameUIManager.BarHeight * .5f + SlotSize * .5f;

    private void MoveTag(Tag tag, float dt)
    {
        tag.Age += dt;
        bool leaves = tag.Age >= tag.Time;
        if (Juice.Motion <= 0f) tag.Pop.Value = 1f;
        else if (leaves) tag.Pop.Step(0f, 7f, 1f, dt);
        else tag.Pop.Step(1f, T.TagHertz, T.TagDamping, dt);
        float pop = Mathf.Max(0f, tag.Pop.Value);
        if (leaves && (pop < .05f || Juice.Motion <= 0f)) { tag.Root.gameObject.SetActive(false); return; }
        tag.Root.anchoredPosition = new Vector2(SlotX(tag.Slot), SlotTop + tag.Row * TagRow - T.TagJump * (1f - pop));
        tag.Root.localScale = Vector3.one * pop;
    }

    private const float HopHertz = 3.4f, HopDamping = .3f, HopSpeed = 320f, FlashTime = .3f, IconY = -1f;

    // The speed carries the picture ten points up.
    private void Hop(int slot)
    {
        _hopAt[slot] = Time.unscaledTime;
        _hops[slot].Speed += HopSpeed * Juice.Motion;
    }

    private void MoveHops()
    {
        for (int i = 0; i < _hopAt.Length; i++)
        {
            if (_hopAt[i] <= 0f) continue;
            float age = Time.unscaledTime - _hopAt[i];
            bool over = age > 1.6f;
            if (over) { _hops[i] = default; _hopAt[i] = 0f; }
            float y = over ? 0f : _hops[i].Step(0f, HopHertz, HopDamping, Time.unscaledDeltaTime);
            (i == ShieldSlot ? _shieldIcon : _cards[i]).rectTransform.anchoredPosition = new Vector2(0f, (i == ShieldSlot ? 0f : IconY) + y);
            _strips[i].GetComponent<Image>().color = age < FlashTime ? Color.white : UiKit.Virus;
        }
    }

    // ------------------------------------------------ a chosen card is minimised like any window: only its title bar travels

    private sealed class Flight
    {
        public RunProgress.Permission Card;
        public RectTransform Power, Curse, CurseBar, Hand;
        public Vector2 PowerFrom, CurseFrom;
        public Spring Drop;
        public float Age;
        public int Slot, Left;
        public bool Landed;
    }

    private const float BarWide = 460f, BarSmall = 56f, BarHigh = 52f, BarLow = 18f;
    private static readonly Color32 XpBlue = new(3, 78, 230, 255), XpPurple = new(101, 0, 100, 255);
    private readonly List<(RectTransform Body, float Until)> _copies = new(10);
    private Flight _flight;

    // power and curse: middle of the two windows, in screen pixels.
    internal static void CardTaken(RunProgress.Permission card, Vector2 power, Vector2 curse)
    {
        if (!_instance) return;
        var hud = _instance;
        hud.EndFlight();
        hud.ShowCards();
        int slot = hud._slotOf[(int)card];
        if (slot < 0) return;
        if (Juice.Motion <= 0f)
        {
            hud.Say(slot, "card." + card, T.NameTime, false);
            Sfx.Play(Sound.Bought, .4f, 1.26f, .23f);
            return;
        }
        float scale = ((RectTransform)hud.transform).rect.width / Screen.width;
        var fly = hud._flight = new Flight { Card = card, Slot = slot, Left = T.FlyCopies, PowerFrom = power * scale + Vector2.up * 181f, CurseFrom = curse * scale, Drop = new Spring { Value = -T.CurseDrop } };
        fly.Curse = PermissionPanel.CurseWindow(hud.transform, IngameUIManager.Instance.HudFont, card, 0, 0, RunProgress.Offer.Count > 3 ? 440f : 524f);
        fly.Power = hud.Bar(XpBlue, card);
        fly.CurseBar = hud.Bar(XpPurple, null);
        fly.CurseBar.gameObject.SetActive(false);
        fly.Hand = UiKit.Picture(hud.transform, "Hand", 0, 0, 84, 84, VirusArt.Get("hans_move")).rectTransform;
        fly.Curse.anchorMin = fly.Curse.anchorMax = fly.Hand.anchorMin = fly.Hand.anchorMax = Vector2.zero;
        fly.Hand.gameObject.SetActive(false);
        hud._bodies[slot].gameObject.SetActive(false);
        hud._strips[slot].gameObject.SetActive(false);
        hud.MoveFlight();
        Sfx.Play(Sound.Bought, .4f, 1.26f, .23f);
    }

    // Everything hangs from the left end, so the shrinking bar cuts its name off.
    private RectTransform Bar(Color color, RunProgress.Permission? card)
    {
        var bar = UiKit.Round(transform, "Title bar", 0, 0, BarWide, BarHigh, 12, color);
        bar.anchorMin = bar.anchorMax = Vector2.zero;
        bar.gameObject.AddComponent<RectMask2D>();
        if (card == null) return bar;
        var row = UiKit.Box(bar, "Row", 0, 0, 0, 0, Color.clear);
        row.anchorMin = row.anchorMax = new Vector2(0f, .5f);
        UiKit.Picture(row, "Icon", 30, 0, 40, 40, VirusArt.Get("card_" + card));
        UiKit.Title(row, IngameUIManager.Instance.HudFont, Localization.Get("card." + card), 238, 0, 360, 44, 32, Color.white, TextAlignmentOptions.Left);
        return bar;
    }

    private static void Shrink(RectTransform bar, Vector2 from, Vector2 to, float k)
    {
        float high = Mathf.Lerp(BarHigh, BarLow, k);
        bar.anchoredPosition = Vector2.Lerp(from, to, k);
        bar.sizeDelta = new Vector2(Mathf.Lerp(BarWide, BarSmall, k), high);
        if (bar.childCount > 0) bar.GetChild(0).localScale = Vector3.one * (high / BarHigh);
    }

    // The frozen copies a slow computer leaves behind a moving window
    private void Trail(Flight fly, RectTransform bar, Color color, float t)
    {
        if (fly.Left <= 0 || t < 1f - fly.Left / (T.FlyCopies + 1f)) return;
        fly.Left--;
        var copy = UiKit.Round(transform, "Copy", bar.anchoredPosition.x, bar.anchoredPosition.y, bar.sizeDelta.x, bar.sizeDelta.y, 12, color);
        copy.anchorMin = copy.anchorMax = Vector2.zero;
        copy.SetSiblingIndex(bar.GetSiblingIndex());
        _copies.Add((copy, Time.unscaledTime + T.CopyStay));
    }

    private void MoveFlight()
    {
        for (int i = _copies.Count - 1; i >= 0; i--)
        {
            if (Time.unscaledTime < _copies[i].Until) continue;
            Destroy(_copies[i].Body.gameObject);
            _copies.RemoveAt(i);
        }
        if (_flight == null) return;
        var fly = _flight;
        float dt = Time.unscaledDeltaTime;
        fly.Age += dt;
        Vector2 slot = At(fly.Slot == ShieldSlot ? _shield : _slots[fly.Slot]);
        if (!fly.Landed)
        {
            float t = Mathf.Clamp01(fly.Age / T.FlyTime);
            Shrink(fly.Power, fly.PowerFrom, slot + Vector2.up * 26f, t * t);
            Trail(fly, fly.Power, XpBlue, t);
            if (t >= 1f)
            {
                fly.Landed = true;
                fly.Left = T.FlyCopies;
                fly.Power.gameObject.SetActive(false);
                _bodies[fly.Slot].gameObject.SetActive(true);
                BarBody.Hit(slot.x, 10f);
                (fly.Slot == ShieldSlot ? _shieldItem : _slotItems[fly.Slot]).Punch(7f);
            }
        }
        // Her window stays behind alone, drops a little, and is fetched.
        Vector2 at = fly.CurseFrom + Vector2.down * (T.CurseDrop + fly.Drop.Value), title = at + Vector2.up * 118f;
        if (fly.Age < T.CurseGoes)
        {
            fly.Curse.anchoredPosition = at;
            fly.Drop.Step(0f, 5f, .4f, dt);
            float come = Mathf.Clamp01((fly.Age - T.GrabAt + .1f) / .1f);
            if (come > 0f && !fly.Hand.gameObject.activeSelf) fly.Hand.gameObject.SetActive(true);
            fly.Hand.anchoredPosition = title + new Vector2(60f, -10f) + new Vector2(90f, 260f) * ((1f - come) * (1f - come));
            return;
        }
        float k = Mathf.Clamp01((fly.Age - T.CurseGoes) / T.CurseTime);
        if (!fly.CurseBar.gameObject.activeSelf)
        {
            fly.Curse.gameObject.SetActive(false);
            fly.CurseBar.gameObject.SetActive(true);
        }
        Shrink(fly.CurseBar, title, slot + Vector2.down * 27f, k * k);
        fly.Hand.anchoredPosition = fly.CurseBar.anchoredPosition + new Vector2(60f * (1f - k * k), -10f);
        if (fly.Landed) Trail(fly, fly.CurseBar, XpPurple, k);
        if (k < 1f || !fly.Landed) return;
        EndFlight();
        Hop(fly.Slot);
        _sinks[fly.Slot].Speed -= Kick(T.Sink, T.PowerHertz, T.PowerDamping) * Juice.Motion;
        Say(fly.Slot, "card." + fly.Card, T.NameTime, false);
        Sfx.Play(Sound.Thud, .3f, 1.4f);
    }

    // Also when the next card comes before this one has arrived.
    private void EndFlight()
    {
        if (_flight == null) return;
        _bodies[_flight.Slot].gameObject.SetActive(true);
        _strips[_flight.Slot].gameObject.SetActive(true);
        Destroy(_flight.Power.gameObject);
        Destroy(_flight.Curse.gameObject);
        Destroy(_flight.CurseBar.gameObject);
        Destroy(_flight.Hand.gameObject);
        _flight = null;
    }

    private static void Light(Image icon, bool on) => icon.color = on ? Color.white : Faint;

    // The key flies from the last enemy, which died under the pointer, to its place in the taskbar.
    internal static void KeyTaken()
    {
        if (!_instance) return;
        var hud = _instance;
        hud._fly = UiKit.Picture(hud.transform, "Key", 0, 0, 96, 96, hud._keyIcon.sprite).rectTransform;
        hud._fly.anchorMin = hud._fly.anchorMax = Vector2.zero;
        float scale = ((RectTransform)hud.transform).rect.width / Screen.width;
        hud._flyFrom = Camera.main.WorldToScreenPoint(CursorManager.Instance.transform.position) * scale;
        hud._flyAge = 0f;
    }

    private void ShowStatus()
    {
        PlaceCards();
        if (_fly)
        {
            // Pops up, hangs a blink, then falls into its slot.
            _flyAge += Mathf.Min(Time.unscaledDeltaTime, .034f);
            float t = Mathf.Clamp01((_flyAge - .35f) / .42f), rise = 1f - Mathf.Pow(1f - Mathf.Clamp01(_flyAge / .18f), 3f);
            t *= t * t;
            Vector2 peak = _flyFrom + Vector2.up * 120f;
            _fly.anchoredPosition = Vector2.Lerp(Vector2.Lerp(_flyFrom, peak, rise), Vector2.Lerp(peak, At(_key), t), t);
            _fly.localScale = Vector3.one * Mathf.Lerp(1f + .3f * Mathf.Sin(Mathf.Clamp01(_flyAge / .3f) * Mathf.PI), .45f, t);
            _fly.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(_flyAge * 20f) * 6f * (1f - t) * Juice.Motion);
            if (t >= 1f) { Destroy(_fly.gameObject); _fly = null; }
        }
        bool key = DungeonController.Instance.HasKey && !_fly, shield = RunProgress.ShieldReady;
        if (key && !_hadKey) _keyItem.Punch(7f);
        if (shield != _hadShield) _shieldItem.Punch(5f);
        bool changed = key != _hadKey || shield != _hadShield;
        _hadKey = key;
        Light(_shieldIcon, _hadShield = shield);
        if (_keyIcon.enabled != key)
        {
            _keyIcon.enabled = key;
            _noKey.gameObject.SetActive(!key);
        }
        if (changed) ShowStates();
    }

    private static readonly Vector2 Home = new(-290, 190);
    private CanvasGroup _lineFade;
    private TMP_Text _bossGoal;

    private void Update()
    {
        ShowStatus();
        if (RunProgress.CardMask != _shown || _spoken != Localization.Language) ShowCards();
        MoveBar();
        MoveTip();
        MoveFlight();
        MoveHops();
        MoveBeats();
        MoveTags();

        var boss = BossEnemy.Current;
        bool playing = GameManager.Instance.CurrentState == GameState.Gameplay && !RunProgress.Choosing;
        // The offer needs the whole screen. The map catches up when it is back.
        if (_map.gameObject.activeSelf == RunProgress.Choosing) _map.gameObject.SetActive(!RunProgress.Choosing);
        MoveBoss(boss, playing);

        SayAfter();
        if (!_line.gameObject.activeSelf) return;
        _lineAge += Mathf.Min(Time.unscaledDeltaTime, .034f);
        if (Time.unscaledTime >= _lineUntil || !playing) { _line.gameObject.SetActive(false); return; }
        // Slides in with one overshoot, and the face hops a few steps while it talks.
        float t = Mathf.Clamp01(_lineAge / .28f), left = 1f - t;
        _line.anchoredPosition = Home + Vector2.down * (214 * left * left * (1f - 2.6f * t));
        _face.rectTransform.anchoredPosition = new Vector2(-198, 8 + (_lineAge < 1.4f ? Mathf.Floor(Mathf.Repeat(_lineAge * 7f, 2f)) * 5f : 0f));
        // Never hides the fight: fades when the pointer or a bullet comes near.
        float fade = Busy() ? .35f : 1f;
        _lineFade.alpha = Mathf.MoveTowards(_lineFade.alpha, fade, Time.unscaledDeltaTime * 6f);
    }

    private bool Busy()
    {
        var camera = Camera.main;
        if (!camera || !CursorManager.Instance) return false;
        Vector2 low = camera.ViewportToWorldPoint(new Vector3(.68f, 0f, 10f)), high = camera.ViewportToWorldPoint(new Vector3(1f, .26f, 10f));
        var area = Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        return area.Contains(CursorManager.Instance.transform.position) || Bullets.I.AnyIn(area);
    }
}

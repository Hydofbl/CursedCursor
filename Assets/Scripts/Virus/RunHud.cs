using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Chosen cards, the virus level, the boss bar and Hansette's remarks during a run.
public sealed class RunHud : MonoBehaviour
{
    private static RunHud _instance;
    private static readonly Dictionary<string, float> Said = new();
    private readonly List<Image> _cards = new();
    private readonly RectTransform[] _segments = new RectTransform[5], _bossFill = new RectTransform[3], _bossGhost = new RectTransform[3];
    private RectTransform _boss, _line;
    private TMP_Text _bossName, _lineText, _virus;
    private Image _face;
    private float _lineUntil, _lineAge;
    private int _shown = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() => Said.Clear();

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

    private void OnDestroy() { if (_instance == this) _instance = null; }

    // Hansette speaks at most every eight seconds, except for bosses.
    internal static void Say(string moment)
    {
        if (!_instance) return;
        bool urgent = moment.StartsWith("boss", System.StringComparison.Ordinal);
        // Moments that come again and again have several short lines. She takes the next one.
        string group = moment switch { "bossHalf" => "half", _ => moment }, key = PopupStorm.Line(group);
        float pause = key != null ? 14f : 40f;
        if (!urgent && (Time.unscaledTime < _instance._lineUntil + 4f || (Said.TryGetValue(moment, out float last) && Time.unscaledTime - last < pause))) return;
        Said[moment] = Time.unscaledTime;
        _instance._lineText.text = Localization.Get(key ?? "hans." + moment);
        _instance._lineUntil = Time.unscaledTime + 4f;
        _instance._lineAge = 0f;
        _instance._line.gameObject.SetActive(true);
    }

    private void Build()
    {
        var font = IngameUIManager.Instance.HudFont;
        var strip = UiKit.Box(transform, "Cards", 0, 0, 0, 0, Color.clear);
        strip.anchorMin = strip.anchorMax = strip.pivot = Vector2.zero;
        for (int i = 0; i < 11; i++)
        {
            var slot = UiKit.Round(strip, "Card", 0, 29, 46, 46, 6, new Color32(236, 233, 216, 255));
            _slotItems.Add(Juice.Add(slot, 0f, 0f));
            _cards.Add(UiKit.Picture(slot, "Icon", 0, 0, 44, 44, null));
        }
        // Shield and key: grey until you have them.
        _shield = Slot(strip, "card_Shield", out _shieldIcon);
        _key = Slot(strip, "key", out _keyIcon);
        // How much of the computer she owns. Reads as "something is installing itself".
        UiKit.Round(strip, "Virus well", 1520, 28, 368, 46, 8, UiKit.Dark);
        _virus = UiKit.Label(strip, font, "", 1390, 28, 92, 44, 28, Color.white, TextAlignmentOptions.Center);
        _virus.enableAutoSizing = true;
        _virus.fontSizeMin = 18;
        _virus.fontSizeMax = 28;
        _share = UiKit.Label(strip, font, "", 1660, 28, 80, 44, 26, Color.white, TextAlignmentOptions.Center);
        for (int i = 0; i < _segments.Length; i++)
        {
            UiKit.Round(strip, "Empty", 1456 + i * 36, 28, 32, 32, 4, new Color32(58, 42, 85, 255));
            _segments[i] = UiKit.Round(strip, "Virus", 1440 + i * 36, 28, 32, 32, 4, UiKit.Virus);
            _segments[i].pivot = new Vector2(0, .5f);
        }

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
        _bossName = UiKit.Label(_boss, font, "", -230, 25, 450, 40, 28, ink, TextAlignmentOptions.Left);
        _bossGoal = UiKit.Label(_boss, font, "", 205, 25, 510, 40, 26, ink, TextAlignmentOptions.Right);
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
        UiKit.Label(_line, font, "Hansette", 22, 46, 300, 34, 26, new Color32(15, 76, 191, 255), TextAlignmentOptions.Left);
        _lineText = UiKit.Label(_line, font, "", 58, -8, 372, 76, 28, UiKit.Ink, TextAlignmentOptions.TopLeft);
        _lineFade = _line.gameObject.AddComponent<CanvasGroup>();
        _line.gameObject.SetActive(false);
    }

    // ------------------------------------------------ the boss bar has weight

    private Spring _barY, _barKick, _fillSpring, _ghostSpring;
    private float _barAge, _hitAt, _nextJolt, _shownHealth = 1f, _bossLeft;
    private RectTransform _broken;
    private float _brokenAge = 9f;
    private int _whole = 3;

    private void MoveBoss(BossEnemy boss, bool playing)
    {
        float dt = Time.unscaledDeltaTime;
        bool on = boss && playing;
        if (on && !_boss.gameObject.activeSelf)
        {
            _boss.gameObject.SetActive(true);
            _bossName.text = Localization.Get(boss.NameKey);
            _bossGoal.text = Localization.Get(boss.NameKey + ".goal");
            _shownHealth = boss.Health01;
            _fillSpring = _ghostSpring = new Spring { Value = boss.Health01 };
            _whole = Mathf.CeilToInt(boss.Health01 * 3f);
            _barY = new Spring { Value = Juice.Motion > 0f ? 160f : 0f };
            _barAge = 0f;
        }
        if (!_boss.gameObject.activeSelf) return;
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
        }
        if (!_broken) return;
        _brokenAge += dt;
        // Falls in four jerks, like everything this computer throws away.
        float t = Mathf.Min(4, (int)(_brokenAge / .06f)) * .25f;
        _broken.gameObject.SetActive(t < 1f && Juice.Motion > 0f);
        _broken.anchoredPosition = new Vector2(_broken.anchoredPosition.x, -18f - 48f * t);
        _broken.localRotation = Quaternion.Euler(0f, 0f, 12f * t);
        _broken.GetComponent<Image>().color = Color.white;
    }

    // ------------------------------------------------ a chosen card flies to its slot

    private RectTransform _cardFly;
    private Vector2 _cardFrom;
    private float _cardAge;
    private int _cardSlot = -1;

    // from: middle of the picture on the card, in screen pixels.
    internal static void CardTaken(RunProgress.Permission card, Vector2 from)
    {
        if (!_instance) return;
        var hud = _instance;
        if (hud._cardFly) Destroy(hud._cardFly.gameObject);
        hud._cardFly = UiKit.Picture(hud.transform, "Card", 0, 0, 150, 150, VirusArt.Get("card_" + card)).rectTransform;
        hud._cardFly.anchorMin = hud._cardFly.anchorMax = Vector2.zero;
        hud._cardFrom = from * (((RectTransform)hud.transform).rect.width / Screen.width);
        hud._cardAge = 0f;
        Sfx.Play(Sound.Bought, .4f, 1.26f, .23f);
        hud._cardSlot = -1;
        if (card == RunProgress.Permission.Shield) return;
        int slot = 0;
        foreach (RunProgress.Permission other in System.Enum.GetValues(typeof(RunProgress.Permission)))
        {
            if (other == card) hud._cardSlot = slot;
            if (RunProgress.Has(other) && other != RunProgress.Permission.Shield) slot++;
        }
    }

    private void FlyCard()
    {
        if (!_cardFly) return;
        _cardAge += Time.unscaledDeltaTime;
        var goal = _cardSlot < 0 ? _shield : (RectTransform)_cards[_cardSlot].transform.parent;
        float t = Mathf.Clamp01((_cardAge - .1f) / .35f), back = Mathf.Sin(Mathf.Clamp01(_cardAge / .2f) * Mathf.PI) * 30f;
        float k = t * t * (3f - 2f * t);
        Vector2 way = (goal.anchoredPosition - _cardFrom).normalized;
        _cardFly.anchoredPosition = Vector2.Lerp(_cardFrom, goal.anchoredPosition, k) - way * back * Juice.Motion + Vector2.up * (Mathf.Sin(k * Mathf.PI) * 90f * Juice.Motion);
        float size = Mathf.Lerp(1f, .3f, k), stretch = Mathf.Sin(t * Mathf.PI) * .2f * Juice.Motion;
        _cardFly.localScale = new Vector3(size * (1f - stretch * .85f), size * (1f + stretch), 1f);
        _cardFly.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-14f, 0f, k) * Juice.Motion);
        // The slot stays empty until the card is there.
        if (_cardSlot >= 0) _cards[_cardSlot].enabled = t >= 1f;
        if (t < 1f) return;
        Destroy(_cardFly.gameObject);
        _cardFly = null;
        if (_cardSlot >= 0) _slotItems[_cardSlot].Punch(7f); else _shieldItem.Punch(7f);
    }

    private readonly List<Juice.Item> _slotItems = new();

    // ------------------------------------------------ the virus label lies for a moment, its number never does

    private float _lieUntil;
    private bool _won;
    internal static void Lie(float time) { if (_instance) _instance._lieUntil = Time.unscaledTime + time; }

    private void ShowLie()
    {
        bool lie = Time.unscaledTime < _lieUntil;
        string text = Localization.Get(lie ? "hans.name" : "hud.virus");
        if (_virus.text != text) _virus.text = text;
        float jitter = lie ? (((int)(Juice.Beat * 4f) & 1) == 0 ? 2f : -2f) * Juice.Motion : 0f;
        _virus.rectTransform.anchoredPosition = new Vector2(1390 + jitter, 28);
    }

    private RectTransform _shield, _key, _fly;
    private Image _shieldIcon, _keyIcon;
    private TMP_Text _share;
    private RoomMap _map;
    private Juice.Item _keyItem, _shieldItem;
    private Vector2 _flyFrom;
    private float _flyAge;
    private bool _hadKey, _hadShield;
    private Language _spoken;
    private static readonly Color32 SlotOn = new(236, 233, 216, 255);

    internal static int RoomsEntered => _instance ? _instance._map.Entered : 0;

    private static RectTransform Slot(Transform strip, string sprite, out Image icon)
    {
        var slot = UiKit.Round(strip, sprite, 0, 29, 46, 46, 6, UiKit.Dark);
        icon = UiKit.Picture(slot, "Icon", 0, 0, 42, 42, VirusArt.Get(sprite) ?? VirusArt.Get("shop_admin"));
        return slot;
    }

    private static void Light(RectTransform slot, Image icon, bool on)
    {
        slot.GetComponent<Image>().color = on ? SlotOn : UiKit.Dark;
        icon.color = on ? Color.white : new Color(.45f, .45f, .5f, .6f);
    }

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
        float at = IngameUIManager.Instance.BarEnd + 33f;
        _shield.anchoredPosition = new Vector2(at, 29);
        _key.anchoredPosition = new Vector2(at + 52, 29);
        float cards = Mathf.Max(763f, at + 104f);
        for (int i = 0; i < _cards.Count; i++) ((RectTransform)_cards[i].transform.parent).anchoredPosition = new Vector2(cards + i * 50, 29);
        if (_fly)
        {
            // Pops up, hangs a blink, then falls into its slot.
            _flyAge += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01((_flyAge - .35f) / .42f), rise = 1f - Mathf.Pow(1f - Mathf.Clamp01(_flyAge / .18f), 3f);
            t *= t * t;
            Vector2 peak = _flyFrom + Vector2.up * 120f;
            _fly.anchoredPosition = Vector2.Lerp(Vector2.Lerp(_flyFrom, peak, rise), Vector2.Lerp(peak, _key.anchoredPosition, t), t);
            _fly.localScale = Vector3.one * Mathf.Lerp(1f + .3f * Mathf.Sin(Mathf.Clamp01(_flyAge / .3f) * Mathf.PI), .45f, t);
            _fly.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(_flyAge * 20f) * 6f * (1f - t) * Juice.Motion);
            if (t >= 1f) { Destroy(_fly.gameObject); _fly = null; }
        }
        bool key = DungeonController.Instance.HasKey && !_fly, shield = RunProgress.ShieldReady;
        if (key && !_hadKey) _keyItem.Punch(7f);
        if (shield != _hadShield) _shieldItem.Punch(5f);
        Light(_key, _keyIcon, _hadKey = key);
        Light(_shield, _shieldIcon, _hadShield = shield);
    }

    private static readonly Vector2 Home = new(-290, 152);
    private CanvasGroup _lineFade;
    private TMP_Text _bossGoal;
    private float _virusShown = -1f;
    private Spring _virusSpring;

    private void Update()
    {
        int mask = RunProgress.CardMask;
        ShowStatus();
        ShowLie();
        FlyCard();
        if (mask != _shown || _spoken != Localization.Language)
        {
            _shown = mask;
            _spoken = Localization.Language;
            int slot = 0;
            foreach (RunProgress.Permission card in System.Enum.GetValues(typeof(RunProgress.Permission)))
            {
                // The shield has a slot of its own.
                if (!RunProgress.Has(card) || card == RunProgress.Permission.Shield) continue;
                _cards[slot].sprite = VirusArt.Get("card_" + card);
                _cards[slot].enabled = _cards[slot].sprite;
                _cards[slot++].transform.parent.gameObject.SetActive(true);
            }
            for (; slot < _cards.Count; slot++) _cards[slot].transform.parent.gameObject.SetActive(false);
            _share.text = Localization.Format("hud.percent", RunProgress.VirusShare());
            _map.Relabel();
        }
        // The last guardian is gone: so is she. The bar runs empty behind the window.
        bool won = GameManager.Instance.CurrentState == GameState.LevelEnd && VirusTuning.LevelIndex + 1 >= ScenesManager.LevelCount;
        float level = won ? 0f : RunProgress.VirusShare() / 20f;
        if (won != _won) { _won = won; _share.text = Localization.Format("hud.percent", won ? 0 : RunProgress.VirusShare()); }
        // One block is a fifth of the computer.
        _virusShown = _virusShown < 0f ? level : _virusSpring.Step(level, 4f, .45f, Time.unscaledDeltaTime);
        if (_virusShown == level) _virusSpring.Value = level;
        for (int i = 0; i < _segments.Length; i++)
        {
            _segments[i].sizeDelta = new Vector2(32f * Mathf.Clamp01(_virusShown - i), 32);
            _segments[i].gameObject.SetActive(_virusShown > i + .05f);
        }

        var boss = BossEnemy.Current;
        bool playing = GameManager.Instance.CurrentState == GameState.Gameplay && !RunProgress.Choosing;
        MoveBoss(boss, playing);

        if (!_line.gameObject.activeSelf) return;
        _lineAge += Time.unscaledDeltaTime;
        if (Time.unscaledTime >= _lineUntil || !playing) { _line.gameObject.SetActive(false); return; }
        // Slides in with one overshoot, and the face hops a few steps while it talks.
        float t = Mathf.Clamp01(_lineAge / .28f), left = 1f - t;
        _line.anchoredPosition = Home + Vector2.down * (190 * left * left * (1f - 2.6f * t));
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

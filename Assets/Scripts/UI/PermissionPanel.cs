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

    // Two lines in the frame of the level: the goal of the run, and what is left to do in this room.
    private void BuildStrip(Transform canvas)
    {
        _strip = UiKit.Box(canvas, "Objective", 0, -54, 780, 96, Color.clear);
        _strip.anchorMin = _strip.anchorMax = new Vector2(.5f, 1f);
        UiKit.Window(_strip, "Window", 0, 0, 780, 96, UiKit.LevelFrame, .36f, UiKit.Paper);
        _goal = UiKit.Fit(UiKit.Title(_strip, _font, "", -110, 26, 524, 38, 28, UiKit.LevelTitle, TextAlignmentOptions.Left), 22);
        _rooms = UiKit.Fit(UiKit.Label(_strip, _font, "", 262, 26, 220, 38, 26, UiKit.LevelTitle, TextAlignmentOptions.Right), 22);
        _hint = UiKit.Fit(UiKit.Label(_strip, _font, "", VirusTuning.LevelIndex == 3 ? -8 : 0, -21, 700, 44, 30, UiKit.Ink, TextAlignmentOptions.Center), 23);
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
        _goal.text = Localization.Get(dc.HasKey ? "goal.guardian" : "goal.key");
        _rooms.text = string.Format(Localization.Get("goal.rooms"), Mathf.Max(1, RunHud.RoomsEntered), dc.LoadedRooms.Count);
        if (notice) return;
        _lastRoom = room;
        _lastCount = left;
        _lastKey = dc.HasKey;
        _lastLanguage = Localization.Language;
        if (left > 0)
        {
            // How to play is said once, in the very first room.
            bool first = room.Role == RoomRole.Start && VirusTuning.LevelIndex == 0;
            Show(Localization.Format(first ? "now.start" : "now.left", left));
        }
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

    // ------------------------------------------------ the offer: Hansette drags real windows in, each with one of her own stuck to it

    private sealed class Pair
    {
        public Permission Card;
        public RectTransform Root, Power, Curse, Icon, Hand, PowerRing, CurseRing;
        public Image PowerFrame, CurseFrame, Check;
        public Spring In, Down, Lift, CurseLift, Side, Box;
        public float X, Born, ForcedOff, LastGhost;
        public bool Stuck, Ticked, Gone;
    }

    private sealed class Ghost { public RectTransform Body; public float Until; }

    [System.Serializable]
    public sealed class Tuning
    {
        [Tooltip("First window and the time between two of them")] public float First = .06f, Step = .09f;
        [Tooltip("Her window comes out, and its box is ticked, so long after the window")] public float CurseAt = .3f, TickAt = .525f;
        [Tooltip("Nothing can be taken before this, so that every curse is read. Plus one step per window")] public float Read = .67f;
        [Tooltip("The windows are dragged in from this height")] public float From = 760f;
        [Tooltip("A frozen window leaves a copy every so many pixels")] public float GhostEvery = 60f, GhostStay = .33f;
        [Tooltip("The active window stands higher")] public float Lift = 8f;
        [Tooltip("Seconds between two of Hansette's pranks while the player thinks")] public float Prank = 2.4f;
        [Tooltip("The box ticks itself again")] public float Again = .14f;
        [Tooltip("Take nothing: speed to the side, gravity and bounce of the Solitaire cards, and how long")] public float Fly = 700f, Gravity = 5200f, Bounce = .75f, Leave = .75f;
    }

    private static readonly Color32 Shade = new(4, 10, 38, 184);
    private const float PowerY = 174f, PowerH = 420f, IconY = 31f, CurseY = -173f, CurseH = 290f, CheckY = 56f, ButtonY = -372f, Floor = -448f;
    private readonly List<Pair> _pairs = new();
    private readonly List<Ghost> _ghosts = new();
    private RectTransform _ghostLayer;
    private Pair _active;
    private bool _taken;
    private float _openAt, _readyAt, _powerW, _curseW;
    private static Tuning C => VirusTuning.I.Cards;
    // A swipe that ends on a card must not pick it, and nobody picks before the curses are on the table.
    private bool Ready => !_taken && Time.unscaledTime > _readyAt;

    private void Build()
    {
        var cards = RunProgress.Offer;
        int n = cards.Count;
        _taken = false;
        _active = null;
        _openAt = Time.unscaledTime;
        _readyAt = _openAt + C.Read + C.Step * (n - 1);
        _pairs.Clear();
        _ghosts.Clear();
        _modal = UiKit.Box(transform, "Permissions", 0, 0, 0, 0, Shade);
        _modal.anchorMin = Vector2.zero;
        _modal.anchorMax = Vector2.one;
        _modal.GetComponent<Image>().raycastTarget = true;
        bool four = n > 3;
        float pitch = four ? 456f : 540f;
        _powerW = four ? 428f : 500f;
        _curseW = four ? 440f : 524f;
        float left = -(Mathf.Max(3, n) - 1) * .5f * pitch - _curseW * .5f, right = -left;

        // One thin window says what this is about. The offer itself lies open on the room.
        float headW = right - left - 372f;
        var head = (RectTransform)UiKit.Window(_modal, "Head", left + headW * .5f, 460, headW, 112, "literally bos frame", .4f, UiKit.Paper).transform.parent;
        UiKit.Picture(head, "Messenger", -headW * .5f + 34, 32, 32, 32, VirusArt.Get("msn icon"));
        UiKit.Fit(UiKit.Title(head, _font, Localization.Get("card.window"), 28, 32, headW - 100, 40, 26, Color.white, TextAlignmentOptions.Left), 24);
        UiKit.Fit(UiKit.Title(head, _font, Localization.Get("card.choose"), 0, -21, headW - 48, 56, 36, UiKit.Ink, TextAlignmentOptions.Left), 28);
        StartCoroutine(Drop(head));

        var pass = UiKit.XpButton(_modal, _font, "Skip", left + 12 + 170, ButtonY, 340, 64, Localization.Get("card.skip"));
        pass.onClick.AddListener(() => { if (Ready) StartCoroutine(Refuse()); });
        if (RunProgress.Rerolls > 0)
        {
            var again = UiKit.XpButton(_modal, _font, "Reroll", right - 12 - 200, ButtonY, 400, 64, Localization.Format("card.reroll", RunProgress.Rerolls));
            again.onClick.AddListener(() => { if (Ready) StartCoroutine(Again()); });
        }
        // She hangs on the last window and looks over it.
        var she = UiKit.Picture(_modal, "Hansette", right - (_curseW - _powerW) * .5f - SheSize * .46f, 446, SheSize, SheSize, VirusArt.Get("hans_hold"));
        StartCoroutine(Peek(she.rectTransform, C.First + C.Step * (n - 1) + C.CurseAt));
        _ghostLayer = UiKit.Box(_modal, "Copies", 0, 0, 0, 0, Color.clear);

        for (int i = 0; i < n; i++)
        {
            MakeCard(cards[i], (i - (n - 1) * .5f) * pitch, i == n - 1);
            _pairs[i].Born = _openAt + C.First + C.Step * i;
        }
        // Only now: the others have to be there to turn pale.
        Activate(_pairs[0]);
        if (EventSystem.current) EventSystem.current.SetSelectedGameObject(_pairs[0].Root.gameObject);
        Animate();
        StartCoroutine(Prank());
    }

    // Slides in like every other window of hers and is there at once.
    private static IEnumerator Drop(RectTransform head)
    {
        Vector2 home = head.anchoredPosition;
        var y = new Spring { Value = Juice.Motion > 0f ? 150f : 0f };
        for (float t = 0f; head && t < .7f; t += Time.unscaledDeltaTime)
        {
            head.anchoredPosition = home + Vector2.up * y.Step(0f, 5f, .6f, Time.unscaledDeltaTime);
            yield return null;
        }
        if (head) head.anchoredPosition = home;
    }

    private IEnumerator Peek(RectTransform she, float wait)
    {
        Vector2 home = she.anchoredPosition;
        she.anchoredPosition = home + Vector2.down * 220f;
        she.gameObject.SetActive(false);
        yield return new WaitForSecondsRealtime(wait);
        if (!she) yield break;
        she.gameObject.SetActive(true);
        var y = new Spring { Value = Juice.Motion > 0f ? -220f : 0f };
        var tilt = new Spring();
        while (she)
        {
            float dt = Time.unscaledDeltaTime;
            // Her fingers lie on the edge of the last window and go with it.
            if (_taken) { she.gameObject.SetActive(false); yield break; }
            she.SetAsLastSibling();
            var last = _pairs[^1].Power.anchoredPosition;
            home.y = last.y + PowerH * .5f + SheSize * .31f;
            float lean = Mathf.Floor(Juice.Beat) % 4f < 2f ? 1.5f : -1.5f;
            she.anchoredPosition = home + Vector2.up * y.Step(0f, 3.4f, .5f, dt);
            she.localRotation = Quaternion.Euler(0f, 0f, tilt.Step(lean * Juice.Motion, 5f, .4f, dt));
            yield return null;
        }
    }

    private void MakeCard(Permission p, float x, bool last)
    {
        // The place that listens never moves, so a window that comes to the front can not flicker at its edge.
        var root = UiKit.Box(_modal, p.ToString(), x, 0, _curseW, 710, Color.clear);
        root.GetComponent<Image>().raycastTarget = true;
        var pair = new Pair { Card = p, Root = root, X = x };

        pair.PowerRing = UiKit.Round(root, "Edge", 0, PowerY, _powerW + 8, PowerH + 8, 18, UiKit.Ring);
        pair.PowerFrame = UiKit.Window(root, "Power", 0, PowerY, _powerW, PowerH, "mini frame", .5f, Color.white);
        pair.Power = (RectTransform)pair.PowerFrame.transform.parent;
        UiKit.Fit(UiKit.Title(pair.Power, _font, Localization.Get("card." + p), last ? -SheSize * .42f : 0f, 181, _powerW - 44 - (last ? SheSize * .84f : 0f), 48, 34, Color.white, TextAlignmentOptions.Left), 26);
        pair.Icon = UiKit.Picture(pair.Power, "Icon", 0, IconY, 224, 224, VirusArt.Get("card_" + p)).rectTransform;
        UiKit.Fit(UiKit.Title(pair.Power, _font, Rule(p, false), 0, -140, _powerW - 40, 98, _powerW < 480f ? 32 : 36, UiKit.Ink, TextAlignmentOptions.Center), 26);

        pair.Curse = CurseWindow(root, _font, p, 0, CurseY, _curseW);
        pair.CurseFrame = pair.Curse.Find("Window/Frame").GetComponent<Image>();
        pair.Check = pair.Curse.Find("Box/Check").GetComponent<Image>();
        pair.CurseRing = UiKit.Round(root, "Edge", 0, CurseY, _curseW + 8, CurseH + 8, 18, UiKit.Ring);
        var box = pair.Curse.Find("Box").gameObject;
        box.GetComponent<Image>().raycastTarget = true;
        var tick = box.AddComponent<Button>();
        tick.transition = Selectable.Transition.None;
        tick.navigation = new Navigation { mode = Navigation.Mode.None };
        // It can be taken off. It does not stay off.
        tick.onClick.AddListener(() =>
        {
            if (_taken || !pair.Ticked) return;
            pair.Check.enabled = false;
            pair.ForcedOff = Time.unscaledTime + C.Again;
            pair.Box.Speed = -120f;
            Sfx.Play(Sound.Tick, .4f, .8f);
        });
        pair.Hand = UiKit.Picture(root, "Hand", 0, 900, 84, 84, VirusArt.Get("hans_move")).rectTransform;
        pair.In.Value = C.From;
        pair.Down.Value = 270f;
        _pairs.Add(pair);

        var button = root.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(() => { if (Ready) StartCoroutine(Take(pair)); });
        root.gameObject.AddComponent<CardFocus>().Chosen = () => { if (!_taken) Activate(pair); };
    }

    // One window is active, as on every desktop. The others keep their text and only lose the colour of their frame.
    private void Activate(Pair pair)
    {
        if (_active == pair) return;
        _active = pair;
        foreach (var each in _pairs)
        {
            bool on = each == pair;
            each.PowerFrame.sprite = UiKit.Sliced(on ? "mini frame" : "mini_frame_off", UiKit.FrameBorder, .5f);
            each.CurseFrame.sprite = UiKit.Sliced(on ? "ds_mini frame" : "ds_mini_frame_off", UiKit.FrameBorder, .5f);
        }
        pair.Root.SetAsLastSibling();
        if (Time.unscaledTime <= _readyAt) return;
        Sfx.Play(Sound.Tick, .2f, 1.3f);
        StartCoroutine(Work(pair));
    }

    // The icon of the active window does its job once, in four poses.
    private IEnumerator Work(Pair pair)
    {
        if (Juice.Motion <= 0f) yield break;
        Vector2 home = new(0f, IconY);
        for (int i = 1; i <= 4 && pair.Icon && !_taken; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            bool rest = i == 4;
            Vector2 move = pair.Card switch
            {
                Permission.Drag or Permission.Track => new Vector2(18f * side, 0f),
                Permission.Fork or Permission.Shield => new Vector2(0f, 14f * side),
                Permission.Autosave or Permission.Clipboard or Permission.Copy => new Vector2(0f, i < 3 ? -12f : 5f),
                _ => Vector2.zero
            };
            pair.Icon.anchoredPosition = rest ? home : home + move;
            pair.Icon.localRotation = Quaternion.Euler(0f, 0f, rest || move != Vector2.zero ? 0f : 9f * side);
            yield return new WaitForSecondsRealtime(.09f);
        }
    }

    private void LateUpdate()
    {
        if (!_modal || !_modal.gameObject.activeSelf) return;
        for (int i = _ghosts.Count - 1; i >= 0; i--)
        {
            if (Time.unscaledTime < _ghosts[i].Until) continue;
            Destroy(_ghosts[i].Body.gameObject);
            _ghosts.RemoveAt(i);
        }
        if (_taken) return;
        Animate();
        for (int i = 0; i < _pairs.Count; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) && Ready) { Activate(_pairs[i]); StartCoroutine(Take(_pairs[i])); return; }
    }

    private void Animate()
    {
        float now = Time.unscaledTime, dt = Time.unscaledDeltaTime;
        bool still = Juice.Motion <= 0f;
        foreach (var pair in _pairs)
        {
            float t = now - pair.Born;
            bool on = t >= 0f;
            if (pair.Power.gameObject.activeSelf != on) { pair.Power.gameObject.SetActive(on); if (on) Sfx.Play(Sound.Pop, .25f, 1.2f + .08f * _pairs.IndexOf(pair)); }
            if (still) { pair.In = default; pair.Down = default; }
            float y = on ? pair.In.Step(0f, 3.2f, .8f, dt) : pair.In.Value;
            float lift = pair.Lift.Step(pair == _active && t > .4f ? C.Lift : 0f, 6f, .5f, dt), side = pair.Side.Step(0f, 5f, .6f, dt);
            pair.Power.anchoredPosition = new Vector2(side, PowerY + y + lift);
            if (on && !still && Mathf.Abs(y - pair.LastGhost) > C.GhostEvery && y > 20f)
            {
                pair.LastGhost = y;
                Copy(pair, pair.X + side, PowerY + y, C.GhostStay, false);
            }

            bool cursed = t >= C.CurseAt;
            if (pair.Curse.gameObject.activeSelf != cursed) pair.Curse.gameObject.SetActive(cursed);
            float down = cursed ? pair.Down.Step(0f, 4.5f, .8f, dt) : pair.Down.Value;
            // It comes out from behind the window and then sticks to the front of it.
            if (cursed && !pair.Stuck && down < 8f)
            {
                pair.Stuck = true;
                pair.Curse.SetSiblingIndex(pair.Power.GetSiblingIndex() + 1);
                Sfx.Play(Sound.Thud, .3f, 1.3f + .08f * _pairs.IndexOf(pair));
            }
            else if (!pair.Stuck && pair.Curse.GetSiblingIndex() > pair.Power.GetSiblingIndex()) pair.Curse.SetSiblingIndex(pair.Power.GetSiblingIndex());
            pair.Curse.anchoredPosition = new Vector2(side, CurseY + (pair.Stuck ? Mathf.Min(down, 0f) : down) + pair.CurseLift.Step(pair == _active && t > .4f ? C.Lift : 0f, 5f, .45f, dt));

            bool edge = pair == _active && pair.Stuck;
            pair.PowerRing.gameObject.SetActive(edge);
            pair.CurseRing.gameObject.SetActive(edge);
            if (edge)
            {
                pair.PowerRing.SetAsFirstSibling();
                pair.CurseRing.SetAsFirstSibling();
                pair.PowerRing.anchoredPosition = pair.Power.anchoredPosition;
                pair.CurseRing.anchoredPosition = pair.Curse.anchoredPosition;
            }

            if (!pair.Ticked && t >= (still ? C.CurseAt + .06f : C.TickAt) || pair.ForcedOff > 0f && now >= pair.ForcedOff)
            {
                pair.Ticked = pair.Check.enabled = true;
                pair.ForcedOff = 0f;
                pair.Box.Speed = -90f;
                Sfx.Play(Sound.Tick, .35f, 1.5f);
            }
            ((RectTransform)pair.Check.transform.parent).localScale = Vector3.one * (1f + pair.Box.Step(0f, 7f, .4f, dt) * .04f);
            Lead(pair, t, y, down);
        }
    }

    // Her pointer on the title bar, then on her own window, then on the box, then away.
    private void Lead(Pair pair, float t, float y, float down)
    {
        if (_pranked == pair) return;
        bool busy = Juice.Motion > 0f && t >= 0f && t < C.TickAt + .5f;
        if (pair.Hand.gameObject.activeSelf != busy) pair.Hand.gameObject.SetActive(busy);
        if (!busy) return;
        pair.Hand.SetAsLastSibling();
        Vector2 goal = t < C.CurseAt ? new Vector2(40f, PowerY + 176f + y) : t < C.TickAt - .06f ? new Vector2(60f, CurseY + 110f + down)
            : t < C.TickAt + .16f ? OnBox : new Vector2(80f, 900f);
        pair.Hand.GetComponent<Image>().sprite = VirusArt.Get(t < C.TickAt - .06f ? "hans_move" : "hans_arrow");
        float follow = t < C.CurseAt ? 1f : 1f - Mathf.Exp(-26f * Time.unscaledDeltaTime);
        pair.Hand.anchoredPosition = Vector2.Lerp(pair.Hand.anchoredPosition, goal, follow);
    }

    private float SheSize => _powerW < 480f ? 160f : 190f;
    private Vector2 OnBox => new(-_curseW * .5f + 78f, CurseY + CheckY - 26f);
    private Pair _pranked;

    // While the player reads: a window is tugged and freezes, or she almost lets go of a tick. Never the window being read.
    private IEnumerator Prank()
    {
        if (Juice.Motion <= 0f) yield break;
        // New cards bring a new one of these.
        var modal = _modal;
        yield return new WaitForSecondsRealtime(C.Read + C.Step * _pairs.Count + C.Prank);
        for (int turn = 0; modal && !_taken; turn++)
        {
            var pair = _pairs[turn % _pairs.Count];
            if (pair != _active)
            {
                _pranked = pair;
                bool box = turn % 2 == 1;
                var hand = pair.Hand;
                hand.gameObject.SetActive(true);
                hand.SetAsLastSibling();
                hand.GetComponent<Image>().sprite = VirusArt.Get(box ? "hans_arrow" : "hans_move");
                Vector2 goal = box ? OnBox : new Vector2(40f, PowerY + 176f), from = new(goal.x + 60f, 900f);
                for (float t = 0f; t < .26f && !_taken; t += Time.unscaledDeltaTime)
                {
                    float k = 1f - Mathf.Pow(1f - t / .26f, 3f);
                    hand.anchoredPosition = Vector2.LerpUnclamped(from, goal, k);
                    yield return null;
                }
                if (box)
                {
                    // Up, no. Up, no.
                    for (int i = 0; i < 4 && !_taken; i++)
                    {
                        hand.anchoredPosition = goal + (i % 2 == 0 ? new Vector2(10f, 8f) : Vector2.zero);
                        yield return new WaitForSecondsRealtime(.12f);
                    }
                }
                else if (!_taken)
                {
                    float way = turn % 4 < 2 ? 1f : -1f;
                    for (int i = 0; i < 3 && !_taken; i++)
                    {
                        Copy(pair, pair.X + pair.Side.Value, PowerY, .2f + i * .04f, false);
                        pair.Side.Value += 8f * way;
                        hand.anchoredPosition = goal + Vector2.right * pair.Side.Value;
                        yield return new WaitForSecondsRealtime(.05f);
                    }
                }
                for (float t = 0f; t < .2f && !_taken; t += Time.unscaledDeltaTime)
                {
                    hand.anchoredPosition = Vector2.LerpUnclamped(goal, from, t * t * 25f);
                    yield return null;
                }
                if (hand) hand.gameObject.SetActive(false);
                _pranked = null;
            }
            yield return new WaitForSecondsRealtime(C.Prank);
        }
        _pranked = null;
    }

    // What a frozen window leaves behind: its frame and paper, no text.
    private void Copy(Pair pair, float x, float y, float stay, bool icon)
    {
        if (_ghosts.Count >= 56) return;
        var body = (RectTransform)UiKit.Window(_ghostLayer, "Copy", x, y, _powerW, PowerH, pair == _active ? "mini frame" : "mini_frame_off", .5f, Color.white).transform.parent;
        if (icon) UiKit.Picture(body, "Icon", 0, IconY, 224, 224, VirusArt.Get("card_" + pair.Card));
        _ghosts.Add(new Ghost { Body = body, Until = Time.unscaledTime + stay });
    }

    // Hansette's half. It has no X: it can not be closed, only taken along. The HUD flies a copy of it to the bar.
    internal static RectTransform CurseWindow(Transform parent, TMP_FontAsset font, Permission p, float x, float y, float w = 524f)
    {
        bool narrow = w < 480f;
        var root = UiKit.Box(parent, "Curse", x, y, w, CurseH, Color.clear);
        var window = UiKit.Window(root, "Window", 0, 0, w, CurseH, "ds_mini frame", .5f, Color.clear).transform.parent;
        // The drawing has a green and white line along its inner edge. The paper lies over it.
        UiKit.Round(window, "Sheet", -2.5f, -19, w - 13, CurseH - 54, 18, UiKit.CurseBack);
        UiKit.Box(window, "Sheet top", -2.5f, 49, w - 13, 100, UiKit.CurseBack);
        UiKit.Fit(UiKit.Title(root, font, Localization.Get("card.curse"), 0, 116, w - 48, 44, 30, Color.white, TextAlignmentOptions.Left), 26);
        // The toolbar nobody asked for, ticked in advance.
        float left = -w * .5f;
        var box = UiKit.Box(root, "Box", left + 48, CheckY, 40, 40, Color.white);
        box.GetComponent<Image>().sprite = VirusArt.Get("checkbox");
        UiKit.Picture(box, "Check", 0, 0, 40, 40, VirusArt.Get("checkbox check"));
        UiKit.Fit(UiKit.Label(root, font, Localization.Get("card.too"), left + 78 + (w - 100) * .5f, CheckY, w - 100, 44, 28, Color.white, TextAlignmentOptions.Left), 24);
        float art = narrow ? 104f : 132f, text = w - art - 64f;
        UiKit.Picture(root, "Icon", left + 24 + art * .5f, -52, art, art, CurseArt(p));
        UiKit.Fit(UiKit.Title(root, font, Rule(p, true), left + 40 + art + text * .5f, -52, text, 150, narrow ? 28 : 32, Color.white, TextAlignmentOptions.Left), 24);
        return root;
    }

    // The sentence of a card with its numbers in it. full: the whole rule, for the pause window.
    internal static string Rule(Permission card, bool curse, bool full = false)
    {
        var t = VirusTuning.I;
        // Percentages and volleys that are written in RunPowers and not in the tuning file.
        const int copyShare = 50, shieldRing = 8, trashRing = 5, zipRing = 6, autosaveShots = 5;
        (float a, float b) = (card, curse) switch
        {
            (Permission.Copy, false) => (copyShare, 0f),
            (Permission.Quarantine, false) => (t.QuarantineBonus, 0f),
            (Permission.Shield, true) => (shieldRing, 0f),
            (Permission.Fork, false) => (t.ForkShare * 100f, 0f),
            (Permission.Drag, false) => (t.FlickMultiplier, 0f),
            (Permission.Drag, true) => ((t.DragBulletSpeed - 1f) * 100f, 0f),
            (Permission.Clipboard, false) => (t.ClipboardMax, 0f),
            (Permission.Defrag, false) => (t.OrbitDamage, 0f),
            (Permission.Autosave, false) => (t.AutosaveEvery, t.AutosaveMultiplier),
            (Permission.Autosave, true) => (t.AutosaveVolley, autosaveShots),
            (Permission.Track, false) => (t.TrackDamage, 0f),
            (Permission.Track, true) => (t.TrackMineEvery, 0f),
            (Permission.Recycle, false) => (t.Fight.RecycleHeal, t.Fight.RecyclePerRoom),
            (Permission.Recycle, true) => (t.RecycleLife, trashRing),
            (Permission.Zip, false) => (t.ZipDamage, 0f),
            (Permission.Zip, true) => (zipRing, 0f),
            _ => (0f, 0f)
        };
        string key = "card." + card + (curse ? ".access" : ".effect");
        if (full && Localization.Has(key + ".full")) key += ".full";
        // A number stays on one line with its word, and the last word never stands alone.
        string text = System.Text.RegularExpressions.Regex.Replace(string.Format(Localization.Get(key), UiKit.Number(a), UiKit.Number(b)), @"(\d) ", "$1\u00a0");
        int last = text.LastIndexOf(' ');
        return full || last < 1 || text.Length - text.LastIndexOf(' ', last - 1) > 16 ? text : text[..last] + "\u00a0" + text[(last + 1)..];
    }

    internal static Sprite CurseArt(Permission p)
    {
        var drawn = VirusArt.Get("curse_" + p.ToString().ToLowerInvariant());
        return drawn ? drawn : VirusArt.Get("card_" + p);
    }

    // ------------------------------------------------ the three ways out

    // The others shut, one after the other. The chosen one goes down to the bar, and just when it looks free its curse goes after it.
    private IEnumerator Take(Pair pair)
    {
        _taken = true;
        foreach (var each in _pairs)
        {
            each.PowerRing.gameObject.SetActive(false);
            each.CurseRing.gameObject.SetActive(false);
        }
        pair.Power.anchoredPosition += Vector2.down * 3f;
        pair.Curse.anchoredPosition += Vector2.down * 3f;
        Sfx.Play(Sound.Swoosh, .5f, .7f);
        yield return new WaitForSecondsRealtime(.06f);
        foreach (var other in _pairs)
        {
            if (other == pair) continue;
            if (other.Power) other.Power.gameObject.SetActive(false);
            other.Hand.gameObject.SetActive(false);
            Sfx.Play(Sound.Pop, .2f, .8f);
            yield return new WaitForSecondsRealtime(.035f);
            if (other.Root) other.Root.gameObject.SetActive(false);
        }
        // Nothing can be chosen while the game is paused.
        while (GameManager.Instance.CurrentState != GameState.Gameplay) yield return null;
        Vector2 power = RectTransformUtility.WorldToScreenPoint(null, pair.Power.position), curse = RectTransformUtility.WorldToScreenPoint(null, pair.Curse.position);
        RunProgress.Choose(pair.Card);
        RunHud.CardTaken(pair.Card, power, curse);
    }

    // Take nothing: her windows shut and the powers hop off like the end of Solitaire. A click ends it.
    private IEnumerator Refuse()
    {
        _taken = true;
        var speeds = new Vector2[_pairs.Count];
        for (int i = 0; i < _pairs.Count; i++)
        {
            var pair = _pairs[i];
            pair.Curse.gameObject.SetActive(false);
            pair.PowerRing.gameObject.SetActive(false);
            pair.CurseRing.gameObject.SetActive(false);
            pair.Hand.gameObject.SetActive(false);
            speeds[i] = new Vector2(C.Fly * (i % 2 == 0 ? -1f : 1f) * Random.Range(.8f, 1.25f), Random.Range(500f, 900f));
        }
        Sfx.Play(Sound.Swoosh, .4f, 1.2f);
        float ghost = 0f;
        for (float t = 0f; t < C.Leave && Juice.Motion > 0f; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            if (t > .1f && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Return))) break;
            float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
            bool print = (ghost -= dt) <= 0f;
            if (print) ghost = .04f;
            for (int i = 0; i < _pairs.Count; i++)
            {
                if (t < i * .06f) continue;
                var body = _pairs[i].Power;
                if (print) Copy(_pairs[i], _pairs[i].X + body.anchoredPosition.x, body.anchoredPosition.y, 9f, true);
                speeds[i].y -= C.Gravity * dt;
                body.anchoredPosition += speeds[i] * dt;
                float low = Floor + PowerH * .5f;
                if (body.anchoredPosition.y > low || speeds[i].y > 0f) continue;
                body.anchoredPosition = new Vector2(body.anchoredPosition.x, low);
                speeds[i].y *= -C.Bounce;
                Sfx.Play(Sound.Pop, .25f, 1f + i * .15f);
            }
            yield return null;
        }
        while (GameManager.Instance.CurrentState != GameState.Gameplay) yield return null;
        RunProgress.Choose(null);
    }

    // New cards: every window stops answering, goes white and is gone.
    private IEnumerator Again()
    {
        _taken = true;
        foreach (var pair in _pairs)
        {
            UiKit.Round(pair.Root, "White", 0, PowerY, _powerW, PowerH, 14, new Color32(255, 255, 255, 170));
            UiKit.Round(pair.Root, "White", 0, CurseY, _curseW, CurseH, 14, new Color32(255, 255, 255, 170));
            Sfx.Play(Sound.Tick, .3f, .7f);
            yield return new WaitForSecondsRealtime(.04f);
        }
        foreach (var pair in _pairs)
        {
            yield return new WaitForSecondsRealtime(.04f);
            pair.Root.gameObject.SetActive(false);
        }
        RunProgress.Reroll();
    }
}

// Tells the panel which window the pointer or the keyboard is on. Leaving a window does not make it less active.
public sealed class CardFocus : MonoBehaviour, IPointerEnterHandler, ISelectHandler
{
    internal System.Action Chosen;
    public void OnPointerEnter(PointerEventData e) => EventSystem.current.SetSelectedGameObject(gameObject);
    public void OnSelect(BaseEventData e) => Chosen?.Invoke();
}

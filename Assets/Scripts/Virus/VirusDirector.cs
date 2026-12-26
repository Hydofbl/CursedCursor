using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// What the virus itself does while its enemies fight: Hansette's hand selects, throws and crops.
// White is coming, red hurts, purple is only Hansette. No events in boss, start or card rooms.
public sealed partial class VirusDirector : MonoBehaviour
{
    private enum Event { None, Select, Solitaire, Swarm, Install, Blue, Crop }

    private static readonly Color32 Warn = new(246, 246, 246, 255), Red = new(238, 34, 43, 255), Purple = new(150, 62, 232, 255),
        Night = new(10, 0, 20, 255), Blue = new(27, 47, 140, 255), Snow = new(250, 248, 255, 255);
    private static readonly HashSet<Event> Seen = new();
    private static readonly List<Event> Bag = new();
    private static readonly List<BaseEnemyManager> Caught = new();
    private static VirusDirector _instance;

    private readonly List<GameObject> _live = new();
    private readonly List<(GameObject Root, float Until)> _leaving = new();
    private readonly int[] _hits = new int[7];
    private Room _room;
    private Event _plan, _last, _beforeLast, _lastLong;
    private int _longs, _beats, _wave, _health;
    private bool _busy, _longRunning, _wasLong;
    private float _quiet, _waveAge, _still, _calm, _shiver = 2f, _gap, _doorWait;
    private bool _knocked;
    private Vector2 _stillAt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() { Seen.Clear(); Bag.Clear(); ForgetSetup(); }

    private static void ForgetSetup()
    {
        _setup = -1f;
        _setupRooms = _admin = _setupLevel = _fights = 0;
        _first = true;
    }

    // Her setup goes on from room to room. The first one cannot be stopped, so everybody sees it finish once.
    private static float _setup = -1f;
    private static int _setupRooms, _admin, _setupLevel, _fights;
    private static bool _first = true;
    private int _freed;
    private bool _installing, _helped;

    private static VirusTuning.EventTuning T => VirusTuning.I.Events;
    private static int Level => VirusTuning.LevelIndex;
    private static float Tick => CursorManager.CombatActive ? Time.deltaTime : 0f;
    private static Vector2 Pointer => CursorManager.Instance.StrokeEnd;
    private static readonly string[] Names = System.Enum.GetNames(typeof(Event));
    private static readonly string[] Killers = { null, "by.select", "by.cards", "by.swarm", null, "by.blue", "by.crop" };
    // The one event on the screen right now. No window opens beside it, and the test bot reads it.
    public static string Showing => !_instance ? "" : _instance._busy ? Names[(int)_instance._last] :
        _instance._longRunning || _instance._bar != null && !_first ? Names[(int)_instance._lastLong] : "";
    private static bool Reduced => !GameFeel.IsScreenShakeOn;

    internal static void Attach()
    {
        if (Level == 0) ForgetSetup();
        _instance = new GameObject("Virus Director").AddComponent<VirusDirector>();
    }

    // Asked before the furniture is placed. True means the room needs a floor without checker tiles.
    internal static bool PlanRoom(Room room) => _instance && _instance.Plan(room);

    private bool Plan(Room room)
    {
        _plan = Event.None;
        bool allowed = room.Role == RoomRole.Passage || room.Role == RoomRole.Junction || room.Role == RoomRole.Key;
        if (allowed) _fights++;
        // The first setup: from the second fight on, until it is through.
        if (_first && allowed && _fights >= 2) _plan = _lastLong = Event.Install;
        else if (allowed && !_wasLong && _longs < T.LongRooms[Level] && Random.value < T.LongChance)
        {
            var options = new List<Event>(3);
            if (room.Waves.Length > 1 && !_first && _setupLevel != Level && _admin == 0) options.Add(Event.Install);
            if (Level >= 1) options.Add(Event.Blue);
            if (Level >= 2) options.Add(Event.Crop);
            if (options.Count > 1) options.Remove(_lastLong);
            if (options.Count > 0) _plan = _lastLong = options[Random.Range(0, options.Count)];
        }
        _wasLong = _plan != Event.None;
        if (_wasLong) _longs++;
        return room.Role != RoomRole.Risk && room.Role != RoomRole.Key;
    }

    private void Start()
    {
        BuildHand();
        _health = int.MaxValue;
    }

    private void OnDestroy() { if (_instance == this) _instance = null; }

    private void Update()
    {
        for (int i = _leaving.Count - 1; i >= 0; i--)
        {
            float left = (_leaving[i].Until - Time.time) / .3f;
            if (left > 0f) { _leaving[i].Root.transform.localScale = Vector3.one * (left * (2f - left)); continue; }
            Destroy(_leaving[i].Root);
            _leaving.RemoveAt(i);
        }
        if (!DungeonController.Instance || !CursorManager.Instance) return;
        var room = DungeonController.Instance.CurrentRoom;
        if (room != _room)
        {
            StopAll(false);
            _room = room;
            _beats = _wave = 0;
            _knocked = false;
            _doorWait = 0f;
            _quiet = T.Quiet[Level] * .5f;
            _freed = 0;
            _helped = false;
            NewRoom();
        }
        MoveHand();
        if (!room || !CursorManager.CombatActive) return;

        bool fighting = room.Status != RoomStatus.cleared && room.SpawnedEnemyCount > 0;
        Meddle(fighting);
        if (!fighting)
        {
            if (room.Status == RoomStatus.cleared && _sign) { Leave(_sign); _sign = null; }
            if (room.Status == RoomStatus.cleared && (_busy || _longRunning || _installing)) StopAll(true);
            _calm = VirusTuning.I.ClearSilence;
            if (room.Status == RoomStatus.cleared) PointOut(room);
            return;
        }
        // Silence belongs to the cleared room, not to the start of the next fight.
        _calm = 0f;
        if (room.Wave != _wave) { _wave = room.Wave; _waveAge = 0f; }
        _waveAge += Time.deltaTime;
        // The crash screen is the floor: never together with burning tiles. Such a room gets the closing picture, or nothing.
        if (_plan == Event.Blue && (room.transform.Find("Rot") || room.transform.Find("Pulse"))) _plan = _lastLong = Level >= 2 ? Event.Crop : Event.None;
        int health = CursorManager.Instance.CursorHealth;
        if (health < _health && _health != int.MaxValue)
        {
            _quiet = Mathf.Max(_quiet, 2f);
            _laugh = LaughTime;
        }
        _health = health;

        if (!GameFeel.BossAlone) Presence();
        if (room.Role is RoomRole.Guardian or RoomRole.Start or RoomRole.Card) return;
        if (_admin > 0 && !_sign && !_installing && _bar == null && !InstallShow.Running) Sign();
        if (_admin > 0 && !_helped && _waveAge > 1.2f) Help();
        if (_plan == Event.Install && _first && _waveAge > .8f)
        {
            _plan = Event.None;
            StartCoroutine(Install(true));
        }
        if (_plan != Event.None && !_longRunning && !_busy && _waveAge > 1f && (_plan != Event.Install || _wave >= 2))
        {
            _longRunning = true;
            StartCoroutine(Long(_plan));
            _plan = Event.None;
            _quiet = T.Quiet[Level];
        }
        if (_busy || _beats >= T.BeatsPerRoom[Level] || _waveAge < 2.5f || _longRunning || _bar != null && !_first) return;
        bool weak = IngameUIManager.Instance && health <= 25;
        _quiet -= Time.deltaTime * (weak ? .5f : 1f);
        if (_quiet > 0f || Bullets.I.Count > 70) return;
        StartBeat();
    }

    private void StartBeat()
    {
        if (Bag.Count == 0)
        {
            Bag.Add(Event.Select);
            Bag.Add(Event.Solitaire);
            if (Level >= 1) Bag.Add(Event.Swarm);
        }
        int pick = -1;
        for (int i = 0, from = Random.Range(0, Bag.Count); i < Bag.Count && pick < 0; i++)
        {
            var option = Bag[(from + i) % Bag.Count];
            if (option != _last && !(option == Event.Swarm && Bullets.I.Count > 60)) pick = (from + i) % Bag.Count;
        }
        if (pick < 0) { Bag.Clear(); _quiet = 1f; return; }
        _last = Bag[pick];
        Bag.RemoveAt(pick);
        _beats++;
        _busy = true;
        StartCoroutine(Beat(_last));
    }

    private IEnumerator Long(Event kind)
    {
        yield return kind == Event.Install ? Install(false) : kind == Event.Blue ? BlueRoom() : Crop();
        _longRunning = false;
        _quiet = T.Quiet[Level];
    }

    private IEnumerator Beat(Event kind)
    {
        float slow = Introduce(kind);
        yield return kind == Event.Select ? Select(slow) : kind == Event.Swarm ? Swarm(slow) : Solitaire(slow);
        Seen.Add(kind);
        _busy = false;
        _quiet = T.Quiet[Level] * Random.Range(.85f, 1.2f);
    }

    // The first showing of an event is slower and hurts half as much.
    private float Introduce(Event kind)
    {
        RunHud.Say(kind == Event.Select ? _hits[(int)kind] > 1 ? "selectHint" : "select" : kind == Event.Swarm ? "swarm" :
            kind == Event.Solitaire ? "solitaire" : kind == Event.Crop ? "crop" : "stuck");
        return Seen.Contains(kind) ? 1f : 1.5f;
    }

    private void Hurt(Event kind, Transform source = null)
    {
        _hits[(int)kind]++;
        int damage = VirusTuning.I.LevelDamage[Level];
        CursorManager.Instance.TakeDamage(Seen.Contains(kind) ? damage : damage / 2, Killers[(int)kind], source);
    }

    // won: the last enemy fell. A setup that was still running stops where it is.
    private void StopAll(bool won)
    {
        StopAllCoroutines();
        EndAct();
        _installing = false;
        var bar = won ? _bar : null;
        for (int i = _live.Count - 1; i >= 0; i--) if (bar == null || _live[i] != bar.Root) Leave(_live[i]);
        if (_room) _room.Kept = Room.FullArena;
        _busy = _longRunning = false;
        _bar = null;
        Free();
        if (bar != null) StartCoroutine(_first && bar.Read < 0f ? Pause(bar) : Half(bar));
    }

    // ---------------------------------------------------------------- drawing helpers

    private GameObject Root(string name)
    {
        var root = new GameObject(name);
        root.transform.SetParent(transform, false);
        root.transform.position = _room.transform.position;
        _live.Add(root);
        return root;
    }

    private void Leave(GameObject root)
    {
        if (!root || !_live.Remove(root)) return;
        // These no longer hurt, so nothing on them stays red.
        foreach (var view in root.GetComponentsInChildren<SpriteRenderer>()) 
        {
            if (view.name == "Edge") view.color = Snow;
            else if (view.name == "Lane") view.enabled = false;
        }
        if (root.name == "Blue") foreach (var text in root.GetComponentsInChildren<TextMeshPro>()) text.color = new Color32(206, 216, 255, 255);
        _leaving.Add((root, Time.time + .3f));
    }

    internal static SpriteRenderer Quad(Transform parent, Color color, string layer, int order, Vector2 at, Vector2 size, string sprite = "solid")
    {
        var view = Grain.On(new GameObject(sprite).AddComponent<SpriteRenderer>());
        view.transform.SetParent(parent, false);
        view.sprite = VirusArt.Get(sprite);
        view.color = color;
        view.sortingLayerName = layer;
        view.sortingOrder = order;
        view.drawMode = sprite == "solid" ? SpriteDrawMode.Sliced : SpriteDrawMode.Tiled;
        Place(view, at, size);
        return view;
    }

    // The paper of a window in the arena: ends under its frame, with the corners of the frame. scale: the one of the frame.
    internal static SpriteRenderer Paper(Transform parent, Color color, string layer, int order, Vector2 size, float scale)
    {
        float side = .14f * scale, top = 1.18f * scale;
        // The black line everything in this game is drawn with.
        var ink = Quad(parent, UiKit.Ink, layer, order - 1, Vector2.zero, size + Vector2.one * .055f);
        ink.sprite = UiKit.Corner(.5f * scale);
        ink.size = size + Vector2.one * .055f;
        var view = Quad(parent, color, layer, order, new Vector2(0f, (side - top) * .5f), new Vector2(size.x - side * 2f, size.y - side - top), "solid");
        view.sprite = UiKit.Corner(.24f * scale);
        view.size = new Vector2(size.x - side * 2f, size.y - side - top);
        return view;
    }

    // A part of a window in the arena. border: pixels of the drawing. scale: drawn size of those pixels.
    internal static SpriteRenderer Plate(Transform parent, string sprite, Vector4 border, float scale, string layer, int order, Vector2 at, Vector2 size)
    {
        var view = Quad(parent, Color.white, layer, order, at, size, "solid");
        view.sprite = UiKit.Sliced(sprite, border, scale);
        view.drawMode = SpriteDrawMode.Sliced;
        view.size = size;
        return view;
    }

    internal static void Outline(Transform parent, Rect area, float width, Color color)
    {
        var edges = new SpriteRenderer[4];
        for (int i = 0; i < 4; i++) edges[i] = Quad(parent, color, "Foreground", 3, Vector2.zero, Vector2.zero);
        Frame(edges, area.center, area.size, width, color);
    }

    private static void Place(SpriteRenderer view, Vector2 at, Vector2 size)
    {
        view.transform.localPosition = at;
        view.size = size;
    }

    internal static TextMeshPro Text(Transform parent, string text, Color color, string layer, int order, Vector2 at, Vector2 size, float points, TextAlignmentOptions align, bool bold = true)
    {
        var label = new GameObject("Text").AddComponent<TextMeshPro>();
        label.transform.SetParent(parent, false);
        label.transform.localPosition = at;
        label.rectTransform.sizeDelta = size;
        // The real bold cut, so nothing is made bold a second time.
        label.font = bold ? UiKit.Head(IngameUIManager.Instance.HudFont) : IngameUIManager.Instance.HudFont;
        label.fontSize = points;
        label.alignment = align;
        label.color = color;
        label.text = text;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.sortingLayerID = SortingLayer.NameToID(layer);
        label.sortingOrder = order;
        return label;
    }

    // Large warnings pulse twice a second, never faster.
    internal static bool Pulse(float time) => Mathf.Repeat(time * 2f, 1f) < .6f;

    private static float Back(float t)
    {
        t = Mathf.Clamp01(t) - 1f;
        return 1f + t * t * (2.7f * t + 1.7f);
    }

    private Vector2 Local(Vector2 world) => world - (Vector2)_room.transform.position;

    private static bool Crosses(Rect area, Vector2 a, Vector2 b)
    {
        for (int i = 0; i <= 6; i++) if (area.Contains(Vector2.Lerp(a, b, i / 6f))) return true;
        return false;
    }

    private static bool Cutting => CursorManager.Instance.StrokeSpeed > 5f &&
        CursorManager.Instance.StrokeStart != CursorManager.Instance.StrokeEnd;

    // ---------------------------------------------------------------- short events

    // She drags a selection box over the player and deletes whatever is inside, her own side too.
    private IEnumerator Select(float slow)
    {
        // She has one pointer, and the blow of the first box is seen before the second one starts.
        if (Level >= 2) yield return SelectBox(slow, 0f);
        yield return SelectBox(slow, Level >= 2 ? T.SelectBetween : 0f);
    }

    // Small first, as if she was not sure, then much larger than anybody expects. What is left is a hole.
    private IEnumerator SelectBox(float slow, float delay)
    {
        yield return Wait(delay);
        Vector2 size = Vector2.Lerp(T.SelectSmall, T.SelectLarge, Level / 3f) * (Level >= 2 ? T.SelectTwo : T.SelectScale);
        Vector2 centre = Local(Pointer);
        centre = new Vector2(Mathf.Clamp(centre.x, -7f + size.x * .5f, 7f - size.x * .5f), Mathf.Clamp(centre.y, -3.7f + size.y * .5f, 3.7f - size.y * .5f));
        Vector2 corner = centre + new Vector2(-size.x, size.y) * .5f;
        var root = Root("Selection");
        Vector2 world = root.transform.position;
        yield return Reach(world + corner, Look.Cross, "tip.select", "cursor.cur");
        _drag = true;
        var fill = Quad(root.transform, Warn, "Background", 6, corner, Vector2.zero);
        var edges = new SpriteRenderer[4];
        for (int i = 0; i < 4; i++) edges[i] = Quad(root.transform, Night, "Foreground", 3, corner, Vector2.zero);
        LevelAudio.Instance.PlayProjectileThrow();
        float grow = 1.05f * slow;
        for (float t = 0f; t < grow; t += Tick)
        {
            // 45 percent, back to 30, and then all of it.
            float k = t / grow, open = k < .35f ? .45f * Mathf.SmoothStep(0f, 1f, k / .35f) : k < .55f ? Mathf.Lerp(.45f, .3f, Mathf.SmoothStep(0f, 1f, (k - .35f) / .2f)) :
                .3f + .7f * Back((k - .55f) / .45f);
            Vector2 now = size * open, middle = corner + new Vector2(now.x, -now.y) * .5f;
            Place(fill, middle, now);
            Color32 tone = Warn;
            tone.a = (byte)(Pulse(t) ? 105 : 60);
            fill.color = tone;
            Frame(edges, middle, now, .09f, Night);
            _handGoal = world + corner + new Vector2(now.x, -now.y);
            yield return null;
        }
        // Everything inside is marked. This is the moment to leave.
        var area = new Rect(centre - size * .5f, size);
        Caught.Clear();
        BaseEnemyManager.Around(_room, world + centre, size.magnitude, null, e => { if (area.Contains(Local(e.transform.position))) Caught.Add(e); });
        foreach (var enemy in Caught)
        {
            float r = enemy.HitRadius * 2.3f;
            Outline(root.transform, new Rect(Local(enemy.transform.position) - Vector2.one * r * .5f, Vector2.one * r), .07f, Night);
        }
        Caught.Clear();
        Sfx.Play(Sound.Tick, .4f, .8f);
        var dashes = Dashes(root.transform, size);
        Place(fill, centre, size);
        for (float t = 0f; t < T.SelectLock * slow; t += Tick)
        {
            Color32 tone = Warn;
            tone.a = (byte)(Pulse(t) ? 150 : 95);
            fill.color = tone;
            Frame(edges, centre, size, .14f, Night);
            March(dashes, centre, size, t * 2.4f, Snow);
            yield return null;
        }
        Click();
        Hold(Look.No, "tip.delete", "cursor.cur");
        Frame(edges, centre, size, .2f, Red);
        March(dashes, centre, size, 0f, Color.clear);
        fill.color = new Color32(238, 34, 43, 190);
        LevelAudio.Instance.PlayEnemyDash();
        Glitch.Kick(.5f, .2f);
        BaseEnemyManager.Around(_room, world + centre, size.magnitude, null, e => { if (area.Contains(Local(e.transform.position))) Caught.Add(e); });
        int share = Mathf.RoundToInt(VirusTuning.I.LevelHealth[Level] * T.SelectEnemyShare);
        foreach (var enemy in Caught) enemy.TakePower(share, Vector2.down);
        Caught.Clear();
        bool hit = false;
        for (float t = 0f; t < .15f; t += Tick)
        {
            if (!hit && Crosses(area, Local(CursorManager.Instance.StrokeStart), Local(Pointer))) { hit = true; Hurt(Event.Select, _hand); }
            yield return null;
        }
        _room.Decay.Break(world + centre, size.y * .6f);
        for (int i = 0; i < 9; i++)
        {
            Vector2 at = world + centre + new Vector2((i % 3 - 1f) * size.x, (i / 3 - 1f) * size.y) * .36f;
            Fx.Shards(at, i % 2 == 0 ? Purple : Fx.Paper, 4, Vector2.zero, 5f);
        }
        Free();
        if (Reduced) { Leave(root); yield break; }
        // Nothing is there any more but the marked edge. It does no harm.
        foreach (Transform part in root.transform) if (part.name != "Dash" && part.gameObject != fill.gameObject) part.gameObject.SetActive(false);
        fill.color = new Color32(10, 0, 20, 210);
        StartCoroutine(Hole(root, fill, dashes, centre, size));
    }

    private IEnumerator Hole(GameObject root, SpriteRenderer fill, SpriteRenderer[] dashes, Vector2 centre, Vector2 size)
    {
        var pop = new Spring { Value = 1.06f };
        for (float t = 0f; t < T.SelectHole && root; t += Tick)
        {
            // The floor is really gone. It opens with a jerk and is sucked shut at the end.
            float shut = Mathf.Clamp01((t - T.SelectHole + .3f) / .3f), open = pop.Step(1f, 5f, .45f, Time.deltaTime) * (1f - shut * shut);
            fill.size = size * open;
            March(dashes, centre, size * Mathf.Max(.05f, open), t * .9f, Purple);
            yield return null;
        }
        Leave(root);
    }

    private static SpriteRenderer[] Dashes(Transform parent, Vector2 size)
    {
        var dashes = new SpriteRenderer[Mathf.RoundToInt((size.x + size.y) * 2f / .6f)];
        for (int i = 0; i < dashes.Length; i++)
        {
            dashes[i] = Quad(parent, Color.clear, "Foreground", 4, Vector2.zero, new Vector2(.34f, .08f));
            dashes[i].name = "Dash";
        }
        return dashes;
    }

    // The marked edge of an old paint program: its dashes walk around, in small steps.
    private static void March(SpriteRenderer[] dashes, Vector2 middle, Vector2 size, float offset, Color color)
    {
        float whole = (size.x + size.y) * 2f, step = whole / dashes.Length;
        offset = Reduced ? 0f : Mathf.Floor(offset / .15f) * .15f;
        for (int i = 0; i < dashes.Length; i++)
        {
            float at = Mathf.Repeat(i * step + offset, whole);
            bool wide = at < size.x || at >= size.x + size.y && at < size.x * 2f + size.y;
            Vector2 place = at < size.x ? new Vector2(at - size.x * .5f, size.y * .5f) : at < size.x + size.y ? new Vector2(size.x * .5f, size.y * .5f - (at - size.x)) :
                at < size.x * 2f + size.y ? new Vector2(size.x * .5f - (at - size.x - size.y), -size.y * .5f) : new Vector2(-size.x * .5f, at - size.x * 2f - size.y - size.y * .5f);
            Place(dashes[i], middle + place, wide ? new Vector2(.34f, .08f) : new Vector2(.08f, .34f));
            dashes[i].color = color;
        }
    }

    private static void Frame(SpriteRenderer[] edges, Vector2 middle, Vector2 size, float width, Color color)
    {
        Place(edges[0], middle + Vector2.up * size.y * .5f, new Vector2(size.x + width, width));
        Place(edges[1], middle + Vector2.down * size.y * .5f, new Vector2(size.x + width, width));
        Place(edges[2], middle + Vector2.left * size.x * .5f, new Vector2(width, size.y + width));
        Place(edges[3], middle + Vector2.right * size.x * .5f, new Vector2(width, size.y + width));
        foreach (var edge in edges) edge.color = color;
    }

    // Copies of a pointer turn towards the real one and fly through the place where it stood.
    private IEnumerator Swarm(float slow)
    {
        yield return Reach(ByHedge(), Look.Move, "tip.move", "cursor.cur");
        if (Level == 3) StartCoroutine(SwarmRing(slow, .9f, 22.5f));
        yield return SwarmRing(slow, 0f, 0f);
        Free();
        if (Level == 3) yield return Wait(.9f);
    }

    private IEnumerator SwarmRing(float slow, float delay, float turn)
    {
        yield return Wait(delay);
        int count = T.SwarmCount;
        var root = Root("Swarm");
        Vector2 centre = Local(Pointer);
        var views = new Transform[count];
        var looks = new SpriteRenderer[count];
        var from = new Vector2[count];
        bool own = VirusArt.Get("ghost_cursor");
        var picture = VirusArt.Get("ghost_cursor") ?? VirusArt.I.Pointer;
        float scale = .75f / Mathf.Max(picture.bounds.size.x, picture.bounds.size.y);
        for (int i = 0; i < count; i++)
        {
            float angle = (i * 360f / count + turn) * Mathf.Deg2Rad;
            from[i] = centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * T.SwarmRadius;
            if (Mathf.Abs(from[i].x) > 7.3f || Mathf.Abs(from[i].y) > 4f) continue;
            looks[i] = Quad(root.transform, Color.white, "Foreground", 8, from[i], Vector2.one);
            looks[i].drawMode = SpriteDrawMode.Simple;
            looks[i].sprite = picture;
            views[i] = looks[i].transform;
            Fx.Line((Vector2)root.transform.position + from[i], (Vector2)root.transform.position + centre, .05f, .8f * slow);
        }
        float wait = .8f * slow;
        for (float t = 0f; t < wait; t += Tick)
        {
            for (int i = 0; i < count; i++)
            {
                if (!views[i]) continue;
                Vector2 inward = (centre - from[i]).normalized;
                float aim = Mathf.Atan2(inward.y, inward.x) * Mathf.Rad2Deg - (own ? 0f : 90f), late = i * .02f;
                views[i].localRotation = Quaternion.Euler(0, 0, aim + 300f * (1f - Back((t - late) / .35f)));
                views[i].localScale = Vector3.one * (scale * Mathf.Max(0f, Back((t - late) / .22f)));
                // Pulls back before it goes.
                views[i].localPosition = from[i] - inward * (.35f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(wait - .25f, wait, t)));
                looks[i].color = t > wait - .3f ? (Color)Warn : Color.white;
            }
            yield return null;
        }
        LevelAudio.Instance.PlayEnemyDash();
        bool hit = false;
        float length = 6f / T.SwarmSpeed, last = length + count * .06f;
        for (float t = 0f; t < last; t += Tick)
        {
            for (int i = 0; i < count; i++)
            {
                float age = t - i * .06f;
                if (!views[i] || age < 0f) continue;
                if (age > length)
                {
                    Fx.Shards(views[i].position, Purple, 3, Vector2.zero, 3f);
                    Destroy(views[i].gameObject);
                    views[i] = null;
                    continue;
                }
                Vector2 inward = (centre - from[i]).normalized, at = from[i] + inward * (age * T.SwarmSpeed - .35f);
                views[i].localPosition = at;
                views[i].localScale = new Vector3(scale * (own ? 1.2f : .85f), scale * (own ? .85f : 1.2f), 1f);
                looks[i].color = Red;
                if (!hit && Bullets.Distance((Vector2)views[i].position, CursorManager.Instance.StrokeStart, Pointer) < .29f) { hit = true; Hurt(Event.Swarm, views[i]); }
            }
            yield return null;
        }
        Leave(root);
    }

    // The victory trail of the old card game, now with an edge. Cutting the live card ends it.
    private IEnumerator Solitaire(float slow)
    {
        var root = Root("Solitaire");
        var path = new List<Vector2>(220);
        float side = Random.value < .5f ? -1f : 1f;
        Vector2 at = new(-7.4f * side, Random.Range(1.6f, 2.8f)), speed = new(T.CardSpeed * side, 1.5f);
        const float dt = .02f;
        while (Mathf.Abs(at.x) < 7.6f)
        {
            path.Add(at);
            speed.y -= 15f * dt;
            at += speed * dt;
            if (at.y > -2.9f) continue;
            at.y = -2.9f;
            speed.y = Mathf.Abs(speed.y) * .84f;
        }
        int step = Mathf.RoundToInt(T.CardCopyEvery / dt);
        yield return Reach((Vector2)root.transform.position + new Vector2(Mathf.Clamp(path[0].x, -6.9f, 6.9f), path[0].y), Look.Move, "tip.move", "cards.dll");
        var dots = new List<SpriteRenderer>(path.Count / step + 1);
        for (int i = 0; i < path.Count; i += step) dots.Add(Quad(root.transform, Warn, "Background", 6, path[i], Vector2.one * .2f));
        float wait = .9f * slow;
        for (float t = 0f; t < wait; t += Tick)
        {
            for (int i = 0; i < dots.Count; i++)
                dots[i].transform.localScale = Vector3.one * Mathf.Max(0f, Back((t - i * .4f / dots.Count) / .2f) * (Pulse(t - i * .03f) ? 1.25f : .85f));
            yield return null;
        }
        Click();
        Free();
        var card = Card(root.transform, false);
        var copies = new List<(Transform View, Vector2 At, float Born)>(dots.Count);
        LevelAudio.Instance.PlayProjectileThrow();
        int laid = 0;
        float duration = path.Count * dt, nextHurt = 0f;
        for (float t = 0f; t < duration + T.CardCopyLife + .3f; t += Tick)
        {
            int index = Mathf.FloorToInt(t / dt);
            if (card)
            {
                if (index >= path.Count) { Destroy(card.gameObject); card = null; }
                else
                {
                    card.localPosition = path[index];
                    bool low = path[index].y < -2.6f;
                    card.localScale = low ? new Vector3(1.12f, .86f, 1f) : Vector3.one;
                    card.localRotation = Quaternion.Euler(0, 0, -side * (index % 24 < 12 ? 5f : -5f));
                    if (Cutting && Bullets.Distance((Vector2)card.position, CursorManager.Instance.StrokeStart, Pointer) < .55f)
                    {
                        GameFeel.Instance.PlayBlocked(card.position, CursorManager.Instance.MoveDirection);
                        RoomLayout.Pay(T.CardCoins, card.position, 3);
                        foreach (var copy in copies) if (copy.View) Fx.Shards(copy.View.position, Purple, 4, Vector2.zero, 4f);
                        break;
                    }
                }
                while (laid * step < index && laid * step < path.Count)
                {
                    var view = Card(root.transform, true);
                    view.localPosition = path[laid * step];
                    copies.Add((view, path[laid * step], t));
                    if (laid < dots.Count) dots[laid].enabled = false;
                    laid++;
                }
            }
            for (int i = 0; i < copies.Count; i++)
            {
                var copy = copies[i];
                if (!copy.View) continue;
                float age = t - copy.Born, left = T.CardCopyLife + .3f - age;
                if (left <= 0f) { Destroy(copy.View.gameObject); continue; }
                copy.View.localScale = Vector3.one * (left < .3f ? left / .3f : 1f + .2f * Mathf.Max(0f, 1f - age / .12f));
                if (age < .12f || left < .3f || t < nextHurt) continue;
                // Furniture hides a copy, so that one does nothing.
                if (_room.Layout && _room.Layout.Solid((Vector2)root.transform.position + copy.At, 0f)) continue;
                if (Bullets.Distance((Vector2)root.transform.position + copy.At, CursorManager.Instance.StrokeStart, Pointer) >= .45f) continue;
                nextHurt = t + 1f;
                Hurt(Event.Solitaire, copy.View);
            }
            yield return null;
        }
        Leave(root);
    }

    private static int _cardOrder;

    private static Transform Card(Transform parent, bool hot)
    {
        var card = new GameObject("Card").transform;
        card.SetParent(parent, false);
        // Later copies cover earlier ones, as in the game this comes from. The live card is on top.
        // Copies lie on the floor under the enemies: one order for all, depth decides.
        int order = hot ? -12 : 7;
        string layer = hot ? "MidgroundUp" : "Foreground";
        // White outside the red: red alone gets lost on the dark floor.
        if (hot) Quad(card, Snow, layer, order, Vector2.zero, new Vector2(.94f, 1.20f)).transform.localPosition += Vector3.forward * .01f;
        Quad(card, hot ? Red : Night, layer, order, Vector2.zero, new Vector2(.86f, 1.12f)).name = "Edge";
        Quad(card, hot ? new Color32(255, 214, 214, 255) : Snow, layer, order, Vector2.zero, new Vector2(.72f, .98f)).sortingOrder = order;
        var face = Quad(card, Color.white, layer, order, Vector2.zero, Vector2.one);
        face.drawMode = SpriteDrawMode.Simple;
        face.sprite = VirusArt.Get(Level >= 2 ? "hansette_face_ds" : "hansette_face");
        if (face.sprite) face.transform.localScale = Vector3.one * (.62f / face.sprite.bounds.size.x);
        // Same order inside one card: depth decides.
        if (hot)
        {
            float lift = .04f * (_cardOrder++ % 80);
            foreach (Transform part in card) part.localPosition += Vector3.back * lift;
        }
        card.GetChild(hot ? 2 : 1).localPosition += Vector3.back * .01f;
        face.transform.localPosition += Vector3.back * .02f;
        return card;
    }

    // ---------------------------------------------------------------- events that last a room

    private sealed class Bar
    {
        public GameObject Root;
        public TextMeshPro Percent, Left, Right;
        public SpriteRenderer[] Cells;
        // Seconds the result has been read. Below zero while the setup still runs.
        public float Read = -1f;
    }

    private Bar _bar;
    private static readonly Color32 Running = new(122, 44, 196, 255), Stopped = new(92, 88, 110, 255), Bright = new(178, 98, 250, 255);

    // She installs herself, and everybody she loses makes room for her. forced: the first one, which no cut can stop.
    private IEnumerator Install(bool forced)
    {
        _installing = true;
        _freed = 0;
        Introduce(Event.Install);
        const float height = 3.15f;
        Vector2 place = (Vector2)_room.transform.position + Vector2.up * height;
        yield return Reach(place + new Vector2(-2.3f, -.05f), Look.Arrow, "tip.install", "hansette.exe");
        Hold(Look.Wait, "tip.install", "hansette.exe");
        var root = Root("Install");
        root.transform.position = place;
        // One window, in front of the hedges and their flowers.
        var group = root.AddComponent<UnityEngine.Rendering.SortingGroup>();
        group.sortingLayerName = "Foreground";
        group.sortingOrder = 7;
        Quad(root.transform, new Color32(42, 15, 69, 255), "Foreground", 2, new Vector2(0f, .16f), new Vector2(5.45f, 1.25f));
        Vector2 size = new(5.26f, .7f);
        // A real setup window. Whoever installs here is Hansette, so it is purple in every level.
        var window = Plate(root.transform, "ds_mini frame", UiKit.FrameBorder, .46f, "Foreground", 3, new Vector2(0f, .16f), new Vector2(5.59f, 1.39f));
        window.name = "Window";
        Quad(root.transform, Night, "Foreground", 4, Vector2.zero, size + Vector2.one * .075f);
        Quad(root.transform, new Color32(42, 20, 64, 255), "Foreground", 4, Vector2.zero, size).sortingOrder = 5;
        const int blocks = 20;
        var cells = new SpriteRenderer[blocks];
        for (int i = 0; i < blocks; i++)
            cells[i] = Quad(root.transform, Running, "Foreground", 6, new Vector2((i + .5f - blocks * .5f) * .259f, 0f), new Vector2(.204f, .556f));
        // Left what a cut brings, right what happens without one.
        int coins = CursorManager.Instance.ApplyCoinGain(T.InstallCoins);
        var bar = _bar = new Bar
        {
            Root = root,
            Cells = cells,
            Percent = Text(root.transform, "", Snow, "Foreground", 8, Vector2.zero, new Vector2(5f, .4f), 2.6f, TextAlignmentOptions.Center),
            Left = Text(root.transform, forced ? Localization.Get("event.install.locked") : Localization.Format("event.install.cut", coins), Snow, "Foreground", 8, new Vector2(-1.75f, .645f), new Vector2(1.8f, .3f), 2.4f, TextAlignmentOptions.Left),
            Right = Text(root.transform, Localization.Get("event.install.full"), Snow, "Foreground", 8, new Vector2(1f, .645f), new Vector2(3.3f, .3f), 2.4f, TextAlignmentOptions.Right)
        };
        if (!forced) _setupLevel = Level;
        else _setupRooms++;
        // It never goes back below where it stood when this room began.
        float least = forced ? Mathf.Max(T.FirstLeast[Mathf.Min(_setupRooms, T.FirstLeast.Length) - 1], _setup) : 0f;
        float value = forced ? least : T.InstallStart, shownValue = value, cut = 0f, shake = 0f, age = 0f;
        int shown = -1;
        bool watching = true;
        while (value < 100f)
        {
            float dt = Tick;
            age += dt;
            if (watching && age > 1.4f) { watching = false; Free(); }
            value += T.InstallSpeed * dt;
            if (_freed > 0)
            {
                value += T.InstallPerEnemy * _freed;
                _freed = 0;
                shake = Mathf.Max(shake, .12f);
            }
            cut -= dt;
            shake = Mathf.Max(0f, shake - dt);
            var area = new Rect(Vector2.up * height - size * .5f, size);
            if (cut <= 0f && Cutting && Crosses(area, Local(CursorManager.Instance.StrokeStart), Local(Pointer)))
            {
                cut = .4f;
                shake = .22f;
                value = Mathf.Max(least, value - T.InstallCut);
                GameFeel.Instance.PlayBlocked(Pointer, CursorManager.Instance.MoveDirection);
                Fx.Shards(Pointer, Purple, 5, CursorManager.Instance.MoveDirection, 4f);
                if (value <= 0f)
                {
                    if (watching) Free();
                    RoomLayout.Pay(T.InstallCoins, root.transform.position, 3, null, true);
                    Fx.Shards(root.transform.position, Purple, 14, Vector2.zero, 7f);
                    Result(bar, Localization.Format("event.install.won", coins), Color.clear);
                    RunHud.Say("install.won");
                    _installing = false;
                    yield return Read(bar);
                    yield break;
                }
            }
            if (forced) _setup = value;
            float pop = Back(age / .35f), wobble = Mathf.Sin(shake * 70f) * shake * Juice.Motion;
            root.transform.localScale = new Vector3(pop * (1f + wobble * .3f), pop * (1f - wobble * .6f), 1f);
            root.transform.localRotation = Quaternion.Euler(0, 0, wobble * 22f);
            // The blocks run after the number, so every enemy that falls is seen going into the bar.
            shownValue = Mathf.Lerp(shownValue, value, 1f - Mathf.Exp(-9f * dt));
            bool last = value > 80f;
            for (int i = 0; i < blocks; i++)
            {
                cells[i].enabled = shownValue > i * 100f / blocks;
                cells[i].color = last ? Pulse(age) ? Bright : Running : Running;
                // A small wave runs through the blocks, the way the old bars did.
                float wave = Mathf.Max(0f, Mathf.Sin(age * 5f - i * .45f));
                cells[i].transform.localScale = new Vector3(1f, .84f + .16f * wave, 1f);
            }
            int percent = Mathf.Min(99, Mathf.FloorToInt(value));
            if (percent != shown)
            {
                bar.Percent.text = Localization.Format("event.install", shown = percent);
                bar.Right.text = Localization.Get(last ? forced ? "event.install.near" : "event.install.last" : "event.install.full");
            }
            yield return null;
        }
        Finish(bar);
        yield return Read(bar);
    }

    // It is through. The whole screen hears about it, and from now on she is the administrator.
    private void Finish(Bar bar)
    {
        _installing = false;
        _first = false;
        _setup = -1f;
        _setupLevel = Level;
        Free();
        foreach (var cell in bar.Cells) cell.enabled = true;
        Result(bar, Localization.Get("event.install.done"), Running);
        InstallShow.Play(() => { _admin = T.AdminRooms; if (_instance) _instance._helped = true; });
        // Nothing is being installed any more, so her pointer says nothing about it.
        Tell(null, null);
    }

    // The fight was over first. The setup waits and goes on in the next room, the third room always sees the end of it.
    private IEnumerator Pause(Bar bar)
    {
        if (_setupRooms >= T.FirstLeast.Length || _setup >= 90f)
        {
            Finish(bar);
            yield return Read(bar);
            yield break;
        }
        _bar = bar;
        Result(bar, Localization.Format("event.install.later", Mathf.FloorToInt(_setup)), Running);
        foreach (var door in _room.DoorList)
            if (door.type == Door.DoorType.top) door.KeepSign(VirusTuning.I.Fight.InstallResult + VirusTuning.I.Fight.InstallFall);
        yield return Read(bar);
    }

    private GameObject _sign;

    // Where her setup stood: who is in charge here now, and for how long.
    private void Sign()
    {
        _sign = Root("Admin");
        _sign.transform.position += Vector3.up * 3.31f;
        var group = _sign.AddComponent<UnityEngine.Rendering.SortingGroup>();
        group.sortingLayerName = "Foreground";
        group.sortingOrder = 7;
        Quad(_sign.transform, UiKit.Ink, "Foreground", 0, Vector2.zero, new Vector2(4.7f, .54f));
        Quad(_sign.transform, Running, "Foreground", 1, Vector2.zero, new Vector2(4.6f, .44f));
        Text(_sign.transform, Localization.Format("event.admin", _admin), Snow, "Foreground", 2, Vector2.zero, new Vector2(4.4f, .42f), 2.6f, TextAlignmentOptions.Center);
        Juice.Add(_sign.transform, 4f, .02f);
        Sfx.Play(Sound.Tick, .3f, .7f);
    }

    // As long as she is the administrator, every fight gets one small helper with her hat.
    private void Help()
    {
        _helped = true;
        _admin--;
        // One trick of hers in a room is enough.
        _doorDone = true;
        Vector2 at = ByHedge();
        if (_room.SpawnedEnemyCount == 0) return;
        var helper = _room.Reinforce(EnemyKind.Runt, at);
        var hat = Grain.On(new GameObject("Hat").AddComponent<SpriteRenderer>());
        hat.sprite = VirusArt.Get("helper_hat");
        if (!hat.sprite) { Destroy(hat.gameObject); return; }
        hat.transform.SetParent(helper.transform, false);
        hat.sortingLayerName = "MidgroundUp";
        hat.sortingOrder = 26;
        float size = helper.HitRadius * 1.7f / helper.transform.lossyScale.x;
        hat.transform.localScale = Vector3.one * (size / hat.sprite.bounds.size.x);
        hat.transform.localPosition = Vector3.up * (helper.HitRadius * 1.15f / helper.transform.lossyScale.x);
        Juice.Add(hat.transform, 6f, .06f);
        Fx.Puffs(at, 0f, .8f);
    }

    // The enemies were faster than the setup.
    private IEnumerator Half(Bar bar)
    {
        _bar = bar;
        if (bar.Read < 0f)
        {
            int coins = VirusTuning.I.Fight.InstallHalf;
            Result(bar, Localization.Format("event.install.half", CursorManager.Instance.ApplyCoinGain(coins)), Stopped);
            RoomLayout.Pay(coins, bar.Root.transform.position, 2, null, true);
        }
        // The upper door hangs its sign where the window stands.
        var t = VirusTuning.I.Fight;
        float until = Mathf.Max(bar.Read, t.InstallWon);
        foreach (var door in _room.DoorList)
            if (door.type == Door.DoorType.top) door.KeepSign(until - bar.Read + t.InstallFall);
        yield return Read(bar, until);
    }

    private static void Result(Bar bar, string text, Color cells)
    {
        bar.Read = 0f;
        bar.Left.text = bar.Right.text = "";
        bar.Percent.text = text;
        bar.Root.transform.localRotation = Quaternion.identity;
        foreach (var cell in bar.Cells)
        {
            cell.color = cells;
            cell.transform.localScale = Vector3.one;
        }
        Seen.Add(Event.Install);
    }

    // Every ending stays long enough to be read.
    private IEnumerator Read(Bar bar, float until = -1f)
    {
        var body = bar.Root.transform;
        var pop = new Spring { Value = -.12f * Juice.Motion };
        if (until < 0f) until = VirusTuning.I.Fight.InstallResult;
        for (; bar.Read < until; bar.Read += Time.deltaTime)
        {
            float squash = pop.Step(0f, 4f, .4f, Time.deltaTime);
            body.localScale = new Vector3(1f - squash * .4f, 1f + squash, 1f);
            yield return null;
        }
        // Crumpled in three grips, then it falls out of the hedge.
        Vector2 from = body.position;
        float whole = VirusTuning.I.Fight.InstallFall;
        Sfx.Play(Sound.Pop, .3f, .7f);
        for (float t = 0f; t < whole && !Reduced; t += Time.deltaTime)
        {
            float k = t / whole, grip = Mathf.Min(3f, Mathf.Floor(k * 6f) + 1f) / 3f, fall = Mathf.InverseLerp(.4f, 1f, k);
            body.position = from + Vector2.down * (2.2f * fall * fall) + Vector2.up * (.25f * Mathf.Sin(Mathf.Min(1f, k / .4f) * Mathf.PI));
            body.localScale = new Vector3(1f - .7f * grip, 1f - .35f * grip, 1f) * (1f - .6f * fall * fall);
            body.localRotation = Quaternion.Euler(0f, 0f, (grip < .5f ? 7f : grip < .9f ? -9f : 5f) - 50f * fall * fall);
            yield return null;
        }
        bar.Root.SetActive(false);
        Fx.Puffs(body.position, 0f, .7f);
        _bar = null;
        Leave(bar.Root);
    }

    // The crash screen becomes the floor. Selected lines burn, two free lines always touch.
    private IEnumerator BlueRoom()
    {
        yield return Reach((Vector2)_room.transform.position + new Vector2(-6.6f, 3.1f), Look.No, "tip.delete", "system32");
        var root = Root("Blue");
        const int columns = 14;
        var sweep = new SpriteRenderer[columns];
        for (int i = 0; i < columns; i++) sweep[i] = Quad(root.transform, Blue, "Background", 4, new Vector2(i + .5f - columns * .5f, 0f), Vector2.zero);
        for (float t = 0f; t < .75f; t += Tick)
        {
            for (int i = 0; i < columns; i++)
                sweep[i].size = new Vector2(1.02f, 7.3f * (Reduced ? 1f : Mathf.Max(0f, Back((t - i * .035f) / .25f))));
            yield return null;
        }
        var lanes = new SpriteRenderer[5];
        var texts = new TextMeshPro[5];
        for (int i = 0; i < 5; i++)
        {
            float y = 3f - i * 1.5f;
            lanes[i] = Quad(root.transform, Color.clear, "Background", 5, new Vector2(0f, y), new Vector2(14f, 1.1f));
            lanes[i].name = "Lane";
            string line = i == 0 ? Localization.Get("event.blue") : Localization.Get("event.blueLine") + "    0x0000" + (0xC0 + i * 13).ToString("X", System.Globalization.CultureInfo.InvariantCulture);
            texts[i] = Text(root.transform, line, new Color32(206, 216, 255, 255), "Background", 7, new Vector2(i == 0 ? .3f : 1.7f, y), new Vector2(i == 0 ? 11.8f : 9f, 1f), 4.4f, TextAlignmentOptions.Left);
        }
        Free();
        yield return Wait(1.8f);
        var chosen = new bool[5];
        while (true)
        {
            // One pair of neighbours stays free.
            int free = Random.Range(0, 4), left = Level == 3 ? 3 : 2;
            for (int i = 0; i < 5; i++) chosen[i] = false;
            for (int guard = 0; guard < 40 && left > 0; guard++)
            {
                int pick = Random.Range(0, 5);
                if (chosen[pick] || pick == free || pick == free + 1) continue;
                chosen[pick] = true;
                left--;
            }
            int first = System.Array.LastIndexOf(chosen, true);
            yield return Reach((Vector2)root.transform.position + new Vector2(-7f, 3f - first * 1.5f), Look.Cross, "tip.select", "system32");
            _drag = true;
            for (float t = 0f; t < T.LaneWarn; t += Tick)
            {
                float open = Back(t / .3f);
                for (int i = 0; i < 5; i++)
                {
                    if (!chosen[i]) continue;
                    _handGoal = (Vector2)root.transform.position + new Vector2(-7f + 14f * open, 3f - i * 1.5f);
                    lanes[i].color = Pulse(t) ? new Color32(246, 246, 246, 235) : new Color32(246, 246, 246, 160);
                    Place(lanes[i], new Vector2(-7f + 7f * open, 3f - i * 1.5f), new Vector2(14f * open, 1.1f));
                    texts[i].color = Night;
                }
                yield return null;
            }
            Click();
            Free();
            LevelAudio.Instance.PlayEnemyDash();
            bool hit = false;
            for (float t = 0f; t < T.LaneOn; t += Tick)
            {
                for (int i = 0; i < 5; i++)
                {
                    if (!chosen[i]) continue;
                    lanes[i].color = Red;
                    texts[i].color = Snow;
                    float y = 3f - i * 1.5f;
                    if (!hit && Crosses(new Rect(-7f, y - .5f, 14f, 1f), Local(CursorManager.Instance.StrokeStart), Local(Pointer))) { hit = true; Hurt(Event.Blue); }
                }
                yield return null;
            }
            Seen.Add(Event.Blue);
            for (int i = 0; i < 5; i++) { lanes[i].color = Color.clear; texts[i].color = new Color32(206, 216, 255, 255); }
            yield return Wait(Mathf.Max(.4f, T.LaneEvery - T.LaneWarn - T.LaneOn));
        }
    }

    // The edges of the picture close in. Three cuts on a corner handle push them back once.
    private IEnumerator Crop()
    {
        Introduce(Event.Crop);
        Vector2 home = _room.transform.position;
        yield return Reach(home + new Vector2(6.9f, 3.4f), Look.Cross, "tip.select", "IMG_0022.jpg");
        Free();
        var root = Root("Crop");
        var bands = new SpriteRenderer[4];
        for (int i = 0; i < 4; i++) bands[i] = Quad(root.transform, Color.white, "Background", 6, Vector2.zero, Vector2.zero, "hazard_tile");
        var coming = new SpriteRenderer[4];
        for (int i = 0; i < 4; i++) coming[i] = Quad(root.transform, Warn, "Background", 7, Vector2.zero, Vector2.zero);
        var handles = new Transform[4];
        var strength = new int[4];
        for (int i = 0; i < 4; i++)
        {
            handles[i] = new GameObject("Handle").transform;
            handles[i].SetParent(root.transform, false);
            strength[i] = 3;
            // White, black, white: on dark hedges a plain white square looks like a missing picture.
            Quad(handles[i], Snow, "Foreground", 3, Vector2.zero, new Vector2(.62f, .62f));
            Quad(handles[i], Night, "Foreground", 4, Vector2.zero, new Vector2(.5f, .5f));
            Quad(handles[i], Snow, "Foreground", 5, Vector2.zero, new Vector2(.26f, .26f));
        }
        int step = 0, last = Mathf.Min(T.CropSizes.Length - 1, Level == 3 ? 3 : 2);
        float clock = T.CropEvery - 2.5f, nextHurt = 0f, nextCut = 0f, time = 0f;
        Vector2 shown = T.CropSizes[0];
        Spring wide = new() { Value = shown.x }, tall = new() { Value = shown.y };
        bool pulling = false;
        while (true)
        {
            float dt = Tick;
            time += dt;
            clock += dt;
            Vector2 kept = T.CropSizes[step];
            bool warning = step < last && clock > T.CropEvery - T.CropWarn;
            if (warning && !pulling)
            {
                pulling = true;
                Aim(home + kept, Look.Move, "tip.move", "IMG_0022.jpg");
            }
            else if (!warning && pulling) { pulling = false; Free(); }
            if (warning && clock >= T.CropEvery)
            {
                pulling = false;
                Click();
                Free();
                clock = 0f;
                step++;
                kept = T.CropSizes[step];
                LevelAudio.Instance.PlayEnemyDash();
                Glitch.Kick(.6f, .25f);
                nextHurt = Mathf.Max(nextHurt, time + .25f);
                Slam(root.transform, home, kept, T.CropSizes[step - 1]);
            }
            _room.Kept = kept;
            // The walls draw back before they come, and go a little too far.
            float near = warning ? Mathf.InverseLerp(T.CropEvery - .45f, T.CropEvery - .05f, clock) : 0f;
            if (dt > 0f && Reduced) shown = kept;
            else if (dt > 0f) shown = new Vector2(wide.Step(kept.x + .35f * near, 4.5f, .5f, dt), tall.Step(kept.y + .35f * near, 4.5f, .5f, dt));
            Bands(bands, shown, T.CropSizes[0]);
            Vector2 next = step < last ? T.CropSizes[step + 1] : kept;
            // The warning walks in from the wall.
            float walked = warning ? Mathf.SmoothStep(0f, 1f, (clock - T.CropEvery + T.CropWarn) / (T.CropWarn * .6f)) : 0f;
            Bands(coming, Vector2.Lerp(kept, next, walked), kept);
            Color32 tone = Warn;
            tone.a = (byte)(warning ? Pulse(clock) ? 140 : 80 : 0);
            foreach (var band in coming) band.color = tone;

            Vector2 a = Local(CursorManager.Instance.StrokeStart), b = Local(Pointer);
            for (int i = 0; i < 4; i++)
            {
                if (!handles[i]) continue;
                Vector2 at = new((i % 2 == 0 ? -1 : 1) * shown.x, (i < 2 ? -1 : 1) * shown.y);
                handles[i].localPosition = at;
                float kick = Mathf.Max(0f, nextCut - time);
                handles[i].localScale = Vector3.one * ((1f + .6f * walked) * (1f + .08f * Mathf.Sin(time * (warning ? 12f : 4f) + i)) + kick);
                if (time < nextCut || !Cutting || Bullets.Distance(at, a, b) > .5f) continue;
                nextCut = time + .25f;
                Fx.Shards(handles[i].position, Purple, 4, CursorManager.Instance.MoveDirection, 4f);
                GameFeel.Instance.PlayBlocked(handles[i].position, CursorManager.Instance.MoveDirection);
                if (--strength[i] > 0) continue;
                Destroy(handles[i].gameObject);
                step = Mathf.Max(0, step - 1);
                clock = 0f;
            }
            if (dt > 0f && time >= nextHurt && step > 0 && (Mathf.Abs(b.x) > kept.x || Mathf.Abs(b.y) > kept.y))
            {
                nextHurt = time + .6f;
                Hurt(Event.Crop);
                Seen.Add(Event.Crop);
            }
            yield return null;
        }
    }

    // What was cut off drops out of the picture, and the hedge loses its flowers.
    private void Slam(Transform root, Vector2 home, Vector2 inner, Vector2 outer)
    {
        Sfx.Play(Sound.Thud, .7f, .7f);
        for (int i = 0; i < 4; i++)
        {
            bool side = i >= 2;
            Vector2 at = home + new Vector2(side ? (i == 2 ? -1f : 1f) * inner.x : 0f, side ? 0f : (i == 0 ? 1f : -1f) * inner.y);
            for (int n = -1; n <= 1; n++) Fx.Leaves(at + (side ? Vector2.up * (n * inner.y * .6f) : Vector2.right * (n * inner.x * .6f)), 4, 6f, .6f);
        }
        if (Reduced) return;
        var strips = new SpriteRenderer[4];
        for (int i = 0; i < 4; i++) strips[i] = Quad(root, Snow, "Foreground", 2, Vector2.zero, Vector2.zero);
        Bands(strips, inner, outer);
        StartCoroutine(Drop(strips));
    }

    private static readonly Vector2[] Outward = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

    private static IEnumerator Drop(SpriteRenderer[] strips)
    {
        var from = new Vector3[strips.Length];
        for (int i = 0; i < from.Length; i++) from[i] = strips[i].transform.localPosition;
        // Each one leaves over its own edge, never across the fight: a short jerk inwards, then out and gone.
        for (float t = 0f; t < .34f; t += Time.deltaTime)
        {
            float k = Mathf.Clamp01((t - .06f) / .28f), way = t < .06f ? -.12f * t / .06f : -.12f + 3.12f * k * k;
            for (int i = 0; i < strips.Length; i++)
            {
                if (!strips[i]) continue;
                strips[i].transform.localPosition = from[i] + (Vector3)(Outward[i] * way);
                strips[i].transform.localRotation = Quaternion.Euler(0f, 0f, (i % 2 == 0 ? 6f + i : -8f - i * .6f) * k);
            }
            yield return null;
        }
        foreach (var strip in strips) if (strip) Destroy(strip.gameObject);
    }

    private static void Bands(SpriteRenderer[] bands, Vector2 inner, Vector2 outer)
    {
        Vector2 gap = Vector2.Max(Vector2.zero, outer - inner);
        Place(bands[0], new Vector2(0f, inner.y + gap.y * .5f), new Vector2(outer.x * 2f, gap.y));
        Place(bands[1], new Vector2(0f, -inner.y - gap.y * .5f), new Vector2(outer.x * 2f, gap.y));
        Place(bands[2], new Vector2(-inner.x - gap.x * .5f, 0f), new Vector2(gap.x, inner.y * 2f));
        Place(bands[3], new Vector2(inner.x + gap.x * .5f, 0f), new Vector2(gap.x, inner.y * 2f));
    }

    private static IEnumerator Wait(float seconds)
    {
        for (float t = 0f; t < seconds; t += Tick) yield return null;
    }

    // ---------------------------------------------------------------- always there

    private void Presence()
    {
        if (_calm > 0f) return;
        // The floor rots under a pointer that rests.
        if (Vector2.Distance(Pointer, _stillAt) > .25f) { _stillAt = Pointer; _still = 0f; }
        _still += Time.deltaTime;
        if (_still > VirusTuning.I.StillTime[Level])
        {
            _still = VirusTuning.I.StillTime[Level] - 1f;
            _room.Decay.Break(Pointer, .8f);
            RunHud.Say("idle");
        }
        // A shiver runs from the left hedge to the right one.
        if (Reduced) return;
        var t = VirusTuning.I;
        bool free = !_busy && !_longRunning && Bullets.I.Count <= 40;
        _gap -= Time.deltaTime;
        float before = _shiver, x = _room.transform.position.x - 8f;
        // Waits at the start line until nothing else is going on.
        if (before < 0f || (free && _gap <= 0f) || before > .01f) _shiver -= Time.deltaTime;
        if (before > 0f && _shiver <= 0f)
        {
            Juice.Ring(new Vector2(x - 1f, _room.transform.position.y), t.ShiverRing, true);
            _gap = t.PresenceGap;
        }
        if (_shiver < 0f)
        {
            BaseEnemyManager.Shiver(_room, x + -Mathf.Min(0f, before) * 26f, x - _shiver * 26f);
            if (_shiver < -.7f) _shiver = t.ShiverEvery[Level];
        }
    }

    // Nobody chose a door for a while: her hand comes out beside a real one and knocks twice.
    private void PointOut(Room room)
    {
        if (_knocked || room.Role == RoomRole.Start || _handTask && !_acting || Herself) return;
        _doorWait += Time.deltaTime;
        if (_doorWait < VirusTuning.I.ClearSilence + VirusTuning.I.DoorHandAfter) return;
        _knocked = true;
        foreach (var door in room.DoorList)
            if (door.IsOpen && door.ConnectedRoom.Status != RoomStatus.cleared) { StartCoroutine(Knock(door)); return; }
    }

    private IEnumerator Knock(Door door)
    {
        var room = _room;
        Vector2 centre = room.transform.position, at = door.transform.position;
        bool wide = door.type == Door.DoorType.top || door.type == Door.DoorType.bottom;
        // Beside the badge, never on it.
        Vector2 inward = wide ? new Vector2(0f, Mathf.Sign(centre.y - at.y)) : new Vector2(Mathf.Sign(centre.x - at.x), 0f);
        Vector2 stand = at + inward * .5f + (wide ? Vector2.left * 1.9f : Vector2.up * 1.7f);
        yield return Reach(stand, Look.Arrow, null, null);
        yield return Hold(.22f);
        if (_room == room) Click();
        yield return Hold(VirusTuning.I.DoorHandTime - .6f);
        Free();
    }

    private static IEnumerator Hold(float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.deltaTime) yield return null;
    }

    // ---------------------------------------------------------------- her pointer: as small as the player's, moved by a mouse

    private enum Look { Arrow, Cross, Move, No, Wait }
    private static readonly string[] Looks = { "hans_arrow", "hans_cross", "hans_move", "hans_no", "hans_wait" };
    private const float LaughTime = .6f;

    private readonly Sprite[] _looks = new Sprite[5];
    private Transform _hand;
    private SpriteRenderer _arrow, _tipEdge, _tipFill;
    private TextMeshPro _tipText;
    private Vector2 _handAt, _handGoal, _dashFrom, _dashTo;
    // _drag: a button is held down, so the pointer sits exactly on what it pulls.
    private bool _handTask, _drag;
    // Her yellow box is wanted, and the moment from which nothing stands in its way.
    private bool _tipOn;
    private float _tipFrom;
    private float _handSide = 1f, _handLag, _nextLook, _dashAge = 1f, _dashTime = 1f, _slapped, _laugh, _tipWide;
    private Spring _press, _pushX, _pushY;
    private Vector2 _tipOff;

    private void BuildHand()
    {
        _hand = new GameObject("Hansette's pointer").transform;
        _hand.SetParent(transform, false);
        for (int i = 0; i < _looks.Length; i++) _looks[i] = VirusArt.Get(Looks[i]);
        _arrow = Quad(_hand, Color.white, "Foreground", 12, Vector2.zero, Vector2.one);
        _arrow.drawMode = SpriteDrawMode.Simple;
        Wear(Look.Arrow);
        // The yellow box of an old desktop: black line, plain letters.
        _tipEdge = Quad(_hand, Color.black, "Foreground", 13, Vector2.zero, Vector2.one);
        _tipFill = Quad(_hand, UiKit.Hint, "Foreground", 14, Vector2.zero, Vector2.one);
        _tipText = Text(_hand, "", Color.black, "Foreground", 15, Vector2.zero, new Vector2(5f, .34f), 2.3f, TextAlignmentOptions.Center, false);
        Tell(null, null);
        _handAt = _dashFrom = _dashTo = _handGoal = new Vector2(100f, 0f);
    }

    private void Wear(Look look)
    {
        var picture = _looks[(int)look] ? _looks[(int)look] : _looks[0];
        _arrow.sprite = picture ? picture : VirusArt.I.Pointer;
        _arrow.color = picture ? Color.white : Purple;
        // The tip of the arrow is the place she points at. The other pictures point with their middle.
        _tipOff = picture == _looks[0] ? new Vector2(.18f, -.3f) * VirusTuning.I.Meddle.Size : Vector2.zero;
        _arrow.transform.localPosition = _tipOff;
        _arrow.transform.localScale = Vector3.one * VirusTuning.I.Meddle.Size * (picture ? Bullets.Native(picture) : .68f / _arrow.sprite.bounds.size.y);
    }

    private void Tell(string key, string file)
    {
        _tipOn = key != null;
        _tipFrom = 0f;
        _tipEdge.enabled = _tipFill.enabled = _tipText.enabled = false;
        if (!_tipOn) return;
        _tipText.text = Localization.Format(key, file);
        _tipWide = _tipText.GetPreferredValues().x + .2f;
        _tipEdge.size = new Vector2(_tipWide + .02f, .36f);
        _tipFill.size = new Vector2(_tipWide, .34f);
    }

    private void Hold(Look look, string key, string file)
    {
        Wear(look);
        Tell(key, file);
    }

    // An event or a knock needs the hand: whatever it was doing for itself ends.
    private void Aim(Vector2 goal, Look look, string key, string file)
    {
        if (_acting) EndAct();
        Point(goal, look, key, file);
    }

    private void Point(Vector2 goal, Look look, string key, string file)
    {
        _handTask = true;
        _drag = false;
        _handGoal = goal;
        Hold(look, key, file);
    }

    // Everything she does starts here: she goes there, says what she is doing, and clicks.
    private IEnumerator Reach(Vector2 goal, Look look, string key, string file)
    {
        Aim(goal, look, key, file);
        for (float t = 0f; t < .45f && (_dashAge < _dashTime || (_dashTo - goal).sqrMagnitude > .01f); t += Time.deltaTime) yield return null;
        Click();
        yield return Hold(.06f);
    }

    private void Click()
    {
        _press.Speed += 9f * Juice.Motion;
        Sfx.Play(Sound.Tick, .3f, 1.1f);
    }

    private void Free()
    {
        _handTask = _drag = false;
        _nextLook = 0f;
        if (_arrow) Hold(Look.Arrow, null, null);
    }

    // Beside the hedge, on the side where she already is.
    private Vector2 ByHedge() => (Vector2)_room.transform.position + new Vector2(_handSide * 6.9f, Mathf.Clamp(Pointer.y - _room.transform.position.y, -3f, 3f));

    // A wrist moves a mouse in one quick stroke, goes a little too far, comes back and rests.
    private static float Stroke(float k, float over) => k < .72f
        ? (1f + over) * Mathf.SmoothStep(0f, 1f, k / .72f)
        : 1f + over * (1f - Mathf.SmoothStep(0f, 1f, (k - .72f) / .28f));

    // In the last guardian room she stands there in person, so there is no pointer.
    private bool Herself => _room && _room.Role == RoomRole.Guardian && Level == 3;

    // Never beside a shot, a number or the sword.
    private bool Crowded(Vector2 middle)
    {
        var t = VirusTuning.I.Fight;
        Vector2 half = new(_tipWide * .5f, .17f), far = half + Vector2.one * t.TipFromShot, sword = Pointer - middle;
        sword = new Vector2(Mathf.Max(0f, Mathf.Abs(sword.x) - half.x), Mathf.Max(0f, Mathf.Abs(sword.y) - half.y));
        return sword.sqrMagnitude < t.TipFromSword * t.TipFromSword || Bullets.I.AnyIn(new Rect(middle - far, far * 2f)) ||
            GameFeel.Instance.NumberNear(new Rect(middle - half, half * 2f), t.TipFromSword);
    }

    private void MoveHand()
    {
        if (!_room) return;
        Vector2 centre = _room.transform.position;
        bool gone = Herself || GameFeel.BossAlone;
        if (_hand.gameObject.activeSelf == gone) _hand.gameObject.SetActive(!gone);
        if (gone)
        {
            // Comes back in from outside.
            _handAt = _handGoal = _dashFrom = _dashTo = centre + new Vector2(_handSide * 10.5f, 0f);
            _dashAge = _dashTime = 1f;
            _nextLook = 0f;
            return;
        }
        var t = VirusTuning.I.Fight;
        float dt = Time.deltaTime;
        if (!_handTask)
        {
            // Only watching: a small move now and then, about a second behind the player.
            _handLag = Mathf.Lerp(_handLag, Pointer.y - centre.y, 1f - Mathf.Exp(-1.6f * dt));
            if (Time.time >= _nextLook)
            {
                _nextLook = Time.time + Random.Range(.7f, 1.6f);
                bool away = _room.Status == RoomStatus.cleared || _room.Role == RoomRole.Start;
                // Leans in when she is about to do something.
                bool soon = _quiet < 1.2f && _beats < T.BeatsPerRoom[Level] && !_busy && !_longRunning;
                _handGoal = centre + new Vector2(_handSide * (away ? 10.5f : soon ? 7.2f : 7.7f), Mathf.Clamp(_handLag + Random.Range(-.3f, .3f), -3f, 3.4f));
            }
        }
        else _handSide = _handGoal.x < centre.x ? -1f : 1f;
        if (Vector2.Distance(_handAt, centre) > 13f)
        {
            _handAt = _dashFrom = _dashTo = centre + new Vector2(_handSide * 10.5f, 0f);
            _dashAge = _dashTime = 1f;
        }
        _dashAge += dt;
        if (_drag || Reduced)
        {
            _handAt = _dashTo = _handGoal;
            _dashAge = _dashTime;
        }
        else
        {
            if (_dashAge >= _dashTime + (_handTask ? t.HandPause * .3f : t.HandPause) && (_handGoal - _dashTo).sqrMagnitude > .01f)
            {
                _dashFrom = _handAt;
                _dashTo = _handGoal;
                _dashAge = 0f;
                _dashTime = Mathf.Clamp(t.HandDash.x + Vector2.Distance(_dashFrom, _dashTo) * t.HandPerUnit, t.HandDash.x, Mathf.Max(t.HandDash.x, t.HandDash.y));
            }
            _handAt = Vector2.LerpUnclamped(_dashFrom, _dashTo, Stroke(Mathf.Clamp01(_dashAge / _dashTime), t.HandOver));
        }
        Slap(centre);
        Vector2 at = _handAt + new Vector2(_pushX.Step(0f, 3f, .5f, dt), _pushY.Step(0f, 3f, .5f, dt));
        if (_laugh > 0f)
        {
            // Five short shakes of the wrist.
            float k = _laugh / LaughTime;
            at.x += Mathf.Sin((1f - k) * 10f * Mathf.PI) * .11f * Mathf.Sqrt(k) * Juice.Motion;
            _laugh -= dt;
        }
        _hand.position = at;
        float press = Mathf.Clamp(_press.Step(0f, 7f, .5f, dt), -.4f, .4f);
        // Turns around its tip, so it can look at what it means.
        var turn = Quaternion.Euler(0f, 0f, press * 25f + _face.Step(_faceGoal, 3.2f, .6f, dt) * Juice.Motion);
        _arrow.transform.localRotation = turn;
        _arrow.transform.localPosition = turn * _tipOff;
        if (!_tipOn) return;
        // Below the pointer, on the inner side of the screen.
        bool flip = at.x - centre.x > 7.6f - _tipWide;
        Vector2 tip = new((flip ? -1f : 1f) * (_tipWide * .5f + .2f), at.y - centre.y < -3f ? .5f : -.85f);
        _tipEdge.transform.localPosition = _tipFill.transform.localPosition = _tipText.transform.localPosition = tip;
        if (Crowded(at + tip)) _tipFrom = Time.time + .25f;
        _tipEdge.enabled = _tipFill.enabled = _tipText.enabled = Time.time >= _tipFrom;
    }

    // Cut across the hand: it jerks away and she has something to say about it.
    private void Slap(Vector2 centre)
    {
        var cursor = CursorManager.Instance;
        if (Time.time < _slapped || cursor.StrokeSpeed < (_onJob ? M.HitSpeed : 14f) || cursor.StrokeStart == cursor.StrokeEnd || Mathf.Abs(_handAt.x - centre.x) > 9f) return;
        Vector2 way = cursor.StrokeEnd - cursor.StrokeStart, near = cursor.StrokeStart + way * Mathf.Clamp01(Vector2.Dot(_handAt - cursor.StrokeStart, way) / way.sqrMagnitude);
        if ((near - _handAt).sqrMagnitude > .45f * .45f) return;
        _slapped = Time.time + .8f;
        _struck = true;
        _slaps++;
        way.Normalize();
        _pushX.Speed += way.x * 22f * Juice.Motion;
        _pushY.Speed += way.y * 22f * Juice.Motion;
        Fx.Shards(_handAt, Purple, 5, way, 4f);
        Sfx.Play(Sound.Pop, .3f, 1.6f);
        RunHud.Say(_slaps >= 3 ? "three" : "rage");
    }
}

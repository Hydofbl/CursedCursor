using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// What the virus itself does while its enemies fight: Hansette's hand selects, throws and crops.
// White is coming, red hurts, purple is only Hansette. No events in boss, start or card rooms.
public sealed class VirusDirector : MonoBehaviour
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
    private float _quiet, _waveAge, _still, _calm, _shiver = 2f, _fidget, _gap, _doorWait;
    private int _lies;
    private bool _knocked;
    private Vector2 _stillAt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() { Seen.Clear(); Bag.Clear(); }

    private static VirusTuning.EventTuning T => VirusTuning.I.Events;
    private static int Level => VirusTuning.LevelIndex;
    private static float Tick => CursorManager.CombatActive ? Time.deltaTime : 0f;
    private static Vector2 Pointer => CursorManager.Instance.StrokeEnd;
    // For the test bot: which events are on the screen right now
    public static string Showing => !_instance ? "" : (_instance._busy ? _instance._last.ToString() : "") + (_instance._longRunning ? _instance._lastLong.ToString() : "");
    private static bool Reduced => !GameFeel.IsScreenShakeOn;

    internal static void Attach() => _instance = new GameObject("Virus Director").AddComponent<VirusDirector>();

    // Asked before the furniture is placed. True means the room needs a floor without checker tiles.
    internal static bool PlanRoom(Room room) => _instance && _instance.Plan(room);

    private bool Plan(Room room)
    {
        _plan = Event.None;
        bool allowed = room.Role == RoomRole.Passage || room.Role == RoomRole.Junction || room.Role == RoomRole.Key;
        if (allowed && !_wasLong && _longs < T.LongRooms[Level] && Random.value < T.LongChance)
        {
            var options = new List<Event>(3);
            if (room.Waves.Length > 1) options.Add(Event.Install);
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
            StopAll();
            _room = room;
            _beats = _wave = _lies = 0;
            _fidget = VirusTuning.I.LabelEvery[Level] * .5f;
            _knocked = false;
            _doorWait = 0f;
            _quiet = T.Quiet[Level] * .5f;
        }
        MoveHand();
        if (!room || !CursorManager.CombatActive) return;

        bool fighting = room.Status != RoomStatus.cleared && room.SpawnedEnemyCount > 0;
        if (!fighting)
        {
            if (room.Status == RoomStatus.cleared && (_busy || _longRunning)) StopAll();
            _calm = VirusTuning.I.ClearSilence;
            if (room.Status == RoomStatus.cleared) PointOut(room);
            return;
        }
        // Silence belongs to the cleared room, not to the start of the next fight.
        _calm = 0f;
        if (room.Wave != _wave) { _wave = room.Wave; _waveAge = 0f; }
        _waveAge += Time.deltaTime;
        int health = CursorManager.Instance.CursorHealth;
        if (health < _health) _quiet = Mathf.Max(_quiet, 2f);
        _health = health;

        Presence();
        if (room.Role is RoomRole.Guardian or RoomRole.Start or RoomRole.Card) return;
        if (_plan != Event.None && !_longRunning && _waveAge > 1f && (_plan != Event.Install || _wave >= 2))
        {
            _longRunning = true;
            StartCoroutine(_plan == Event.Install ? Install() : _plan == Event.Blue ? BlueRoom() : Crop());
            _plan = Event.None;
            _quiet = T.Quiet[Level];
        }
        if (_busy || _beats >= T.BeatsPerRoom[Level] || _waveAge < 2.5f || (_longRunning && Level < 2)) return;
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

    private void Hurt(Event kind)
    {
        _hits[(int)kind]++;
        int damage = VirusTuning.I.LevelDamage[Level];
        CursorManager.Instance.TakeDamage(Seen.Contains(kind) ? damage : damage / 2);
    }

    private void Pay(int coins, Vector2 at)
    {
        coins = CursorManager.Instance.ApplyCoinGain(coins);
        GameDataManager.Instance.AddCoin(coins);
        for (int i = 0; i < 3; i++) Fx.Coin(at, i < 2 ? coins / 3 : coins - coins / 3 * 2);
    }

    private void StopAll()
    {
        StopAllCoroutines();
        for (int i = _live.Count - 1; i >= 0; i--) Leave(_live[i]);
        if (_room) _room.Kept = Room.FullArena;
        _busy = _longRunning = false;
        _handTask = false;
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

    private static SpriteRenderer Quad(Transform parent, Color color, string layer, int order, Vector2 at, Vector2 size, string sprite = "solid")
    {
        var view = new GameObject(sprite).AddComponent<SpriteRenderer>();
        view.transform.SetParent(parent, false);
        view.sprite = VirusArt.Get(sprite);
        view.color = color;
        view.sortingLayerName = layer;
        view.sortingOrder = order;
        view.drawMode = sprite == "solid" ? SpriteDrawMode.Sliced : SpriteDrawMode.Tiled;
        Place(view, at, size);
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

    private static void Place(SpriteRenderer view, Vector2 at, Vector2 size)
    {
        view.transform.localPosition = at;
        view.size = size;
    }

    internal static TextMeshPro Text(Transform parent, string text, Color color, string layer, int order, Vector2 at, Vector2 size, float points, TextAlignmentOptions align)
    {
        var label = new GameObject("Text").AddComponent<TextMeshPro>();
        label.transform.SetParent(parent, false);
        label.transform.localPosition = at;
        label.rectTransform.sizeDelta = size;
        label.font = IngameUIManager.Instance.HudFont;
        label.fontSize = points;
        label.fontStyle = FontStyles.Bold;
        label.alignment = align;
        label.color = color;
        label.text = text;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.sortingLayerID = SortingLayer.NameToID(layer);
        label.sortingOrder = order;
        return label;
    }

    // Large warnings pulse twice a second, never faster.
    private static bool Pulse(float time) => Mathf.Repeat(time * 2f, 1f) < .6f;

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

    private static bool Cutting => CursorManager.Instance.StrokeSpeed > 5f && !CursorManager.Instance.IsBlunt &&
        CursorManager.Instance.StrokeStart != CursorManager.Instance.StrokeEnd;

    // ---------------------------------------------------------------- short events

    // She drags a selection box over the player and deletes whatever is inside, her own side too.
    private IEnumerator Select(float slow)
    {
        if (Level >= 2) StartCoroutine(SelectBox(slow, .6f));
        yield return SelectBox(slow, 0f);
        if (Level >= 2) yield return Wait(.7f);
    }

    private IEnumerator SelectBox(float slow, float delay)
    {
        yield return Wait(delay);
        Vector2 size = Vector2.Lerp(T.SelectSmall, T.SelectLarge, Level / 3f);
        Vector2 centre = Local(Pointer);
        centre = new Vector2(Mathf.Clamp(centre.x, -7f + size.x * .5f, 7f - size.x * .5f), Mathf.Clamp(centre.y, -3.7f + size.y * .5f, 3.7f - size.y * .5f));
        Vector2 corner = centre + new Vector2(-size.x, size.y) * .5f;
        var root = Root("Selection");
        Vector2 world = root.transform.position;
        _handTask = true;
        _handGoal = world + corner;
        yield return Wait(.4f);
        var fill = Quad(root.transform, Warn, "Background", 6, corner, Vector2.zero);
        var edges = new SpriteRenderer[4];
        for (int i = 0; i < 4; i++) edges[i] = Quad(root.transform, Night, "Foreground", 3, corner, Vector2.zero);
        LevelAudio.Instance.PlayProjectileThrow();
        float grow = .8f * slow, hold = .3f * slow;
        for (float t = 0f; t < grow + hold; t += Tick)
        {
            float open = Back(t / grow);
            Vector2 now = size * open, middle = corner + new Vector2(now.x, -now.y) * .5f;
            Place(fill, middle, now);
            Color32 tone = Warn;
            tone.a = (byte)(Pulse(t) ? 105 : 60);
            fill.color = tone;
            Frame(edges, middle, now, .09f, Night);
            if (t < grow + .1f) _handGoal = world + corner + new Vector2(now.x, -now.y);
            yield return null;
        }
        Frame(edges, centre, size, .14f, Red);
        fill.color = new Color32(238, 34, 43, 190);
        LevelAudio.Instance.PlayEnemyDash();
        Glitch.Kick(.35f, .18f);
        var area = new Rect(centre - size * .5f, size);
        Caught.Clear();
        BaseEnemyManager.Around(_room, world + centre, size.magnitude, null, e => { if (area.Contains(Local(e.transform.position))) Caught.Add(e); });
        int share = Mathf.RoundToInt(VirusTuning.I.LevelHealth[Level] * T.SelectEnemyShare);
        foreach (var enemy in Caught) enemy.TakePower(share, Vector2.down);
        Caught.Clear();
        bool hit = false;
        for (float t = 0f; t < .15f; t += Tick)
        {
            if (!hit && Crosses(area, Local(CursorManager.Instance.StrokeStart), Local(Pointer))) { hit = true; Hurt(Event.Select); }
            yield return null;
        }
        _room.Decay.Break(world + centre, size.y * .6f);
        for (int i = 0; i < 4; i++)
            Fx.Shards(world + centre + new Vector2((i % 2 - .5f) * size.x, (i / 2 - .5f) * size.y) * .7f, Purple, 4, Vector2.zero, 4f);
        _handTask = false;
        Leave(root);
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
        if (Level == 3) StartCoroutine(SwarmRing(slow, .9f, 22.5f));
        yield return SwarmRing(slow, 0f, 0f);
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
                if (!hit && Bullets.Distance((Vector2)views[i].position, CursorManager.Instance.StrokeStart, Pointer) < .29f) { hit = true; Hurt(Event.Swarm); }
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
        _handTask = true;
        _handGoal = (Vector2)root.transform.position + path[0];
        var dots = new List<SpriteRenderer>(path.Count / step + 1);
        for (int i = 0; i < path.Count; i += step) dots.Add(Quad(root.transform, Warn, "Background", 6, path[i], Vector2.one * .2f));
        float wait = .9f * slow;
        for (float t = 0f; t < wait; t += Tick)
        {
            for (int i = 0; i < dots.Count; i++)
                dots[i].transform.localScale = Vector3.one * Mathf.Max(0f, Back((t - i * .4f / dots.Count) / .2f) * (Pulse(t - i * .03f) ? 1.25f : .85f));
            yield return null;
        }
        _handTask = false;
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
                        Pay(T.CardCoins, card.position);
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
                Hurt(Event.Solitaire);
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

    // She installs herself. The bar hangs at 99 percent, which is the last chance.
    private IEnumerator Install()
    {
        Introduce(Event.Install);
        var root = Root("Install");
        const float height = 3.15f;
        root.transform.position += Vector3.up * height;
        Vector2 size = new(5.26f, .7f);
        // A real setup window. Whoever installs here is Hansette, so it is purple in every level.
        var window = Plate(root.transform, "ds_mini frame", UiKit.FrameBorder, .46f, "Foreground", 3, new Vector2(0f, .16f), new Vector2(5.59f, 1.39f));
        window.name = "Window";
        Quad(root.transform, Night, "Foreground", 4, Vector2.zero, size + Vector2.one * .075f);
        Quad(root.transform, new Color32(42, 20, 64, 255), "Foreground", 4, Vector2.zero, size).sortingOrder = 5;
        const int blocks = 20;
        var cells = new SpriteRenderer[blocks];
        for (int i = 0; i < blocks; i++)
            cells[i] = Quad(root.transform, new Color32(163, 73, 245, 255), "Foreground", 6, new Vector2((i + .5f - blocks * .5f) * .259f, 0f), new Vector2(.204f, .556f));
        var label = Text(root.transform, "", Snow, "Foreground", 6, new Vector2(-1.05f, .645f), new Vector2(3.2f, .3f), 2.4f, TextAlignmentOptions.Left);
        var order = Text(root.transform, Localization.Get("event.install.cut"), Snow, "Foreground", 6, new Vector2(1.33f, .645f), new Vector2(2.6f, .3f), 2.4f, TextAlignmentOptions.Right);
        float value = T.InstallStart, hold = 0f, cut = 0f, shake = 0f, age = 0f;
        int shown = -1;
        while (true)
        {
            float dt = Tick;
            age += dt;
            if (value < 99f) value = Mathf.Min(99f, value + T.InstallFill * dt);
            else if ((hold += dt) >= T.InstallHold) break;
            cut -= dt;
            shake = Mathf.Max(0f, shake - dt);
            var area = new Rect(Vector2.up * height - size * .5f, size);
            if (cut <= 0f && Cutting && Crosses(area, Local(CursorManager.Instance.StrokeStart), Local(Pointer)))
            {
                cut = .4f;
                shake = .22f;
                value = value >= 99f ? 60f : value - T.InstallCut;
                hold = 0f;
                GameFeel.Instance.PlayBlocked(Pointer, CursorManager.Instance.MoveDirection);
                Fx.Shards(Pointer, Purple, 5, CursorManager.Instance.MoveDirection, 4f);
                if (value <= 0f)
                {
                    Pay(T.InstallCoins, root.transform.position);
                    Fx.Shards(root.transform.position, Purple, 14, Vector2.zero, 7f);
                    Seen.Add(Event.Install);
                    Leave(root);
                    yield break;
                }
            }
            float pop = Back(age / .35f), wobble = Mathf.Sin(shake * 70f) * shake;
            root.transform.localScale = new Vector3(pop * (1f + wobble * .3f), pop * (1f - wobble * .6f), 1f);
            root.transform.localRotation = Quaternion.Euler(0, 0, wobble * 22f);
            bool stuck = value >= 99f;
            for (int i = 0; i < blocks; i++)
            {
                bool on = value > i * 100f / blocks;
                cells[i].enabled = on;
                cells[i].color = stuck ? Pulse(hold) ? Warn : Red : new Color32(163, 73, 245, 255);
                // A small wave runs through the blocks, the way the old bars did.
                float wave = Mathf.Max(0f, Mathf.Sin(age * 5f - i * .45f));
                cells[i].transform.localScale = new Vector3(1f, .84f + .16f * wave, 1f);
            }
            int percent = Mathf.FloorToInt(value);
            if (percent != shown)
            {
                label.text = string.Format(Localization.Get("event.install"), shown = percent);
                order.text = Localization.Get(stuck ? "event.install.last" : "event.install.cut");
            }
            yield return null;
        }
        Vector2 mouth = (Vector2)_room.transform.position + Vector2.up * 2.3f;
        Glitch.Kick(.8f, .4f);
        for (int i = 0; i < 2; i++)
        {
            Bullets.I.Ring(mouth, 18, 2.7f, VirusTuning.I.LevelDamage[Level], i * .5f);
            _room.Decay.Pulse(.2f);
            yield return Wait(.6f);
        }
        if (_room.SpawnedEnemyCount > 0) _room.Reinforce(EnemyKind.Runt, mouth);
        Seen.Add(Event.Install);
        Leave(root);
    }

    // The crash screen becomes the floor. Selected lines burn, two free lines always touch.
    private IEnumerator BlueRoom()
    {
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
            _handTask = true;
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
            _handTask = false;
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
            Quad(handles[i], Night, "Foreground", 3, Vector2.zero, new Vector2(.56f, .56f));
            Quad(handles[i], Snow, "Foreground", 4, Vector2.zero, new Vector2(.4f, .4f));
        }
        int step = 0, last = Mathf.Min(T.CropSizes.Length - 1, Level == 3 ? 3 : 2);
        float clock = T.CropEvery - 2.5f, nextHurt = 0f, nextCut = 0f, time = 0f;
        Vector2 shown = T.CropSizes[0];
        while (true)
        {
            float dt = Tick;
            time += dt;
            clock += dt;
            Vector2 kept = T.CropSizes[step];
            bool warning = step < last && clock > T.CropEvery - 1.5f;
            if (warning && clock >= T.CropEvery)
            {
                clock = 0f;
                step++;
                kept = T.CropSizes[step];
                LevelAudio.Instance.PlayEnemyDash();
                Glitch.Kick(.3f, .2f);
            }
            _room.Kept = kept;
            if (dt > 0f) shown = Vector2.Lerp(shown, kept, 1f - Mathf.Exp(-14f * dt));
            Bands(bands, shown, T.CropSizes[0]);
            Vector2 next = step < last ? T.CropSizes[step + 1] : kept;
            Bands(coming, next, kept);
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
                handles[i].localScale = Vector3.one * (1f + .08f * Mathf.Sin(time * 4f + i) + kick);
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
        // The label of the virus meter says her name for a moment. Its number, health, coins and the boss never lie.
        if (_lies >= t.LabelPerRoom[Level] || t.LabelEvery[Level] <= 0f) return;
        _fidget -= Time.deltaTime;
        if (_fidget > 0f || !free || _gap > 0f) return;
        _fidget = t.LabelEvery[Level] * Random.Range(.8f, 1.2f);
        _gap = t.PresenceGap;
        _lies++;
        RunHud.Lie(t.LabelTime);
    }

    // Nobody chose a door for a while: her hand comes out beside a real one and knocks twice.
    private void PointOut(Room room)
    {
        if (_knocked || room.Role == RoomRole.Start || _handTask) return;
        _doorWait += Time.deltaTime;
        if (_doorWait < VirusTuning.I.ClearSilence + VirusTuning.I.DoorHandAfter) return;
        _knocked = true;
        foreach (var door in room.DoorList)
            if (door.IsOpen && door.ConnectedRoom.Status != RoomStatus.cleared) { StartCoroutine(Knock(door)); return; }
    }

    private IEnumerator Knock(Door door)
    {
        _handTask = true;
        var room = _room;
        Vector2 centre = room.transform.position, at = door.transform.position;
        bool wide = door.type == Door.DoorType.top || door.type == Door.DoorType.bottom;
        // Beside the badge, never on it.
        Vector2 inward = wide ? new Vector2(0f, Mathf.Sign(centre.y - at.y)) : new Vector2(Mathf.Sign(centre.x - at.x), 0f);
        Vector2 stand = at + inward * .5f + (wide ? Vector2.left * 1.9f : Vector2.up * 1.7f);
        float time = VirusTuning.I.DoorHandTime;
        if (Reduced) _handAt = stand;
        for (float t = 0f; t < time && _room == room; t += Time.deltaTime)
        {
            float tap = Reduced || t < .5f || t > 1.1f ? 0f : Mathf.Abs(Mathf.Sin((t - .5f) / .3f * Mathf.PI)) * .4f;
            _handGoal = stand - inward * tap;
            yield return null;
        }
        _handTask = false;
    }

    private Transform _hand;
    private Vector2 _handAt, _handSpeed, _handGoal;
    private bool _handTask;
    private float _handSide = 1f, _handLag, _tap;

    private void BuildHand()
    {
        _hand = new GameObject("Hansette's hand").transform;
        _hand.SetParent(transform, false);
        var arrow = Quad(_hand, Color.white, "Foreground", 12, Vector2.zero, Vector2.one);
        arrow.drawMode = SpriteDrawMode.Simple;
        arrow.sprite = VirusArt.Get("hansette_hand_r") ?? VirusArt.I.Pointer;
        if (!VirusArt.Get("hansette_hand_r")) arrow.color = Purple;
        // The drawn hand points with its upper left corner. Its name is written larger than the drawn tag.
        bool own = VirusArt.Get("hansette_hand_r");
        if (own) arrow.transform.localPosition = new Vector2(.5f, -.54f);
        else arrow.transform.localScale = Vector3.one * (1.1f / arrow.sprite.bounds.size.y);
        // Her purple block on the left is on everything she writes on.
        var tag = _tag = Plate(_hand, "label_name", new Vector4(60, 28, 28, 28), .42f, "Foreground", 13, new Vector2(.95f, -.85f), new Vector2(1.5f, .42f));
        Text(tag.transform, Localization.Get("hans.name"), Night, "Foreground", 14, new Vector2(.09f, 0f), new Vector2(1.1f, .34f), 2.1f, TextAlignmentOptions.Center);
        _handAt = new Vector2(100f, 0f);
        _arrow = arrow;
        _arrowColor = arrow.color;
    }

    private SpriteRenderer _tag, _arrow;
    private Color _arrowColor;
    private float _solid = .5f, _slapped;

    // Waits outside the hedge at the player's height, about a second late.
    private void MoveHand()
    {
        if (!_room) return;
        Vector2 centre = _room.transform.position;
        if (!_handTask)
        {
            _handLag = Mathf.Lerp(_handLag, Pointer.y - centre.y, 1f - Mathf.Exp(-1.6f * Time.deltaTime));
            _tap += Time.deltaTime;
            float tap = _quiet < 1.2f && _beats < T.BeatsPerRoom[Level] && !_busy ? Mathf.Abs(Mathf.Sin(_tap * 11f)) * .28f : 0f;
            _handGoal = centre + new Vector2(_handSide * (7.75f - tap), Mathf.Clamp(_handLag, -3f, 3.4f) + Mathf.Sin(_tap * 1.7f) * .12f);
            if (_room.Status == RoomStatus.cleared || _room.Role == RoomRole.Start) _handGoal.x = centre.x + _handSide * 10.5f;
        }
        else _handSide = Mathf.Sign(_handGoal.x - centre.x);
        // Only watching: half there. Solid means she is doing something.
        _solid = Mathf.MoveTowards(_solid, _handTask ? 1f : .75f, Time.deltaTime * 5f);
        _arrow.color = new Color(_arrowColor.r, _arrowColor.g, _arrowColor.b, _solid);
        if (Vector2.Distance(_handAt, centre) > 13f) _handAt = centre + new Vector2(_handSide * 10.5f, 0f);
        float dt = Mathf.Min(Time.deltaTime, .025f);
        // Cut across the hand: it jerks away and she has something to say about it.
        var cursor = CursorManager.Instance;
        if (Time.time > _slapped && cursor.StrokeSpeed > 14f && cursor.StrokeStart != cursor.StrokeEnd && Mathf.Abs(_handAt.x - centre.x) < 9f)
        {
            Vector2 way = cursor.StrokeEnd - cursor.StrokeStart, near = cursor.StrokeStart + way * Mathf.Clamp01(Vector2.Dot(_handAt - cursor.StrokeStart, way) / way.sqrMagnitude);
            if ((near - _handAt).sqrMagnitude < .6f * .6f)
            {
                _slapped = Time.time + 1.2f;
                _handSpeed += way.normalized * (26f * Juice.Motion);
                Fx.Shards(_handAt, Purple, 5, way.normalized, 4f);
                Sfx.Play(Sound.Pop, .3f, 1.6f);
                RunHud.Say("rage");
            }
        }
        const float frequency = 15f, damping = .72f;
        _handSpeed += (frequency * frequency * (_handGoal - _handAt) - 2f * damping * frequency * _handSpeed) * dt;
        _handAt += _handSpeed * dt;
        _hand.position = _handAt;
        // The name stays on the inner side, so the edge of the screen never cuts it.
        _tag.transform.localPosition = new Vector2(Mathf.Abs(_handGoal.x - centre.x) > 9f ? .95f : Mathf.Min(.95f, 8.02f - (_handAt.x - centre.x)), -.85f);
        _hand.rotation = Quaternion.Euler(0f, 0f, Mathf.Clamp(-_handSpeed.x * .9f, -16f, 16f));
        _tag.transform.rotation = Quaternion.identity;
        float stretch = Mathf.Clamp(_handSpeed.magnitude * .008f, 0f, .16f);
        _hand.localScale = new Vector3(1f - stretch * .7f, 1f + stretch, 1f);
    }
}

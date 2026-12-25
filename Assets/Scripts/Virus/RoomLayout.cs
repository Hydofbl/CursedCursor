using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Things standing inside a room. The pointer can always pass (the hand is never blocked),
// but crossing a window blunts the cut and the checker tiles hurt.
public sealed class RoomLayout : MonoBehaviour
{
    private enum Kind { Window, Folder, Rot, Pulse }
    private sealed class Block
    {
        public Kind Kind;
        public Rect Area;
        public SpriteRenderer View;
        public SpriteRenderer[] Parts;
        public int Hits = 3;
        public float Phase, Shake;
        public bool On = true;
        // Pictures load from the top, line by line, like on a telephone line. The body is there from the start.
        public int Loaded;
    }

    // x, y, width, height. W window, B folder, H checker, P pulsing checker.
    private static readonly string[] Shapes =
    {
        "W-3.5,0,1,2.8 W3.5,0,1,2.8",
        "W0,0,2,2",
        "W-3.7,1.2,1,1 W3.7,1.2,1,1 W-3.7,-1.2,1,1 W3.7,-1.2,1,1",
        "W-3.6,1.2,2,.8 W0,0,2,.8 W3.6,-1.2,2,.8",
        "W-2.9,0,3.6,.8 W2.9,0,3.6,.8",
        "B0,.6,1,1.2 B0,-.6,1,1.2 B0,1.8,1,1.2 B0,-1.8,1,1.2",
        "B0,1.2,3.2,.7 B0,-1.2,3.2,.7 B-1.3,0,.7,1.7 B1.3,0,.7,1.7",
        "H0,0,5,.8 H0,1.05,.8,1.3 H0,-1.05,.8,1.3",
        "H-4.7,2.9,3.2,1 H4.7,2.9,3.2,1 H-4.7,-2.9,3.2,1 H4.7,-2.9,3.2,1",
        "P-3.5,0,1.2,4.6 P0,0,1.2,4.6 P3.5,0,1.2,4.6",
        "W0,1.6,1,1.6 W0,-1.6,1,1.6 P0,0,1,1.6",
        "W-4.2,0,1,1.6 W4.2,0,1,1.6"
    };
    // Shapes a normal fight may use at each level.
    private static readonly int[][] Pools =
    {
        new[] { 0, 1, 2 }, new[] { 0, 2, 3, 5, 7 }, new[] { 1, 3, 4, 5, 7, 8 }, new[] { 3, 4, 7, 8, 9, 10 }
    };
    private static readonly char[] Hot = { 'H', 'P' };
    private static readonly List<int> Bag = new();

    private readonly List<Block> _blocks = new();
    private Room _room;
    private float _hurtAt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetBag() { Bag.Clear(); _told = false; }

    internal static RoomLayout Build(Room room, bool cleanFloor)
    {
        int level = VirusTuning.LevelIndex, shape;
        switch (room.Role)
        {
            case RoomRole.Start: case RoomRole.Card: return null;
            case RoomRole.File: shape = 6; break;
            case RoomRole.Guardian: shape = 11; break;
            case RoomRole.Key: shape = level == 0 ? 0 : 1; break;
            case RoomRole.Risk: shape = level < 2 ? 7 : level == 2 ? 9 : 10; break;
            default:
                Bag.RemoveAll(i => System.Array.IndexOf(Pools[level], i) < 0);
                if (Bag.Count == 0) Bag.AddRange(Pools[level]);
                int pick = Random.Range(0, Bag.Count);
                // Events that use the whole floor cannot share it with checker tiles.
                for (int i = 0; cleanFloor && i < Bag.Count && Shapes[Bag[pick]].IndexOfAny(Hot) >= 0; i++) pick = (pick + 1) % Bag.Count;
                shape = Bag[pick];
                Bag.RemoveAt(pick);
                break;
        }
        var layout = room.gameObject.AddComponent<RoomLayout>();
        layout._room = room;
        layout.Place(Shapes[shape], Random.value < .5f ? -1 : 1, Random.value < .5f ? -1 : 1);
        return layout;
    }

    private void Place(string shape, int mirrorX, int mirrorY)
    {
        foreach (string part in shape.Split(' '))
        {
            float[] n = System.Array.ConvertAll(part.Substring(1).Split(','), s => float.Parse(s, CultureInfo.InvariantCulture));
            var block = new Block
            {
                Kind = part[0] == 'W' ? Kind.Window : part[0] == 'B' ? Kind.Folder : part[0] == 'H' ? Kind.Rot : Kind.Pulse,
                Area = new Rect(n[0] * mirrorX - n[2] * .5f, n[1] * mirrorY - n[3] * .5f, n[2], n[3]),
                Phase = _blocks.Count
            };
            bool hot = block.Kind >= Kind.Rot;
            var view = new GameObject(block.Kind.ToString()).AddComponent<SpriteRenderer>();
            view.transform.SetParent(transform, false);
            view.transform.localPosition = block.Area.center;
            view.sprite = VirusArt.Get(hot ? "hazard_tile" : "block_frame");
            view.drawMode = hot ? SpriteDrawMode.Tiled : SpriteDrawMode.Sliced;
            view.size = block.Area.size;
            view.sortingLayerName = hot ? "Background" : "MidgroundUp";
            view.sortingOrder = hot ? 4 : -4;
            block.View = view;
            if (!hot)
            {
                var shade = new GameObject("Shade").AddComponent<SpriteRenderer>();
                shade.transform.SetParent(view.transform, false);
                shade.transform.localPosition = new Vector3(.1f, -.14f);
                shade.sprite = VirusArt.Get("solid");
                shade.drawMode = SpriteDrawMode.Sliced;
                shade.size = block.Area.size;
                shade.color = new Color(.04f, 0, .08f, .45f);
                shade.sortingLayerName = "MidgroundDown";
            }
            if (block.Kind == Kind.Folder)
            {
                // A row of whole folders. One stretched folder reads as a plank.
                view.enabled = false;
                float shorter = Mathf.Min(n[2], n[3]), longer = Mathf.Max(n[2], n[3]), size = Mathf.Max(.95f, shorter * 1.15f);
                int folders = Mathf.Max(1, Mathf.RoundToInt(longer / (size * .8f)));
                block.Parts = new SpriteRenderer[folders];
                for (int i = 0; i < folders; i++)
                {
                    var folder = block.Parts[i] = new GameObject("Folder").AddComponent<SpriteRenderer>();
                    folder.transform.SetParent(view.transform, false);
                    folder.sortingLayerName = view.sortingLayerName;
                    // Lower ones stand in front.
                    folder.sortingOrder = view.sortingOrder + (n[3] > n[2] ? folders - i : 0);
                    folder.sprite = VirusArt.Actor("block_folder");
                    float along = folders == 1 ? 0f : (i / (folders - 1f) - .5f) * (longer - size * .8f);
                    folder.transform.localPosition = n[2] > n[3] ? new Vector2(along, i % 2 * .05f) : new Vector2(i % 2 * .05f, -along);
                    folder.transform.localScale = Vector3.one * (size / 1.8f);
                }
                foreach (Transform child in view.transform) if (child.name == "Shade") child.gameObject.SetActive(false);
                _blocks.Add(block);
                continue;
            }
            // An hourglass on a frozen window, a few flames on a burning patch. Never one per tile.
            int parts = hot ? Mathf.Clamp(Mathf.RoundToInt(n[2] * n[3] * .9f), 2, 6) : block.Kind == Kind.Window && Mathf.Min(n[2], n[3]) >= 1f ? 1 : 0;
            block.Parts = new SpriteRenderer[parts];
            for (int i = 0; i < parts; i++)
            {
                var piece = block.Parts[i] = new GameObject("Part").AddComponent<SpriteRenderer>();
                piece.transform.SetParent(view.transform, false);
                piece.sortingLayerName = view.sortingLayerName;
                piece.sortingOrder = view.sortingOrder + 1;
                piece.sprite = VirusArt.Get("block_hourglass");
                if (!hot) { piece.transform.localPosition = Vector2.down * .1f; continue; }
                bool wide = n[2] > n[3];
                float along = ((i + .5f) / parts - .5f) * ((wide ? n[2] : n[3]) - .1f), across = Random.Range(-.3f, .3f) * (wide ? n[3] : n[2]);
                piece.transform.localPosition = wide ? new Vector2(along, across) : new Vector2(across, along);
                piece.flipX = Random.value < .5f;
            }
            _blocks.Add(block);
        }
    }

    // Is there a window or folder at this place?
    internal bool Solid(Vector2 world, float radius)
    {
        Vector2 p = world - (Vector2)transform.position;
        foreach (var b in _blocks)
            if (b.Kind <= Kind.Folder && p.x > b.Area.xMin - radius && p.x < b.Area.xMax + radius &&
                p.y > b.Area.yMin - radius && p.y < b.Area.yMax + radius) return true;
        return false;
    }

    // Walkers slide along the side they touch.
    internal Vector2 Slide(Vector2 from, Vector2 to, float radius)
    {
        if (!Solid(to, radius) || Solid(from, radius)) return to;
        Vector2 step = to - from;
        float length = step.magnitude;
        var alongX = new Vector2(from.x + Mathf.Sign(step.x) * length, from.y);
        var alongY = new Vector2(from.x, from.y + Mathf.Sign(step.y) * length);
        bool freeX = !Solid(alongX, radius), freeY = !Solid(alongY, radius);
        if (freeX && freeY) return Mathf.Abs(step.x) > Mathf.Abs(step.y) ? alongX : alongY;
        return freeX ? alongX : freeY ? alongY : from;
    }

    // Returns true when the stroke crossed a window and lost its edge.
    internal bool Cross(Vector2 start, Vector2 end, int damage)
    {
        bool blunt = false;
        Vector2 a = start - (Vector2)transform.position, b = end - (Vector2)transform.position;
        for (int i = _blocks.Count - 1; i >= 0; i--)
        {
            var block = _blocks[i];
            if (!block.On || !Touches(block.Area, a, b)) continue;
            if (block.Kind >= Kind.Rot)
            {
                if (Time.time < _hurtAt) continue;
                _hurtAt = Time.time + .5f;
                CursorManager.Instance.TakeDamage(damage);
                continue;
            }
            if (block.Kind == Kind.Folder && !block.Area.Contains(a) && CursorManager.Instance.StrokeSpeed > 6f)
            {
                block.Shake = .16f;
                Fx.Shards(end, Fx.Paper, 4, Vector2.zero, 3f);
                if (--block.Hits <= 0)
                {
                    Fx.Sheets(block.View.transform.position, 7);
                    LevelAudio.Instance.PlayEnemyDeath();
                    Destroy(block.View.gameObject);
                    _blocks.RemoveAt(i);
                    continue;
                }
            }
            blunt = true;
        }
        if (blunt && !_told)
        {
            _told = true;
            PermissionPanel.Notify("run.blunt");
        }
        return blunt;
    }

    private static bool _told;

    // Slab test of a segment against a box.
    private static bool Touches(Rect r, Vector2 a, Vector2 b)
    {
        Vector2 d = b - a;
        float enter = 0f, exit = 1f;
        for (int axis = 0; axis < 2; axis++)
        {
            if (Mathf.Abs(d[axis]) < .0001f)
            {
                if (a[axis] < r.min[axis] || a[axis] > r.max[axis]) return false;
                continue;
            }
            float t0 = (r.min[axis] - a[axis]) / d[axis], t1 = (r.max[axis] - a[axis]) / d[axis];
            if (t0 > t1) (t0, t1) = (t1, t0);
            enter = Mathf.Max(enter, t0);
            exit = Mathf.Min(exit, t1);
            if (enter > exit) return false;
        }
        return true;
    }

    private float _age, _fall;
    private bool _boss;

    private static void Load(Block b, float age)
    {
        if (b.Loaded >= 4) return;
        b.Loaded = Juice.Motion > 0f ? Mathf.Clamp(1 + (int)((age - b.Phase * .06f) / .119f), 0, 4) : 4;
        if (b.Kind == Kind.Window) b.View.size = new Vector2(b.Area.width, Mathf.Max(.05f, b.Area.height * b.Loaded / 4f));
        for (int i = 0; i < b.Parts.Length; i++) b.Parts[i].enabled = b.Kind == Kind.Folder ? b.Loaded * b.Parts.Length > i * 4 : b.Loaded >= 4;
        foreach (Transform child in b.View.transform)
            if (child.name == "Shade" && b.Kind == Kind.Window) child.GetComponent<SpriteRenderer>().enabled = b.Loaded >= 4;
    }

    private void Update()
    {
        if (DungeonController.Instance.CurrentRoom != _room) return;
        var t = VirusTuning.I;
        bool cleared = _room.Status == RoomStatus.cleared;
        // The guardian takes its room along: whatever stands here folds up, one after the other.
        var boss = BossEnemy.Current;
        if (boss && boss.CurrentState != EnemyState.Die) _boss = true;
        else if (_boss)
        {
            if (_fall == 0f) Fx.DropAttacks();
            _fall += Time.unscaledDeltaTime;
            foreach (var b in _blocks)
            {
                b.On = false;
                float left = Juice.Motion > 0f ? 1f - Mathf.Clamp01(Mathf.Floor((_fall - b.Phase * .06f) / .06f) / 3f) : 0f;
                b.View.transform.localScale = new Vector3(1f, left, 1f);
                if (left <= 0f) b.View.gameObject.SetActive(false);
            }
            return;
        }
        _age += Time.deltaTime;
        foreach (var b in _blocks)
        {
            if (b.Kind >= Kind.Rot)
            {
                float cycle = Mathf.Repeat(Time.time + b.Phase, t.PulseOff + t.PulseWarn + t.PulseOn);
                bool warn = !cleared && b.Kind == Kind.Pulse && cycle >= t.PulseOff && cycle < t.PulseOff + t.PulseWarn;
                b.On = !cleared && (b.Kind == Kind.Rot || cycle >= t.PulseOff + t.PulseWarn);
                bool step = Mathf.Floor(Time.time * 5f) % 2f > 0f;
                b.View.sprite = VirusArt.Get(b.On ? "hazard_tile" : "hazard_warn");
                b.View.color = b.On ? Color.white : new Color(1f, 1f, 1f, warn ? step ? 1f : .6f : .16f);
                Fx.Edge(b.View, b.On);
                for (int i = 0; i < b.Parts.Length; i++)
                {
                    int frame = Mathf.FloorToInt(Time.time * 8f + i * 1.7f) % 3 + 1;
                    b.Parts[i].enabled = b.On;
                    b.Parts[i].sprite = VirusArt.Get(frame == 1 ? "flame_1" : frame == 2 ? "flame_2" : "flame_3");
                }
            }
            else
            {
                Load(b, _age);
                b.Shake = Mathf.Max(0, b.Shake - Time.deltaTime);
                b.View.transform.localPosition = b.Area.center + new Vector2(0f, b.Kind == Kind.Window ? b.Area.height * .5f * (1f - b.Loaded / 4f) : 0f) + Vector2.right * (Mathf.Sin(b.Shake * 90f) * b.Shake * .5f);
                // The hourglass turns over every two seconds and never finishes.
                float turn = Mathf.Min(4, (int)(Mathf.Repeat(Time.time + b.Phase * .357f, 1.904f) / .119f)) * .25f;
                if (b.Kind == Kind.Window) foreach (var part in b.Parts) part.transform.localRotation = Quaternion.Euler(0f, 0f, 180f * turn);
            }
        }
    }
}

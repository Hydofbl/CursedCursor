using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Things standing inside a room. A hedge stops the sword, bullets and enemies. A folder does too, until it is cut open.
// The hand is never stopped. Checker tiles hurt.
public sealed class RoomLayout : MonoBehaviour
{
    private enum Kind { Wall, Folder, Rot, Pulse }
    private sealed class Block
    {
        public Kind Kind;
        public Rect Area;
        public SpriteRenderer View;
        // Worn lies on top of a part from level 2 on: the same drawing with the wear of the level.
        public SpriteRenderer[] Parts, Worn;
        public Vector3 Size = Vector3.one;
        public int Hits;
        public float Phase, Shake, NextCut;
        public bool On = true;
        // Pictures load from the top, line by line, like on a telephone line. The body is there from the start.
        public int Loaded;
    }

    // x, y, width, height. W hedge, B folder, H checker, P pulsing checker.
    // A hedge is one straight bar of 2.4 to 2.73 units, the length of the drawing. 1.02 units stay free beside it, 1.57 in front of every door.
    // Every shape leaves one place where a window of hers fits with 1.02 units around it.
    private static readonly string[] Shapes =
    {
        "W-3.3,0,.81,2.73 W3.3,0,.81,2.73",
        "W0,.95,2.73,.81 W0,-.95,2.73,.81",
        "W-3.6,1.5,2.4,.81 W3.6,-1.5,2.4,.81",
        "W-4.2,1.5,2.4,.81 W0,0,.81,2.4 W4.2,-1.5,2.4,.81",
        "W-3.2,1.2,2.73,.81 W3.2,-1.2,2.73,.81",
        "B0,.525,1,1.05 B0,-.525,1,1.05 B0,1.575,1,1.05 B0,-1.575,1,1.05",
        "B0,1.2,3.2,.7 B-1.1,-1.2,1,.7 B1.1,-1.2,1,.7 B-1.3,0,.7,1.7 B1.3,0,.7,1.7",
        "H-2,0,4,.8 H-2,1.05,.8,1.3 H-2,-1.05,.8,1.3",
        "H-4.7,2.9,3.2,1 H4.7,2.9,3.2,1 H-4.7,-2.9,3.2,1 H4.7,-2.9,3.2,1",
        "P-4.9,0,1.2,4.2 P-2.2,0,1.2,4.2 P3.9,0,1.2,4.2",
        "W-4.6,0,.81,2.73 W4.8,0,.81,2.73 P-1.6,0,1.2,4.6",
        "W-4.2,0,.81,2.4 W4.2,0,.81,2.4"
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
    private static void ResetBag() => Bag.Clear();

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
                Kind = part[0] == 'W' ? Kind.Wall : part[0] == 'B' ? Kind.Folder : part[0] == 'H' ? Kind.Rot : Kind.Pulse,
                Area = new Rect(n[0] * mirrorX - n[2] * .5f, n[1] * mirrorY - n[3] * .5f, n[2], n[3]),
                Phase = _blocks.Count,
                Hits = VirusTuning.I.FolderHits
            };
            bool hot = block.Kind >= Kind.Rot;
            var view = new GameObject(block.Kind.ToString()).AddComponent<SpriteRenderer>();
            view.transform.SetParent(transform, false);
            view.transform.localPosition = block.Area.center;
            var hedge = block.Kind == Kind.Wall ? Hedge(n[2] > n[3]) : null;
            view.sprite = hot ? VirusArt.Get("hazard_tile") : hedge ? hedge : VirusArt.Get("block_frame");
            // Leaves hang over the solid part, so a hedge is never cut into slices.
            view.drawMode = hot ? SpriteDrawMode.Tiled : hedge ? SpriteDrawMode.Simple : SpriteDrawMode.Sliced;
            if (!hedge) view.size = block.Area.size;
            else block.Size = n[2] > n[3] ? new Vector3(n[2] / HedgeLong, n[3] / HedgeWide, 1f) : new Vector3(n[2] / HedgeWide, n[3] / HedgeLong, 1f);
            view.transform.localScale = block.Size;
            view.sortingLayerName = hot ? "Background" : "MidgroundUp";
            view.sortingOrder = hot ? 4 : -4;
            block.View = view;
            if (!hot)
            {
                var shade = new GameObject("Shade").AddComponent<SpriteRenderer>();
                shade.transform.SetParent(view.transform, false);
                shade.transform.localPosition = new Vector3(.1f, -.14f);
                shade.sprite = hedge ? hedge : VirusArt.Get("solid");
                if (!hedge)
                {
                    shade.drawMode = SpriteDrawMode.Sliced;
                    shade.size = block.Area.size;
                }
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
                block.Worn = new SpriteRenderer[folders];
                for (int i = 0; i < folders; i++)
                {
                    var folder = block.Parts[i] = new GameObject("Folder").AddComponent<SpriteRenderer>();
                    folder.transform.SetParent(view.transform, false);
                    folder.sortingLayerName = view.sortingLayerName;
                    // Lower ones stand in front.
                    folder.sortingOrder = view.sortingOrder - 6 + (n[3] > n[2] ? folders - i : 0) * 2;
                    if (Wear())
                    {
                        var worn = block.Worn[i] = new GameObject("Worn").AddComponent<SpriteRenderer>();
                        worn.transform.SetParent(folder.transform, false);
                        worn.sharedMaterial = _wear;
                        worn.sortingLayerName = view.sortingLayerName;
                        worn.sortingOrder = folder.sortingOrder + 1;
                    }
                    Draw(block, i, "block_folder");
                    float along = folders == 1 ? 0f : (i / (folders - 1f) - .5f) * (longer - size * .8f);
                    folder.transform.localPosition = n[2] > n[3] ? new Vector2(along, i % 2 * .05f) : new Vector2(i % 2 * .05f, -along);
                    folder.transform.localScale = Vector3.one * (size / 1.8f);
                }
                foreach (Transform child in view.transform) if (child.name == "Shade") child.gameObject.SetActive(false);
                _blocks.Add(block);
                continue;
            }
            // A few flames on a burning patch. Never one per tile.
            int parts = hot ? Mathf.Clamp(Mathf.RoundToInt(n[2] * n[3] * .9f), 2, 6) : 0;
            block.Parts = new SpriteRenderer[parts];
            for (int i = 0; i < parts; i++)
            {
                var piece = block.Parts[i] = new GameObject("Part").AddComponent<SpriteRenderer>();
                piece.transform.SetParent(view.transform, false);
                piece.sortingLayerName = view.sortingLayerName;
                piece.sortingOrder = view.sortingOrder + 1;
                bool wide = n[2] > n[3];
                float along = ((i + .5f) / parts - .5f) * ((wide ? n[2] : n[3]) - .1f), across = Random.Range(-.3f, .3f) * (wide ? n[3] : n[2]);
                piece.transform.localPosition = wide ? new Vector2(along, across) : new Vector2(across, along);
                piece.flipX = Random.value < .5f;
            }
            _blocks.Add(block);
        }
    }

    // Size of the solid part of the hedge drawings.
    private const float HedgeLong = 2.73f, HedgeWide = .81f;

    // The artist's hedge, in the state of this level.
    private static Sprite Hedge(bool wide)
    {
        string name = wide ? "wall_hedge_h" : "wall_hedge_v";
        int level = VirusTuning.LevelIndex;
        return (level > 0 ? VirusArt.Actor(name + "_" + (level + 1)) : null) ?? VirusArt.Get(name);
    }

    private static Material _wear;
    private static int _wearLevel;

    // One material for all folders of a level. Level 1 is clean and needs none.
    private static bool Wear()
    {
        int level = VirusTuning.LevelIndex;
        if (level == 0) return false;
        if (_wear && _wearLevel == level) return true;
        var shader = Resources.Load<Shader>("Wear");
        if (!shader) return false;
        if (!_wear) _wear = new Material(shader) { hideFlags = HideFlags.DontSave };
        _wearLevel = level;
        _wear.SetFloat("_Level", level);
        _wear.SetFloat("_Grain", level == 1 ? .06f : level == 2 ? .035f : .04f);
        _wear.SetFloat("_Patch", VirusTuning.I.FolderPatches[level]);
        var mask = VirusArt.Get("wear_mask_" + (level + 1));
        if (mask) _wear.SetTexture("_WearMask", mask.texture);
        return true;
    }

    private static void Draw(Block block, int part, string name)
    {
        var sprite = VirusArt.Actor(name);
        if (!sprite) return;
        block.Parts[part].sprite = sprite;
        if (block.Worn[part]) block.Worn[part].sprite = VirusArt.Get(name);
    }

    // Is there a hedge, a folder or one of her windows at this place?
    internal bool Solid(Vector2 world, float radius) => Stands(world, radius) || ArenaAds.BlocksBullet(world, radius);

    // Only a hedge or a folder.
    internal bool Stands(Vector2 world, float radius)
    {
        Vector2 p = world - (Vector2)transform.position;
        foreach (var b in _blocks)
            if (Stands(b) && p.x > b.Area.xMin - radius && p.x < b.Area.xMax + radius &&
                p.y > b.Area.yMin - radius && p.y < b.Area.yMax + radius) return true;
        return false;
    }

    private static bool Stands(Block b) => b.Kind <= Kind.Folder && b.On;

    // Room for a window: this far from everything solid and from every burning tile.
    internal bool Free(Rect world, float gap)
    {
        foreach (var b in _blocks)
            if ((b.Kind > Kind.Folder || Stands(b)) && Grown(b.Area, transform.position, gap).Overlaps(world)) return false;
        return true;
    }

    private static Rect Grown(Rect area, Vector2 by, float grow) =>
        new Rect(area.xMin + by.x - grow, area.yMin + by.y - grow, area.width + grow * 2f, area.height + grow * 2f);

    // ---------------------------------------------------------------- the way of the sword

    private const float Skin = .002f;
    private static readonly Rect[] Boxes = new Rect[32];
    private static int _boxes;

    private static void Gather(float radius)
    {
        _boxes = 0;
        var room = DungeonController.Instance.CurrentRoom;
        if (room.Layout)
            foreach (var b in room.Layout._blocks)
                if (Stands(b) && _boxes < Boxes.Length) Boxes[_boxes++] = Grown(b.Area, room.transform.position, radius);
        _boxes = ArenaAds.Solids(Boxes, _boxes, radius);
    }

    // The floor of the room, or what the crop has left of it.
    internal static Vector2 Inside(Vector2 world)
    {
        var room = DungeonController.Instance.CurrentRoom;
        Vector2 centre = room.transform.position, p = world - centre;
        return centre + new Vector2(Mathf.Clamp(p.x, -room.Kept.x, room.Kept.x), Mathf.Clamp(p.y, -room.Kept.y, room.Kept.y));
    }

    // Walks the whole way, stops at what is solid and slides along it. blocked: something solid was touched.
    internal static Vector2 SwordPath(Vector2 from, Vector2 to, float radius, out bool blocked)
    {
        Gather(radius);
        blocked = false;
        Vector2 at = Out(Inside(from)), left = Inside(to) - at;
        for (int i = 0; i < 3 && left.sqrMagnitude > 1e-8f; i++)
        {
            float first = 1f;
            int side = -1;
            for (int k = 0; k < _boxes; k++)
                if (Enters(Boxes[k], at, left, out float t, out int axis) && t < first) { first = t; side = axis; }
            if (side < 0) return at + left;
            blocked = true;
            at += left * first;
            at[side] -= Mathf.Sign(left[side]) * Skin;
            left *= 1f - first;
            left[side] = 0f;
        }
        return at;
    }

    // The closest free place, for whatever appears on top of the sword.
    internal static Vector2 FreeSpot(Vector2 world, float radius)
    {
        Gather(radius);
        return Out(Inside(world));
    }

    private static Vector2 Out(Vector2 p)
    {
        for (int pass = 0; pass < 4; pass++)
        {
            int inside = Holding(p);
            if (inside < 0) return p;
            var box = Boxes[inside];
            Vector2 best = p;
            float closest = float.MaxValue;
            for (int k = 0; k < 4; k++)
            {
                Vector2 way = p;
                if (k == 0) way.x = box.xMin - Skin;
                else if (k == 1) way.x = box.xMax + Skin;
                else if (k == 2) way.y = box.yMin - Skin;
                else way.y = box.yMax + Skin;
                float cost = Vector2.Distance(way, p);
                if ((Inside(way) - way).sqrMagnitude > 1e-8f || Holding(way) >= 0) cost += 100f;
                if (cost >= closest) continue;
                closest = cost;
                best = way;
            }
            p = best;
        }
        return p;
    }

    private static int Holding(Vector2 p)
    {
        for (int k = 0; k < _boxes; k++)
            if (p.x > Boxes[k].xMin && p.x < Boxes[k].xMax && p.y > Boxes[k].yMin && p.y < Boxes[k].yMax) return k;
        return -1;
    }

    // Where a step from the outside meets a box, 0 to 1, and which side it meets.
    private static bool Enters(Rect r, Vector2 a, Vector2 d, out float enter, out int side)
    {
        enter = float.MinValue;
        side = -1;
        float exit = float.MaxValue;
        for (int axis = 0; axis < 2; axis++)
        {
            float low = r.min[axis], high = r.max[axis];
            if (Mathf.Abs(d[axis]) < 1e-6f)
            {
                if (a[axis] <= low || a[axis] >= high) return false;
                continue;
            }
            float t0 = (low - a[axis]) / d[axis], t1 = (high - a[axis]) / d[axis];
            if (t0 > t1) (t0, t1) = (t1, t0);
            if (t0 > enter) { enter = t0; side = axis; }
            exit = Mathf.Min(exit, t1);
        }
        return side >= 0 && enter >= 0f && enter < 1f && enter < exit;
    }

    // Does this step go over the edge of a box, in or out?
    internal static bool OverEdge(Rect r, Vector2 a, Vector2 b)
    {
        bool from = r.Contains(a), to = r.Contains(b);
        return from != to || (!from && Touches(r, a, b));
    }

    internal static float Gap(Rect r, Vector2 p) => new Vector2(
        Mathf.Max(0f, Mathf.Max(r.xMin - p.x, p.x - r.xMax)), Mathf.Max(0f, Mathf.Max(r.yMin - p.y, p.y - r.yMax))).magnitude;

    internal static void Pay(int coins, Vector2 at, int pieces, Vector2? number = null, bool said = false)
    {
        coins = CursorManager.Instance.ApplyCoinGain(coins);
        GameDataManager.Instance.AddCoin(coins);
        int share = coins / pieces;
        for (int i = 0; i < pieces; i++) Fx.Coin(at, i < pieces - 1 ? share : coins - share * (pieces - 1));
        // said: a window beside it already names the sum.
        if (!said) GameFeel.Instance.Number(number ?? at, "+" + coins, NumberKind.Coin);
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

    // The way of the sword over burning tiles.
    internal void Burn(Vector2 start, Vector2 end, int damage)
    {
        if (Time.time < _hurtAt) return;
        Vector2 a = start - (Vector2)transform.position, b = end - (Vector2)transform.position;
        foreach (var block in _blocks)
        {
            if (block.Kind < Kind.Rot || !block.On || !Touches(block.Area, a, b)) continue;
            _hurtAt = Time.time + .5f;
            CursorManager.Instance.TakeDamage(damage, "by.floor");
            return;
        }
    }

    // The hand goes fast over the edge of a folder while the sword is there.
    internal void Cut(Vector2 start, Vector2 end, Vector2 sword, float speed)
    {
        var t = VirusTuning.I;
        if (speed < t.CutSpeed) return;
        Vector2 home = transform.position, a = start - home, b = end - home;
        for (int i = _blocks.Count - 1; i >= 0; i--)
        {
            var block = _blocks[i];
            if (block.Kind != Kind.Folder || !block.On || Time.time < block.NextCut) continue;
            if (!OverEdge(block.Area, a, b) || Gap(block.Area, sword - home) > t.CutReach) continue;
            block.NextCut = Time.time + t.CutGap;
            block.Shake = .16f;
            block.Hits--;
            Vector2 middle = home + block.Area.center;
            int cuts = t.FolderHits - block.Hits;
            Fx.Shards(sword, Fx.Paper, 4, (end - start).normalized, 3f);
            if (block.Hits > 0)
            {
                Sfx.Play(Sound.Cut, .35f, .9f + .15f * cuts);
                // The lid opens further with every cut.
                for (int k = 0; k < block.Parts.Length; k++)
                {
                    Draw(block, k, "folder_" + Mathf.Min(cuts, 2));
                    block.Parts[k].transform.localRotation = Quaternion.Euler(0f, 0f, (k % 2 == 0 ? 5f : -5f) * cuts);
                }
                if (cuts > 1) Fx.Sheets(middle, 2);
                continue;
            }
            Fx.Sheets(middle, 7);
            Sfx.Play(Sound.Pop, .5f, .9f);
            Pay(t.FolderCoins, middle, 1);
            Destroy(block.View.gameObject);
            _blocks.RemoveAt(i);
        }
    }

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
        if (b.Kind == Kind.Wall) b.View.transform.localScale = new Vector3(b.Size.x, b.Size.y * Mathf.Max(.05f, b.Loaded / 4f), 1f);
        for (int i = 0; i < b.Parts.Length; i++) b.Parts[i].enabled = b.Kind == Kind.Folder ? b.Loaded * b.Parts.Length > i * 4 : b.Loaded >= 4;
        if (b.Worn != null) for (int i = 0; i < b.Worn.Length; i++) if (b.Worn[i]) b.Worn[i].enabled = b.Parts[i].enabled;
        foreach (Transform child in b.View.transform)
            if (child.name == "Shade" && b.Kind == Kind.Wall) child.GetComponent<SpriteRenderer>().enabled = b.Loaded >= 4;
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
                b.View.transform.localScale = new Vector3(b.Size.x, b.Size.y * left, 1f);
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
                b.View.transform.localPosition = b.Area.center + new Vector2(0f, b.Kind == Kind.Wall ? b.Area.height * .5f * (1f - b.Loaded / 4f) : 0f) + Vector2.right * (Mathf.Sin(b.Shake * 90f) * b.Shake * .5f);
            }
        }
    }
}

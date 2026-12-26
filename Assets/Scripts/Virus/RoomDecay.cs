using UnityEngine;

// The floor and hedges of one room, breaking cell by cell. Kills clean a patch, damage taken breaks one.
public sealed class RoomDecay : MonoBehaviour
{
    internal const int W = 36, H = 20;
    // Seconds, the same numbers as in Rot.shader: ink runs around the ground, the ground falls. Grass is pressed back.
    private const float Crack = .25f, Gone = .37f, Mended = .08f, Clock = .5f;
    private static readonly Vector2 Size = new Vector2(18f, 10f);
    private static readonly int Grid = Shader.PropertyToID("_Grid"), RoomId = Shader.PropertyToID("_Room"), Dim = Shader.PropertyToID("_Dim"),
        ToUv = Shader.PropertyToID("_ToUv"), Sway = Shader.PropertyToID("_Sway"),
        Sat = Shader.PropertyToID("_Sat"), Fine = Shader.PropertyToID("_Fine"),
        Floor = Shader.PropertyToID("_Floor"), Rough = Shader.PropertyToID("_Rough"), Deep = Shader.PropertyToID("_Deep");
    private static readonly System.Collections.Generic.Dictionary<Sprite, Material> Materials = new();

    private readonly float[] _local = new float[W * H];
    private readonly float[] _grain = new float[W * H];
    private readonly byte[] _stage = new byte[W * H];
    // The look a square of the floor had before, and the seconds since it began to change. Below zero it rests.
    private readonly byte[] _before = new byte[W * H];
    private readonly float[] _since = new float[W * H];
    // Patches of the third level that are broken through to the floor of the fourth.
    private readonly bool[] _deep = new bool[W * H];
    private readonly bool[] _rim = new bool[W * H];
    private readonly Color32[] _pixels = new Color32[W * H];
    private Texture2D _texture;
    private Room _room;
    private float _creep, _next, _pulse, _cleanFront = -1f, _last;
    private bool _moves;
    private Vector2 _lastKill;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() => Materials.Clear();

    internal int StageAt(int x, int y) => _stage[y * W + x];

    // First cell of the square of grass this cell lies in.
    private static int Square(int cell) => cell / W / 2 * 2 * W + cell % W / 2 * 2;

    // Order in which the cells of the floor and of the hedges break: 0 last, 1 first.
    private void Rank(bool rim)
    {
        var cells = new System.Collections.Generic.List<int>();
        for (int i = 0; i < _grain.Length; i++) if (_rim[i] == rim) cells.Add(i);
        cells.Sort((a, b) => _grain[a].CompareTo(_grain[b]));
        var rank = new float[cells.Count];
        for (int i = 0; i < cells.Count; i++) rank[i] = (i + .5f) / cells.Count;
        for (int i = 0; i < cells.Count; i++) _grain[cells[i]] = rank[i];
        // A square of the floor breaks as one piece.
        if (!rim) foreach (int cell in cells) _grain[cell] = _grain[Square(cell)];
    }

    // Three holes of two by two squares, never in front of a door or in the middle of the room, never side by side.
    private void Dig()
    {
        const int holes = 3;
        var dug = new Vector2[holes];
        int n = 0;
        for (int tries = 1; n < holes && tries < 400; tries++)
        {
            // The first ones may leave no place for the last.
            if (tries % 40 == 0) n = 0;
            var at = new Vector2(Random.Range(-6, 7), Random.Range(-2, 3));
            var arena = Room.FullArena;
            float door = Mathf.Min(Vector2.Distance(new Vector2(Mathf.Abs(at.x), at.y), new Vector2(arena.x, 0f)), Vector2.Distance(new Vector2(at.x, Mathf.Abs(at.y)), new Vector2(0f, arena.y)));
            bool free = door > 2.4f && at.magnitude > 2f;
            for (int k = 0; k < n; k++) free &= Mathf.Abs(at.x - dug[k].x) > 2.5f || Mathf.Abs(at.y - dug[k].y) > 2.5f;
            if (free) dug[n++] = at;
        }
        for (int k = 0; k < n; k++)
        {
            int left = (int)dug[k].x * 2 + W / 2 - 2, low = (int)dug[k].y * 2 + H / 2 - 2;
            for (int y = low; y < low + 4; y++)
            for (int x = left; x < left + 4; x++) _deep[y * W + x] = true;
        }
    }

    // The same drawing without its grain.
    private static Texture Soft(Texture source)
    {
        RenderTexture from = null;
        int width = source.width, height = source.height;
        while (width > 192)
        {
            width /= 2;
            height /= 2;
            var next = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            next.filterMode = FilterMode.Bilinear;
            Graphics.Blit(from ? from : source, next);
            if (from) RenderTexture.ReleaseTemporary(from);
            from = next;
        }
        if (!from) return source;
        var soft = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { filterMode = FilterMode.Bilinear, wrapMode = source.wrapMode, name = source.name + " soft" };
        Graphics.Blit(from, soft);
        RenderTexture.ReleaseTemporary(from);
        return soft;
    }

    public static RoomDecay Attach(Room room)
    {
        var decay = room.gameObject.AddComponent<RoomDecay>();
        decay._room = room;
        decay.Build();
        return decay;
    }

    private void Build()
    {
        if (!VirusArt.I || !VirusArt.I.Rot) { enabled = false; return; }
        _texture = new Texture2D(W, H, TextureFormat.RGBA32, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        float seed = Random.value * 100f;
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
        {
            // Breaks in clumps and starts at the hedges.
            float edge = Mathf.Max(Mathf.Abs(x - (W - 1) * .5f) / (W * .5f), Mathf.Abs(y - (H - 1) * .5f) / (H * .5f));
            _rim[y * W + x] = edge > .8f;
            // The floor breaks in patches of at least two by two squares of grass, never in single dots.
            int px = edge > .8f ? x : x / 4 * 4, py = edge > .8f ? y : y / 4 * 4;
            _grain[y * W + x] = Mathf.PerlinNoise(px * .17f + seed, py * .17f) + edge * .2f + (px * 7 + py * 13) % 11 * .0001f;
        }
        Rank(true);
        Rank(false);
        if (VirusTuning.I.WorstStage[VirusTuning.LevelIndex] == 2) Dig();

        var block = new MaterialPropertyBlock();
        foreach (var renderer in _room.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (renderer.gameObject.layer == LayerMask.NameToLayer("Minimap")) continue;
            var stages = VirusArt.Surface(renderer.sprite);
            if (stages == null) continue;
            renderer.sprite = stages.Clean;
            renderer.sharedMaterial = MaterialFor(stages, renderer.name == "Background");
            renderer.GetPropertyBlock(block);
            block.SetTexture(Grid, _texture);
            block.SetVector(RoomId, new Vector4(transform.position.x, transform.position.y, Size.x, Size.y));
            bool floor = renderer.name == "Background";
            var look = VirusTuning.I;
            int level = VirusTuning.LevelIndex;
            block.SetFloat(Dim, (floor ? look.FloorLight : look.HedgeLight)[level]);
            block.SetFloat(Sat, (floor ? look.FloorColour : look.HedgeColour)[level]);
            block.SetFloat(Fine, floor ? look.FloorGrain[level] : 1f);
            Vector2 size = renderer.sprite.bounds.size;
            Vector3 right = renderer.transform.InverseTransformVector(Vector3.right), up = renderer.transform.InverseTransformVector(Vector3.up);
            block.SetVector(ToUv, new Vector4(right.x / size.x, right.y / size.y, up.x / size.x, up.y / size.y));
            block.SetFloat(Floor, floor ? 1f : 0f);
            block.SetFloat(Rough, look.WorstStage[level] == 3 ? .2f : .12f);
            block.SetVector(Deep, new Vector4(look.FloorLight[3], look.FloorColour[3], look.WorstStage[level] == 2 ? 1f : 0f, 0f));
            block.SetFloat(Sway, floor ? 0f : VirusTuning.I.Sway);
            renderer.SetPropertyBlock(block);
        }
        Step(true);
    }

    private static Material MaterialFor(VirusArt.Stages stages, bool floor)
    {
        if (Materials.TryGetValue(stages.Clean, out var material) && material) return material;
        material = new Material(VirusArt.I.Rot);
        material.SetTexture("_Two", stages.Two.texture);
        material.SetTexture("_Three", stages.Three.texture);
        material.SetTexture("_Four", stages.Four.texture);
        if (floor)
        {
            material.SetTexture("_TwoSoft", Soft(stages.Two.texture));
            material.SetTexture("_ThreeSoft", Soft(stages.Three.texture));
            material.SetTexture("_FourSoft", Soft(stages.Four.texture));
            Sprite icon = VirusArt.Get("rot_icon"), torn = VirusArt.Get("rot_icon_torn");
            if (icon) material.SetTexture("_Icon", icon.texture);
            if (torn) material.SetTexture("_IconTorn", torn.texture);
            material.SetVector("_HasIcon", new Vector4(icon ? 1f : 0f, torn ? 1f : 0f, 0f, 0f));
        }
        return Materials[stages.Clean] = material;
    }

    public void Heal(Vector2 world, float radius)
    {
        _lastKill = world - (Vector2)transform.position;
        Brush(world, radius, -.6f);
    }

    // Grass under a health pickup. Leaves the place of the last kill alone.
    internal void Mend(Vector2 world, float radius) => Brush(world, radius, -.6f);

    private float _cleanAt = -1f, _cleanSpeed;

    // The room is won: the grass runs from the last cut and reaches the furthest door in a fixed time.
    internal void Clean()
    {
        float furthest = 0f;
        foreach (var door in _room.DoorList)
            if (door.gameObject.activeSelf && door.HasNextRoom)
                furthest = Mathf.Max(furthest, Vector2.Distance(_lastKill, door.transform.position - transform.position));
        _cleanSpeed = Mathf.Max(6f, furthest / Mathf.Max(.1f, VirusTuning.I.Fight.DoorWave));
        _cleanAt = Time.time;
        _next = 0f;
    }

    // Seconds until the grass gets there. Zero when it has already been there, or when nothing moves.
    internal float Until(Vector2 world)
    {
        if (!enabled || _cleanAt < 0f || Juice.Motion <= 0f) return 0f;
        float way = Vector2.Distance(_lastKill, world - (Vector2)transform.position);
        return Mathf.Max(0f, _cleanAt + way / _cleanSpeed - Time.time);
    }

    public void Break(Vector2 world, float radius)
    {
        if (_room.Status != RoomStatus.cleared) Brush(world, radius, .45f);
    }

    private bool _ended;

    // One visible heave of the whole room, for bosses and cards.
    public void Pulse(float amount) => _pulse = amount;

    private void Brush(Vector2 world, float radius, float amount)
    {
        Vector2 local = world - (Vector2)transform.position + Size * .5f;
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
        {
            // On the floor whole squares of grass turn, never half of one.
            bool rim = _rim[y * W + x];
            float cx = rim ? x + .5f : x / 2 * 2 + 1f, cy = rim ? y + .5f : y / 2 * 2 + 1f;
            float distance = Vector2.Distance(local, new Vector2(cx * Size.x / W, cy * Size.y / H));
            if (distance > radius) continue;
            _local[y * W + x] = Mathf.Clamp(_local[y * W + x] + amount * (1.2f - distance / radius), -.9f, .6f);
        }
    }

    private void Update()
    {
        // The clean front keeps running behind the result window.
        float now = GameManager.Instance.IsLevelEnd ? Time.unscaledTime : Time.time;
        if (GameManager.Instance.IsLevelEnd && !_ended) { _ended = true; _next = 0f; }
        if (_moves) Move(Mathf.Clamp(now - _last, 0f, .05f));
        _last = now;
        if (now < _next) return;
        var dungeon = DungeonController.Instance;
        if (!dungeon || Vector2.Distance(Camera.main.transform.position, transform.position) > 19f) return;
        var t = VirusTuning.I;
        // The running front is drawn twice as often, or the doors would seem to open before it.
        bool runs = _cleanAt >= 0f && _cleanFront < 20f;
        _next = now + t.RotStep * (runs ? .5f : 1f);
        if (_room.Status != RoomStatus.cleared && dungeon.CurrentRoom == _room)
            _creep = Mathf.Min(t.CreepMax, _creep + t.CreepPerSecond * t.RotStep);
        else if (_room.Status == RoomStatus.cleared)
        {
            // From the place of the last kill a clean front runs through the room.
            if (_room.Role != RoomRole.Guardian && _cleanAt >= 0f) _cleanFront = Mathf.Clamp((now - _cleanAt) * _cleanSpeed, 0f, 40f);
            else _cleanFront = Mathf.Min(40f, Mathf.Max(0f, _cleanFront) + t.CleanWaveSpeed / t.BossCleanScale * t.RotStep);
        }
        _pulse = Mathf.MoveTowards(_pulse, 0, .04f);
        Step(false);
    }

    private void Step(bool instant)
    {
        var t = VirusTuning.I;
        int level = VirusTuning.LevelIndex;
        float rise = Mathf.Min(t.RiseMax[level], RunProgress.Corruption * t.RotPerCard + _creep) + _pulse;
        float floorShare = t.FloorShare[level] + rise, edgeShare = t.HedgeShare[level] + rise;
        bool cleaning = _cleanFront >= 0f && _cleanFront < 40f;
        // The border of the hedges keeps swaying a little even when nothing happens. The floor lies still.
        float sway = Mathf.Sin(Time.time * .9f) * .018f;
        for (int i = 0; i < _local.Length; i++)
        {
            bool clean = false;
            if (_cleanFront >= 0f)
            {
                int x = i % W, y = i / W;
                var cell = new Vector2((_rim[i] ? x + .5f : x / 2 * 2 + 1f) * Size.x / W, (_rim[i] ? y + .5f : y / 2 * 2 + 1f) * Size.y / H) - Size * .5f;
                clean = (cell - _lastKill).sqrMagnitude < _cleanFront * _cleanFront;
                if (clean && _local[i] > 0f) _local[i] = 0f;
            }
            // Every level has one main look and at most one neighbour of it.
            float share = _rim[i] ? edgeShare : floorShare;
            int worst = t.WorstStage[level], least = Mathf.Max(0, worst - 1);
            byte target = (byte)(_grain[i] + _local[i] + (_rim[i] ? sway : 0f) > 1f - share ? worst : least);
            // A kill close by closes a hole for a while.
            if (_deep[i] && _local[i] > -.3f) target = 3;
            // A cleaned room shows grass again, less of it the further the virus got.
            if (clean) target = (byte)(1f - _grain[i] < t.CleanShare[level] * (_room.Role == RoomRole.Guardian ? t.BossCleanScale : 1f) ? 0 : 1);
            // Nothing new breaks while the front is on its way.
            if (cleaning && target > _stage[i]) target = _stage[i];
            bool changing = target != _stage[i] && !instant;
            if (instant || Juice.Motion <= 0f) { _before[i] = target; _since[i] = -1f; }
            else if (changing)
            {
                // A square that is only cracked still shows its old look.
                bool cracked = _since[i] >= 0f && _since[i] < Crack && _stage[i] > _before[i];
                if (!cracked) _before[i] = _stage[i];
                _since[i] = cracked && target == _before[i] ? -1f : 0f;
                _moves = true;
            }
            _stage[i] = target;
            // Even tenths are settled, the extra half tenth tells the shader this cell is changing.
            byte shade = (byte)Mathf.RoundToInt((target * .3f + (changing ? .05f : 0f)) * 255f);
            _pixels[i] = Pixel(i, shade);
            if (_local[i] != 0) _local[i] = Mathf.MoveTowards(_local[i], 0, _local[i] > 0f ? .0025f : t.HealFade[level]);
        }
        _texture.SetPixels32(_pixels);
        _texture.Apply(false);
    }

    // Red: the look now. Green: how far the change is, full at rest. Blue: the look before.
    private Color32 Pixel(int i, byte shade) => new(shade, (byte)(_since[i] < 0f ? 255 : Mathf.Min(254, Mathf.RoundToInt(_since[i] / Clock * 255f))), (byte)Mathf.RoundToInt(_before[i] * .3f * 255f), 255);

    // Every frame, only while something breaks or heals.
    private void Move(float step)
    {
        _moves = false;
        for (int i = 0; i < _since.Length; i++)
        {
            if (_since[i] < 0f) continue;
            _since[i] += step;
            if (_since[i] >= (_stage[i] > _before[i] ? Gone : Mended)) { _since[i] = -1f; _before[i] = _stage[i]; }
            else _moves = true;
            _pixels[i] = Pixel(i, _pixels[i].r);
        }
        _texture.SetPixels32(_pixels);
        _texture.Apply(false);
    }

    private void OnDestroy() { if (_texture) Destroy(_texture); }
}

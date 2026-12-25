using UnityEngine;

// The floor and hedges of one room, breaking cell by cell. Kills clean a patch, damage taken breaks one.
public sealed class RoomDecay : MonoBehaviour
{
    private const int W = 36, H = 20;
    private static readonly Vector2 Size = new Vector2(18f, 10f);
    private static readonly int Grid = Shader.PropertyToID("_Grid"), RoomId = Shader.PropertyToID("_Room"), Dim = Shader.PropertyToID("_Dim"),
        ToUv = Shader.PropertyToID("_ToUv"), Sway = Shader.PropertyToID("_Sway"),
        Sat = Shader.PropertyToID("_Sat"), Fine = Shader.PropertyToID("_Fine");
    private static readonly System.Collections.Generic.Dictionary<Sprite, Material> Materials = new();

    private readonly float[] _local = new float[W * H];
    private readonly float[] _grain = new float[W * H];
    private readonly byte[] _stage = new byte[W * H];
    private readonly bool[] _rim = new bool[W * H];
    private readonly Color32[] _pixels = new Color32[W * H];
    private Texture2D _texture;
    private Room _room;
    private float _creep, _next, _pulse, _cleanFront = -1f;
    private Vector2 _lastKill;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() => Materials.Clear();

    // Order in which the cells of the floor and of the hedges break: 0 last, 1 first.
    private void Rank(bool rim)
    {
        var cells = new System.Collections.Generic.List<int>();
        for (int i = 0; i < _grain.Length; i++) if (_rim[i] == rim) cells.Add(i);
        cells.Sort((a, b) => _grain[a].CompareTo(_grain[b]));
        var rank = new float[cells.Count];
        for (int i = 0; i < cells.Count; i++) rank[i] = (i + .5f) / cells.Count;
        for (int i = 0; i < cells.Count; i++) _grain[cells[i]] = rank[i];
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
        }
        return Materials[stages.Clean] = material;
    }

    public void Heal(Vector2 world, float radius)
    {
        _lastKill = world - (Vector2)transform.position;
        Brush(world, radius, -.6f);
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
        if (now < _next) return;
        var dungeon = DungeonController.Instance;
        if (!dungeon || Vector2.Distance(Camera.main.transform.position, transform.position) > 19f) return;
        var t = VirusTuning.I;
        _next = now + t.RotStep;
        if (_room.Status != RoomStatus.cleared && dungeon.CurrentRoom == _room)
            _creep = Mathf.Min(t.CreepMax, _creep + t.CreepPerSecond * t.RotStep);
        else if (_room.Status == RoomStatus.cleared)
        {
            // From the place of the last kill a clean front runs through the room.
            float speed = t.CleanWaveSpeed / (_room.Role == RoomRole.Guardian ? t.BossCleanScale : 1f);
            _cleanFront = Mathf.Min(40f, Mathf.Max(0f, _cleanFront) + speed * t.RotStep);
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
        // The border keeps swaying a little even when nothing happens.
        float sway = Mathf.Sin(Time.time * .9f) * .018f;
        for (int i = 0; i < _local.Length; i++)
        {
            bool clean = false;
            if (_cleanFront >= 0f)
            {
                var cell = new Vector2((i % W + .5f) * Size.x / W, (i / W + .5f) * Size.y / H) - Size * .5f;
                clean = (cell - _lastKill).sqrMagnitude < _cleanFront * _cleanFront;
                if (clean && _local[i] > 0f) _local[i] = 0f;
            }
            // Every level has one main look and at most one neighbour of it.
            float share = _rim[i] ? edgeShare : floorShare;
            int worst = t.WorstStage[level], least = Mathf.Max(0, worst - 1);
            byte target = (byte)(_grain[i] + _local[i] + sway > 1f - share ? worst : least);
            // A cleaned room shows grass again, less of it the further the virus got.
            if (clean) target = (byte)(1f - _grain[i] < t.CleanShare[level] * (_room.Role == RoomRole.Guardian ? t.BossCleanScale : 1f) ? 0 : 1);
            // Nothing new breaks while the front is on its way.
            if (cleaning && target > _stage[i]) target = _stage[i];
            bool changing = target != _stage[i] && !instant;
            _stage[i] = target;
            // Even tenths are settled, the extra half tenth tells the shader this cell is changing.
            byte shade = (byte)Mathf.RoundToInt((target * .3f + (changing ? .05f : 0f)) * 255f);
            _pixels[i] = new Color32(shade, shade, shade, 255);
            if (_local[i] != 0) _local[i] = Mathf.MoveTowards(_local[i], 0, _local[i] > 0f ? .0025f : t.HealFade[level]);
        }
        _texture.SetPixels32(_pixels);
        _texture.Apply(false);
    }

    private void OnDestroy() { if (_texture) Destroy(_texture); }
}

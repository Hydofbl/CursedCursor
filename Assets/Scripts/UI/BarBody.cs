using UnityEngine;
using UnityEngine.UI;

// The body of the bar at the bottom: one long strip that a blow dents. The dent runs along it like through a sheet of tin
// and carries every part that stands on it. Only its upper edge moves.
public sealed class BarBody : MaskableGraphic
{
    private struct Dent { public float X, Depth, Age; }

    private const float Column = 16f, Tile = 512f, Speed = 1400f, Hold = .05f, Reach = 1200f;
    // How loose the bar has become, level by level: hertz and damping.
    private static readonly Vector2[] Loose = { new(5f, .6f), new(4f, .45f), new(3.2f, .35f), new(2.6f, .45f) };
    private static BarBody _instance;
    private readonly Dent[] _dents = new Dent[5];
    private Sprite _picture;
    private int _next;
    private bool _still;
    // Points the end with the health hangs down while there is little left.
    internal static float Sag;
    internal static Vector2 Spring => Loose[VirusTuning.LevelIndex];
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() { _instance = null; Sag = 0f; }

    internal static string Name(string part) => part + "_" + (VirusTuning.LevelIndex + 1);

    internal static void Attach(RectTransform bar)
    {
        var body = new GameObject("Body", typeof(RectTransform), typeof(CanvasRenderer)).AddComponent<BarBody>();
        body.gameObject.layer = bar.gameObject.layer;
        var rect = body.rectTransform;
        rect.SetParent(bar, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        rect.SetAsFirstSibling();
        body.raycastTarget = false;
        body._picture = VirusArt.Get(Name("bar_body"));
        _instance = body;
        Sag = 0f;
        // What the level has done to the bar happens before the player's eyes.
        body._breakAt = VirusTuning.LevelIndex > 0 ? Time.unscaledTime + 1.1f : 0f;
        body.Dress();
        if (InstallShow.Sealed) Seal(false);
    }

    // Only the seal stands on the bar itself. Stamped on: from the front, once too small, then right.
    private void Dress()
    {
        if (!_seal) return;
        float t = Mathf.Clamp01(_sealAge / .3f), x = rectTransform.rect.width - 290f;
        _seal.anchorMin = _seal.anchorMax = Vector2.zero;
        _seal.anchoredPosition = new Vector2(x, 44f - At(x));
        _seal.localScale = Vector3.one * (t < .4f ? Mathf.Lerp(2f, .86f, t * t / .16f) : Mathf.Lerp(.86f, 1f, (t - .4f) / .6f));
        _seal.localRotation = Quaternion.Euler(0f, 0f, -11f);
    }

    // A blow for the whole bar.
    internal static void Middle(float depth) { if (_instance) Hit(_instance.rectTransform.rect.width * .5f, depth); }

    // The seal of whoever owns this computer now.
    private RectTransform _seal;
    private float _sealAge, _breakAt;
    internal static void Seal(bool fresh)
    {
        if (!_instance || _instance._seal) return;
        var seal = _instance._seal = UiKit.Box(_instance.transform, "Seal", 0, 0, 0, 0, Color.clear);
        UiKit.Picture(seal, "Face", 0, 0, 56, 56, VirusArt.Get("hans icon"));
        _instance._sealAge = fresh ? 0f : 9f;
        _instance.Dress();
    }

    // x: points from the left end. depth: points it is pressed in.
    internal static void Hit(float x, float depth)
    {
        if (!_instance || Juice.Motion <= 0f) return;
        _instance._dents[_instance._next] = new Dent { X = x, Depth = depth, Age = .0001f };
        _instance._next = (_instance._next + 1) % _instance._dents.Length;
    }

    // How far the bar is pressed in there right now.
    internal static float At(float x)
    {
        if (!_instance) return 0f;
        float sum = Sag * Mathf.Exp(-x * x / (420f * 420f));
        var spring = Spring;
        float w = spring.x * Mathf.PI * 2f;
        foreach (var dent in _instance._dents)
        {
            if (dent.Age <= 0f) continue;
            float far = Mathf.Abs(x - dent.X), t = dent.Age - far / Speed;
            if (t <= 0f) continue;
            float wave = t < Hold ? Mathf.Sin(t / Hold * Mathf.PI * .5f)
                : Mathf.Exp(-spring.y * w * (t - Hold)) * Mathf.Cos(w * Mathf.Sqrt(1f - spring.y * spring.y) * (t - Hold));
            sum += dent.Depth * wave * Mathf.Exp(-far / Reach) * (far < 230f ? 1f : .6f);
        }
        return Mathf.Clamp(sum, -14f, 60f);
    }

    public override Texture mainTexture => _picture ? _picture.texture : s_WhiteTexture;

    private void Update()
    {
        bool any = Sag > .05f;
        if (_seal && _sealAge < 1f) { _sealAge += Time.unscaledDeltaTime; any = true; }
        if (_breakAt > 0f && Time.unscaledTime > _breakAt)
        {
            _breakAt = 0f;
            Hit(rectTransform.rect.width * .7f, 8f + 5f * VirusTuning.LevelIndex);
            Sfx.Play(Sound.Thud, .5f, .7f);
        }
        for (int i = 0; i < _dents.Length; i++)
        {
            if (_dents[i].Age <= 0f) continue;
            _dents[i].Age += Time.unscaledDeltaTime;
            if (_dents[i].Age > 3f) _dents[i].Age = 0f; else any = true;
        }
        if (!any && _still) return;
        _still = !any;
        SetVerticesDirty();
        Dress();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        var area = GetPixelAdjustedRect();
        var uv = _picture ? UnityEngine.Sprites.DataUtility.GetOuterUV(_picture) : new Vector4(0, 0, 1, 1);
        int n = Mathf.CeilToInt(area.width / Column);
        for (int i = 0; i < n; i++)
        {
            float left = i * Column, right = left + Column, u = Mathf.Repeat(left, Tile) / Tile;
            float u0 = Mathf.Lerp(uv.x, uv.z, u), u1 = Mathf.Lerp(uv.x, uv.z, u + Column / Tile);
            int first = mesh.currentVertCount;
            mesh.AddVert(new Vector3(area.xMin + left, area.yMin), color, new Vector2(u0, uv.y));
            mesh.AddVert(new Vector3(area.xMin + left, area.yMax - At(left)), color, new Vector2(u0, uv.w));
            mesh.AddVert(new Vector3(area.xMin + right, area.yMax - At(right)), color, new Vector2(u1, uv.w));
            mesh.AddVert(new Vector3(area.xMin + right, area.yMin), color, new Vector2(u1, uv.y));
            mesh.AddTriangle(first, first + 1, first + 2);
            mesh.AddTriangle(first + 2, first + 3, first);
        }
    }
}

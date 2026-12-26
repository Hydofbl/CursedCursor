using UnityEngine;

// One print for the photograph, contact icon and hunter. All coordinates start at the top left.
public static class ShadowArt
{
    private static Sprite _shadow, _corners, _path;
    // Her head as a flat shadow, one unit wide. The shape below is only for a project without the drawing.
    public static Sprite Sprite => _shadow ? _shadow : _shadow = VirusArt.Get("shadow_head") is { } drawn
        ? UnityEngine.Sprite.Create(drawn.texture, drawn.rect, Vector2.one * .5f, drawn.rect.width, 0, SpriteMeshType.FullRect)
        : Draw("Photograph shadow", 128, ShadowPixel);
    internal static Sprite Corners => _corners ? _corners : _corners = Draw("Copy corners", 64, CornerPixel);
    internal static Sprite Path => _path ? _path : _path = Draw("Return path", 32, PathPixel);

    // The tilted outline from the concept board, including the missing strip on the right.
    private static readonly Vector2Int[] Outline =
    {
        new(4, 31), new(49, 8), new(99, 5), new(110, 29), new(85, 34),
        new(88, 51), new(118, 44), new(118, 80), new(101, 93), new(112, 116),
        new(41, 123), new(43, 101), new(22, 93)
    };

    private static Color32 ShadowPixel(int x, int y)
    {
        // Keep the two coloured fringes confined to the eye, even on the smallest avatar.
        int eye = y - 61 + (x - 27) / 5;
        if (x >= 27 && x < 66 && eye >= -2 && eye < 8)
        {
            if (eye < 0) return new Color32(162, 74, 244, 255);
            if (eye >= 6) return new Color32(149, 232, 230, 255);
            return new Color32(241, 255, 255, 255);
        }

        bool inside = false;
        Vector2Int a = Outline[Outline.Length - 1];
        foreach (var b in Outline)
        {
            if ((a.y > y) != (b.y > y) && x < a.x + (float)(y - a.y) * (b.x - a.x) / (b.y - a.y))
                inside = !inside;
            a = b;
        }
        return inside ? new Color32(7, 5, 23, 255) : default;
    }

    private static readonly Color32 Ink = new(17, 17, 17, 255);
    private static readonly Color32 Light = new(255, 255, 255, 255);

    private static Color32 CornerPixel(int x, int y)
    {
        // Opposite pairs leave the glyph and the attack direction unobstructed.
        if (x > 31) { x = 63 - x; y = 63 - y; }
        int edge = Mathf.Min(x, y);
        int end = Mathf.Max(x, y);
        if (edge >= 1 && edge <= 4 && end <= 17)
            return (edge == 2 || edge == 3) && end < 17 ? Light : Ink;
        if (edge >= 7 && edge <= 10 && end <= 20)
            return (edge == 8 || edge == 9) && end < 20 ? Light : Ink;
        return default;
    }

    private static Color32 PathPixel(int x, int y)
    {
        int edge = Mathf.Min(y, 31 - y);
        if (edge < 2 || edge > 11) return default;
        if (edge < 4 || edge > 9) return Ink;
        return y < 16 ? Color32.Lerp(new Color32(162, 74, 244, 255), Light, x / 31f) : Light;
    }

    private static Sprite Draw(string name, int size, System.Func<int, int, Color32> sample)
    {
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
            pixels[(size - 1 - y) * size + x] = sample(x, y);

        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = name, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear
        };
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        var sprite = UnityEngine.Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * .5f,
            size, 0, SpriteMeshType.FullRect);
        sprite.name = name;
        return sprite;
    }
}

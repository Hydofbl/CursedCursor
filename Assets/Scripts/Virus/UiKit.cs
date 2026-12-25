using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The building blocks of every window made in code. Frames are cut from the artist's own XP windows.
internal static class UiKit
{
    internal static readonly Color32 Ink = new(19, 38, 78, 255), Paper = new(242, 241, 228, 255), Price = new(74, 20, 112, 255),
        PriceBack = new(234, 223, 251, 255), Dark = new(10, 0, 20, 255), Virus = new(163, 73, 245, 255), Ring = new(240, 160, 40, 255);

    private static readonly Dictionary<string, Sprite> Cut = new(System.StringComparer.Ordinal);
    private static Sprite _round;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() { Cut.Clear(); _round = null; }

    internal static RectTransform Box(Transform parent, string name, float x, float y, float w, float h, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image)) { layer = parent.gameObject.layer };
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(w, h);
        rect.anchoredPosition = new Vector2(x, y);
        var image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return rect;
    }

    internal static Image Picture(Transform parent, string name, float x, float y, float w, float h, Sprite sprite)
    {
        var image = Box(parent, name, x, y, w, h, Color.white).GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        // Never a white box where a drawing is missing.
        image.enabled = sprite;
        return image;
    }

    // border: left, bottom, right, top in pixels of the drawing. scale: drawn size of those pixels.
    internal static Sprite Sliced(string name, Vector4 border, float scale)
    {
        string key = name + scale.ToString(System.Globalization.CultureInfo.InvariantCulture) + "/" + border.w.ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (Cut.TryGetValue(key, out var made) && made) return made;
        var source = VirusArt.Get(name);
        if (!source) return null;
        return Cut[key] = Sprite.Create(source.texture, source.rect, new Vector2(.5f, .5f), 100f / scale, 0, SpriteMeshType.FullRect, border);
    }

    internal static readonly Vector4 FrameBorder = new(70, 60, 70, 122);

    // A window with its paper. The title bar is 122 * scale high.
    internal static Image Window(Transform parent, string name, float x, float y, float w, float h, string frame, float scale, Color paper)
    {
        var border = FrameBorder;
        if (frame == "menu_frame")
        {
            // This drawing has scroll bars at the right and at the bottom. The window grows by them, its content stays.
            float bar = 110f * scale, low = 40f * scale;
            w += bar; x += bar * .5f; h += low; y -= low * .5f;
            // Only a tall window has room for the arrows of the bar.
            border = h > 400f * scale ? new Vector4(70, 140, 130, 195) : new Vector4(70, 60, 130, 122);
        }
        var root = Box(parent, name, x, y, w, h, Color.white);
        float side = 14f * scale, top = 118f * scale;
        Round(root, "Paper", 0, (side - top) * .5f, w - side * 2f, h - side - top, 24f * scale, paper);
        var image = root.GetComponent<Image>();
        image.sprite = Sliced(frame, border, scale);
        image.type = Image.Type.Sliced;
        // Drawn over the paper, with an open middle.
        image.enabled = false;
        var chrome = Box(root, "Frame", 0, 0, w, h, Color.white).GetComponent<Image>();
        chrome.sprite = image.sprite;
        chrome.type = Image.Type.Sliced;
        chrome.fillCenter = false;
        return chrome;
    }

    internal static RectTransform Round(Transform parent, string name, float x, float y, float w, float h, float radius, Color color)
    {
        var rect = Box(parent, name, x, y, w, h, color);
        var image = rect.GetComponent<Image>();
        image.sprite = Corner();
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 32f / Mathf.Max(1f, radius);
        return rect;
    }

    private static Sprite Corner()
    {
        if (_round) return _round;
        const int size = 72, radius = 32;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
        var pixels = new Color32[size * size];
        for (int i = 0; i < pixels.Length; i++)
        {
            float px = i % size + .5f, py = i / size + .5f;
            var inner = new Vector2(Mathf.Clamp(px, radius, size - radius), Mathf.Clamp(py, radius, size - radius));
            float cover = Mathf.Clamp01(radius + .5f - Vector2.Distance(inner, new Vector2(px, py)));
            pixels[i] = new Color32(255, 255, 255, (byte)(cover * 255f));
        }
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        return _round = Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * .5f, 100, 0, SpriteMeshType.FullRect, Vector4.one * radius);
    }

    // Windows inside a level wear the frame of that level.
    internal static string LevelFrame => VirusTuning.LevelIndex switch
        { 0 => "mini frame", 1 => "ds_literally bos frame", 2 => "ds_mini frame", _ => "menu_frame" };
    internal static Color LevelTitle => VirusTuning.LevelIndex == 1 ? Dark : Color.white;

    // The painted green plate: the one main action of a screen.
    internal static Button PlateButton(Transform parent, TMP_FontAsset font, string name, float x, float y, float w, float h, string caption)
    {
        var border = new Vector4(48, 52, 48, 44);
        var plate = Box(parent, name, x, y, w, h, Color.white).GetComponent<Image>();
        plate.sprite = Sliced("play_plate", border, 1f);
        if (!plate.sprite) plate.color = new Color32(30, 122, 30, 255);
        plate.type = Image.Type.Sliced;
        plate.raycastTarget = true;
        var button = plate.gameObject.AddComponent<Button>();
        button.targetGraphic = plate;
        button.transition = Selectable.Transition.SpriteSwap;
        var lit = Sliced("play_plate_hover", border, 1f);
        button.spriteState = new SpriteState { highlightedSprite = lit, selectedSprite = lit, pressedSprite = Sliced("play_plate_pressed", border, 1f) };
        var label = Label(plate.transform, font, "<b>" + caption + "</b>", 0, 2, w - 40, h - 14, 38, Color.white, TextAlignmentOptions.Center);
        label.enableAutoSizing = true;
        label.fontSizeMax = 38;
        label.fontSizeMin = 28;
        Juice.Add(plate.transform, 0f, .008f);
        return button;
    }

    // The artist's XP button in its four states.
    internal static Button XpButton(Transform parent, TMP_FontAsset font, string name, float x, float y, float w, float h, string caption, float size = 28f)
    {
        var border = new Vector4(10, 10, 10, 10);
        var face = Box(parent, name, x, y, w, h, Color.white).GetComponent<Image>();
        face.sprite = Sliced("xp button", border, 1f);
        face.type = Image.Type.Sliced;
        face.raycastTarget = true;
        var button = face.gameObject.AddComponent<Button>();
        button.targetGraphic = face;
        button.transition = Selectable.Transition.SpriteSwap;
        var hover = Sliced("xp button hover", border, 1f);
        button.spriteState = new SpriteState { highlightedSprite = hover, selectedSprite = hover,
            pressedSprite = Sliced("xp button pressed", border, 1f), disabledSprite = Sliced("xp button disabled", border, 1f) };
        Label(face.transform, font, caption, 0, 0, w - 24, h - 8, size, Ink, TextAlignmentOptions.Center);
        return button;
    }

    // Wraps instead of shrinking.
    internal static TMP_Text Label(Transform parent, TMP_FontAsset font, string text, float x, float y, float w, float h,
        float size, Color color, TextAlignmentOptions align)
    {
        var label = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        label.gameObject.layer = parent.gameObject.layer;
        label.rectTransform.SetParent(parent, false);
        label.rectTransform.anchoredPosition = new Vector2(x, y);
        label.rectTransform.sizeDelta = new Vector2(w, h);
        label.font = font;
        label.alignment = align;
        label.color = color;
        label.fontSize = size;
        label.raycastTarget = false;
        label.text = text;
        return label;
    }

    // Numbers follow the player's language.
    internal static string Number(float value) => value.ToString("0.##",
        System.Globalization.CultureInfo.GetCultureInfo(Localization.Language == Language.Turkish ? "tr-TR" : "en-US"));
}

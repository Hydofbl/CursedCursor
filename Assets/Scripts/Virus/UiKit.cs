using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The building blocks of every window made in code. Frames are cut from the artist's own XP windows.
internal static class UiKit
{
    internal static readonly Color32 Ink = new(17, 17, 17, 255), Paper = new(236, 233, 216, 255), Edge = new(127, 157, 185, 255),
        Dark = new(10, 0, 20, 255), Virus = new(163, 73, 245, 255), Ring = new(240, 160, 40, 255), Well = new(20, 10, 36, 255),
        CurseBack = new(42, 15, 69, 255), CurseInk = new(217, 184, 255, 255), Hint = new(255, 255, 225, 255);

    private static readonly Dictionary<string, Sprite> Cut = new(System.StringComparer.Ordinal);
    private static readonly Dictionary<TMP_FontAsset, TMP_FontAsset> Cuts = new();
    private static Sprite _round;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() { Cut.Clear(); Cuts.Clear(); _round = null; }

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
        // The recolouring of the purple one left a green edge. This copy is clean.
        var source = VirusArt.Get(name == "ds_mini frame" ? "frame_purple" : name);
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

    // A part of the bar at the bottom, in the look of this level. The drawings are twice as large as they are shown.
    internal static Image Part(Transform parent, string name, float x, float y, float w, float h, string part, bool round = false)
    {
        // What can stand crooked has a clear edge around it, so its line is smooth.
        float clear = part is "bar_up" or "bar_down" or "bar_health" ? 4f : 0f;
        var image = Box(parent, name, x, y, w + clear, h + clear, Color.white).GetComponent<Image>();
        Dress(image, part, round);
        return image;
    }

    internal static void Dress(Image image, string part, bool round = false)
    {
        image.sprite = Sliced(BarBody.Name(part), round ? new Vector4(32, 32, 84, 32) : new Vector4(32, 32, 32, 32), .5f);
        image.type = Image.Type.Sliced;
        if (!image.sprite) image.color = Well;
    }

    // Hansette holding on to an edge from behind. Her body goes behind the thing, her fingers in front of it.
    // The edge runs through both pictures at the same height: .309 of the size below their middle.
    internal const float HoldEdge = .309f;
    internal static (RectTransform Body, RectTransform Hands) Holder(Transform back, Transform front, float size)
    {
        var picture = VirusArt.Get("hans_hold");
        var body = Picture(back, "Hansette", 0, 0, size, size, picture).rectTransform;
        var hands = Box(front, "Fingers", 0, 0, size, size, Color.clear);
        if (!picture) return (body, hands);
        const float wide = .25f, high = .2656f;
        float w = picture.texture.width, h = picture.texture.height;
        for (int i = 0; i < 2; i++)
        {
            string key = "hans_hold/" + i;
            if (!Cut.TryGetValue(key, out var hand) || !hand)
                hand = Cut[key] = Sprite.Create(picture.texture, new Rect(i * (1f - wide) * w, 0f, wide * w, high * h), Vector2.one * .5f);
            Picture(hands, "Hand", (i == 0 ? -.375f : .375f) * size, (high - 1f) * .5f * size, wide * size, high * size, hand);
        }
        return (body, hands);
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

    // The same corner for windows that stand in the room. radius: units.
    internal static Sprite Corner(float radius)
    {
        string key = "corner/" + radius.ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (Cut.TryGetValue(key, out var made) && made) return made;
        var whole = Corner();
        return Cut[key] = Sprite.Create(whole.texture, whole.rect, Vector2.one * .5f, 32f / Mathf.Max(.01f, radius), 0, SpriteMeshType.FullRect, whole.border);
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
    internal static Button PlateButton(Transform parent, TMP_FontAsset font, string name, float x, float y, float w, float h, string caption, float scale = 1f)
    {
        var border = new Vector4(48, 52, 48, 44);
        var plate = Box(parent, name, x, y, w, h, Color.white).GetComponent<Image>();
        plate.sprite = Sliced("play_plate", border, scale);
        if (!plate.sprite) plate.color = new Color32(30, 122, 30, 255);
        plate.type = Image.Type.Sliced;
        plate.raycastTarget = true;
        var button = plate.gameObject.AddComponent<Button>();
        button.targetGraphic = plate;
        button.transition = Selectable.Transition.SpriteSwap;
        var lit = Sliced("play_plate_hover", border, scale);
        button.spriteState = new SpriteState { highlightedSprite = lit, selectedSprite = lit, pressedSprite = Sliced("play_plate_pressed", border, scale) };
        var label = Title(plate.transform, font, caption, 0, 2, w - 40, h - 14, 38, Color.white, TextAlignmentOptions.Center);
        Fit(label, 28);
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
        Fit(Label(face.transform, font, caption, 0, 0, w - 24, h - 8, size, Ink, TextAlignmentOptions.Center), size * .85f);
        return button;
    }

    // ------------------------------------------------ two voices: regular for text, bold for titles

    private static TMP_FontAsset BoldOf(TMP_FontAsset font) => font.fontWeightTable is { Length: > 7 } cuts ? cuts[7].regularTypeface : null;

    // The regular cut of a family. Its <b> draws the real bold letters, the <b> of a bold cut only swells them.
    internal static TMP_FontAsset Body(TMP_FontAsset font)
    {
        if (!font || BoldOf(font)) return font;
        if (Cuts.TryGetValue(font, out var known) && known) return known;
        var body = font;
        foreach (var other in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
            if (other != font && BoldOf(other) == font) { body = other; break; }
        return Cuts[font] = body;
    }

    // The real bold cut. Never put <b> or FontStyles.Bold on top of it.
    internal static TMP_FontAsset Head(TMP_FontAsset font)
    {
        var bold = font ? BoldOf(font) : null;
        return bold ? bold : font;
    }

    // Wraps instead of shrinking.
    internal static TMP_Text Label(Transform parent, TMP_FontAsset font, string text, float x, float y, float w, float h,
        float size, Color color, TextAlignmentOptions align) => Write(parent, Body(font), text, x, y, w, h, size, color, align);

    internal static TMP_Text Title(Transform parent, TMP_FontAsset font, string text, float x, float y, float w, float h,
        float size, Color color, TextAlignmentOptions align) => Write(parent, Head(font), text, x, y, w, h, size, color, align);

    // Shrinks down to the given size when a translation is too long.
    internal static TMP_Text Fit(TMP_Text label, float smallest)
    {
        label.fontSizeMax = label.fontSize;
        label.fontSizeMin = smallest;
        label.enableAutoSizing = true;
        return label;
    }

    // The yellow hint box of the old desktop. Grows with its text, also when the text changes later.
    // It hangs from its upper left corner.
    internal static RectTransform Tip(Transform parent, TMP_FontAsset font, string text)
    {
        var tip = Box(parent, "Tip", 0, 0, 10, 10, Color.black);
        tip.pivot = new Vector2(0f, 1f);
        Stack(tip, 1, 1);
        var fit = tip.gameObject.AddComponent<ContentSizeFitter>();
        fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var paper = Box(tip, "Paper", 0, 0, 10, 10, Hint);
        Stack(paper, 10, 5);
        Label(paper, font, text, 0, 0, 10, 10, 24, Ink, TextAlignmentOptions.Left).textWrappingMode = TextWrappingModes.NoWrap;
        LayoutRebuilder.ForceRebuildLayoutImmediate(tip);
        return tip;
    }

    private static void Stack(RectTransform box, int side, int top)
    {
        var group = box.gameObject.AddComponent<HorizontalLayoutGroup>();
        group.padding = new RectOffset(side, side, top, top);
        group.childControlWidth = group.childControlHeight = true;
        group.childForceExpandWidth = group.childForceExpandHeight = true;
    }

    private static TMP_Text Write(Transform parent, TMP_FontAsset font, string text, float x, float y, float w, float h,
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

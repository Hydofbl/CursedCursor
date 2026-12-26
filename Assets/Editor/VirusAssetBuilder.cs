using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Imports the virus drawings and fills the lookup assets. Run again after changing a sprite.
public static class VirusAssetBuilder
{
    private const string Drawings = "Assets/Sprites/Virus", Home = "Assets/Scripts/Virus/Resources", Ingame = "Assets/Sprites/ingame";

    // Left, bottom, right, top in pixels.
    private static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4>
    { ["fx_select"] = new Vector4(12, 12, 12, 12),
        ["block_frame"] = new Vector4(64, 64, 96, 92), ["block_folder"] = new Vector4(100, 90, 112, 216), ["play_plate"] = new Vector4(100, 60, 100, 60),
        ["ad_frame_dash"] = new Vector4(64, 64, 64, 64)
    };

    [MenuItem("Cursed Cursor/Rebuild Virus Assets")]
    public static void Rebuild()
    {
        // All in one go, and only what has other settings than it should have.
        AssetDatabase.StartAssetEditing();
        try { foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Drawings })) Import(AssetDatabase.GUIDToAssetPath(guid)); }
        finally { AssetDatabase.StopAssetEditing(); }

        // Tick, Pop, Cut, Bought, Swoosh, Door, Thud, Death, Message, Curse, Hurt
        var bank = Asset<SoundBank>(Home + "/SoundBank.asset");
        bank.Clips = new[] { "Windows Navigation Start.wav", "Effects/Projectile Throw.wav", "Effects/Cursor Attack 2.wav", "Effects/Upgrade Bought.wav", "Effects/Enemy Dash.wav",
            "Effects/Door Open.wav", "Effects/Door Open.wav", "Effects/Enemy Death.wav", "msn-sound_1.mp3", "Windows XP Shutdown.mp3", "Effects/Cursor Hit.wav" }
            .Select(n => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/" + n)).ToArray();
        EditorUtility.SetDirty(bank);

        var art = Asset<VirusArt>(Home + "/VirusArt.asset");
        // The artist's own window parts are looked up by name as well. The originals are not changed.
        var shell = new[] { "mini frame", "literally bos frame", "msn notification", "msn icon", "uyari icon", "xp button", "xp button hover", "xp button pressed",
            "xp button disabled", "hans icon", "upgrade hans", "uwu hans anime", "X BUT", "checkbox", "checkbox check", "taskbar button", "notepad icon" }.Select(n => "Assets/Sprites/Windows/" + n + ".png")
            .Concat(new[] { "ds_mini frame", "ds_literally bos frame", "ds_menu frame" }.Select(n => "Assets/Sprites/Windows/distorted windows/" + n + ".png"));
        art.Sprites = AssetDatabase.FindAssets("t:Sprite", new[] { Drawings }).Select(AssetDatabase.GUIDToAssetPath).Concat(shell)
            .Select(AssetDatabase.LoadAssetAtPath<Sprite>).Where(x => x).ToArray();
        var named = new Dictionary<string, Sprite>();
        foreach (string guid in AssetDatabase.FindAssets("t:Sprite", new[] { Ingame }))
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guid));
            if (sprite) named[sprite.name] = sprite;
        }
        var walls = new[] { "grass bg", "up_door", "down_door", "left_door", "right_door", "left_up_wall", "left_down_wall", "right_up_wall", "right_down_wall",
            "left_left_up_wall", "left_left_down_wall", "right_right_up_wall", "right_right_down_wall" };
        art.Surfaces = walls.Select(n => Stage(named, n)).ToArray();
        art.Heads = new[] { "ataberk_enemy", "batuhan_enemy", "enemydora", "tunca_enemy" }.Select(n => Stage(named, n)).ToArray();
        // Level 4 has its own small heads, four on one sheet, in another order.
        var last = LastHeads();
        for (int i = 0; i < 4; i++) art.Heads[i].Four = last[new[] { 0, 3, 2, 1 }[i]];
        art.HansetteBroken = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Windows/ds_uwu hans anime.png");
        art.Pointer = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ingame/cursor.png");
        art.Serif = Serif();
        art.Rot = Shader.Find("Cursed Cursor/Rot");
        art.ScreenRot = Resources.Load<Shader>("ScreenRot");
        EditorUtility.SetDirty(art);
        EditorUtility.SetDirty(Asset<VirusTuning>(Home + "/VirusTuning.asset"));

        Shop();
        ScreenPass(art.ScreenRot);
        AssetDatabase.SaveAssets();
        Debug.Log($"Virus assets: {art.Sprites.Length} sprites, {art.Surfaces.Count(Full)}/{walls.Length} surfaces, {art.Heads.Count(h => h.Clean && h.Two && h.Three)}/4 heads, " +
            $"pointer {(bool)art.Pointer}, broken Hansette {(bool)art.HansetteBroken}, shaders {(bool)art.Rot} {(bool)art.ScreenRot}");
    }

    // Only the cutting changes: a stray spot left of the first head stays out. The picture is not touched.
    private static Sprite[] LastHeads()
    {
        const string path = Ingame + "/sv4/distorted enemies/sv4_pixelated_enemy_export.png", first = "sv4_pixelated_enemy_export_0";
        var factory = new UnityEditor.U2D.Sprites.SpriteDataProviderFactories();
        factory.Init();
        var data = factory.GetSpriteEditorDataProviderFromObject(AssetImporter.GetAtPath(path));
        data.InitSpriteEditorDataProvider();
        var rects = data.GetSpriteRects();
        var head = System.Array.Find(rects, r => r.name == first);
        if (head.rect.x < 14f)
        {
            head.rect = new Rect(14, 80, 36, 40);
            data.SetSpriteRects(rects);
            data.Apply();
            ((AssetImporter)data.targetObject).SaveAndReimport();
        }
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().OrderBy(x => x.name, System.StringComparer.Ordinal).ToArray();
    }

    private static bool Full(VirusArt.Stages s) => s.Clean && s.Two && s.Three && s.Four;

    private static VirusArt.Stages Stage(Dictionary<string, Sprite> named, string name)
    {
        Sprite Find(string prefix) => named.TryGetValue(prefix + name, out var s) ? s :
            name == "grass bg" && named.TryGetValue(prefix + "bg", out s) ? s : null;
        return new VirusArt.Stages { Clean = Find(""), Two = Find("sv2_"), Three = Find("sv3_"), Four = Find("sv4_") };
    }

    private static T Asset<T>(string path) where T : ScriptableObject
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset) return asset;
        AssetDatabase.CreateAsset(asset = ScriptableObject.CreateInstance<T>(), path);
        return asset;
    }

    // Liberation Serif Bold (open licence): the voice of a missing file.
    private static TMPro.TMP_FontAsset Serif()
    {
        const string path = Home + "/LiberationSerif-Bold SDF.asset";
        var made = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(path);
        if (made) return made;
        var font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/LiberationSerif-Bold.ttf");
        if (!font) return null;
        made = TMPro.TMP_FontAsset.CreateFontAsset(font, 90, 9, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024);
        AssetDatabase.CreateAsset(made, path);
        made.atlasTexture.name = "Atlas";
        made.material.name = "Material";
        AssetDatabase.AddObjectToAsset(made.atlasTexture, made);
        AssetDatabase.AddObjectToAsset(made.material, made);
        return made;
    }

    private static void Import(string path)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        string name = Path.GetFileNameWithoutExtension(path), before = EditorJsonUtility.ToJson(importer);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        bool flat = path.Contains("/Interface/");
        // The lines around the heads share the canvas of the heads.
        bool line = path.Contains("/Heads/");
        importer.spritePixelsPerUnit = line ? 1250 : flat || name == "cursor_rim" ? 100 : name == "solid" ? 32 : 256;
        if (line) importer.maxTextureSize = 512;
        // Parts of level 4 stand in hard blocks like the heads they belong to.
        bool blocks = name.Contains("_px", System.StringComparison.Ordinal);
        importer.filterMode = blocks ? FilterMode.Point : FilterMode.Bilinear;
        importer.mipmapEnabled = !blocks;
        // Masks are numbers, not colours.
        bool mask = name.StartsWith("wear_mask", System.StringComparison.Ordinal);
        importer.sRGBTexture = !mask;
        importer.alphaIsTransparency = !mask;
        importer.textureCompression = mask || blocks ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.wrapMode = mask || name.StartsWith("hazard", System.StringComparison.Ordinal) ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        importer.spriteBorder = Borders.TryGetValue(name, out var border) ? border : Vector4.zero;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        settings.spriteGenerateFallbackPhysicsShape = false;
        importer.SetTextureSettings(settings);
        if (EditorJsonUtility.ToJson(importer) != before) importer.SaveAndReimport();
    }

    // The desktop shop reads its list from Resources. The scene keeps its reference when the asset moves.
    private static void Shop()
    {
        const string old = "Assets/ScriptableObjects/UpgradeData.asset", now = "Assets/Resources/UpgradeData.asset";
        if (!AssetDatabase.LoadAssetAtPath<UpgradeData>(now)) AssetDatabase.MoveAsset(old, now);
        var data = AssetDatabase.LoadAssetAtPath<UpgradeData>(now);
        if (data.Upgrades.Length >= 6) return;
        data.Upgrades = new[]
        {
            new Upgrade { Type = UpgradeType.Damage, TitleKey = "shop.damage", AmountPerLevel = 5, Prices = new[] { 150, 400, 800, 1400 } },
            new Upgrade { Type = UpgradeType.Health, TitleKey = "shop.health", AmountPerLevel = 25, Prices = new[] { 150, 350, 700, 1200 } },
            new Upgrade { Type = UpgradeType.CoinGain, TitleKey = "shop.coin_gain", AmountPerLevel = 20, Prices = new[] { 200, 450, 900 } },
            new Upgrade { Type = UpgradeType.Reroll, TitleKey = "shop.reroll", AmountPerLevel = 1, Prices = new[] { 250, 600 } },
            new Upgrade { Type = UpgradeType.Restore, TitleKey = "shop.restore", AmountPerLevel = 1, Prices = new[] { 900 } },
            new Upgrade { Type = UpgradeType.Admin, TitleKey = "shop.admin", AmountPerLevel = 1, Prices = new[] { 1200 } }
        };
        EditorUtility.SetDirty(data);
    }

    // One full-screen pass that does nothing until Glitch turns it on.
    private static void ScreenPass(Shader shader)
    {
        const string path = Home + "/ScreenRot.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!material) AssetDatabase.CreateAsset(material = new Material(shader), path);
        var renderer = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>("Assets/Settings/Renderer2D.asset");
        if (renderer.rendererFeatures.Any(f => f && f.name == "Screen Rot")) return;
        var feature = ScriptableObject.CreateInstance<FullScreenPassRendererFeature>();
        feature.name = "Screen Rot";
        feature.passMaterial = material;
        feature.fetchColorBuffer = true;
        feature.injectionPoint = FullScreenPassRendererFeature.InjectionPoint.AfterRenderingPostProcessing;
        AssetDatabase.AddObjectToAsset(feature, renderer);
        AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out string _, out long id);
        var so = new SerializedObject(renderer);
        var list = so.FindProperty("m_RendererFeatures");
        list.arraySize++;
        list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = feature;
        var map = so.FindProperty("m_RendererFeatureMap");
        map.arraySize++;
        map.GetArrayElementAtIndex(map.arraySize - 1).longValue = id;
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(renderer);
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

// Lookup for the virus drawings and for the three broken versions of every hand-drawn sprite.
// Filled by the editor menu "Cursed Cursor/Rebuild Virus Assets".
public sealed class VirusArt : ScriptableObject
{
    [Serializable]
    public class Stages
    {
        public Sprite Clean, Two, Three, Four;
        public bool Has(Sprite sprite) => sprite && (sprite == Clean || sprite == Two || sprite == Three || sprite == Four);
    }

    public Sprite[] Sprites;
    public Stages[] Surfaces;
    public Stages[] Heads;
    public Sprite HansetteBroken;
    public Sprite Pointer;
    public TMPro.TMP_FontAsset Serif;
    public Shader Rot, ScreenRot;

    private Dictionary<string, Sprite> _byName;
    private static VirusArt _instance;
    public static VirusArt I => _instance ? _instance : _instance = Resources.Load<VirusArt>("VirusArt");

    public static Sprite Get(string name)
    {
        if (!I) return null;
        if (I._byName == null)
        {
            I._byName = new Dictionary<string, Sprite>(StringComparer.Ordinal);
            foreach (var sprite in I.Sprites) if (sprite) I._byName[sprite.name] = sprite;
        }
        return I._byName.TryGetValue(name, out var found) ? found : null;
    }

    // From level 2 on the floor is dark and noisy, so everything that acts wears a white rim.
    public static Sprite Actor(string name) => (VirusTuning.LevelIndex > 0 ? Get(name + "_r") : null) ?? Get(name);

    public static Stages Surface(Sprite sprite) => I ? Array.Find(I.Surfaces, s => s.Has(sprite)) : null;
    public static Stages Head(Sprite sprite) => I ? Array.Find(I.Heads, s => s.Has(sprite)) : null;
}

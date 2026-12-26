using UnityEngine;

// One scene, one hand: whatever is drawn into a room carries the grain and the tired colours of the heads of that level.
// White rims and warnings stay white, and the red that hurts stays red.
internal static class Grain
{
    // Still grain of levels 1 to 4, measured on the heads.
    internal static readonly float[] Levels = { 0f, .06f, .035f, .04f };
    private static Material _skin;
    private static int _level = -1;

    // Null on the first level, where everything is clean.
    internal static Material Skin
    {
        get
        {
            int level = VirusTuning.LevelIndex;
            if (level <= 0) return null;
            if (_skin && _level == level) return _skin;
            var shader = Resources.Load<Shader>("Wear");
            if (!shader) return null;
            if (!_skin) _skin = new Material(shader) { hideFlags = HideFlags.DontSave };
            _level = level;
            _skin.SetFloat("_Level", level);
            // The heads of the last level are pixel drawings without grain, so nothing beside them has any.
            _skin.SetFloat("_Grain", level == 3 ? 0f : Levels[level]);
            _skin.SetFloat("_Keep", 1f);
            return _skin;
        }
    }

    internal static SpriteRenderer On(SpriteRenderer view)
    {
        if (Skin is { } skin) view.sharedMaterial = skin;
        return view;
    }
}

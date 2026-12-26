using UnityEditor;
using UnityEngine;

// Records numbered frames with a fixed clock, so motion can be judged picture by picture.
[InitializeOnLoad]
public static class Filmstrip
{
    private static string _name;
    private static int _left, _every, _count, _frame = -1;

    private const string Pending = "CursedCursor.Film";

    static Filmstrip() => EditorApplication.update += Tick;

    // Starts with the first frame of the next Play. "name|seconds|every"
    public static void OnPlay(string order) => SessionState.SetString(Pending, order);

    // seconds of game time, one picture every "every" frames of 1/60 s
    public static void Record(string name, float seconds, int every)
    {
        System.IO.Directory.CreateDirectory("Temp/film/" + name);
        _name = name;
        _every = every;
        _left = Mathf.RoundToInt(seconds * 60f);
        _count = 0;
        Time.captureDeltaTime = 1f / 60f;
        // Windows run on real time: never faster than the pictures.
        if (QualitySettings.vSyncCount > 0) SessionState.SetInt(Sync, QualitySettings.vSyncCount);
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    private const string Sync = "Filmstrip.Sync";

    // In the editor this writes to the project settings, so it has to be put back or the game is built without it.
    public static void PutBack()
    {
        Time.captureDeltaTime = 0f;
        Application.targetFrameRate = -1;
        QualitySettings.vSyncCount = SessionState.GetInt(Sync, 1);
        if (!EditorApplication.isPlaying) AssetDatabase.SaveAssets();
    }

    public static bool Busy => _left > 0;

    private static void Tick()
    {
        if (_left <= 0 && EditorApplication.isPlaying && SessionState.GetString(Pending, "") is { Length: > 0 } order)
        {
            SessionState.EraseString(Pending);
            var part = order.Split('|');
            Record(part[0], float.Parse(part[1], System.Globalization.CultureInfo.InvariantCulture), int.Parse(part[2]));
        }
        if (_left <= 0) return;
        if (!EditorApplication.isPlaying) { _left = 0; PutBack(); return; }
        if (Time.frameCount == _frame) return;
        _frame = Time.frameCount;
        if (_left % _every == 0) ScreenCapture.CaptureScreenshot($"Temp/film/{_name}/{++_count:000}.png");
        if (--_left > 0) return;
        PutBack();
    }
}

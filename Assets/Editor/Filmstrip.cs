using UnityEditor;
using UnityEngine;

// Records numbered frames with a fixed clock, so motion can be judged picture by picture.
[InitializeOnLoad]
public static class Filmstrip
{
    private static string _name;
    private static int _left, _every, _count, _frame = -1;

    static Filmstrip() => EditorApplication.update += Tick;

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
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    public static bool Busy => _left > 0;

    private static void Tick()
    {
        if (_left <= 0) return;
        if (!EditorApplication.isPlaying) { _left = 0; Time.captureDeltaTime = 0f; return; }
        if (Time.frameCount == _frame) return;
        _frame = Time.frameCount;
        if (_left % _every == 0) ScreenCapture.CaptureScreenshot($"Temp/film/{_name}/{++_count:000}.png");
        if (--_left > 0) return;
        Time.captureDeltaTime = 0f;
        Application.targetFrameRate = -1;
    }
}

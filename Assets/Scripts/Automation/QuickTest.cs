using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#elif DEVELOPMENT_BUILD
using System;
#endif

/// <summary>
/// Shorter levels for testing: fewer rooms and fewer enemies.
/// Editor: menu "Cursed Cursor/Quick Test". Development build: "-quicktest" argument.
/// Always off in release builds.
/// </summary>
public static class QuickTest
{
    // Fewer enemies still earn enough to try the shop
    public const int CoinMultiplier = 6;

    // Set by the editor's Auto Play. Returns the pointer in pixels in place of the mouse.
    internal static System.Func<Vector2> Pointer;
    internal static bool Driven => Application.isEditor && Pointer != null;

#if UNITY_EDITOR
    private const string MenuPath = "Cursed Cursor/Quick Test";
    private const string PrefKey = "CursedCursor.QuickTest";

    public static bool Enabled => EditorPrefs.GetBool(PrefKey, false);

    [MenuItem(MenuPath)]
    private static void Toggle() => EditorPrefs.SetBool(PrefKey, !Enabled);

    [MenuItem(MenuPath, true)]
    private static bool ValidateToggle()
    {
        Menu.SetChecked(MenuPath, Enabled);
        return true;
    }
#elif DEVELOPMENT_BUILD
    public static bool Enabled { get; } = Array.IndexOf(Environment.GetCommandLineArgs(), "-quicktest") >= 0;
#else
    public static bool Enabled => false;
#endif
}

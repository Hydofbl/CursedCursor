using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Play always opens the game the way a player sees it: from the main menu scene.
// Boss tests, sandboxes and the recording tools start where they are.
[InitializeOnLoad]
public static class PlayFromStart
{
    private const string Menu_ = "Cursed Cursor/Play From Start", Key = "CursedCursor.PlayFromStart";
    private const string First = "Assets/Scenes/MainMenuScene.unity";

    static PlayFromStart()
    {
        EditorApplication.delayCall += Choose;
        EditorSceneManager.activeSceneChangedInEditMode += (_, _) => Choose();
        EditorApplication.playModeStateChanged += state => { if (state == PlayModeStateChange.ExitingEditMode) Choose(); };
    }

    [MenuItem(Menu_)]
    private static void Toggle() { EditorPrefs.SetBool(Key, !EditorPrefs.GetBool(Key, true)); Choose(); }

    [MenuItem(Menu_, true)]
    private static bool Check() { Menu.SetChecked(Menu_, EditorPrefs.GetBool(Key, true)); return true; }

    private static void Choose()
    {
        if (EditorApplication.isPlaying) return;
        string path = SceneManager.GetActiveScene().path;
        bool level = path.StartsWith("Assets/Scenes/Level", System.StringComparison.Ordinal);
        bool on = level && EditorPrefs.GetBool(Key, true) && !SessionState.GetBool("CursedCursor.AutoPlay", false);
        EditorSceneManager.playModeStartScene = on ? AssetDatabase.LoadAssetAtPath<SceneAsset>(First) : null;
    }
}

using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// The Game window in the size of the itch.io page, so everything is judged as the players see it.
public static class ItchView
{
    private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy;

    [MenuItem("Cursed Cursor/View like itch.io")]
    public static void Page() => Set(PlayerSettings.defaultWebScreenWidth, PlayerSettings.defaultWebScreenHeight);

    public static string Set(int width, int height)
    {
        var editor = typeof(Editor).Assembly;
        var sizes = editor.GetType("UnityEditor.GameViewSizes");
        object all = typeof(ScriptableSingleton<>).MakeGenericType(sizes).GetProperty("instance", Any).GetValue(null);
        object group = sizes.GetProperty("currentGroup", Any).GetValue(all);
        var groupType = group.GetType();
        int count = (int)groupType.GetMethod("GetTotalCount", Any).Invoke(group, null);
        var get = groupType.GetMethod("GetGameViewSize", Any);
        var sizeType = editor.GetType("UnityEditor.GameViewSize");
        var fixedSize = Enum.Parse(editor.GetType("UnityEditor.GameViewSizeType"), "FixedResolution");
        int index = -1;
        for (int i = 0; i < count && index < 0; i++)
        {
            object size = get.Invoke(group, new object[] { i });
            if ((int)sizeType.GetProperty("width", Any).GetValue(size) == width && (int)sizeType.GetProperty("height", Any).GetValue(size) == height
                && sizeType.GetProperty("sizeType", Any).GetValue(size).Equals(fixedSize)) index = i;
        }
        if (index < 0)
        {
            object made = Activator.CreateInstance(sizeType, fixedSize, width, height, "itch.io");
            groupType.GetMethod("AddCustomSize", Any).Invoke(group, new[] { made });
            index = count;
        }
        var viewType = editor.GetType("UnityEditor.GameView");
        var view = EditorWindow.GetWindow(viewType);
        viewType.GetProperty("selectedSizeIndex", Any).SetValue(view, index);
        view.Repaint();
        return index + ": " + width + "x" + height;
    }
}

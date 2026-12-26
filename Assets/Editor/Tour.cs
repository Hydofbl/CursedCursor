using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

// Walks through the game by a written list, for pictures of every screen. Reads Temp/tour.txt of this project only,
// one order per line, and writes what happened to Temp/tour.log.
// refresh | rebuild | tests | scene <path> | play | stop | wait <s> | shot <name> | film <name> <s> <every>
// click <part of parent/name> | open <icon> | call <Type.Method> [args] | set <Type.Field> <value> | errors | buttons
[InitializeOnLoad]
public static class Tour
{
    private const string Orders = "Temp/tour.txt", Notes = "Temp/tour.log", Left = "CursedCursor.Tour", Until = "CursedCursor.TourWait";
    private const BindingFlags Any = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    static Tour()
    {
        EditorApplication.update += Tick;
        Application.logMessageReceived += (text, _, type) =>
        {
            if (type is LogType.Error or LogType.Exception or LogType.Assert) Note("  " + type + ": " + text.Split('\n')[0]);
        };
    }

    private static void Note(string text) => File.AppendAllText(Notes, text + "\n");

    private static void Tick()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (File.Exists(Orders))
        {
            SessionState.SetString(Left, File.ReadAllText(Orders).Replace("\r", ""));
            SessionState.EraseFloat(Until);
            File.Delete(Orders);
            File.WriteAllText(Notes, "");
        }
        string list = SessionState.GetString(Left, "");
        if (list.Length == 0 || EditorApplication.isPlayingOrWillChangePlaymode != EditorApplication.isPlaying) return;
        if (Filmstrip.Busy || EditorApplication.timeSinceStartup < SessionState.GetFloat(Until, 0f)) return;
        int end = list.IndexOf('\n');
        string order = (end < 0 ? list : list[..end]).Trim();
        SessionState.SetString(Left, end < 0 ? "" : list[(end + 1)..]);
        if (order.Length == 0) return;
        try { Note(order + " > " + Do(order)); }
        catch (Exception e) { Note(order + " > FAILED " + (e.InnerException ?? e).Message); }
        if (end < 0 || list[(end + 1)..].Trim().Length == 0) Note("END");
    }

    private static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

    private static string Do(string order)
    {
        var part = order.Split(' ', 2);
        string rest = part.Length > 1 ? part[1] : "";
        var args = rest.Split(' ');
        switch (part[0])
        {
            case "refresh": AssetDatabase.Refresh(); return EditorUtility.scriptCompilationFailed ? "compile FAILED" : "ok";
            case "rebuild": VirusAssetBuilder.Rebuild(); return "ok";
            case "tests": return Tests();
            case "scene": EditorSceneManager.OpenScene(rest); return "ok";
            case "play": EditorApplication.isPlaying = true; return "ok";
            case "stop": EditorApplication.isPlaying = false; return "ok";
            case "wait": SessionState.SetFloat(Until, (float)EditorApplication.timeSinceStartup + Number(rest)); return "ok";
            case "film": Filmstrip.Record(args[0], Number(args[1]), int.Parse(args[2])); return "ok";
            case "filmplay": Filmstrip.OnPlay(string.Join("|", args)); EditorApplication.isPlaying = true; return "ok";
            case "shot":
                Directory.CreateDirectory("Temp/shots");
                ScreenCapture.CaptureScreenshot("Temp/shots/" + rest + ".png");
                SessionState.SetFloat(Until, (float)EditorApplication.timeSinceStartup + .4f);
                return "ok";
            case "buttons": return string.Join(", ", Buttons().Select(Path));
            case "click":
            {
                var button = Buttons().FirstOrDefault(b => Path(b).Contains(rest, StringComparison.Ordinal));
                if (!button) return "NOT THERE";
                button.onClick.Invoke();
                return Path(button);
            }
            case "open":
            {
                var icon = UnityEngine.Object.FindObjectsByType<DesktopIcon>(FindObjectsSortMode.None).FirstOrDefault(i => i.name.Contains(rest, StringComparison.Ordinal));
                if (!icon) return "NOT THERE";
                var data = new PointerEventData(EventSystem.current);
                icon.OnPointerClick(data);
                icon.OnPointerClick(data);
                return icon.name;
            }
            case "call":
            {
                int dot = args[0].LastIndexOf('.');
                var method = Find(args[0][..dot]).GetMethods(Any).First(m => m.Name == args[0][(dot + 1)..] && m.GetParameters().Length >= args.Length - 1);
                var needs = method.GetParameters();
                var values = needs.Select((p, i) => i + 1 < args.Length ? Value(args[i + 1], p.ParameterType) : p.HasDefaultValue ? p.DefaultValue : p.ParameterType.IsArray ? System.Array.CreateInstance(p.ParameterType.GetElementType(), 0) : null).ToArray();
                return method.Invoke(null, values)?.ToString() ?? "ok";
            }
            case "set":
            {
                int dot = args[0].LastIndexOf('.');
                var type = Find(args[0][..dot]);
                string name = args[0][(dot + 1)..];
                if (type.GetProperty(name, Any) is { } property) property.SetValue(null, Value(args[1], property.PropertyType));
                else { var field = type.GetField(name, Any); field.SetValue(null, Value(args[1], field.FieldType)); }
                return "ok";
            }
            default: return "?";
        }
    }

    private static object Value(string text, Type type) => text == "null" ? null :
        type.IsEnum ? Enum.Parse(type, text) : Convert.ChangeType(text, type, CultureInfo.InvariantCulture);

    private static Type Find(string name) => typeof(Door).Assembly.GetType(name) ?? typeof(Tour).Assembly.GetType(name);

    private static UnityEngine.UI.Button[] Buttons() => UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None);

    private static string Path(Component c) => (c.transform.parent ? c.transform.parent.name + "/" : "") + c.name;

    private static string Tests()
    {
        var bad = new List<string>();
        var checks = new GameChecks();
        var all = typeof(GameChecks).GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);
        foreach (var check in all)
            try { check.Invoke(checks, null); }
            catch (Exception e) { bad.Add(check.Name + ": " + (e.InnerException ?? e).Message.Split('\n')[0]); }
        return bad.Count == 0 ? all.Length + " passed" : string.Join(" | ", bad);
    }
}

// Keeps the real save while a tour plays with it.
public static class SaveKeeper
{
    private static readonly string[] Texts = { "CursedCursor.Bank.v1" }, Numbers = { "CursedCursor.Recovered.v1", "Language" };

    public static string Keep()
    {
        foreach (string key in Texts) SessionState.SetString("Keep." + key, PlayerPrefs.GetString(key, ""));
        foreach (string key in Numbers) SessionState.SetInt("Keep." + key, PlayerPrefs.GetInt(key, int.MinValue));
        return string.Join(" ", Texts.Select(k => PlayerPrefs.GetString(k, "-"))) + " " + string.Join(" ", Numbers.Select(k => PlayerPrefs.GetInt(k, -1)));
    }

    public static string Restore()
    {
        foreach (string key in Texts)
            if (SessionState.GetString("Keep." + key, "") is { Length: > 0 } text) PlayerPrefs.SetString(key, text); else PlayerPrefs.DeleteKey(key);
        foreach (string key in Numbers)
        {
            int number = SessionState.GetInt("Keep." + key, int.MinValue);
            if (number == int.MinValue) PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetInt(key, number);
        }
        PlayerPrefs.Save();
        return Keep();
    }
}

public static class BossKeys
{
    public static string Jump(string part) { if (!BossEnemy.Current) return "no boss"; typeof(BossEnemy).GetMethod("Jump", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public).Invoke(BossEnemy.Current, new object[] { int.Parse(part) }); return "jump " + part; }
}

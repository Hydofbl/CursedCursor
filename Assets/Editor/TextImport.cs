using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Puts a list of texts (key, Turkish, English, separated by tabs) into the text table. Existing keys are replaced.
public static class TextImport
{
    // drop: every key that starts with one of these is taken out first.
    public static string Run(string path, params string[] drop)
    {
        var table = AssetDatabase.LoadAssetAtPath<TextTable>("Assets/Resources/TextTable.asset");
        var entries = new List<TextEntry>(table.Entries);
        int before = entries.Count;
        entries.RemoveAll(e => drop.Any(d => e.Key.StartsWith(d, System.StringComparison.Ordinal)));
        int gone = before - entries.Count, set = 0;
        foreach (string line in File.ReadAllLines(path))
        {
            var part = line.Split('\t');
            if (part.Length < 3) continue;
            entries.RemoveAll(e => e.Key == part[0]);
            entries.Add(new TextEntry { Key = part[0], Turkish = part[1], English = part[2] });
            set++;
        }
        Undo.RecordObject(table, "Import texts");
        table.Entries = entries.ToArray();
        EditorUtility.SetDirty(table);
        AssetDatabase.SaveAssetIfDirty(table);
        return $"removed {gone}, set {set}, total {entries.Count}";
    }
}

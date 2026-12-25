using System;
using System.Collections.Generic;
using UnityEngine;

public enum Language
{
    Turkish,
    English
}

public static class Localization
{
    private const string PrefKey = "Language";

    private static Dictionary<string, TextEntry> _entries;

    public static event Action LanguageChanged;

    // Follows the system language until the player chooses one
    public static Language Language
    {
        get
        {
            Language systemLanguage = Application.systemLanguage == SystemLanguage.Turkish ? Language.Turkish : Language.English;
            return (Language)PlayerPrefs.GetInt(PrefKey, (int)systemLanguage);
        }
        set
        {
            PlayerPrefs.SetInt(PrefKey, (int)value);
            LanguageChanged?.Invoke();
        }
    }

    public static bool Has(string key)
    {
        _entries ??= LoadEntries();
        return _entries.ContainsKey(key);
    }

    public static string Get(string key)
    {
        _entries ??= LoadEntries();

        if (!_entries.TryGetValue(key, out TextEntry entry))
        {
            Debug.LogWarning("Text key does not exist: " + key);
            return key;
        }

        return Language == Language.Turkish ? entry.Turkish : entry.English;
    }

    public static string Format(string key, object value)
    {
        return string.Format(Get(key), value);
    }

    private static Dictionary<string, TextEntry> LoadEntries()
    {
        var entries = new Dictionary<string, TextEntry>();

        foreach (TextEntry entry in Resources.Load<TextTable>("TextTable").Entries)
        {
            entries.Add(entry.Key, entry);
        }

        return entries;
    }
}

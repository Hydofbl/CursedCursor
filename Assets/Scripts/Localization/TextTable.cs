using System;
using UnityEngine;

[Serializable]
public class TextEntry
{
    public string Key;
    [TextArea(1, 12)] public string Turkish;
    [TextArea(1, 12)] public string English;
}

// All texts of the game, loaded from Resources/TextTable
[CreateAssetMenu(fileName = "TextTable.asset", menuName = "Game Datas/Text Table")]
public class TextTable : ScriptableObject
{
    public TextEntry[] Entries;
}

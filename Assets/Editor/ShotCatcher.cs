using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// While Auto Play runs, films the moments that have to be judged picture by picture: a room change to the side and
// upwards, the entrance and the end of each guardian, the last enemy of a room and the death of the cursor.
[InitializeOnLoad]
public static class ShotCatcher
{
    private const string Key = "CursedCursor.ShotCatcher";
    private static readonly HashSet<string> Done = new HashSet<string>();
    private static bool _moving, _choosing;
    private static Room _from;
    private static GameState _state;
    private static int _left;

    static ShotCatcher() => EditorApplication.update += Tick;

    [MenuItem("Cursed Cursor/Catch Shots")]
    public static void Toggle() { SessionState.SetBool(Key, !SessionState.GetBool(Key, false)); Done.Clear(); }

    public static string Report() => string.Join(", ", Done);

    private static void Film(string name, float seconds, int every)
    {
        if (Filmstrip.Busy || !Done.Add(name)) return;
        Filmstrip.Record(name, seconds, every);
    }

    private static void Tick()
    {
        if (!EditorApplication.isPlaying || !SessionState.GetBool(Key, false)) return;
        var dungeon = DungeonController.Instance;
        if (!dungeon || !dungeon.CurrentRoom || !GameManager.Instance) { _from = null; return; }
        var room = dungeon.CurrentRoom;
        string level = "L" + (VirusTuning.LevelIndex + 1) + "_";
        if (_from && room != _from) Film(level + (room.X != _from.X ? "side" : "up"), .9f, 2);
        if (_moving && !dungeon.InTransition && room.Role == RoomRole.Guardian) Film(level + "bossIn", 2f, 5);
        else if (_moving && !dungeon.InTransition && room.EnemiesLeft > 0) Film(level + "enter", 1.8f, 5);
        bool choosing = RunProgress.Choosing;
        if (choosing && !_choosing) Film(level + "cards", 4.5f, 9);
        _choosing = choosing;
        int left = room.EnemiesLeft;
        if (_left > 0 && left == 0 && room.Role != RoomRole.Guardian && room == _from) Film(level + (Done.Contains(level + "roomDone") ? "after" : "roomDone"), Done.Contains(level + "roomDone") ? 5f : 1.4f, Done.Contains(level + "roomDone") ? 12 : 5);
        var state = GameManager.Instance.CurrentState;
        if (state != _state && state == GameState.LevelEnd) Film(level + "bossOut", 2.4f, 6);
        if (state != _state && state == GameState.GameOver) Film(level + "death", 2f, 5);
        _state = state;
        _left = left;
        _from = room;
        _moving = dungeon.InTransition;
    }
}

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The drawn map: rooms already entered and their neighbours. Replaces the second camera.
public sealed class RoomMap : MonoBehaviour
{
    private static readonly Color32 Night = new(15, 20, 54, 255), Faint = new(138, 151, 201, 255), Been = new(95, 127, 184, 255), BeenRim = new(172, 219, 255, 255);
    private readonly HashSet<Room> _entered = new();
    private readonly List<GameObject> _drawn = new();
    private RectTransform _grid;
    private TMP_Text _title;
    private Room _shown;
    private bool _key, _clear;
    private Juice.Item _item;

    internal int Entered => _entered.Count;

    internal static RoomMap Attach(Transform canvas, TMP_FontAsset font)
    {
        var window = UiKit.Box(canvas, "Map", VirusTuning.LevelIndex == 3 ? -185 : -145, -113, 274, 214, Color.clear);
        window.anchorMin = window.anchorMax = Vector2.one;
        UiKit.Window(window, "Window", 0, 0, 274, 214, UiKit.LevelFrame, .36f, Night);
        var map = window.gameObject.AddComponent<RoomMap>();
        map._title = UiKit.Title(window, font, "", 0, 85, 236, 38, 26, UiKit.LevelTitle, TextAlignmentOptions.Left);
        map._grid = UiKit.Box(window, "Rooms", 0, -20, 0, 0, Color.clear);
        map._item = Juice.Add(window, 0f, 0f);
        return map;
    }

    internal void Relabel() => _title.text = Localization.Get("hud.map");

    private void Update()
    {
        var dungeon = DungeonController.Instance;
        if (!dungeon || !dungeon.CurrentRoom) return;
        var now = dungeon.CurrentRoom;
        bool clear = now.Status == RoomStatus.cleared;
        if (now == _shown && dungeon.HasKey == _key && clear == _clear) return;
        if (now != _shown) _item.Punch(4f);
        _shown = now;
        _key = dungeon.HasKey;
        _clear = clear;
        _entered.Add(now);
        Draw(dungeon);
    }

    private const float CellW = 56f, CellH = 40f, PitchX = 64f, PitchY = 48f;

    private void Draw(DungeonController dungeon)
    {
        foreach (var old in _drawn) Destroy(old);
        _drawn.Clear();
        var known = new HashSet<Room>(_entered);
        foreach (var room in _entered)
            foreach (var door in room.DoorList)
                if (door.HasNextRoom && door.ConnectedRoom) known.Add(door.ConnectedRoom);
        int left = int.MaxValue, right = int.MinValue, low = int.MaxValue, high = int.MinValue;
        foreach (var room in known)
        {
            left = Mathf.Min(left, room.X); right = Mathf.Max(right, room.X);
            low = Mathf.Min(low, room.Y); high = Mathf.Max(high, room.Y);
        }
        // As large as the window allows, up to a third more than drawn: on a web page the pictures in it are small.
        float scale = Mathf.Min(1.35f, Mathf.Min(250f / ((right - left) * PitchX + CellW + 4f), 154f / ((high - low) * PitchY + CellH + 4f)));
        Vector2 At(Room room) => new Vector2((room.X - (left + right) * .5f) * PitchX, (room.Y - (low + high) * .5f) * PitchY) * scale;

        foreach (var room in known)
            foreach (var door in room.DoorList)
            {
                if (!_entered.Contains(room) || !door.HasNextRoom || !door.ConnectedRoom) continue;
                Vector2 a = At(room), b = At(door.ConnectedRoom);
                Keep(UiKit.Box(_grid, "Link", (a.x + b.x) / 2, (a.y + b.y) / 2, Mathf.Abs(a.x - b.x) + 5 * scale, Mathf.Abs(a.y - b.y) + 5 * scale, Faint));
            }
        foreach (var room in known)
        {
            bool current = room == dungeon.CurrentRoom, been = room.Status == RoomStatus.cleared;
            string icon = current ? "cursor" : been ? null : RoleIcon(room, dungeon.HasKey);
            Color rim = current ? UiKit.Ring : been ? BeenRim : RoleColor(room.Role);
            Vector2 at = At(room);
            var cell = UiKit.Round(_grid, "Room", at.x, at.y, CellW * scale, CellH * scale, 6 * scale, rim);
            UiKit.Round(cell, "Fill", 0, 0, CellW * scale - 6, CellH * scale - 6, 3 * scale, current ? Color.white : been ? Been : Night);
            Keep(cell);
            var sprite = icon == "cursor" ? VirusArt.I.Pointer : icon == null ? null : VirusArt.Get(icon);
            if (sprite) UiKit.Picture(cell, "Icon", 0, 0, 36 * scale, 36 * scale, sprite);
        }
    }

    private void Keep(RectTransform item) => _drawn.Add(item.gameObject);

    // Shared with the badges on the doors.
    internal static string RoleIcon(Room room, bool key) => room.Role switch
    {
        RoomRole.Key => "badge_key", RoomRole.File => "badge_file", RoomRole.Card => "badge_card", RoomRole.Risk => "badge_coins",
        RoomRole.Guardian => key ? "badge_guardian" : "badge_lock", _ => null
    };

    internal static Color32 RoleColor(RoomRole role) => role switch
    {
        RoomRole.Key => new Color32(255, 215, 0, 255), RoomRole.File => new Color32(246, 246, 246, 255), RoomRole.Card => UiKit.Virus,
        RoomRole.Risk => new Color32(201, 166, 107, 255), RoomRole.Guardian => new Color32(238, 34, 43, 255), _ => Faint
    };
}

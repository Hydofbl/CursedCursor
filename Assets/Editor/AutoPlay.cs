using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Plays the open level by itself: cuts, collects, picks cards and walks through every room.
// For finding errors and dead ends. It says nothing about difficulty, because it never dies.
[InitializeOnLoad]
public static class AutoPlay
{
    private const string Menu_ = "Cursed Cursor/Auto Play", Key = "CursedCursor.AutoPlay";
    private static Vector2 _at;
    private static bool _live, _seenCards;
    private static float _endAt;
    private static float _side = 1f, _next, _stuck, _shot;
    private static Room _room;
    private static bool _ended;
    private static string _event = "";
    private static float _eventShot = float.MaxValue;
    private static int _shots, _hurt, _lastHealth;
    private static readonly HashSet<Room> Seen = new HashSet<Room>();
    public static readonly StringBuilder Log = new StringBuilder();
    // 0 hunts. 1 leaves the enemies alone and cuts the first window that opens. 2 stands still and lets itself be killed.
    public static int Mood { get => SessionState.GetInt(Key + ".Mood", 0); set => SessionState.SetInt(Key + ".Mood", value); }

    private static readonly System.Reflection.BindingFlags Inside = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public |
        System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance;

    private static int _windows;
    private static int Windows()
    {
        var ads = Object.FindFirstObjectByType<ArenaAds>();
        return ads ? ((System.Collections.ICollection)typeof(ArenaAds).GetField("_ads", Inside).GetValue(ads)).Count : 0;
    }

    public static string Diary() => "\n" + Log;

    private static Rect? Window()
    {
        var ads = Object.FindFirstObjectByType<ArenaAds>();
        if (!ads) return null;
        var list = (System.Collections.IList)typeof(ArenaAds).GetField("_ads", Inside).GetValue(ads);
        return list.Count == 0 ? null : (Rect)list[0].GetType().GetMember("Area", Inside)[0].Get(list[0]);
    }

    private static object Get(this System.Reflection.MemberInfo member, object from) =>
        member is System.Reflection.FieldInfo field ? field.GetValue(from) : ((System.Reflection.PropertyInfo)member).GetValue(from);

    internal static bool On => SessionState.GetBool(Key, false);
    static AutoPlay() => EditorApplication.update += Tick;

    [MenuItem(Menu_)]
    public static void Toggle()
    {
        SessionState.SetBool(Key, !SessionState.GetBool(Key, false));
        QuickTest.Pointer = null;
    }

    [MenuItem(Menu_, true)]
    private static bool Check() { Menu.SetChecked(Menu_, SessionState.GetBool(Key, false)); return true; }

    private static void Tick()
    {
        if (!EditorApplication.isPlaying || !SessionState.GetBool(Key, false)) { _live = false; return; }
        if (!CursorManager.Instance || !DungeonController.Instance || !DungeonController.Instance.CurrentRoom) { _live = false; return; }
        // Goes on to the next level by itself.
        if (GameManager.Instance.CurrentState == GameState.LevelEnd)
        {
            if (_endAt == 0f) { _endAt = Time.unscaledTime + 4f; Log.AppendLine("WON " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name); }
            if (Time.unscaledTime > _endAt - 1f && !_ended) { _ended = true; Shoot("result"); }
            if (Time.unscaledTime > _endAt)
            {
                _endAt = 0f; _ended = false; _live = false;
                if (GameDataManager.Instance.GetLevel() <= ScenesManager.LevelCount) ScenesManager.Instance.LoadSavedLevel();
                else UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenuScene");
            }
            return;
        }
        _endAt = 0f;
        _ended = false;
        if (!_live)
        {
            _live = true;
            _room = null;
            Seen.Clear();
            QuickTest.Pointer = Move;
        }
        if (RunProgress.Choosing && Time.unscaledTime > _next)
        {
            if (_next < Time.unscaledTime - 4f) { _next = Time.unscaledTime + 1.4f; _seenCards = false; return; }
            if (!_seenCards) { _seenCards = true; _next = Time.unscaledTime + .4f; Shoot("cards"); return; }
            Log.AppendLine("card " + RunProgress.Offer[0]);
            RunProgress.Choose(RunProgress.Offer[0]);
        }
    }

    private static Vector2 Move()
    {
        var cursor = CursorManager.Instance;
        if (!cursor || !DungeonController.Instance || !DungeonController.Instance.CurrentRoom) return Vector2.zero;
        var room = DungeonController.Instance.CurrentRoom;
        if (cursor.CursorHealth < _lastHealth) _hurt++;
        if (Mood != 2 && cursor.CursorHealth < 50) cursor.Heal(200);
        _lastHealth = cursor.CursorHealth;
        if (room != _room)
        {
            if (_room) Log.AppendLine($"  left after {Time.time - _stuck:0.0}s, hits taken {_hurt}");
            _room = room;
            _hurt = 0;
            _stuck = Time.time;
            _shot = Time.time + 2.2f;
            _at = cursor.transform.position;
            Seen.Add(room);
            Log.AppendLine($"{UnityEngine.SceneManagement.SceneManager.GetActiveScene().name} {room.Role} waves [{string.Join("|", room.Waves)}]");
        }
        int windows = Windows();
        if (windows > _windows) { Log.AppendLine("  window opened"); _shot = Mathf.Min(_shot, Time.time + 1f); }
        _windows = windows;
        string happening = VirusDirector.Showing;
        if (happening != _event) { _event = happening; _eventShot = happening == "" ? float.MaxValue : Time.time + 1.2f; if (happening != "") Log.AppendLine("  event " + happening); }
        if (Time.time > _eventShot) { _eventShot = Time.time + 1.5f; Shoot("event_" + happening); }
        if (Time.time > _shot) { _shot = Time.time + 6f; Shoot(room.Role.ToString()); }
        if (Time.time - _stuck > 90f) { Log.AppendLine("STUCK in " + room.Role + " enemies " + room.SpawnedEnemyCount); _stuck = Time.time; Shoot("stuck"); }

        Vector2 centre = room.transform.position, goal;
        float speed = 14f;
        var enemy = BaseEnemyManager.Nearest(room, _at, 50f, null);
        if (enemy && Mood == 2) goal = enemy.transform.position + Vector3.right * 1.4f;
        else if (enemy && Mood == 1 && room.Role != RoomRole.Start && happening != "Blue" && happening != "Crop")
        {
            // Waits a moment in front of the window, then cuts right through it, again and again.
            var window = Window();
            goal = window.HasValue ? window.Value.center + new Vector2(_side * (window.Value.width * .5f + 1.1f), 0f) : centre + new Vector2(Mathf.Sin(Time.time * 1.3f) * 3f, Mathf.Cos(Time.time * .9f) * 1.5f);
            speed = window.HasValue ? 26f : 4f;
            if (window.HasValue && Vector2.Distance(_at, goal) < .3f && Time.time > _next) { _side = -_side; _next = Time.time + 1.1f; }
            if (window.HasValue && Vector2.Distance(_at, goal) < .3f) speed = 0f;
        }
        else if (enemy)
        {
            Vector2 body = enemy.transform.position;
            goal = body + new Vector2(_side * 1.9f, _side * .7f);
            if (Vector2.Distance(_at, goal) < .3f) _side = -_side;
        }
        else
        {
            var door = room.Status == RoomStatus.cleared ? Way(room) : null;
            goal = door ? (Vector2)door.GetComponent<Collider2D>().bounds.center : centre;
            if (door && !door.Armed) goal = centre;
            speed = 7f;
        }
        _at = Vector2.MoveTowards(_at, goal, speed * Mathf.Min(Time.unscaledDeltaTime, .05f));
        return Camera.main.WorldToScreenPoint(_at + GameFeel.Instance.ShakeOffset);
    }

    // Breadth first to the closest room not seen yet. The guardian comes last.
    private static Door Way(Room from)
    {
        var first = new Dictionary<Room, Door> { [from] = null };
        var queue = new Queue<Room>(new[] { from });
        Door boss = null;
        while (queue.Count > 0)
        {
            var room = queue.Dequeue();
            foreach (var door in room.GetComponentsInChildren<Door>(true))
            {
                if (!door.HasNextRoom || !door.ConnectedRoom || first.ContainsKey(door.ConnectedRoom)) continue;
                var start = room == from ? door : first[room];
                first[door.ConnectedRoom] = start;
                if (door.ConnectedRoom.Role == RoomRole.Guardian) { boss = start; continue; }
                if (!Seen.Contains(door.ConnectedRoom)) return start;
                queue.Enqueue(door.ConnectedRoom);
            }
        }
        return boss;
    }

    private static void Shoot(string name)
    {
        System.IO.Directory.CreateDirectory("Temp/shots");
        ScreenCapture.CaptureScreenshot($"Temp/shots/auto_{++_shots:000}_{UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}_{name}.png");
    }
}

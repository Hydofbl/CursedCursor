using UnityEditor;
using UnityEngine;

// Opens the screens of the game for a picture, without playing up to them.
public static class Screens
{
    // Changes the level while playing. Much faster than stopping and starting again.
    public static void Go(string scene) => UnityEngine.SceneManagement.SceneManager.LoadScene(scene);
    // Two of a kind at a quarter of their health, and a healthy hunter who stands by.
    public static void Two(string kind)
    {
        var room = DungeonController.Instance.CurrentRoom;
        foreach (var old in BaseEnemyManager.In(room)) Object.DestroyImmediate(old.gameObject);
        for (int i = 0; i < 3; i++)
        {
            var made = room.Reinforce(i < 2 ? System.Enum.Parse<EnemyKind>(kind) : EnemyKind.Hunter, (Vector2)room.transform.position + new Vector2(i % 2 == 0 ? -3.5f : 3.5f, i < 2 ? 1.4f : -1.8f), true);
            if (i > 1 && kind != "Hunter") { made.IsPassive = true; continue; }
            made.Halve();
            made.Halve();
            SecondState.Try(made);
        }
    }
    // Everybody and everything in one picture, to see whether it comes from one hand.
    public static void Line()
    {
        var room = DungeonController.Instance.CurrentRoom;
        foreach (var old in BaseEnemyManager.In(room)) Object.DestroyImmediate(old.gameObject);
        Vector2 middle = room.transform.position;
        string[] kinds = { "Hunter", "Thrower", "Spammer", "Eye", "Gate", "Miner", "Lock" };
        for (int i = 0; i < kinds.Length; i++)
            room.Reinforce(System.Enum.Parse<EnemyKind>(kinds[i]), middle + new Vector2(-5.7f + 1.9f * i, 1.7f), true).IsPassive = true;
        Bullets.I.Ring(middle + new Vector2(-4.5f, -1.6f), 8, .5f, 1, 0f, false, default);
        for (int i = 0; i < 3; i++) Fx.Hold(VirusArt.Get(i == 0 ? "coin_kb" : i == 1 ? "mine" : "bullet_big"), middle + new Vector2(-1.6f + i, -1.6f), 9);
        Plates.Drop("boss_guard_plate", middle + new Vector2(2.5f, -.6f), Vector2.up * .2f, 1f, 3);
        var show = new GameObject("Window").transform;
        show.position = middle + new Vector2(4.6f, -1.7f);
        VirusDirector.Paper(show, UiKit.Paper, "Foreground", 3, new Vector2(2.6f, 2f), .4f);
        VirusDirector.Plate(show, "ds_mini frame", UiKit.FrameBorder, .4f, "Foreground", 4, Vector2.zero, new Vector2(2.6f, 2f));
        Fx.Shards(middle + new Vector2(.6f, -2.8f), Fx.Paper, 8, Vector2.zero, 2f);
    }
    // A new field keeps its first default in the memory of the editor. This writes the values of the script into the settings file.
    public static string CascadeDefaults()
    {
        var t = VirusTuning.I.Popups.Cascade = new WindowCascade.Tuning();
        EditorUtility.SetDirty(VirusTuning.I);
        AssetDatabase.SaveAssetIfDirty(VirusTuning.I);
        return "freeze " + t.Freeze + ", blue " + t.Blue;
    }
    // The two uppermost things on the desktop.
    public static string Top()
    {
        var root = Object.FindFirstObjectByType<RecoveryDesktop>().transform;
        return root.GetChild(root.childCount - 2).name + " < " + root.GetChild(root.childCount - 1).name;
    }
    public static void Pause() => GameManager.Instance.PauseGame();
    public static void Resume() => GameManager.Instance.ResumeGame();
    public static void Cards() => RunProgress.OfferCards(() => { });
    public static void Skip() => RunProgress.Choose(null);
    public static void Die() => CursorManager.Instance.TakeDamage(9999, "by.bullet");
    // What is drawn around the enemies right now.
    public static string Near()
    {
        var text = new System.Text.StringBuilder();
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (!r.enabled || r.bounds.size.x > 6f || r.bounds.size.x < .8f) continue;
            foreach (var enemy in BaseEnemyManager.In(DungeonController.Instance.CurrentRoom))
                if (Vector2.Distance(r.bounds.center, enemy.transform.position) < 3f)
                {
                    text.Append(r.transform.root.name + "/" + (r.transform.parent ? r.transform.parent.name + "/" : "") + r.name + " " + (r is SpriteRenderer s && s.sprite ? s.sprite.name : r.GetType().Name) + " " + r.bounds.center + r.bounds.size + " " + r.sortingOrder + " | ");
                    break;
                }
        }
        return text.ToString();
    }
    public static void Hands() => RunProgress.Grant(RunProgress.Permission.Drag, RunProgress.Permission.Copy, RunProgress.Permission.Zip, RunProgress.Permission.Track);
    public static void Kill() { foreach (var boss in Object.FindObjectsByType<BossEnemy>(FindObjectsSortMode.None)) boss.GetHit(99999); }
    public static void Four()
    {
        Cards();
        foreach (RunProgress.Permission card in System.Enum.GetValues(typeof(RunProgress.Permission)))
            if (RunProgress.Offer.Count < 4 && !RunProgress.Offer.Contains(card)) RunProgress.Offer.Add(card);
        PermissionPanel.Close();
        PermissionPanel.Open();
    }
    public static void Press(string number)
    {
        var modal = GameObject.Find("Permissions").transform;
        modal.Find(RunProgress.Offer[int.Parse(number) - 1].ToString()).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
    }
    public static void Look(string number) => UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(
        GameObject.Find("Permissions").transform.Find(RunProgress.Offer[int.Parse(number) - 1].ToString()).gameObject);
    public static void Virus(string what) => typeof(VirusDirector).GetMethod("Show", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).Invoke(null, new object[] { what });
    // Waits for a fight, takes the bot off the pointer and starts it there.
    public static void Wish(string what)
    {
        if (!AutoPlay.On) AutoPlay.Toggle();
        void Tick()
        {
            if (!Application.isPlaying) { EditorApplication.update -= Tick; return; }
            var room = DungeonController.Instance ? DungeonController.Instance.CurrentRoom : null;
            if (!room || DungeonController.Instance.InTransition || room.Status == RoomStatus.cleared || room.SpawnedEnemyCount < 2 || !BaseEnemyManager.Nearest(room, room.transform.position, 30f, null)) return;
            EditorApplication.update -= Tick;
            AutoPlay.Toggle();
            Virus(what);
        }
        EditorApplication.update += Tick;
    }
    public static void Bot() { if (!AutoPlay.On) AutoPlay.Toggle(); }
    public static void Stage(string number) => BossEnemy.Current.Jump(int.Parse(number));
    // The last desktop. Restore the save afterwards.
    // The desktop on the way to a level.
    public static void Menu(string level) { GameDataManager.Instance.SetLevel(int.Parse(level)); UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenuScene"); }
    public static void Final() { GameDataManager.Instance.SetLevel(ScenesManager.LevelCount + 1); UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenuScene"); }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// One small scene per boss. It opens the real level with nothing but the guardian's room in it,
// so there is no second copy of a level to keep up to date. Never part of a release build.
public sealed class BossTest : MonoBehaviour
{
    [Range(1, 4)] [SerializeField] private int level = 1;
    [SerializeField] private int health = 500, damage = 45;

    internal static bool On { get; private set; }
    private static bool _strong = true;
    private static int _health, _damage;
    private bool _set;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() { On = false; _strong = true; }

    private void Awake()
    {
        On = true;
        _health = health;
        _damage = damage;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += Loaded;
        SceneManager.LoadScene(level);
    }

    private void OnDestroy() => SceneManager.sceneLoaded -= Loaded;
    // After a win the next level follows, again with nothing but its guardian.
    private void Loaded(Scene scene, LoadSceneMode mode)
    {
        _set = false;
        if (scene.buildIndex is >= 1 and <= 4) level = scene.buildIndex;
    }

    internal static List<DungeonPlanner.Cell> Rooms(VirusTuning.LevelPlan plan) =>
        new() { new DungeonPlanner.Cell { Role = RoomRole.Guardian, Waves = plan.Boss } };

    private void Update()
    {
        var cursor = CursorManager.Instance;
        if (!cursor || SceneManager.GetActiveScene().buildIndex != level) return;
        if (!_set && cursor.CursorHealth > 0)
        {
            _set = true;
            if (_strong)
            {
                cursor.SetPower(_health, _damage);
                RunProgress.Grant(RunProgress.Permission.Shield, RunProgress.Permission.Defrag);
            }
        }
        if (Input.GetKeyDown(KeyCode.R)) SceneManager.LoadScene(level);
        if (Input.GetKeyDown(KeyCode.G)) { _strong = !_strong; RunProgress.Grant(); SceneManager.LoadScene(level); }
        for (int i = 0; i < 3; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) && BossEnemy.Current) BossEnemy.Current.Jump(i);
    }

    private GUIStyle _style;

    private void OnGUI()
    {
        if (!CursorManager.Instance || SceneManager.GetActiveScene().buildIndex != level) return;
        GUI.backgroundColor = Color.black;
        _style ??= new GUIStyle(GUI.skin.box) { normal = { textColor = Color.white }, fontSize = Mathf.RoundToInt(Screen.height / 54f), alignment = TextAnchor.MiddleLeft };
        string text = Localization.Format("test.boss", _strong ? Localization.Get("test.strong") : Localization.Get("test.normal"));
        GUI.Box(new Rect(Screen.width * .01f, Screen.height * .12f, Screen.width * .2f, Screen.height * .16f), text, _style);
    }
}

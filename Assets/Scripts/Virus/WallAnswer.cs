using TMPro;
using UnityEngine;

// Level 4: the wall says NOT FOUND everywhere, except beside the pointer. There it has found somebody.
public sealed class WallAnswer : MonoBehaviour
{
    private SpriteRenderer _paper;
    private TextMeshPro _word;
    private int _shown, _length;
    private float _next, _rest;

    internal static void Attach()
    {
        if (VirusTuning.LevelIndex == 3) new GameObject("Wall answer").AddComponent<WallAnswer>();
    }

    // The run is over and won: the walls on both sides stop looking, sheet after sheet. Runs on the clock of the windows.
    internal static void All()
    {
        var wall = FindAnyObjectByType<WallAnswer>();
        if (!wall || wall._all) return;
        wall._all = true;
        wall.StartCoroutine(wall.Everywhere());
    }

    private bool _all;

    private System.Collections.IEnumerator Everywhere()
    {
        Vector2 room = DungeonController.Instance.CurrentRoom.transform.position;
        for (int i = 0; i < 8; i++)
        {
            var sheet = new GameObject("Found").transform;
            sheet.SetParent(transform, false);
            sheet.position = room + new Vector2(i % 2 == 0 ? 7.8f : -7.8f, 2.2f - 1.5f * (i / 2));
            Build(sheet);
            _paper.enabled = true;
            _word.maxVisibleCharacters = _length;
            if (Juice.Motion <= 0f) continue;
            Sfx.Play(Sound.Tick, .3f, 1f + .08f * i);
            yield return new WaitForSecondsRealtime(.06f);
        }
    }

    private void Update()
    {
        if (_all) return;
        var dungeon = DungeonController.Instance;
        if (!dungeon || !dungeon.CurrentRoom || !CursorManager.Instance || Time.time < _next) return;
        _next = Time.time + .06f;
        Vector2 room = dungeon.CurrentRoom.transform.position, local = (Vector2)CursorManager.Instance.transform.position - room;
        // How far it still is to the left or right wall. The upper and lower walls are under the windows of the HUD.
        float gap = 7.1f - Mathf.Abs(local.x);
        var at = new Vector2(room.x + 7.8f * Mathf.Sign(local.x), room.y + Mathf.Clamp(local.y, -2.6f, 1.6f));
        bool near = CursorManager.CombatActive && dungeon.CurrentRoom.Status != RoomStatus.cleared && gap < 2f && (_shown == 0 || Vector2.Distance(at, transform.position) < 1.6f);
        if (!near && _shown == 0) return;
        if (!_word) Build(transform);
        if (near && _shown == 0)
        {
            if (Time.time < _rest) return;
            transform.position = at;
            _paper.enabled = true;
        }
        if (Juice.Motion <= 0f) _shown = near ? _length : 0;
        else _shown = Mathf.Clamp(_shown + (near ? 1 : -1), 0, _length);
        _word.maxVisibleCharacters = _shown;
        if (_shown > 0) return;
        _paper.enabled = false;
        _rest = Time.time + .5f;
    }

    private void Build(Transform parent)
    {
        _paper = VirusDirector.Plate(parent, "solid", Vector4.zero, 1f, "Foreground", 6, Vector2.zero, new Vector2(1.45f, .46f));
        _paper.color = new Color32(238, 238, 238, 255);
        string text = Localization.Get("wall.found");
        _length = text.Length;
        _word = VirusDirector.Text(parent, text, Color.black, "Foreground", 7, Vector2.zero, new Vector2(1.9f, .5f), 4f, TextAlignmentOptions.Center);
        var font = Resources.Load<TMP_FontAsset>("LiberationSerif-Bold SDF");
        if (font) _word.font = font;
        _word.maxVisibleCharacters = 0;
    }
}

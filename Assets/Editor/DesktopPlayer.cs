using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Closes the windows on the desktop one by one like a player, so the storm can be watched without a hand on the mouse.
[InitializeOnLoad]
public static class DesktopPlayer
{
    private static float _every, _next;
    private static int _press, _done;

    static DesktopPlayer() => EditorApplication.update += Step;

    // every: seconds between two clicks, 0 stops it. press: each so many-th window gets its first button instead of the X.
    public static string Run(float every, int press) { _every = every; _press = press; _next = _done = 0; return "ok"; }
    public static void Fast() => Run(.22f, 5);
    public static void Person() => Run(.6f, 4);
    public static void Stop() => _every = 0f;

    public static string Report()
    {
        var storm = Object.FindAnyObjectByType<PopupStorm>();
        if (!storm) return "no storm";
        var text = new StringBuilder();
        text.Append("open ").Append(storm.Count).Append(" closed ").Append(WindowTally.Session).Append(" beaten ").Append(storm.Beaten).Append(" coins ").Append(GameDataManager.Instance.GetCoin()).Append(" |");
        for (int i = 0; i < storm.Count; i++) text.Append(' ').Append(storm.NameOf(storm.Shown(i))).Append(',');
        return text.ToString();
    }

    private static void Step()
    {
        if (_every <= 0f || !EditorApplication.isPlaying || Time.unscaledTime < _next) return;
        var storm = Object.FindAnyObjectByType<PopupStorm>();
        if (!storm) return;
        for (int i = storm.transform.childCount - 1; i >= 0; i--)
        {
            var body = storm.transform.GetChild(i);
            var group = body.GetComponent<CanvasGroup>();
            if (body.name != "Popup" || !group || !group.blocksRaycasts) continue;
            var button = _press > 0 && ++_done % _press == 0 ? body.Find("B0") : null;
            var hit = button ? button.GetComponent<Button>() : body.Find("Close").GetComponent<Button>();
            if (!hit.interactable) hit = body.Find("Close").GetComponent<Button>();
            hit.onClick.Invoke();
            _next = Time.unscaledTime + _every;
            return;
        }
    }
}

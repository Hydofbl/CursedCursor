using UnityEngine;
using UnityEngine.UI;

// What lives on a sick desktop when nobody works on it: a snail behind the taskbar and a worm in every window
// that nobody answers. Both move in steps, never smoothly.
public sealed class DesktopCritters : MonoBehaviour
{
    private const float Step = .119f;

    private PopupStorm _storm;
    private System.Func<bool> _quiet;
    private RectTransform _rect, _snail, _worm, _host;
    private Image _snailFace, _wormFace;
    private Vector2 _wormAt, _wormWay;
    private float _next, _snailAt, _hide;
    private int _tick;

    // quiet: true as long as somebody else has the word.
    internal void Build(PopupStorm storm, System.Func<bool> quiet)
    {
        _quiet = quiet;
        _storm = storm;
        _rect = (RectTransform)transform;
        _snailAt = Time.unscaledTime + 24f;
    }

    private Vector2 Room => _rect.rect.size * .5f;
    // The upper edge of the task bar.
    private float Floor => 58f - Room.y;

    private Image Make(string art, float w, float h)
    {
        var image = UiKit.Picture(transform, art, 0, 0, w, h, VirusArt.Get(art + "_a_r"));
        image.rectTransform.pivot = new Vector2(.5f, 0f);
        return image;
    }

    private void Update()
    {
        if (Portal.Open || Juice.Motion <= 0f || _storm.Hangs || Time.unscaledTime < _next) return;
        _next = Time.unscaledTime + Step;
        if (_quiet())
        {
            _snailAt = Time.unscaledTime + 24f;
            return;
        }
        _tick++;
        Snail(Time.unscaledTime);
        Worm();
    }

    // ------------------------------------------------ the snail that lives in an error

    private void Snail(float now)
    {
        if (!_snail)
        {
            if (now < _snailAt) return;
            _snailFace = Make("salyangoz", 180, 128);
            _snail = _snailFace.rectTransform;
            _snail.anchoredPosition = new Vector2(-Room.x - 90f, Floor - 5f);
            _snailFace.raycastTarget = true;
            var button = _snail.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            // Somebody is home.
            button.onClick.AddListener(() => { _hide = Time.unscaledTime + 1.6f; _storm.Knock(_snail.anchoredPosition + new Vector2(0f, 260f)); });
            return;
        }
        bool shy = now < _hide;
        _snail.localScale = shy ? new Vector3(.9f, .86f, 1f) : Vector3.one;
        if (shy || _tick % 3 != 0) return;
        bool reach = _tick % 6 == 0;
        _snailFace.sprite = VirusArt.Get(reach ? "salyangoz_a_r" : "salyangoz_b_r");
        // Pulls only on every second drawing. The other one is for reaching out.
        if (reach) return;
        _snail.anchoredPosition += new Vector2(16f, 0f);
        if (_snail.anchoredPosition.x < Room.x + 100f) return;
        Destroy(_snail.gameObject);
        _snail = null;
        _snailAt = now + 40f;
    }

    // ------------------------------------------------ the worm in the window nobody answers

    private void Worm()
    {
        if (!_worm)
        {
            if (_tick % 8 != 0) return;
            _host = _storm.Lonely(6f, out var size);
            if (!_host) return;
            _wormFace = UiKit.Picture(_host, "Worm", 0, 0, 210, 114, VirusArt.Get("kurt_a"));
            _worm = _wormFace.rectTransform;
            // It crawls along the lower edge, outside, where all of it can be seen.
            _wormAt = new Vector2(-size.x * .5f - 20f, -size.y * .5f - 40f);
            _wormWay = new Vector2(15f, 0f);
            _worm.anchoredPosition = _wormAt;
            return;
        }
        if (_tick % 5 == 0) return;
        _wormFace.sprite = VirusArt.Get(_tick % 2 == 0 ? "kurt_a" : "kurt_b");
        _wormAt += _wormWay;
        _worm.anchoredPosition = _wormAt;
        if (_wormAt.x > _host.sizeDelta.x * .5f + 20f) { Destroy(_worm.gameObject); _worm = null; }
    }

    private void OnDisable()
    {
        if (_snail) Destroy(_snail.gameObject);
        _snail = null;
    }
}

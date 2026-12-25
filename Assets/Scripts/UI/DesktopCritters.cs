using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// What lives on a sick desktop when nobody works on it. Real viruses of the DOS years did two of these things:
// the letters of a name fall down, and an ambulance drives past. Everything moves in steps, never smoothly.
public sealed class DesktopCritters : MonoBehaviour
{
    private const float Step = .119f;

    private sealed class Letter { public RectTransform Body; public Vector2 At, From, Kick; public float Floor, Turn; public int Fallen; public Spring X, Y; }

    private readonly List<Letter> _letters = new();
    private TMP_FontAsset _font;
    private PopupStorm _storm;
    private Func<Transform> _icon;
    private RectTransform _rect;
    private TMP_Text _source;
    private RectTransform _truck, _snail, _worm;
    private Image _truckFace, _snailFace, _wormFace;
    private RectTransform _host, _bitten;
    private Vector2 _mouse, _wormAt, _wormWay;
    private float _still, _next, _dropAt, _snailAt, _hide;
    private int _tick, _bites, _wormSteps;

    internal void Build(TMP_FontAsset font, PopupStorm storm, Func<Transform> icon)
    {
        _font = font;
        _storm = storm;
        _icon = icon;
        _rect = (RectTransform)transform;
        _snailAt = Time.unscaledTime + 14f;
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
        if (Portal.Open) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_rect, Input.mousePosition, null, out var mouse);
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f), now = Time.unscaledTime;
        bool moved = (mouse - _mouse).sqrMagnitude > 4f;
        Vector2 speed = mouse - _mouse;
        _still = moved ? 0f : _still + dt;
        _mouse = mouse;
        Letters(mouse, speed, dt);
        if (_press > 0f && (_press -= dt) <= 0f) StartButton.localPosition += Vector3.up * 4f;
        if (Juice.Motion <= 0f || now < _next) return;
        _next = now + Step;
        _tick++;
        if (!_source && !_truck && _still > 8f) Begin();
        if (_source) Drop(now);
        if (_truck) Drive();
        Snail(now);
        Worm();
    }

    // ------------------------------------------------ the falling name

    private void Begin()
    {
        var icon = _icon();
        var label = icon ? icon.GetComponentInChildren<TextMeshProUGUI>() : null;
        if (!label) return;
        label.ForceMeshUpdate();
        _source = label;
        _dropAt = Time.unscaledTime;
    }

    private void Drop(float now)
    {
        var info = _source.textInfo;
        int left = Mathf.Min(_source.maxVisibleCharacters, info.characterCount) - 1;
        if (left >= 0 && _letters.Count < 12)
        {
            if (_tick % 2 != 0) return;
            _source.maxVisibleCharacters = left;
            var sign = info.characterInfo[left];
            if (!char.IsLetterOrDigit(sign.character)) return;
            Vector2 at = _rect.InverseTransformPoint(_source.transform.TransformPoint((sign.bottomLeft + sign.topRight) * .5f));
            var label = UiKit.Label(transform, _font, "<b>" + sign.character + "</b>", at.x, at.y, 60, 60, 45, Color.white, TextAlignmentOptions.Center);
            // White like the name it was, with a dark edge, or it is lost on the clouds.
            label.outlineWidth = .28f;
            label.outlineColor = UiKit.Dark;
            _letters.Add(new Letter { Body = label.rectTransform, At = at, From = at, Floor = Floor + 20f + UnityEngine.Random.Range(0f, 5f), Turn = UnityEngine.Random.Range(-70f, 70f) });
            _dropAt = now;
            return;
        }
        if (now - _dropAt < 1.6f) return;
        _truckFace = Make("arac", 260, 150);
        _truck = _truckFace.rectTransform;
        _truck.anchoredPosition = new Vector2(-Room.x - 150f, Floor - 6f);
        Sfx.Play(Sound.Door, .25f, 1.3f, 0f, true);
        _doing = _source;
        _source = null;
    }

    private TMP_Text _doing;
    internal Transform StartButton;
    private float _press;

    private void Letters(Vector2 mouse, Vector2 speed, float dt)
    {
        foreach (var letter in _letters)
        {
            if (!letter.Body) continue;
            // The pointer kicks what lies on the floor.
            if (letter.Fallen >= 5 && (letter.At + letter.Kick - mouse).sqrMagnitude < 46f * 46f && speed.sqrMagnitude > 9f)
            {
                letter.X.Speed += Mathf.Clamp(speed.x * 14f, -420f, 420f);
                letter.Y.Speed += 260f;
            }
            letter.Kick = new Vector2(letter.X.Step(letter.X.Value, 5f, .35f, dt), Mathf.Max(0f, letter.Y.Step(0f, 5f, .35f, dt)));
            letter.Body.anchoredPosition = letter.At + letter.Kick;
        }
        if (Juice.Motion <= 0f || Time.unscaledTime < _next) return;
        foreach (var letter in _letters)
        {
            if (!letter.Body || letter.Fallen >= 5) continue;
            float t = ++letter.Fallen / 5f;
            letter.At = new Vector2(letter.From.x + Mathf.Sin(letter.From.x) * 30f * t, Mathf.Lerp(letter.From.y, letter.Floor, t * t));
            letter.Body.localRotation = Quaternion.Euler(0f, 0f, letter.Turn * t);
            if (letter.Fallen < 5) continue;
            Sfx.Play(Sound.Tick, .12f, .7f, 0f, true);
            // Heavy enough to press the Start button.
            if (_press <= 0f && StartButton) { _press = .06f; StartButton.localPosition += Vector3.down * 4f; }
        }
    }

    // Where its scoop is on the screen. Nowhere when there is no truck.
    internal float Front => _truck ? _rect.TransformPoint(new Vector3(_truck.anchoredPosition.x + 118f, 0f)).x : float.MinValue;

    // It is a rubbish truck. It cleans up what she broke and is very proud of that.
    private void Drive()
    {
        _truckFace.sprite = VirusArt.Get(_tick % 2 == 0 ? "arac_a_r" : "arac_b_r");
        // Stops at every seventh step, as if it looked around.
        if (_tick % 7 == 0) return;
        float x = _truck.anchoredPosition.x + 34f;
        _truck.anchoredPosition = new Vector2(x, Floor - 6f + (_storm.Bump(x + 118f, Floor + 140f) ? 10f : 0f));
        float scoop = _truck.anchoredPosition.x + 118f;
        for (int i = _letters.Count - 1; i >= 0; i--)
        {
            var letter = _letters[i];
            if (!letter.Body || letter.At.x + letter.Kick.x > scoop) continue;
            Destroy(letter.Body.gameObject);
            _letters.RemoveAt(i);
            Sfx.Play(Sound.Pop, .15f, 1.6f, 0f, true);
        }
        if (_truck.anchoredPosition.x < Room.x + 150f) return;
        Destroy(_truck.gameObject);
        _truck = null;
        Whole();
        _still = -6f;
    }

    private void Whole()
    {
        if (_doing) _doing.maxVisibleCharacters = int.MaxValue;
        if (_source) _source.maxVisibleCharacters = int.MaxValue;
        _doing = _source = null;
    }

    // ------------------------------------------------ the snail that lives in an error

    private void Snail(float now)
    {
        if (!_snail)
        {
            if (now < _snailAt || _truck) return;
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
            _bites = _wormSteps = 0;
            // It crawls along the lower edge and eats from there. Text and buttons stay whole.
            _wormAt = new Vector2(-size.x * .5f - 20f, -size.y * .5f - 40f);
            _wormWay = new Vector2(15f, 0f);
            _bitten = UiKit.Box(_host, "Bites", 0, 0, size.x - 6f, size.y - 6f, Color.clear);
            _bitten.gameObject.AddComponent<RectMask2D>();
            _bitten.SetSiblingIndex(1);
            _worm.anchoredPosition = _wormAt;
            return;
        }
        if (_tick % 5 == 0) return;
        _wormFace.sprite = VirusArt.Get(_tick % 2 == 0 ? "kurt_a" : "kurt_b");
        _wormAt += _wormWay;
        _worm.anchoredPosition = _wormAt;
        _wormSteps++;
        float half = _host.sizeDelta.x * .5f;
        if (_wormSteps % 5 == 0 && _bites < 5 && _wormAt.x > 60f - half && _wormAt.x < half - 60f)
        {
            // What it leaves is bigger than what it is.
            float size = _bites % 2 == 0 ? 104f : 128f;
            var hole = UiKit.Picture(_bitten, "Hole", _wormAt.x - 50f, -_bitten.sizeDelta.y * .5f - 12f, size, size, VirusArt.Get("d" + (1 + _bites % 3)));
            hole.rectTransform.localRotation = Quaternion.Euler(0f, 0f, _bites * 90f);
            _bites++;
            Sfx.Play(Sound.Tick, .2f, .6f + .1f * _bites, 0f, true);
        }
        if (_wormAt.x > half + 20f) { Destroy(_worm.gameObject); _worm = null; }
    }

    private void OnDisable()
    {
        Whole();
        if (_press > 0f && StartButton) StartButton.localPosition += Vector3.up * 4f;
        _press = 0f;
        foreach (var letter in _letters) if (letter.Body) Destroy(letter.Body.gameObject);
        _letters.Clear();
        if (_truck) Destroy(_truck.gameObject);
        if (_snail) Destroy(_snail.gameObject);
        _truck = _snail = null;
    }
}

using UnityEngine;
using UnityEngine.UI;

// A few seconds of the real rules, played in the launcher window without any text.
public sealed class LauncherDemo : MonoBehaviour
{
    private const float Length = 4.4f;
    private RectTransform _head, _pointer, _trail, _spam;
    private readonly RectTransform[] _bullets = new RectTransform[10];
    private Image _headImage;
    private VirusArt.Stages _stages;
    private int _level;
    private float _start;

    internal void Build(int level)
    {
        _level = level;
        _start = Time.unscaledTime;
        var art = VirusArt.I;
        if (!art || art.Heads.Length == 0) { enabled = false; return; }
        var floor = System.Array.Find(art.Surfaces, s => s.Clean && s.Clean.name == "grass bg");
        if (floor != null)
        {
            var ground = UiKit.Picture(transform, "Floor", 0, 0, 624, 330, level == 1 ? floor.Clean : level == 2 ? floor.Two : level == 3 ? floor.Three : floor.Four);
            ground.preserveAspect = false;
        }
        _stages = art.Heads[Random.Range(0, art.Heads.Length)];
        _trail = UiKit.Box(transform, "Cut", 0, 0, 10, 10, Color.white);
        _trail.pivot = new Vector2(1f, .5f);
        _headImage = UiKit.Picture(transform, "Head", -20, 6, 190, 190, _stages.Clean);
        _head = _headImage.rectTransform;
        const float unit = 58f;
        _spam = UiKit.Box(transform, "Spam", 150, 62, 10, 10, Color.clear);
        UiKit.Picture(_spam, "Left", -.603f * unit, .099f * unit, unit, 1.562f * unit, VirusArt.Get("enemy_popup_back_L"));
        UiKit.Picture(_spam, "Right", .569f * unit, .105f * unit, .875f * unit, 1.438f * unit, VirusArt.Get("enemy_popup_back_R"));
        UiKit.Picture(_spam, "Dora", 0, 0, 2f * unit, 2f * unit, art.Heads[2].Clean);
        for (int i = 0; i < _bullets.Length; i++)
            _bullets[i] = UiKit.Picture(transform, "Bullet", 0, 0, 24, 24, VirusArt.Get("bullet")).rectTransform;
        _pointer = UiKit.Picture(transform, "Pointer", 0, 0, 70, 84, CursorSprite()).rectTransform;
        Update();
    }

    // The new power tries itself out here first: the pointer of the demo swells and cuts big twice.
    internal void Upgrade()
    {
        _swell.Speed = 9f * Juice.Motion;
        _big = 2;
    }

    private Spring _swell;
    private int _big;
    private float _lastT;

    private static Sprite CursorSprite() => VirusArt.I.Pointer ? VirusArt.I.Pointer : null;

    private static float Ease(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }

    private void Update()
    {
        float t = Mathf.Repeat(Time.unscaledTime - _start, Length);
        // Two cuts through the head, then a step between the bullets.
        Vector2 a = new(-180, -92), b = new(120, 84), c = new(-170, 96), d = new(40, -112), e = new(-120, -30);
        Vector2 at = t < .7f ? a : t < .92f ? Vector2.Lerp(a, b, Ease((t - .7f) / .22f)) : t < 1.35f ? b :
            t < 1.57f ? Vector2.Lerp(b, c, Ease((t - 1.35f) / .22f)) : t < 2.7f ? Vector2.Lerp(c, d, Ease((t - 1.8f) / .7f)) :
            Vector2.Lerp(d, e, Ease((t - 2.95f) / .5f));
        _pointer.anchoredPosition = at;
        if (t < _lastT && _big > 0) _big--;
        _lastT = t;
        _pointer.localScale = Vector3.one * (1f + _swell.Step(_big > 0 ? .4f : 0f, 5f, .35f, Mathf.Min(Time.unscaledDeltaTime, .034f)));
        bool cutting = (t > .7f && t < 1f) || (t > 1.35f && t < 1.65f);
        _trail.gameObject.SetActive(cutting);
        if (cutting)
        {
            Vector2 from = t < 1.2f ? a : b, delta = at - from;
            _trail.anchoredPosition = at;
            _trail.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            _trail.sizeDelta = new Vector2(delta.magnitude * .8f, 12f * (1f - Mathf.InverseLerp(t < 1.2f ? .88f : 1.53f, t < 1.2f ? 1f : 1.65f, t)));
        }
        float hit = t > 1.48f ? t - 1.48f : t > .82f ? t - .82f : 9f;
        bool dead = t > 1.48f;
        float squash = hit < .35f ? Mathf.Cos(hit * 28f) * (1f - hit / .35f) * .3f : 0f;
        _headImage.sprite = dead ? _stages.Three : t > .82f ? _stages.Two : _level > 2 ? _stages.Two : _stages.Clean;
        float gone = dead ? Mathf.Clamp01((hit - .08f) / .16f) : 0f;
        float born = t < .3f ? Ease(t / .3f) + Mathf.Sin(t / .3f * Mathf.PI) * .2f : 1f;
        _head.localScale = new Vector3((1f + squash) * born, (1f - squash) * born * (1f - gone), 1f);
        _head.anchoredPosition = new Vector2(-20 - gone * 60f, 6 + Mathf.Abs(Mathf.Sin(t * 8f)) * 9f);
        _spam.localScale = Vector3.one * (t > 2.3f && t < 2.7f ? 1f + .16f * Mathf.Sin((t - 2.3f) * 40f) * (2.7f - t) * 2.5f : 1f);
        for (int i = 0; i < _bullets.Length; i++)
        {
            bool live = t > 2.6f;
            _bullets[i].gameObject.SetActive(live);
            if (!live) continue;
            float angle = (i + .5f) * Mathf.PI * 2f / _bullets.Length;
            _bullets[i].anchoredPosition = new Vector2(150, 62) + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * ((t - 2.6f) * 200f);
        }
    }
}

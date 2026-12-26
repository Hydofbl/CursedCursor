using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Every way between the desktop and a level goes through a print. Going in: the photo leaves its window, swallows
// the desktop and turns over, and its back is the floor of the level. Coming back: the screen itself becomes a print.
// The long way in plays once per session and a click skips it.
public sealed class Portal : MonoBehaviour
{
    private const float RimPixels = 76f;
    private static bool _seen;
    private static Portal _live;

    internal static bool Open => _live;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() { _seen = false; _live = null; }

    private struct Thing { public Transform Body; public Vector3 From, Size; public float Delay; public bool Gone; }

    private RectTransform _paper, _hole;
    private Image _front, _back;
    private RectTransform[] _bars;
    private CanvasGroup _fade;
    private Image _pointer;
    private bool _sword;
    private Spring _drawn;
    private float _k;

    internal static Sprite Floor(int level)
    {
        var art = VirusArt.I;
        var floor = art ? System.Array.Find(art.Surfaces, s => s.Clean && s.Clean.name == "grass bg") : null;
        if (floor == null) return null;
        return level <= 1 ? floor.Clean : level == 2 ? floor.Two : level == 3 ? floor.Three : floor.Four;
    }

    // photo: the print on screen, or none. things: whatever is pulled into it, the last one gets stuck.
    internal static void Enter(int level, RectTransform photo = null, List<Transform> things = null)
    {
        if (_live) return;
        Make();
        _live.StartCoroutine(_live.In(level, photo, things));
    }

    internal static void Return()
    {
        if (_live) return;
        Make();
        _live.StartCoroutine(_live.Out());
    }

    private static void Make()
    {
        var go = new GameObject("Portal", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
        DontDestroyOnLoad(go);
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;
        _live = go.AddComponent<Portal>();
        _live._k = Screen.height / 1080f;
        _live._fade = go.AddComponent<CanvasGroup>();
        // Nothing below may be clicked while the picture moves.
        var shield = UiKit.Box(go.transform, "Shield", 0, 0, 0, 0, Color.clear);
        shield.anchorMin = Vector2.zero;
        shield.anchorMax = Vector2.one;
        shield.GetComponent<Image>().raycastTarget = true;
        _live._paper = UiKit.Box(go.transform, "Paper", 0, 0, 1, 1, Color.white);
        _live._hole = UiKit.Box(_live._paper, "Picture", 0, 0, 0, 0, Color.white);
        _live._hole.anchorMin = Vector2.zero;
        _live._hole.anchorMax = Vector2.one;
        _live._hole.gameObject.AddComponent<RectMask2D>();
        _live._front = UiKit.Box(_live._hole, "Front", 0, 0, 0, 0, Color.white).GetComponent<Image>();
        _live._back = UiKit.Box(_live._hole, "Back", 0, 0, 0, 0, Color.white).GetComponent<Image>();
        _live._back.enabled = false;
        _live._paper.gameObject.SetActive(false);
    }

    // The plain arrow of the desktop goes in, a sword comes out.
    private void Pointer()
    {
        _pointer = UiKit.Picture(transform, "Pointer", 0, 0, 0, 0, VirusArt.Get("cursor_plain"));
        _pointer.rectTransform.sizeDelta = Vector2.one * (RecoveryDesktop.PointerSize * Mathf.Min(Screen.width / 1920f, _k));
        Cursor.visible = !_pointer.sprite;
        Update();
    }

    private void Draw()
    {
        if (_sword || !_pointer) return;
        _sword = true;
        var sword = VirusArt.I ? VirusArt.I.Pointer : null;
        if (!sword) return;
        _pointer.sprite = sword;
        _pointer.enabled = true;
        Cursor.visible = false;
        _drawn.Speed = 9f * Juice.Motion;
    }

    private void Update()
    {
        if (!_pointer) return;
        var rect = _pointer.rectTransform;
        rect.SetAsLastSibling();
        Vector2 tip = _sword ? Vector2.zero : RecoveryDesktop.PointerTip * rect.sizeDelta.x;
        rect.anchoredPosition = (Vector2)Input.mousePosition - new Vector2(Screen.width, Screen.height) * .5f + tip;
        float s = 1f + _drawn.Step(0f, 5f, .35f, Mathf.Min(Time.unscaledDeltaTime, .034f));
        rect.localScale = new Vector3(s, s, 1f);
        rect.localRotation = Quaternion.Euler(0f, 0f, (1f - s) * 60f);
    }

    private static float Smooth(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }
    private static float Late(float t) { t = Mathf.Clamp01(t); return t * t * t; }
    private static float Early(float t) => 1f - Late(1f - Mathf.Clamp01(t));

    // The picture covers its frame, whatever shape the paper has.
    private void Place(Vector2 at, Vector2 size, float turn, float rim, float angle)
    {
        _paper.anchoredPosition = at;
        _paper.sizeDelta = size;
        _paper.localScale = new Vector3(Mathf.Max(.02f, turn), 1f, 1f);
        _paper.localRotation = Quaternion.Euler(0f, 0f, angle);
        _hole.sizeDelta = Vector2.one * (-2f * rim);
        Vector2 room = size - Vector2.one * (2f * rim);
        float square = Mathf.Max(room.x, room.y);
        _front.rectTransform.sizeDelta = new Vector2(square, square);
        // The floor hangs exactly where the arena will draw it: full screen height behind a growing frame.
        float share = Mathf.Max(room.x / Screen.width, room.y / Screen.height) * Mathf.Lerp(1f, 1f + 2f * rim / Mathf.Max(1f, size.y), Smooth(size.x / Screen.width));
        float tall = Screen.height * share;
        _back.rectTransform.sizeDelta = new Vector2(tall * 2048f / 1080f, tall);
    }

    private IEnumerator In(int level, RectTransform photo, List<Transform> things)
    {
        var art = Resources.Load<RecoveryArt>("RecoveryArt");
        _front.sprite = art ? art.Photo : null;
        _back.sprite = Floor(level);
        // As dark as the arena will draw it, or the picture jumps when the level takes over.
        float light = level <= 1 ? 1f : VirusTuning.I.FloorLight[Mathf.Clamp(level, 1, 4) - 1];
        var shade = new Color(light, light, light);
        _back.color = shade;
        bool calm = Juice.Motion <= 0f, full = !_seen && photo && !calm;
        Pointer();
        _seen = true;
        var load = SceneManager.LoadSceneAsync("Level" + level);
        load.allowSceneActivation = false;
        Vector2 screen = new(Screen.width, Screen.height), from = Vector2.zero;
        float small = 330f * _k;
        if (photo)
        {
            var corners = new Vector3[4];
            photo.GetWorldCorners(corners);
            from = (Vector2)(corners[0] + corners[2]) * .5f - screen * .5f;
            small = corners[2].x - corners[0].x;
        }
        else
        {
            // It comes out of the button that was pressed.
            var pressed = UnityEngine.EventSystems.EventSystem.current ? UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject : null;
            from = (pressed ? (Vector2)pressed.transform.position : (Vector2)Input.mousePosition) - screen * .5f;
            from = new Vector2(Mathf.Clamp(from.x, -screen.x * .5f, screen.x * .5f), Mathf.Clamp(from.y, -screen.y * .5f, screen.y * .5f));
        }
        if (calm)
        {
            _paper.gameObject.SetActive(true);
            _front.enabled = false;
            _back.enabled = true;
            Place(Vector2.zero, screen, 1f, 0f, 0f);
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / .2f) { _fade.alpha = t; yield return null; }
            _fade.alpha = 1f;
        }
        else
        {
            var pulled = new List<Thing>();
            if (full && things != null)
                for (int i = 0; i < things.Count; i++)
                    if (things[i] && things[i].gameObject.activeInHierarchy)
                        pulled.Add(new Thing { Body = things[i], From = things[i].position, Size = things[i].localScale, Delay = .16f + .3f * i / things.Count });
            if (photo) photo.gameObject.SetActive(false);
            _paper.gameObject.SetActive(photo);
            Vector3 mouth = (Vector3)(from + screen * .5f);
            var gulp = new Spring();
            bool turned = false;
            float start = full ? .62f : photo ? .476f : 0f, total = start + .42f;
            for (float t = 0f; t < total; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
            {
                if (t > .15f && Input.GetMouseButtonDown(0)) break;
                for (int i = 0; i < pulled.Count; i++)
                {
                    var thing = pulled[i];
                    if (!thing.Body || thing.Gone) continue;
                    bool last = i == pulled.Count - 1;
                    float p = (t - thing.Delay) / .24f;
                    if (p < 0f) continue;
                    // A short step back before it goes.
                    float go = p < .22f ? -.06f * Mathf.Sin(p / .22f * Mathf.PI) : Late((p - .22f) / .78f);
                    if (last && p > .8f)
                    {
                        // The bin does not fit. Two pushes, then a pop.
                        float stuck = (p - .8f) * .24f;
                        if (stuck > .13f) go = 1f;
                        else
                        {
                            thing.Body.position = mouth + Vector3.right * (small * .3f - Mathf.Abs(Mathf.Sin(stuck / .13f * Mathf.PI * 2f)) * 14f * _k);
                            thing.Body.localScale = Vector3.Scale(thing.Size, new Vector3(.5f, .32f, 1f));
                            continue;
                        }
                    }
                    if (go >= 1f)
                    {
                        thing.Gone = true;
                        thing.Body.localScale = Vector3.zero;
                        gulp.Speed += last ? 3f : 1.2f;
                        Sfx.Play(last ? Sound.Pop : Sound.Tick, last ? .45f : .2f, last ? .6f : 1.2f + .06f * i, 0f, !last);
                        pulled[i] = thing;
                        continue;
                    }
                    thing.Body.position = Vector3.LerpUnclamped(thing.From, mouth, go);
                    float lean = Mathf.Max(0f, go);
                    thing.Body.localScale = new Vector3(thing.Size.x * (1f - lean * .9f), thing.Size.y * (1f - lean * .94f), 1f);
                }
                float lift = Smooth(t / .16f) * (full ? 1f : 0f), swell = 1f + gulp.Step(0f, 7f, .35f, Mathf.Min(Time.unscaledDeltaTime, .034f));
                float g = t - start;
                float size = small * (1f + .12f * lift) * swell;
                if (g < 0f) { Place(from + Vector2.up * (18f * _k * lift), Vector2.one * size, 1f, 11f * _k, 4f * lift); yield return null; continue; }
                _paper.gameObject.SetActive(true);
                if (!turned) { turned = true; Sfx.Play(Sound.Swoosh, .4f, .7f); Sfx.Play(Sound.Door, .5f, .8f, .165f); }
                if (g < .14f)
                {
                    float p = g / .14f;
                    Place(Vector2.Lerp(from, from * .6f, p), Vector2.one * Mathf.Lerp(size, 560f * _k, p), 1f - Late(p), Mathf.Lerp(11f, 30f, p) * _k, 4f * (1f - p));
                }
                else
                {
                    // The other side: the floor of the level.
                    Draw();
                    _front.enabled = false;
                    _back.enabled = true;
                    float p = (g - .14f) / .28f;
                    var shape = Vector2.Lerp(Vector2.one * (560f * _k), screen, Smooth(p));
                    Place(Vector2.Lerp(from * .6f, Vector2.zero, Smooth(p)), shape, Early(p / .5f), Mathf.Lerp(30f, RimPixels, p) * _k, 0f);
                }
                yield return null;
            }
            _paper.gameObject.SetActive(true);
            _front.enabled = false;
            _back.enabled = true;
            Place(Vector2.zero, screen, 1f, RimPixels * _k, 0f);
        }
        Draw();
        yield return null;
        load.allowSceneActivation = true;
        while (!load.isDone) yield return null;
        // The first room stands after two frames.
        yield return null;
        yield return null;
        // From here on the level draws its own.
        if (_pointer) Destroy(_pointer.gameObject);
        _pointer = null;
        for (float t = 0f; t < 1f; t += Mathf.Min(Time.unscaledDeltaTime, .034f) / (calm ? .2f : .34f))
        {
            if (calm) _fade.alpha = 1f - t;
            else
            {
                // The picture clears first, the white rim leaves the screen last.
                _paper.gameObject.SetActive(t < .45f);
                if (t < .45f) _fade.alpha = 1f; 
                _back.color = new Color(shade.r, shade.g, shade.b, 1f - Smooth(t / .4f));
                _paper.GetComponent<Image>().enabled = false;
                _hole.GetComponent<Image>().enabled = false;
                Rim(RimPixels * _k, Late((t - .25f) / .75f) * RimPixels * 1.1f * _k);
            }
            yield return null;
        }
        Finish();
        if (!calm) Juice.Ring(CursorManager.Instance ? CursorManager.Instance.transform.position : Vector3.zero, .14f);
    }

    private IEnumerator Out()
    {
        bool calm = Juice.Motion <= 0f, lost = RunProgress.LastLoss && RunProgress.Album.Count > 0;
        // The white rim closes over whatever is on screen, like a camera taking its picture.
        for (float t = 0f; !calm && t < .14f; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            Rim(RimPixels * _k, (1f - Early(t / .14f)) * RimPixels * _k);
            yield return null;
        }
        if (!calm) Rim(RimPixels * _k, 0f);
        yield return new WaitForEndOfFrame();
        var shot = ScreenCapture.CaptureScreenshotAsTexture();
        var picture = Sprite.Create(shot, new Rect(0, 0, shot.width, shot.height), Vector2.one * .5f);
        _back.sprite = picture;
        _back.enabled = true;
        _front.enabled = false;
        if (_bars != null) foreach (var bar in _bars) bar.gameObject.SetActive(false);
        _paper.gameObject.SetActive(true);
        void Shot(Vector2 at, float scale, float turn, float angle)
        {
            Place(at, new Vector2(Screen.width, Screen.height) * scale, turn, 0f, angle);
            _back.rectTransform.sizeDelta = new Vector2(Screen.width, Screen.height) * scale;
        }
        Shot(Vector2.zero, 1f, 1f, 0f);
        var load = SceneManager.LoadSceneAsync("MainMenuScene");
        while (!load.isDone) yield return null;
        Time.timeScale = 1f;
        yield return null;
        yield return null;
        if (calm)
        {
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / .2f) { _fade.alpha = 1f - t; yield return null; }
        }
        else
        {
            var traces = FindFirstObjectByType<DesktopTraces>();
            var target = lost && traces ? traces.Newest : null;
            Vector2 to = target ? (Vector2)target.position - new Vector2(Screen.width, Screen.height) * .5f + Vector2.up * (40f * _k) : new Vector2(0f, Screen.height * -.62f);
            RectTransform print = null;
            if (target)
            {
                target.gameObject.SetActive(false);
                print = DesktopTraces.Print(transform, RunProgress.Album[^1], 0, 0, 2f * _k);
                print.gameObject.SetActive(false);
            }
            for (float t = 0f; t < 1f; t += Mathf.Min(Time.unscaledDeltaTime, .034f) / .5f)
            {
                float e = Smooth(t), size = Mathf.Lerp(1f, target ? .16f : .1f, Early(t)), side = Mathf.Sin(t * Mathf.PI) * -160f * _k;
                Vector2 at = Vector2.Lerp(Vector2.zero, to, e) + new Vector2(side, Mathf.Sin(t * Mathf.PI) * 90f * _k);
                float turn = target ? Mathf.Abs(Mathf.Cos(Mathf.Clamp01((t - .2f) / .5f) * Mathf.PI)) : 1f;
                bool over = target && t > .45f;
                _paper.gameObject.SetActive(!over);
                if (print) print.gameObject.SetActive(over);
                if (!over) { Shot(at, size, turn, -8f * e); }
                else
                {
                    // The other side of the shot is the print for the album.
                    print.anchoredPosition = at;
                    float s = Mathf.Lerp(1.5f, .5f, Early((t - .45f) / .55f));
                    print.localScale = new Vector3(s * Mathf.Max(.03f, turn), s, 1f);
                    print.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-10f, traces.NewestTilt + traces.Crooked, e));
                }
                yield return null;
            }
            if (target) target.gameObject.SetActive(true);
        }
        _back.sprite = null;
        Destroy(picture);
        Destroy(shot);
        Finish();
    }

    private void Finish()
    {
        _live = null;
        Destroy(gameObject);
    }

    private void OnDestroy() { if (_live == this) _live = null; }

    // Four bars, so the arena shows between them.
    private void Rim(float band, float away)
    {
        if (_bars == null)
        {
            _bars = new RectTransform[4];
            for (int i = 0; i < 4; i++) _bars[i] = UiKit.Box(transform, "Rim", 0, 0, 1, 1, Color.white);
        }
        float w = Screen.width, h = Screen.height;
        Set(_bars[0], 0, h / 2 - band / 2 + away, w * 1.2f, band);
        Set(_bars[1], 0, -h / 2 + band / 2 - away, w * 1.2f, band);
        Set(_bars[2], -w / 2 + band / 2 - away, 0, band, h * 1.2f);
        Set(_bars[3], w / 2 - band / 2 + away, 0, band, h * 1.2f);
    }

    private static void Set(RectTransform bar, float x, float y, float w, float h)
    {
        bar.anchoredPosition = new Vector2(x, y);
        bar.sizeDelta = new Vector2(w, h);
    }
}

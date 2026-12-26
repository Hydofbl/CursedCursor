using System.Collections;
using UnityEngine;

// The setup is through. Everything stops, and one window takes the whole room. Nobody gets hurt.
// It hangs on the camera, so walking into the next room does not end it.
public sealed class InstallShow : MonoBehaviour
{
    private static VirusTuning.EventTuning T => VirusTuning.I.Events;

    internal static void Play(System.Action done) => new GameObject("Install show").AddComponent<InstallShow>().StartCoroutine(
        FindFirstObjectByType<InstallShow>().Run(done));

    private Transform _view, _over;
    // The card of a key room waits for it.
    internal static bool Running;

    // Once she is through, her seal stays on the bar until the run is over.
    internal static bool Sealed;

    private void OnDestroy() => Running = false;

    private void LateUpdate()
    {
        if (!Camera.main) return;
        transform.position = (Vector2)Camera.main.transform.position + Vector2.up * .35f;
    }

    private IEnumerator Run(System.Action done)
    {
        Running = true;
        const float land = .1f, rest = .55f;
        float whole = T.ShowSilence + T.ShowTime + land + rest;
        BaseEnemyManager.FrozenUntil = Time.time + whole;
        CursorManager.Instance.Spare(whole + .4f);
        Bullets.I.Clear();
        LevelAudio.Instance.Duck(.05f, T.ShowSilence + .3f);
        var group = gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
        group.sortingLayerName = "Foreground";
        group.sortingOrder = 34;
        yield return new WaitForSeconds(T.ShowSilence);
        // Smaller ones behind it come first and stay out like a fan.
        var small = new Transform[6];
        string[] art = { "hans_hold", "hans_hug", "hans_empty", "hans_hold", "hans_hug", "hans_empty" };
        for (int i = 0; i < small.Length; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            small[i] = Window(new Vector2(3.1f, 2.6f), art[i], null, i * 3);
            small[i].localPosition = new Vector3(side * (5.4f + .5f * (i / 2)), 2f - 1.9f * (i / 2));
            StartCoroutine(Pop(small[i], (i % 3 - 1) * 7f));
            Sfx.Play(Sound.Pop, .35f, .7f + .08f * i, 0f, true);
            yield return new WaitForSeconds(.05f);
        }
        yield return new WaitForSeconds(.18f);
        // Two by two they close towards the middle, and then she is there at once.
        for (int pair = 0; pair < 3; pair++)
        {
            StartCoroutine(Gulp(small[pair * 2]));
            StartCoroutine(Gulp(small[pair * 2 + 1]));
            Sfx.Play(Sound.Tick, .6f, .8f + .2f * pair, 0f, true);
            yield return new WaitForSeconds(.12f);
        }
        _view = Window(new Vector2(9.4f, 6.1f), "hans_hug", Localization.Get("install.show"), 24);
        // Heavy: it comes down from the front, and everything around it feels the blow.
        for (float t = 0f; t < 1f && Juice.Motion > 0f; t += Time.deltaTime / land)
        {
            _view.localScale = Vector3.one * Mathf.Lerp(1.25f, 1f, t * t);
            yield return null;
        }
        BarBody.Middle(16f);
        StartCoroutine(Settle());
        Glitch.Kick(1f, .4f);
        Sfx.Play(Sound.Thud, .8f, .6f);
        Juice.Ring(transform.position, .16f);
        RunHud.Say("install.done");
        yield return new WaitForSeconds(.7f);
        // One block more than there is room for.
        _over.gameObject.SetActive(true);
        _view.localScale = new Vector3(1.02f, .99f, 1f);
        Sfx.Play(Sound.Pop, .5f, .6f);
        yield return new WaitForSeconds(Mathf.Max(0f, T.ShowTime - 1f));
        // Everything goes down into the taskbar, where it stays.
        Sfx.Play(Sound.Swoosh, .5f, .8f);
        for (float t = 0f; t < 1f; t += Time.deltaTime / .3f)
        {
            float k = t * t;
            _view.localPosition = Vector3.down * (6f * k);
            _view.localScale = new Vector3(1f - .75f * k, 1f - .9f * k, 1f);
            yield return null;
        }
        Sealed = true;
        BarBody.Middle(26f);
        BarBody.Seal(true);
        RunHud.Grab();
        Sfx.Play(Sound.Thud, .8f, .5f);
        done?.Invoke();
        Destroy(gameObject);
    }

    private static IEnumerator Gulp(Transform window)
    {
        Vector3 from = window.localPosition;
        for (float t = 0f; t < 1f; t += Time.deltaTime / .16f)
        {
            float k = t * t * t;
            window.localPosition = from * (1f + .12f * Mathf.Sin(Mathf.Clamp01(t * 2f) * Mathf.PI) * (1f - k) - k);
            window.localScale = Vector3.one * (1f - .7f * k);
            yield return null;
        }
        Destroy(window.gameObject);
    }

    private IEnumerator Settle()
    {
        Spring wide = new() { Value = .05f * Juice.Motion };
        for (float t = 0f; t < .6f; t += Time.deltaTime)
        {
            float squash = wide.Step(0f, 3.2f, .4f, Time.deltaTime);
            _view.localScale = new Vector3(1f + squash, 1f - squash * 1.2f, 1f);
            yield return null;
        }
        _view.localScale = Vector3.one;
    }

    private static IEnumerator Pop(Transform window, float turn)
    {
        for (float t = 0f; t < 1f && window; t += Time.deltaTime / .24f)
        {
            float k = 1f - (1f - t) * (1f - t) * (1f - t), over = Mathf.Sin(t * Mathf.PI) * .14f * Juice.Motion;
            window.localScale = new Vector3(k + over, k - over * .6f, 1f);
            window.localRotation = Quaternion.Euler(0f, 0f, turn * k);
            yield return null;
        }
        if (window) window.localScale = Vector3.one;
    }

    private Transform Window(Vector2 size, string art, string title, int order)
    {
        var body = new GameObject("Window").transform;
        body.SetParent(transform, false);
        const string layer = "Foreground";
        VirusDirector.Paper(body, new Color32(214, 196, 240, 255), layer, order, size, title == null ? .4f : .62f);
        VirusDirector.Plate(body, "ds_mini frame", UiKit.FrameBorder, title == null ? .4f : .62f, layer, order + 1, Vector2.zero, size);
        var face = VirusDirector.Quad(body, Color.white, layer, order + 2, Vector2.zero, Vector2.one);
        face.drawMode = SpriteDrawMode.Simple;
        face.sprite = VirusArt.Get(art);
        float tall = size.y * (title == null ? .66f : .62f);
        if (face.sprite) face.transform.localScale = Vector3.one * (tall / face.sprite.bounds.size.y);
        face.transform.localPosition = new Vector3(title == null ? 0f : -size.x * .24f, title == null ? -.18f : -.1f);
        if (title == null) return body;
        VirusDirector.Text(body, title, UiKit.Ink, layer, order + 3, new Vector2(size.x * .2f, .7f), new Vector2(4.6f, 2f), 5.4f, TMPro.TextAlignmentOptions.Center).textWrappingMode = TMPro.TextWrappingModes.Normal;
        VirusDirector.Text(body, Localization.Get("install.show.small"), UiKit.Ink, layer, order + 3, new Vector2(size.x * .2f, -.75f), new Vector2(4.4f, 1f), 3f, TMPro.TextAlignmentOptions.Center, false).textWrappingMode = TMPro.TextWrappingModes.Normal;
        // The title of the setup, white on blue like every other one.
        VirusDirector.Text(body, Localization.Get("install.title"), Color.white, layer, order + 3, new Vector2(-.35f, size.y * .5f - .37f), new Vector2(size.x - 1.6f, .5f), 3.2f, TMPro.TextAlignmentOptions.Left);
        // The bar, full to the last block.
        VirusDirector.Quad(body, UiKit.Ink, layer, order + 2, new Vector2(0f, -size.y * .37f), new Vector2(8.1f, .56f));
        for (int i = 0; i < 24; i++) VirusDirector.Quad(body, UiKit.Virus, layer, order + 3, new Vector2((i - 11.5f) * .33f, -size.y * .37f), new Vector2(.27f, .42f));
        _over = VirusDirector.Quad(body, UiKit.Virus, layer, order + 4, new Vector2(4.13f, -size.y * .37f), new Vector2(.27f, .5f)).transform;
        _over.gameObject.SetActive(false);
        return body;
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The old Mindows start screen, once each time the game is opened. The first pass of the bar is ordinary.
// On the second a purple block gets in behind the three blue ones, eats them and runs into the end of the bar. That shakes the
// letters loose. The paws of the logo grab for them, miss, and everything falls onto the desktop below. Nobody looks out of the mask.
// The purple block stays: it is handed to the desktop, where it becomes the lock on the photo.
public class İntroController : MonoBehaviour
{
    [SerializeField] private CanvasGroup introGroup;
    [SerializeField] private GameObject introObj;
    [SerializeField] private AudioClip _clip;
    [Tooltip("Black before the logo, start and length of the ordinary pass, length of the pass with the purple block")]
    [SerializeField] private float blackTime = .12f, firstAt = .3f, firstPass = .95f, secondPass = 1.25f;
    [Tooltip("Stillness after the blow, then the paws grab for the falling letters this long, and how far they reach")]
    [SerializeField] private float stillTime = .2f, grabTime = .62f, grabReach = 58f;
    [Tooltip("Seconds between two falling letters, and until the desktop is there")] [SerializeField] private float letterStep = .012f, cutAfter = .3f;
    [Tooltip("Pull on the falling letters, and what is left of their speed on the taskbar")] [SerializeField] private float gravity = 3600f, bounce = .28f;

    // The three blocks inside the bar, in units of the bar. Left and Right are the ends of its frame.
    private const float Left = -466f, Right = 466f, Gap = 54f, Taskbar = -478f;
    private static readonly Color32 Purple = new(150, 50, 235, 255);
    // Middle of each part in the 2000 pixel drawing of the logo, and its size there.
    private static readonly (string name, float x, float y, float w, float h)[] Parts =
    {
        ("logo_mask", 1004f, 923.5f, 958f, 541f), ("logo_ear_l", 592.5f, 482f, 399f, 374f), ("logo_ear_r", 1417.5f, 482f, 399f, 374f),
        ("logo_paw_l", 631f, 1361f, 562f, 544f), ("logo_paw_r", 1379f, 1361f, 562f, 544f)
    };

    private sealed class Part { public RectTransform Body; public Vector2 Home; public Spring Hop, Lift; public float Goal; }
    private sealed class Drop { public RectTransform Body; public Vector2 Speed; public float At, Turn, Floor; public int Hits; }

    private readonly List<Part> _parts = new();
    private readonly List<Drop> _drops = new();
    private Spring _bump;
    private static bool _played;
    private bool _running;

    internal static bool Played => _played;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() => _played = false;

    private void Start()
    {
        if (!_running && introObj) introObj.SetActive(false);
    }

    // done gets the purple block, already lying above the desktop.
    internal void Play(Action<RectTransform> done)
    {
        _played = _running = true;
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        StartCoroutine(Show(done));
    }

    private static bool Skip => Input.anyKeyDown;

    private IEnumerator Show(Action<RectTransform> done)
    {
        // Covers every screen shape.
        var black = transform.GetChild(0);
        ((RectTransform)black).sizeDelta = new Vector2(5200f, 3000f);
        introGroup.alpha = 1f;
        var stuff = transform.GetChild(1);
        stuff.gameObject.SetActive(false);
        var bar = GetComponentInChildren<Animator>(true);
        bar.enabled = false;
        var row = (RectTransform)bar.transform.Find("Bars");
        row.gameObject.SetActive(true);
        var blocks = row.GetComponentsInChildren<Image>(true);
        // From left to right, the way they travel.
        Array.Sort(blocks, (a, b) => a.rectTransform.anchoredPosition.x.CompareTo(b.rectTransform.anchoredPosition.x));
        foreach (var block in blocks) { block.gameObject.SetActive(true); block.enabled = false; }
        yield return null;

        var kept = Block();
        kept.gameObject.SetActive(false);
        var barRect = (RectTransform)bar.transform;
        Arrange(stuff, barRect);
        Vector2 barHome = barRect.anchoredPosition;
        float second = firstAt + firstPass, hit = second + secondPass, fall = hit + stillTime;
        bool calm = Juice.Motion <= 0f, skipped = false, struck = false;
        int eaten = 0;
        for (float t = 0f; t < fall; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
        {
            if (t > .1f && Skip) { skipped = true; break; }
            float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
            // There at once, like the real one.
            if (t >= blackTime && !stuff.gameObject.activeSelf)
            {
                stuff.gameObject.SetActive(true);
                // The text comes from the table when it is switched on. Its last line then starts under the M.
                var name = stuff.Find("Logo").GetComponent<TMP_Text>();
                int line = name.text.LastIndexOf('\n');
                if (line >= 0) name.text = name.text.Insert(line + 1, "<space=11>");
            }
            if (t < second)
            {
                float tail = Left - Gap * 3f + (Right - Left + Gap * 3f) * Mathf.Clamp01((t - firstAt) / firstPass);
                for (int i = 0; i < blocks.Length; i++) Put(blocks[i], tail + i * Gap, t >= firstAt);
            }
            else
            {
                float k = Mathf.Clamp01((t - second) / secondPass), purple = Left - Gap * 6f + (Right - Left + Gap * 6f) * k;
                for (int i = 0; i < blocks.Length; i++)
                {
                    // They run, the first one fastest. It does not help.
                    float x = Left + i * Gap + (420f + 190f * i) * k;
                    if (i == eaten && purple > x - Gap * .8f)
                    {
                        eaten++;
                        kept.localScale = Vector3.one * (1f + .14f * eaten);
                        Sfx.Play(Sound.Pop, .35f, .8f + .15f * eaten);
                        // The other parts of the logo feel every bite.
                        if (!calm) _parts[eaten].Hop.Speed += 190f;
                    }
                    Put(blocks[i], x, i >= eaten);
                }
                kept.position = row.TransformPoint(new Vector3(purple, blocks[0].transform.localPosition.y));
                kept.gameObject.SetActive(purple >= Left);
                if (t >= hit && !struck)
                {
                    struck = true;
                    _bump.Speed += calm ? 0f : 900f;
                    if (!calm) foreach (var part in _parts) part.Hop.Speed += 260f;
                    Sfx.Play(Sound.Thud, .5f, .8f);
                }
            }
            barRect.anchoredPosition = barHome + Vector2.right * _bump.Step(0f, 6f, .3f, dt);
            Move(dt, calm);
            yield return null;
        }

        kept.gameObject.SetActive(true);
        if (skipped || calm) kept.localScale = Vector3.one;
        barRect.anchoredPosition = barHome;
        kept.position = row.TransformPoint(new Vector3(Right, blocks[0].transform.localPosition.y));
        if (!skipped && !calm)
        {
            Loosen(stuff);
            for (float t = 0f; t < grabTime && !Skip; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
            {
                float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
                Fall();
                Grab(t / grabTime);
                Move(dt, false);
                barRect.anchoredPosition = barHome + Vector2.right * _bump.Step(0f, 6f, .3f, dt);
                kept.position = row.TransformPoint(new Vector3(Right, blocks[0].transform.localPosition.y));
                yield return null;
            }
            LetGo();
            for (float t = 0f; t < cutAfter && !Skip; t += Mathf.Min(Time.unscaledDeltaTime, .034f))
            {
                Fall();
                kept.localScale = Vector3.one * Mathf.SmoothStep(1f + .14f * eaten, 1f, t / .12f);
                yield return null;
            }
            kept.localScale = Vector3.one;
        }
        // The screen goes, what fell off it goes on falling.
        black.gameObject.SetActive(false);
        stuff.gameObject.SetActive(false);
        introGroup.blocksRaycasts = false;
        if (_clip && AudioManager.instance) AudioManager.instance.PlaySound(_clip);
        done(kept);
        while (_drops.Count > 0)
        {
            Fall();
            yield return null;
        }
        _running = false;
        introObj.SetActive(false);
    }

    private static void Put(Image block, float x, bool there)
    {
        block.rectTransform.anchoredPosition = new Vector2(x, block.rectTransform.anchoredPosition.y);
        block.enabled = there && x >= Left - 1f && x <= Right + 1f;
    }

    // One axis for the logo, the name and the bar, and the logo cut into the five parts it is drawn from.
    private void Arrange(Transform stuff, RectTransform bar)
    {
        bar.anchoredPosition = new Vector2(0f, bar.anchoredPosition.y);
        var logo = (RectTransform)stuff.Find("Logo");
        logo.anchoredPosition += Vector2.left * 69f;
        foreach (RectTransform child in stuff)
        {
            if (child == logo || child == bar) continue;
            // The names left, the jam right, both at the same margin.
            child.anchoredPosition += child.anchoredPosition.x < 0f ? new Vector2(19f, 0f) : new Vector2(-32f, 9f);
        }
        RectTransform panda = null;
        foreach (RectTransform child in logo)
        {
            if (child.GetComponent<Image>()) panda = child;
            else if (child.anchoredPosition.x < 0f) child.anchoredPosition += Vector2.right * 20f;
        }
        if (!panda) return;
        panda.anchoredPosition += new Vector2(-22.6f, 17f);
        panda.GetComponent<Image>().enabled = false;
        float unit = panda.sizeDelta.x / 2000f;
        foreach (var part in Parts)
        {
            var home = new Vector2((part.x - 1000f) * unit, (1000f - part.y) * unit);
            var body = UiKit.Picture(panda, part.name, home.x, home.y, part.w * unit, part.h * unit, VirusArt.Get(part.name)).rectTransform;
            _parts.Add(new Part { Body = body, Home = home });
        }
    }

    // Right paw first, that is where the letters start. Then the left one, then both, always too late.
    private void Grab(float k)
    {
        _parts[4].Goal = k is > .04f and < .3f or > .62f ? -grabReach : 0f;
        _parts[3].Goal = k is > .32f and < .56f or > .7f ? -grabReach : 0f;
    }

    private void Move(float dt, bool calm)
    {
        for (int i = 0; i < _parts.Count; i++)
        {
            var part = _parts[i];
            float hop = part.Hop.Step(0f, 6f, .35f, dt), lift = calm ? part.Goal : part.Lift.Step(part.Goal, 4.5f, .62f, dt);
            part.Lift.Value = lift;
            part.Body.anchoredPosition = part.Home + Vector2.up * (hop + lift);
            // A paw turns inwards as it reaches, an ear goes up on the side of the paw below it.
            if (i > 2) part.Body.localRotation = Quaternion.Euler(0f, 0f, (i == 3 ? -1f : 1f) * lift * .22f + hop * .4f);
            else if (i > 0) part.Body.localRotation = Quaternion.Euler(0f, 0f, (i == 1 ? -1f : 1f) * _parts[i + 2].Lift.Value * .14f + hop * .8f);
        }
    }

    // Every letter of the name becomes a thing of its own, from right to left.
    private void Loosen(Transform stuff)
    {
        var letters = new List<(float x, RectTransform body)>();
        foreach (var text in stuff.Find("Logo").GetComponentsInChildren<TMP_Text>())
        {
            text.ForceMeshUpdate();
            for (int i = 0; i < text.textInfo.characterCount; i++)
            {
                var letter = text.textInfo.characterInfo[i];
                if (!letter.isVisible) continue;
                Vector3 middle = text.transform.TransformPoint((letter.bottomLeft + letter.topRight) * .5f);
                Vector2 at = transform.InverseTransformPoint(middle);
                float scale = text.transform.lossyScale.x / transform.lossyScale.x;
                var copy = UiKit.Label(transform, letter.fontAsset, letter.character.ToString(), at.x, at.y, 200f, 200f, letter.pointSize, letter.color, TextAlignmentOptions.CenterGeoAligned);
                copy.font = letter.fontAsset;
                copy.textWrappingMode = TextWrappingModes.NoWrap;
                copy.transform.localScale = Vector3.one * scale;
                letters.Add((at.x, copy.rectTransform));
            }
            text.enabled = false;
        }
        letters.Sort((a, b) => b.x.CompareTo(a.x));
        for (int i = 0; i < letters.Count; i++) Release(letters[i].body, i * letterStep);
        Sfx.Play(Sound.Swoosh, .5f, .8f);
    }

    // The parts of the panda follow what they could not hold.
    private void LetGo()
    {
        // In the order they are drawn, so the paws stay in front of the mask.
        foreach (var part in _parts) part.Body.SetParent(transform, true);
        for (int i = _parts.Count - 1; i >= 0; i--) Release(_parts[i].Body, (_parts.Count - 1 - i) * .06f);
    }

    private void Release(RectTransform body, float after) => _drops.Add(new Drop
    {
        Body = body, At = Time.unscaledTime + after, Speed = new Vector2(UnityEngine.Random.Range(-60f, 60f), 90f),
        Turn = UnityEngine.Random.Range(-150f, 150f), Floor = Taskbar + UnityEngine.Random.Range(10f, 34f)
    });

    // Down to the taskbar, one bounce, a short rest, and off behind the lower edge.
    private void Fall()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
        for (int i = _drops.Count - 1; i >= 0; i--)
        {
            var drop = _drops[i];
            if (Time.unscaledTime < drop.At) continue;
            drop.Speed.y -= gravity * dt;
            drop.Body.anchoredPosition += drop.Speed * dt;
            drop.Body.localRotation *= Quaternion.Euler(0f, 0f, drop.Turn * dt);
            var at = drop.Body.anchoredPosition;
            if (at.y < -760f)
            {
                Destroy(drop.Body.gameObject);
                _drops.RemoveAt(i);
                continue;
            }
            if (drop.Hits > 1 || at.y > drop.Floor || drop.Speed.y > 0f) continue;
            drop.Body.anchoredPosition = new Vector2(at.x, drop.Floor);
            if (++drop.Hits == 1)
            {
                drop.Speed = new Vector2(drop.Speed.x, -drop.Speed.y * bounce);
                drop.Turn *= .5f;
                if (i % 5 == 0) Sfx.Play(Sound.Tick, .25f, UnityEngine.Random.Range(.6f, 1.3f));
                continue;
            }
            drop.Speed = Vector2.zero;
            drop.Turn = 0f;
            drop.At = Time.unscaledTime + .45f + (i % 7) * .05f;
        }
    }

    // The same size as the blue ones, drawn on the canvas itself, so it can outlive this screen.
    private RectTransform Block()
    {
        var box = UiKit.Round(transform.parent, "Purple block", 0, 0, 22, 22, 4, new Color32(74, 12, 130, 255));
        UiKit.Round(box, "Face", 0, 0, 18, 18, 3, Purple);
        UiKit.Round(box, "Shine", 0, 4, 12, 6, 3, new Color32(214, 160, 255, 255));
        box.SetAsLastSibling();
        return box;
    }
}

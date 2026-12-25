using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// What lost runs leave on the desktop: a print for each, the head that did it, a broken pointer by the bin.
// Lives behind the windows and never takes a click. Kept in memory only, gone when the game closes.
public sealed class DesktopTraces : MonoBehaviour
{
    private static readonly float[] SlotX = { 410, 585, 760, 935, 1110 }, SlotTilt = { -6, 4, -3, 6, -5 };
    internal const float PrintW = 150f, PrintH = 176f, SlotY = 916f;
    private const int AlbumSize = 10;
    private readonly List<RectTransform> _prints = new();
    private RectTransform _peek, _wanted;
    private Spring _rise, _drop, _squash, _tilt;
    private float _peekShown, _hideUntil, _age, _nextLook, _look;
    private bool _landed, _binned;

    internal RectTransform Newest { get; private set; }
    internal float NewestTilt { get; private set; }
    internal bool AlbumFull { get; private set; }
    // The hand of Hansette straightens the newest print, so it lands crooked.
    internal float Crooked = 9f;

    private static Vector2 At(float x, float y) => new(x - 960f, 540f - y);

    // One lost run as a print: the floor of that level and the head on it.
    internal static RectTransform Print(Transform parent, RunProgress.Loss loss, float x, float y, float scale)
    {
        var card = UiKit.Box(parent, "Print", x, y, PrintW * scale, PrintH * scale, new Color32(127, 157, 185, 255));
        UiKit.Box(card, "Paper", 0, 0, (PrintW - 6f) * scale, (PrintH - 6f) * scale, Color.white);
        var hole = UiKit.Box(card, "Picture", 0, 13f * scale, 130f * scale, 130f * scale, Color.white);
        hole.gameObject.AddComponent<RectMask2D>();
        UiKit.Picture(hole, "Floor", 0, 0, 250f * scale, 132f * scale, Portal.Floor(loss.Level)).preserveAspect = false;
        var heads = VirusArt.I ? VirusArt.I.Heads : null;
        if (heads == null || loss.Head < 0 || loss.Head >= heads.Length)
        {
            // Nobody to blame: the pointer lies there alone.
            UiKit.Picture(card, "Broken", 0f, 13f * scale, 116f * scale, 116f * scale, VirusArt.Get("cursor_broken_top"));
            return card;
        }
        var set = heads[loss.Head];
        // Pushes out of the picture, over the paper.
        UiKit.Picture(card, "Head", 6f * scale, 16f * scale, 116f * scale, 116f * scale, loss.Level < 2 ? set.Clean : loss.Level < 3 ? set.Two : loss.Level < 4 ? set.Three : set.Four);
        return card;
    }

    internal void Build(TMP_FontAsset font, bool fresh)
    {
        foreach (Transform child in transform) Destroy(child.gameObject);
        _prints.Clear();
        Newest = null;
        var album = RunProgress.Album;
        AlbumFull = album.Count >= AlbumSize;
        for (int i = Mathf.Max(0, album.Count - SlotX.Length); i < album.Count; i++)
        {
            var at = At(SlotX[i % SlotX.Length], SlotY);
            var print = Print(transform, album[i], at.x, at.y, 1f);
            print.localRotation = Quaternion.Euler(0f, 0f, SlotTilt[i % SlotX.Length]);
            _prints.Add(print);
        }
        if (_prints.Count > 0)
        {
            Newest = _prints[^1];
            NewestTilt = SlotTilt[(album.Count - 1) % SlotX.Length];
        }
        Bin();
        Wanted(font);
        Peek();
        _landed = !fresh;
        _age = fresh ? 0f : 9f;
        _drop = new Spring { Value = fresh ? 40f : 0f };
        if (!fresh) Crooked = 0f;
        Update();
    }

    private void Bin()
    {
        int n = RunProgress.SessionLosses;
        int count = n >= 6 ? 3 : n >= 3 ? 2 : n >= 1 ? 1 : 0;
        Vector2[] at = { new(140, 70), new(33, 66), new(146, 112) };
        float[] tilt = { -28f, 24f, -84f };
        for (int i = 0; i < count; i++)
            UiKit.Picture(transform, "Broken", at[i].x - 960, 540 - at[i].y, 46, 54, VirusArt.Get(i % 2 == 0 ? "cursor_broken_top" : "cursor_broken_bottom"))
                .rectTransform.localRotation = Quaternion.Euler(0f, 0f, tilt[i]);
    }

    // The head that beat the player most often. Not a hunt poster: the last place it was seen.
    private void Wanted(TMP_FontAsset font)
    {
        int best = -1;
        for (int i = 0; i < RunProgress.Blame.Length; i++) if (RunProgress.Blame[i] > 1 && (best < 0 || RunProgress.Blame[i] > RunProgress.Blame[best])) best = i;
        if (best < 0 || !VirusArt.I || best >= VirusArt.I.Heads.Length) return;
        int level = 1;
        foreach (var loss in RunProgress.Album) if (loss.Head == best) level = loss.Level;
        _wanted = UiKit.Picture(transform, "Last seen", 153 - 960, 540 - 712, 236, 336, VirusArt.Get("wanted_card")).rectTransform;
        Vector2 In(float x, float y, float w, float h) => new(x + w / 2 - 118, 168 - y - h / 2);
        var head = UiKit.Picture(_wanted, "Head", 0, 17, 172, 166, VirusArt.I.Heads[best].Clean);
        Juice.Add(head.transform, 2.5f, .015f);
        UiKit.Picture(_wanted, "Marks", 0, 17, 192, 178, VirusArt.Get("wanted_marks"));
        var p = In(16, 4, 172, 28);
        UiKit.Label(_wanted, font, "<b>" + Localization.Get("desk.lastSeen") + "</b>", p.x, p.y, 172, 30, 24, Color.white, TextAlignmentOptions.Left);
        p = In(14, 254, 208, 32);
        UiKit.Label(_wanted, font, "<b>" + Localization.Format("desk.lastSeenLevel", level) + "</b>", p.x, p.y, 208, 34, 26, UiKit.Ink, TextAlignmentOptions.Left);
        p = In(14, 288, 208, 30);
        UiKit.Label(_wanted, font, Localization.Format("desk.lastSeenCount", RunProgress.Blame[best]), p.x, p.y, 208, 32, 24, UiKit.Ink, TextAlignmentOptions.Left);
        _wanted.localRotation = Quaternion.Euler(0f, 0f, 2f);
    }

    // The latest winner looks over the taskbar and ducks when the pointer comes close.
    private void Peek()
    {
        _peek = null;
        int head = RunProgress.KillerHead;
        if (!RunProgress.LastLoss || head < 0 || !VirusArt.I || head >= VirusArt.I.Heads.Length) return;
        var sprite = VirusArt.I.Heads[head].Clean;
        _peek = UiKit.Box(transform, "Winner", 1252 - 960, 540 - 1100, 150, 150, Color.clear);
        var rim = VirusArt.Get(sprite.name + "_rim");
        if (rim) UiKit.Picture(_peek, "Rim", 0, 0, 150, 150, rim);
        UiKit.Picture(_peek, "Head", 0, 0, 150, 150, sprite);
        int times = head < RunProgress.Blame.Length ? RunProgress.Blame[head] : 1;
        _peekShown = times >= 3 ? 116f : times == 2 ? 88f : 60f;
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        if (!Portal.Open) _age += dt;
        if (Newest && !AlbumFull)
        {
            // Falls the last bit onto the wallpaper, squashes once and stays.
            float y = _age > .05f || _landed ? _drop.Step(0f, 5f, .5f, dt) : _drop.Value;
            if (!_landed && y < 2f) { _landed = true; _squash.Speed = -2.4f * Juice.Motion; }
            float s = _squash.Step(0f, 6f, .35f, dt);
            var slot = At(SlotX[(RunProgress.Album.Count - 1) % SlotX.Length], SlotY);
            Newest.anchoredPosition = slot + Vector2.up * (Mathf.Max(-4f, y) * Juice.Motion);
            Newest.localScale = new Vector3(1f - s * .6f, 1f + s, 1f);
            Newest.localRotation = Quaternion.Euler(0f, 0f, NewestTilt + _tilt.Step(Crooked, 4f, .4f, dt));
        }
        if (AlbumFull) ThrowAway();
        if (!_peek) return;
        Vector2 mouse = Input.mousePosition;
        if (Vector2.Distance(RectTransformUtility.WorldToScreenPoint(null, _peek.position), mouse) < 170f * Screen.height / 1080f) _hideUntil = Time.unscaledTime + .9f;
        bool up = _age > .75f && Time.unscaledTime > _hideUntil;
        // Checks both sides now and then, like someone who should not be there.
        if (Time.unscaledTime > _nextLook) { _nextLook = Time.unscaledTime + Random.Range(1.1f, 2.6f); _look = _look > 0f ? -7f : _look < 0f ? 0f : 7f; }
        float shown = _rise.Step(up ? _peekShown : -20f, up ? 2.6f : 6f, up ? .45f : .9f, dt);
        _peek.anchoredPosition = new Vector2(1252 - 960, -482f - 75f + shown);
        _peek.localRotation = Quaternion.Euler(0f, 0f, Mathf.MoveTowardsAngle(_peek.localEulerAngles.z, _look * Juice.Motion, 90f * dt));
    }

    // Ten prints are enough: they fly into the bin one after another and the album starts again.
    private void ThrowAway()
    {
        if (_binned || _age < 1.4f) return;
        var bin = At(86, 78);
        bool left = false;
        for (int i = 0; i < _prints.Count; i++)
        {
            if (!_prints[i]) continue;
            float k = Mathf.Clamp01((_age - 1.4f - i * .12f) / .5f);
            var from = At(SlotX[(RunProgress.Album.Count - _prints.Count + i) % SlotX.Length], SlotY);
            float e = k * k * (3f - 2f * k);
            _prints[i].anchoredPosition = Vector2.Lerp(from, bin, e) + Vector2.up * (Mathf.Sin(k * Mathf.PI) * 150f);
            _prints[i].localScale = Vector3.one * (1f - e * .85f);
            _prints[i].localRotation = Quaternion.Euler(0f, 0f, e * -200f);
            if (k < 1f) left = true; else _prints[i].gameObject.SetActive(false);
        }
        if (left) return;
        _binned = true;
        RunProgress.Album.Clear();
    }
}

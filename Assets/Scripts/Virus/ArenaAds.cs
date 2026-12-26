using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

// Her windows in a fight. A dashed frame first, then a wall for the sword, bullets and enemies.
// It lies on the floor, so every bullet and every warning is drawn over it.
// Three fast cuts of the hand open it: the close button falls off, and it pays what its title bar promised.
// What the player left open on the desktop stands in the first fight. Those windows pay nothing.
// It never leaves by itself. When the room is won it is no wall any more and pays at the first cut.
public sealed class ArenaAds : MonoBehaviour
{
    [System.Serializable]
    public class Tuning
    {
        [Tooltip("Windows per room, per level, and how many may stand at once. Those from the desktop come on top")] public int[] PerRoom = { 2, 2, 3, 3 };
        public int AtOnce = 2;
        [Tooltip("Seconds after the start of a wave, between two of them, and of the empty frame before one lands")] public float First = 1.2f;
        public float Every = 9f, Ghost = .5f;
        [Tooltip("Seconds without a window after the sword was hit")] public float Mercy = .8f;
        [Tooltip("Longest side of the picture in units")] public float Longest = 2.6f;
        [Tooltip("Units that stay free to the middle of a door and to the sword")] public float DoorGap = 2.04f;
        public float SwordGap = 2.5f;
        [Tooltip("Units to every wall, folder, burning tile and other window. The sword fits through")] public float Clear = 1.02f;
        [Tooltip("No window with more bullets than this")] public int Bullets = 40;
        [Tooltip("What it pays: coins, or health when the player has this much or less")] public int Coins = 15;
        public int Heal = 15, HeartBelow = 50;
        [Tooltip("Units per second at which it pushes enemies out")] public float Shove = 7f;
        [Tooltip("After each cut: width of the gap in units, and degrees it hangs")] public float[] Gaps = { .055f, .13f };
        public float[] Leans = { 3f, 7f };
        [Tooltip("Units the upper half slides at the second cut, and seconds everything holds still at the last one")] public float Slip = .11f;
        public float Pause = .07f;
        [Tooltip("Close button that falls off: height of the jump in units, and size")] public float Leap = 1.48f;
        public float Grow = 1.5f;
        [Tooltip("Units from the pieces up to the number of the reward")] public float RewardUp = .83f;
        [Tooltip("Windows from the desktop: size, longest side of their drawing, and units to the sword")] public Vector2 LeftWindow = new(3.4f, 1.6f);
        public float LeftPicture = .95f;
        public float LeftGap = 1.5f;
        [Tooltip("Brightness of the hedges beside the room on a wide screen")] public float SideLight = .5f;
    }

    // The whole window until the first cut. Then two of them, each showing its own side.
    private sealed class Half
    {
        public Transform Root;
        public SpriteRenderer Picture;
        public TextMeshPro[] Words;
        public Material Skin;
        // From the cut into this half.
        public Vector2 At, Side;
    }

    private sealed class Ad
    {
        public Transform Body;
        public Half Top, Low;
        public GameObject Dash;
        public SpriteRenderer Ink;
        public Transform Close;
        public readonly List<TextMeshPro> Words = new();
        public string[] Says;
        public Sprite One, Two;
        public Rect Area;
        public bool Landed, Soft, Heart, Free;
        public float Age, NextCut, Way = 1f;
        public int Cuts;
        public Spring In, Turn, Push, Gap, Slip;
        public Vector2 PushWay;
    }

    // Something that fell off a window.
    private struct Piece
    {
        public Transform Body;
        public Half Half;
        public Vector2 Speed;
        public Vector3 Size;
        public float Spin, Age, Life, Grow;
    }

    private const string Layer = "Foreground";
    // Orders inside one window. The window as a whole lies on the grass, under the burning tiles and the lanes.
    private const int Order = 0, Orders = 10;
    // What falls off flies over the enemies, still under the bullets.
    private const int Flying = 28;
    private const float TitleBar = .44f, Strip = .52f, Side = .08f, Corner = .2f;
    // 22 pixels at full HD. Nothing on a window is smaller, only a long title may go down to 14.
    private const float Small = 2.04f, Title = 1.3f;
    // The one advert with labels in its picture instead of a sentence. The line below it belongs to it.
    private const string Faces = "ad4_once_sonra", FacesLine = "pop.6";

    private static ArenaAds _instance;
    private readonly List<Ad> _ads = new();
    private readonly List<Ad> _old = new();
    private readonly List<Piece> _pieces = new();
    // Windows of the desktop that wait for a place.
    private readonly List<string> _due = new();
    private Room _room;
    private int _wave, _left, _next, _health;
    private float _wait, _age, _hurtAt;

    private static Tuning T => VirusTuning.I.Ads;

    internal static void Attach()
    {
        _instance = new GameObject("Arena ads").AddComponent<ArenaAds>();
        _instance._next = Random.Range(0, PopupStorm.Adverts.Length);
    }

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
        foreach (var ad in _ads) Away(ad);
        foreach (var ad in _old) Away(ad);
        foreach (var piece in _pieces) if (piece.Half != null) Destroy(piece.Half.Skin);
    }

    private static void Away(Ad ad)
    {
        if (ad.Body) Destroy(ad.Body.gameObject);
        if (ad.Low == null) return;
        Destroy(ad.Top.Skin);
        Destroy(ad.Low.Skin);
    }

    // ---------------------------------------------------------------- what the others ask

    internal static bool BlocksBullet(Vector2 at, float radius)
    {
        if (!_instance) return false;
        foreach (var ad in _instance._ads)
            if (Wall(ad) && at.x > ad.Area.xMin - radius && at.x < ad.Area.xMax + radius && at.y > ad.Area.yMin - radius && at.y < ad.Area.yMax + radius) return true;
        return false;
    }

    // Adds the windows to the boxes the sword has to go around. Returns the new count.
    internal static int Solids(Rect[] boxes, int count, float grow)
    {
        if (!_instance) return count;
        foreach (var ad in _instance._ads)
            if (Wall(ad) && count < boxes.Length)
                boxes[count++] = new Rect(ad.Area.xMin - grow, ad.Area.yMin - grow, ad.Area.width + grow * 2f, ad.Area.height + grow * 2f);
        return count;
    }

    // The same for a window that is only announced.
    internal static bool Covers(Vector2 at, float radius)
    {
        if (!_instance) return false;
        foreach (var ad in _instance._ads)
            if (!ad.Soft && RoomLayout.Gap(ad.Area, at) < radius) return true;
        return false;
    }

    // The first wave of a room is about to come and its furniture stands. In the first fight the windows of the desktop are already there.
    internal static void Ready(Room room)
    {
        if (!_instance || WindowTally.Left.Count == 0 || room.Role == RoomRole.Guardian) return;
        _instance.Enter(room);
        for (int i = 0; i < WindowTally.Left.Count && i < 3; i++) _instance._due.Add(WindowTally.Left[i]);
        WindowTally.Left.Clear();
        for (int i = 0; _instance._due.Count > 0 && _instance.OpenLeft(.119f * i); i++) { }
    }

    private static bool Wall(Ad ad) => ad.Landed && !ad.Soft;

    // The room is won: every window is only a dashed frame now, and still pays.
    internal static void RoomDone()
    {
        if (!_instance) return;
        foreach (var ad in _instance._ads)
        {
            if (ad.Soft) continue;
            if (!ad.Landed) _instance.Land(ad);
            ad.Soft = true;
            Outline(ad.Top, false);
            if (ad.Low != null) Outline(ad.Low, false);
            ad.Dash.SetActive(true);
        }
    }

    private static void Outline(Half half, bool on)
    {
        foreach (var view in half.Root.GetComponentsInChildren<SpriteRenderer>(true))
            if (view.name is "Frame" or "Shade" or "Ink") view.enabled = on;
    }

    // The hand went from a to b. The sword has to be at the window, so nothing is cut from behind a hedge.
    internal static void Cut(Vector2 a, Vector2 b, Vector2 sword, float speed)
    {
        var t = VirusTuning.I;
        if (!_instance || speed < t.CutSpeed) return;
        for (int i = _instance._ads.Count - 1; i >= 0; i--)
        {
            var ad = _instance._ads[i];
            if (!ad.Landed || Time.time < ad.NextCut || !RoomLayout.OverEdge(ad.Area, a, b)) continue;
            if (!ad.Soft && RoomLayout.Gap(ad.Area, sword) > t.CutReach) continue;
            ad.NextCut = Time.time + t.CutGap;
            _instance.Strike(ad, i, a, b);
        }
    }

    // ---------------------------------------------------------------- the room

    private void Update()
    {
        var dungeon = DungeonController.Instance;
        var cursor = CursorManager.Instance;
        if (!dungeon || !cursor || !dungeon.CurrentRoom) return;
        var room = dungeon.CurrentRoom;
        Enter(room);
        if (_old.Count > 0 && !dungeon.InTransition)
        {
            foreach (var old in _old) Away(old);
            _old.Clear();
        }
        Fall(GameManager.Instance.IsFrozen ? 0f : Mathf.Min(Time.unscaledDeltaTime, .034f));
        float dt = CursorManager.CombatActive ? Time.deltaTime : 0f;
        Move(dt);
        if (dt <= 0f) return;
        if (cursor.CursorHealth < _health) _hurtAt = Time.time;
        _health = cursor.CursorHealth;
        if (room.Status == RoomStatus.cleared) { RoomDone(); return; }
        if (room.EnemiesLeft == 0) return;
        if (room.Wave != _wave) { _wave = room.Wave; _age = 0f; }
        _age += dt;
        _wait -= dt;
        if (_due.Count > 0 && _wait <= 0f)
        {
            if (!OpenLeft(0f)) _wait = .4f;
            return;
        }
        int standing = 0;
        foreach (var ad in _ads) if (!ad.Free) standing++;
        if (standing >= T.AtOnce || _left <= 0 || _wait > 0f || _age < T.First || room.Role is RoomRole.Start or RoomRole.Guardian or RoomRole.Card) return;
        if (Bullets.I.Count > T.Bullets || Time.time - _hurtAt < T.Mercy || VirusDirector.Showing.Length > 0) return;
        var advert = Next();
        float unit = T.Longest / Mathf.Max(advert.W, advert.H * 1.3f);
        var size = new Vector2(advert.W * unit + Side * 2f, advert.H * unit + TitleBar + (advert.Art == Faces ? Strip : 0f) + Side);
        if (!Spot(cursor.transform.position, size, false, out var at))
        {
            // Another picture has another shape, and the player moves.
            _wait = .4f;
            return;
        }
        _left--;
        _wait = T.Every;
        Open(advert, at, size, unit);
    }

    private void Enter(Room room)
    {
        if (room == _room) return;
        // What was left behind stays on its wall until the camera is gone.
        _old.AddRange(_ads);
        _ads.Clear();
        _due.Clear();
        _room = room;
        _wave = 0;
        _left = T.PerRoom[VirusTuning.LevelIndex];
        _wait = 0f;
    }

    // The two banners would be unreadable at this size.
    private PopupStorm.Advert Next()
    {
        var all = PopupStorm.Adverts;
        for (int i = 0; i < all.Length; i++)
        {
            var advert = all[_next++ % all.Length];
            if (advert.W < advert.H * 3f) return advert;
        }
        return all[0];
    }

    // early: it stands before the fight begins, so it may be closer to the sword and keeps to the top and the bottom.
    private bool Spot(Vector2 sword, Vector2 size, bool early, out Vector2 at)
    {
        Vector2 centre = _room.transform.position;
        at = centre;
        var layout = _room.Layout;
        Vector2 reach = Vector2.Max(Vector2.zero, Room.FullArena - Vector2.one * T.Clear - size * .5f);
        for (int i = 0; i < 80; i++)
        {
            at = centre + new Vector2(Random.Range(-reach.x, reach.x), Random.Range(-reach.y, reach.y));
            if (early) at.y = centre.y + Mathf.Max(0f, reach.y - Random.Range(0f, .3f)) * (Random.value < .5f ? -1f : 1f);
            var area = new Rect(at - size * .5f, size);
            if (RoomLayout.Gap(area, sword) < (early ? T.LeftGap : T.SwordGap) || (layout && !layout.Free(area, T.Clear))) continue;
            bool free = true;
            foreach (var door in _room.DoorList)
            {
                if (!door.HasNextRoom) continue;
                Vector2 way = (Vector2)door.transform.position - centre;
                way = new Vector2(Mathf.Clamp(way.x, -Room.FullArena.x, Room.FullArena.x), Mathf.Clamp(way.y, -Room.FullArena.y, Room.FullArena.y));
                if (RoomLayout.Gap(area, centre + way) < T.DoorGap) { free = false; break; }
            }
            if (!free) continue;
            var wide = new Rect(area.min - Vector2.one * T.Clear, area.size + Vector2.one * (T.Clear * 2f));
            foreach (var other in _ads) if (other.Area.Overlaps(wide)) { free = false; break; }
            if (free) return true;
        }
        return false;
    }

    // ---------------------------------------------------------------- building

    // The empty window: shadow, bar, paper, frame, and a place for one picture.
    private Ad Begin(Vector2 at, Vector2 size, Sprite one, float width, Vector2 place)
    {
        var ad = new Ad { Area = new Rect(at - size * .5f, size), One = one };
        ad.Body = new GameObject("Arena ad").transform;
        ad.Body.SetParent(transform, false);
        ad.Body.position = at;
        Sorted(ad.Body, "Background", 1);
        ad.Dash = Dashes(ad.Body, size);
        var content = new GameObject("Content").transform;
        content.SetParent(ad.Body, false);
        ad.Top = new Half { Root = content };
        // All of them have the round corners of the frame.
        Rounded(content, "Shade", 0, new Vector2(.09f, -.12f), size, new Color(.04f, 0f, .08f, .55f));
        ad.Ink = Rounded(content, "Ink", 1, Vector2.zero, size + Vector2.one * .074f, UiKit.Dark);
        ad.Ink.enabled = false;
        // The bar under the frame keeps its colour when the frame is gone.
        Rounded(content, "Bar", 2, Vector2.zero, size - Vector2.one * .08f, new Color32(0, 84, 227, 255));
        Rounded(content, "Paper", 3, new Vector2(0f, -TitleBar * .5f), new Vector2(size.x - .08f, size.y - TitleBar - .08f), UiKit.Paper);
        var picture = ad.Top.Picture = new GameObject("Picture").AddComponent<SpriteRenderer>();
        picture.transform.SetParent(content, false);
        picture.transform.localPosition = place;
        picture.sprite = ad.One;
        if (ad.One) picture.transform.localScale = Vector3.one * (width / ad.One.bounds.size.x);
        picture.sortingLayerName = Layer;
        picture.sortingOrder = Order + 4;
        var frame = VirusDirector.Plate(content, "literally bos frame", new Vector4(40f, 40f, 40f, 122f), .36f, Layer, Order + 5, Vector2.zero, size);
        frame.name = "Frame";
        return ad;
    }

    private void End(Ad ad)
    {
        var size = ad.Area.size;
        ad.Close = Button(ad.Top.Root, new Vector2(size.x * .5f - .27f, size.y * .5f - TitleBar * .5f));
        ad.Top.Words = ad.Words.ToArray();
        ad.Says = System.Array.ConvertAll(ad.Top.Words, word => word.text);
        ad.Top.Root.gameObject.SetActive(false);
        _ads.Add(ad);
        Sfx.Play(Sound.Tick, .4f, .8f);
    }

    private static void Sorted(Transform body, string layer, int order)
    {
        var group = body.gameObject.AddComponent<SortingGroup>();
        group.sortingLayerName = layer;
        group.sortingOrder = order;
    }

    // One window that was still open when the game was started, with the same words. False when there is no place now.
    private bool OpenLeft(float after)
    {
        var size = T.LeftWindow;
        if (!Spot(CursorManager.Instance.transform.position, size, true, out var at)) return false;
        string key = _due[0];
        _due.RemoveAt(0);
        // The same drawing it had on the desktop.
        string art = PopupStorm.ArtOf(key);
        var drawing = (art == null ? null : VirusArt.Get(art)) ?? VirusArt.Get("uyari icon");
        float paper = -TitleBar * .5f, left = -size.x * .5f, face = T.LeftPicture, from = left + face + .2f;
        // Begin wants the width. A tall drawing keeps to the same longest side.
        float width = drawing ? face * Mathf.Min(1f, drawing.bounds.size.x / drawing.bounds.size.y) : face;
        var ad = Begin(at, size, drawing, width, new Vector2(left + .1f + face * .5f, paper));
        ad.Free = true;
        ad.Age = T.Ghost - .2f - after;
        // The title is never cut short, it gets smaller.
        var title = Label(ad, Localization.Get(key + ".title"), Color.white, new Vector2(-.16f, size.y * .5f - TitleBar * .5f), new Vector2(size.x - .62f, .36f), TextAlignmentOptions.Left);
        Fit(title, 2.8f);
        title.fontSizeMin = Title;
        title.textWrappingMode = TextWrappingModes.NoWrap;
        title.overflowMode = TextOverflowModes.Overflow;
        // The words of some windows stand under the bare key.
        string text = Localization.Has(key + ".text") ? key + ".text" : key;
        float room = size.x * .5f - .12f - from;
        Fit(Label(ad, Localization.Get(text), UiKit.Dark, new Vector2(from + room * .5f, paper), new Vector2(room, size.y - TitleBar - .12f), TextAlignmentOptions.Left), 2.8f);
        End(ad);
        return true;
    }

    private void Open(PopupStorm.Advert advert, Vector2 at, Vector2 size, float unit)
    {
        float w = advert.W * unit, h = advert.H * unit, top = size.y * .5f - TitleBar;
        var ad = Begin(at, size, VirusArt.Get(advert.Art), w, new Vector2(0f, top - h * .5f));
        ad.Two = advert.Other != null ? VirusArt.Get(advert.Other) : null;
        ad.Heart = CursorManager.Instance.CursorHealth <= T.HeartBelow;
        var content = ad.Top.Root;
        bool faces = advert.Art == Faces;
        for (int i = faces ? 1 : 0; i < advert.Texts.Length; i++)
        {
            var text = advert.Texts[i];
            var place = new Vector2(text.At.center.x * unit - w * .5f, top - text.At.center.y * unit);
            var label = Label(ad, Localization.Get(text.Key), text.White ? Color.white : UiKit.Dark, place, text.At.size * unit, TextAlignmentOptions.Center);
            if (faces)
            {
                // The drawn plate is too small for words that can be read in a fight.
                label.fontSize = Small + .1f;
                var wide = new Vector2(label.GetPreferredValues().x + .16f, .32f);
                label.rectTransform.sizeDelta = wide;
                Plate(content, 6, place, wide + Vector2.one * .05f, UiKit.Dark);
                Plate(content, 7, place, wide, Color.white);
                continue;
            }
            Fit(label, text.Size * unit * 13f);
        }
        if (faces) Fit(Label(ad, Localization.Get(FacesLine), UiKit.Dark, new Vector2(0f, top - h - Strip * .5f), new Vector2(size.x - .3f, Strip - .04f), TextAlignmentOptions.Center), 2.4f);
        // What it pays is on its title bar from the start.
        float bar = top + TitleBar * .5f, left = -size.x * .5f + .3f;
        var icon = new GameObject("Reward").AddComponent<SpriteRenderer>();
        icon.transform.SetParent(content, false);
        icon.transform.localPosition = new Vector2(left, bar);
        icon.sprite = VirusArt.Get(ad.Heart ? "heart" : "coin_kb");
        if (icon.sprite) icon.transform.localScale = Vector3.one * (.32f / Mathf.Max(icon.sprite.bounds.size.x, icon.sprite.bounds.size.y));
        icon.sortingLayerName = Layer;
        icon.sortingOrder = Order + 6;
        int pays = ad.Heart ? T.Heal : CursorManager.Instance.ApplyCoinGain(T.Coins);
        Label(ad, "+" + pays, Color.white, new Vector2(left + .62f, bar), new Vector2(.8f, .36f), TextAlignmentOptions.Left).fontSize = 3f;
        End(ad);
    }

    private static SpriteRenderer Plate(Transform parent, int order, Vector2 at, Vector2 size, Color color)
    {
        var view = VirusDirector.Plate(parent, "solid", Vector4.zero, 1f, Layer, Order + order, at, size);
        view.color = color;
        return view;
    }

    private static Sprite _round;

    // A plate with the corner of the window frame.
    private static SpriteRenderer Rounded(Transform parent, string name, int order, Vector2 at, Vector2 size, Color color)
    {
        if (!_round)
        {
            const int wide = 64;
            var texture = new Texture2D(wide, wide, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[wide * wide];
            for (int i = 0; i < pixels.Length; i++)
            {
                float away = new Vector2(i % wide - 31.5f, i / wide - 31.5f).magnitude;
                pixels[i] = new Color32(255, 255, 255, (byte)(255f * Mathf.Clamp01(32f - away)));
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            _round = Sprite.Create(texture, new Rect(0, 0, wide, wide), Vector2.one * .5f, 32f / Corner, 0, SpriteMeshType.FullRect, Vector4.one * 31f);
            _round.hideFlags = HideFlags.DontSave;
        }
        var view = Plate(parent, order, at, size, color);
        view.name = name;
        view.sprite = _round;
        view.size = size;
        return view;
    }

    private static TextMeshPro Label(Ad ad, string text, Color color, Vector2 at, Vector2 size, TextAlignmentOptions align)
    {
        var label = VirusDirector.Text(ad.Top.Root, text, color, Layer, Order + 8, at, size, 3f, align);
        ad.Words.Add(label);
        return label;
    }

    private static void Fit(TextMeshPro label, float largest)
    {
        label.textWrappingMode = TextWrappingModes.Normal;
        label.enableAutoSizing = true;
        label.fontSizeMin = Small;
        label.fontSizeMax = Mathf.Max(Small, largest);
    }

    private static Transform Button(Transform parent, Vector2 at)
    {
        var button = new GameObject("Button").transform;
        button.SetParent(parent, false);
        button.localPosition = at;
        Plate(button, Orders + 6, Vector2.zero, Vector2.one * .28f, Color.white);
        Plate(button, Orders + 7, Vector2.zero, Vector2.one * .24f, new Color32(214, 62, 32, 255));
        for (int i = 0; i < 2; i++)
            Plate(button, Orders + 8, Vector2.zero, new Vector2(.19f, .04f), Color.white).transform.localRotation = Quaternion.Euler(0f, 0f, i == 0 ? 45f : -45f);
        return button;
    }

    // White and dark pieces in turn, so it is seen on every floor.
    private static GameObject Dashes(Transform parent, Vector2 size)
    {
        var root = new GameObject("Dash");
        root.transform.SetParent(parent, false);
        var drawn = VirusArt.Get("ad_frame_dash");
        if (drawn)
        {
            var view = Plate(root.transform, 9, Vector2.zero, size, Color.white);
            view.sprite = drawn;
            view.drawMode = SpriteDrawMode.Tiled;
            view.size = size;
            return root;
        }
        const float thick = .06f;
        for (int side = 0; side < 4; side++)
        {
            bool flat = side < 2;
            float length = flat ? size.x : size.y, far = ((flat ? size.y : size.x) - thick) * (side % 2 == 0 ? .5f : -.5f);
            int count = Mathf.Max(3, Mathf.RoundToInt(length / .2f));
            float step = length / count;
            for (int i = 0; i < count; i++)
            {
                float along = (i + .5f) * step - length * .5f;
                Plate(root.transform, 9, flat ? new Vector2(along, far) : new Vector2(far, along),
                    flat ? new Vector2(step, thick) : new Vector2(thick, step), i % 2 == 0 ? Color.white : UiKit.Dark);
            }
        }
        return root;
    }

    // ---------------------------------------------------------------- its life

    private void Land(Ad ad)
    {
        ad.Landed = true;
        ad.Dash.SetActive(false);
        ad.Top.Root.gameObject.SetActive(true);
        ad.In.Value = Juice.Motion > 0f ? 0f : 1f;
        Sfx.Play(Sound.Thud, .35f, 1.3f);
        for (int i = 0; i < 4; i++)
            Fx.Shards(ad.Area.center + new Vector2((i % 2 - .5f) * ad.Area.width, (i / 2 - .5f) * ad.Area.height), Fx.Paper, 2, Vector2.zero, 2.5f);
    }

    private void Move(float dt)
    {
        float step = Mathf.Min(dt, .034f);
        foreach (var ad in _ads)
        {
            ad.Age += dt;
            if (dt > 0f && !ad.Soft) ShoveOut(ad, dt);
            if (!ad.Landed)
            {
                if (ad.Age < T.Ghost) continue;
                Land(ad);
            }
            // It comes down on the floor from in front of the glass.
            float open = Mathf.LerpUnclamped(1.16f, 1f, ad.In.Step(1f, 5f, .5f, step)), lean = 0f;
            if (ad.Cuts > 0) lean = T.Leans[Mathf.Min(ad.Cuts, T.Leans.Length) - 1] * ad.Way * Juice.Motion;
            ad.Body.SetPositionAndRotation(ad.Area.center + ad.PushWay * ad.Push.Step(0f, 6f, .4f, step), Quaternion.Euler(0f, 0f, ad.Turn.Step(lean, 4f, .3f, step)));
            ad.Top.Root.localScale = Vector3.one * open;
            bool second = ad.Two && Juice.Motion > 0f && (int)(Time.time / .119f) / 5 % 2 != 0;
            ad.Top.Picture.sprite = second ? ad.Two : ad.One;
            if (ad.Low == null) continue;
            ad.Low.Root.localScale = ad.Top.Root.localScale;
            ad.Low.Picture.sprite = ad.Top.Picture.sprite;
            Apart(ad, step);
        }
    }

    // Moves the two halves to the width of the last cut.
    private static void Apart(Ad ad, float step)
    {
        float gap = T.Gaps[Mathf.Min(ad.Cuts, T.Gaps.Length) - 1], slip = ad.Cuts > 1 ? T.Slip : 0f;
        if (Juice.Motion > 0f)
        {
            gap = ad.Gap.Step(gap, 7f, .5f, step);
            slip = ad.Slip.Step(slip, 7f, .5f, step);
        }
        var side = ad.Top.Side;
        ad.Top.Root.localPosition = side * (gap * .5f) + new Vector2(side.y, -side.x) * (slip * ad.Way);
        ad.Low.Root.localPosition = side * (gap * -.5f);
        Aim(ad.Top);
        Aim(ad.Low);
    }

    private static readonly int CutId = Shader.PropertyToID("_Cut");

    // The cut goes wherever the piece goes.
    private static void Aim(Half half)
    {
        Vector2 at = half.Root.TransformPoint(half.At), side = half.Root.TransformDirection(half.Side);
        half.Skin.SetVector(CutId, new Vector4(side.x, side.y, Vector2.Dot(at, side), 0f));
    }

    private static Ad _pusher;
    private static float _pushStep;
    private static readonly System.Action<BaseEnemyManager> PushOut = Push;

    private void ShoveOut(Ad ad, float dt)
    {
        _pusher = ad;
        _pushStep = T.Shove * dt;
        BaseEnemyManager.Around(_room, ad.Area.center, ad.Area.size.magnitude * .5f, null, PushOut);
    }

    // To the nearest side that is still inside the space of the enemies.
    private static void Push(BaseEnemyManager enemy)
    {
        float grow = enemy.HitRadius * .7f + .02f;
        var area = _pusher.Area;
        Vector2 at = enemy.transform.position, centre = _instance._room.transform.position, goal = at;
        if (at.x <= area.xMin - grow || at.x >= area.xMax + grow || at.y <= area.yMin - grow || at.y >= area.yMax + grow) return;
        float closest = float.MaxValue;
        for (int k = 0; k < 4; k++)
        {
            Vector2 way = at;
            if (k == 0) way.x = area.xMin - grow;
            else if (k == 1) way.x = area.xMax + grow;
            else if (k == 2) way.y = area.yMin - grow;
            else way.y = area.yMax + grow;
            float cost = Vector2.Distance(way, at);
            if (Mathf.Abs(way.x - centre.x) > 6f || Mathf.Abs(way.y - centre.y) > 2.4f) cost += 100f;
            if (_instance._room.Layout && _instance._room.Layout.Stands(way, grow * .5f)) cost += 50f;
            if (cost >= closest) continue;
            closest = cost;
            goal = way;
        }
        if (enemy.TryGetComponent<Rigidbody2D>(out var body)) body.position = Vector2.MoveTowards(at, goal, _pushStep);
    }

    private void Strike(Ad ad, int index, Vector2 a, Vector2 b)
    {
        Vector2 way = (b - a).normalized;
        ad.Way = way.x < 0f ? 1f : -1f;
        ad.Cuts++;
        bool open = ad.Soft || ad.Cuts >= 3;
        Along(ad.Area, a, way, out var from, out var to);
        Vector2 middle = (from + to) * .5f;
        if (open && ad.Close)
        {
            Drop(new Piece { Body = ad.Close, Speed = way * 1.2f + new Vector2(Random.Range(-.6f, .6f), Mathf.Sqrt(2f * Gravity * T.Leap)), Spin = Random.Range(-420f, 420f), Life = 1f, Grow = T.Grow });
            ad.Close = null;
        }
        bool halves = Part(ad, middle, way, Vector2.Distance(from, to));
        Fx.Shards(middle, Fx.Paper, 4, way, 4f);
        Sfx.Play(Sound.Cut, .5f, .9f + .2f * Mathf.Min(ad.Cuts, 3));
        ad.PushWay = way;
        ad.Push.Speed = 3.4f * Juice.Motion;
        if (!open) return;
        _ads.RemoveAt(index);
        Sfx.Play(Sound.Pop, .5f, .9f);
        Fx.Sheets(ad.Area.center, 4);
        Juice.Ring(ad.Area.center, .09f);
        // Above the pieces, or below them when there is no floor left above.
        float up = ad.Area.yMax + T.RewardUp;
        if (up > _room.transform.position.y + 3.6f) up = ad.Area.yMin - T.RewardUp;
        var reward = new Vector2(ad.Area.center.x, up);
        WindowTally.Count();
        if (ad.Heart) Mend(reward);
        else if (!ad.Free) RoomLayout.Pay(T.Coins, ad.Area.center, 3, reward);
        RunHud.Say("pop");
        if (halves && Juice.Motion > 0f)
        {
            Apart(ad, 0f);
            Fly(ad.Top, way);
            Fly(ad.Low, way);
            Destroy(ad.Body.gameObject);
        }
        else Away(ad);
    }

    // Grass grows again under the sword and the blocks fly from there into the bar.
    private void Mend(Vector2 reward)
    {
        var cursor = CursorManager.Instance;
        Vector2 at = cursor.transform.position;
        cursor.Heal(T.Heal);
        IngameUIManager.Instance.Refill(at, T.Heal);
        GameFeel.Instance.Number(reward, "+" + T.Heal, NumberKind.Heal);
        _room.Decay.Mend(at, VirusTuning.I.HealRadius);
    }

    // The part of a straight line that lies on the window.
    private static void Along(Rect area, Vector2 a, Vector2 way, out Vector2 from, out Vector2 to)
    {
        float enter = float.MinValue, exit = float.MaxValue;
        for (int axis = 0; axis < 2; axis++)
        {
            if (Mathf.Abs(way[axis]) < .0001f) continue;
            float t0 = (area.min[axis] - a[axis]) / way[axis], t1 = (area.max[axis] - a[axis]) / way[axis];
            enter = Mathf.Max(enter, Mathf.Min(t0, t1));
            exit = Mathf.Min(exit, Mathf.Max(t0, t1));
        }
        from = a + way * enter;
        to = a + way * exit;
        if (exit > enter && exit < 1000f) return;
        from = area.center - way * .5f;
        to = area.center + way * .5f;
    }

    // ---------------------------------------------------------------- falling apart

    private const float Gravity = 15f;
    private static Shader _slice;

    // Two copies of the window as it is now. Each shows only its own side of the newest cut.
    private static bool Part(Ad ad, Vector2 middle, Vector2 way, float length)
    {
        if (!_slice) _slice = Resources.Load<Shader>("Slice");
        if (!_slice) return false;
        way = ad.Body.InverseTransformDirection(way);
        Vector2 at = ad.Body.InverseTransformPoint(middle), side = new(-way.y, way.x);
        if (side.y < 0f) side = -side;
        // Everything comes apart with a black edge, the dashed frame of a won room too.
        ad.Dash.SetActive(false);
        if (ad.Low == null)
        {
            if (ad.Close) ad.Close.SetParent(ad.Body, true);
            var copy = Instantiate(ad.Top.Root.gameObject, ad.Body).transform;
            ad.Low = new Half
            {
                Root = copy, Picture = copy.GetChild(ad.Top.Picture.transform.GetSiblingIndex()).GetComponent<SpriteRenderer>(),
                Words = System.Array.ConvertAll(ad.Top.Words, word => copy.GetChild(word.transform.GetSiblingIndex()).GetComponent<TextMeshPro>())
            };
            Dress(ad.Top, 0);
            Dress(ad.Low, Orders);
        }
        Outline(ad.Top, true);
        Outline(ad.Low, true);
        ad.Top.At = ad.Low.At = at;
        ad.Top.Side = side;
        ad.Low.Side = -side;
        float angle = Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg;
        for (int i = 0; i < 2; i++)
        {
            var half = i == 0 ? ad.Top : ad.Low;
            var edge = Plate(half.Root, 9 + i * Orders, at, new Vector2(length, .08f), UiKit.Dark);
            edge.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            edge.sharedMaterial = half.Skin;
        }
        if (ad.Close) ad.Close.SetParent(Vector2.Dot((Vector2)ad.Body.InverseTransformPoint(ad.Close.position) - at, side) >= 0f ? ad.Top.Root : ad.Low.Root, true);
        for (int i = 0; i < ad.Says.Length; i++) Tear(ad.Top.Words[i], ad.Low.Words[i], ad.Says[i], at, side);
        Apart(ad, 0f);
        return true;
    }

    private static void Dress(Half half, int up)
    {
        half.Skin = new Material(_slice) { hideFlags = HideFlags.DontSave };
        foreach (var view in half.Root.GetComponentsInChildren<SpriteRenderer>(true))
        {
            view.sharedMaterial = half.Skin;
            view.sortingOrder += up;
        }
        foreach (var word in half.Words) word.sortingOrder += up;
    }

    // Every letter stays with the half that holds its middle. The other half keeps an empty place for it.
    private static void Tear(TextMeshPro top, TextMeshPro low, string text, Vector2 at, Vector2 side)
    {
        top.text = text;
        top.ForceMeshUpdate();
        var info = top.textInfo;
        StringBuilder above = new(), below = new();
        bool up = true, first = true;
        for (int i = 0; i < info.characterCount; i++)
        {
            var letter = info.characterInfo[i];
            if (letter.index >= text.Length) break;
            if (letter.isVisible)
            {
                Vector2 place = top.transform.localPosition + (letter.bottomLeft + letter.topRight) * .5f;
                bool mine = Vector2.Dot(place - at, side) >= 0f;
                if (first || mine != up)
                {
                    above.Append(mine ? "<alpha=#FF>" : "<alpha=#00>");
                    below.Append(mine ? "<alpha=#00>" : "<alpha=#FF>");
                }
                up = mine;
                first = false;
            }
            above.Append(text[letter.index]);
            below.Append(text[letter.index]);
        }
        top.text = above.ToString();
        low.text = below.ToString();
    }

    private void Fly(Half half, Vector2 way)
    {
        Vector2 side = half.Root.TransformDirection(half.Side);
        // A negative age holds it still.
        Drop(new Piece { Body = half.Root, Half = half, Speed = side * 1.5f + way * .8f + Vector2.up * 1.2f, Spin = half.Side.y >= 0f ? 45f : -45f, Age = -T.Pause, Life = .75f, Grow = 1f });
    }

    private void Drop(Piece piece)
    {
        piece.Body.SetParent(transform, true);
        if (Juice.Motion <= 0f) { Destroy(piece.Body.gameObject); return; }
        Sorted(piece.Body, Layer, Flying);
        piece.Size = piece.Body.localScale;
        _pieces.Add(piece);
    }

    private void Fall(float dt)
    {
        for (int i = _pieces.Count - 1; i >= 0; i--)
        {
            var piece = _pieces[i];
            piece.Age += dt;
            if (piece.Age > 0f)
            {
                piece.Speed += Vector2.down * (Gravity * dt);
                float left = 1f - Mathf.InverseLerp(piece.Life * .7f, piece.Life, piece.Age), grown = 1f - Mathf.Clamp01(piece.Age / .12f);
                piece.Body.position += (Vector3)(piece.Speed * dt);
                piece.Body.Rotate(0f, 0f, piece.Spin * dt);
                piece.Body.localScale = piece.Size * (Mathf.Lerp(1f, piece.Grow, 1f - grown * grown) * left * (2f - left));
                if (piece.Half != null) Aim(piece.Half);
            }
            _pieces[i] = piece;
            if (piece.Age < piece.Life) continue;
            Destroy(piece.Body.gameObject);
            if (piece.Half != null) Destroy(piece.Half.Skin);
            _pieces.RemoveAt(i);
        }
    }
}

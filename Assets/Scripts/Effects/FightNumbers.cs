using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

internal enum NumberKind { Hit, Coin, Heal, Hurt, Shield, Curse }

// Every number of a fight, at the place where it happened. A fixed set of labels, nothing is made while fighting.
public sealed class FightNumbers : MonoBehaviour
{
    // Seconds, units and world text points. A hundred and eight pixels are one unit, ten points are one unit.
    [System.Serializable]
    public class Tuning
    {
        [Header("Numbers")]
        [Tooltip("Cuts on one enemy within this time are one number")] public float Sum = .35f;
        [Tooltip("How long a cut number stays after the last cut, and how long the others stay")] public float HitTime = .5f, OtherTime = 1f;
        [Tooltip("The coins of a kill, and their number, come this much after the last cut")] public float CoinsOut = .26f;
        public float HitSize = 3.2f, CoinSize = 4.4f, HurtSize = 5.2f;
        [Tooltip("Coins, or health, this close in time (Sum) and place are one number")] public float SumNear = 1.85f;
        [Tooltip("Free space between two numbers, and how far health stands above the coins")] public float Gap = .37f, HealAbove = .56f;
        [Header("Getting hurt")] public float HurtStop = .07f;
        [Tooltip("The number stands this far above the sword and follows it for so many seconds of its life")] public float HurtUp = .65f, HurtFollow = .6f, HurtTime = .75f;
        [Tooltip("No other number within this distance of it")] public float HurtAlone = 1.11f;
        [Tooltip("Width of the red line, and of the red and black lines together")] public float HurtRed = .056f, HurtBlack = .074f;
        [Tooltip("Tearing of the screen: strength and seconds")] public Vector2 HurtGlitch = new Vector2(.16f, .12f);
        [Header("Close enemies after their own hit")] [Tooltip("How far a hunter bounces back, how fast, and how long it stands still")] public float BounceBack = .9f;
        public float BounceTime = .12f, BounceRest = .6f;
        [Header("Restore point")] [Tooltip("How far it throws the enemies, and how fast")] public float RestorePush = 3.24f;
        public float RestoreTime = .25f;
        [Header("Curses")] [Tooltip("Curses that worked while a guardian was brought in are shown afterwards, this far apart")] public float CurseGap = .6f;
        public float CurseIcon = .5f;
        [Tooltip("The small sign of a known curse, at most once in this many seconds")] public float CurseEvery = 4f;
        [Header("A hit")] [Tooltip("Size of the drawn cut, and how many pieces fly along it")] public float SlashSize = .7f;
        public int HitPieces = 5;
        [Tooltip("Seconds after contact and units along the swipe")] public AnimationCurve HitRecoil = new AnimationCurve(
            new Keyframe(0f, 0f), new Keyframe(.03f, .22f), new Keyframe(.11f, -.05f), new Keyframe(.22f, 0f));
        [Tooltip("A guardian moves this share of it")] public float HeavyRecoil = .7f;
        [Tooltip("The mark of the sword: seconds, units, width of its ink edge, and the speeds where it starts and is full")] public float SwipeTime = .14f, SwipeWidth = .42f, SwipeInk = .03f;
        public Vector2 SwipeSpeed = new Vector2(3f, 14f);
        [Header("A death, seconds after the last cut")] [Tooltip("Everything stands still until then")] public float DeathStop = .055f;
        [Tooltip("It lands and comes apart: the loudest moment of the sound")] public float TearAt = .19f;
        [Tooltip("End of the bounce, and when it is flat")] public float BounceAt = .26f, FlatAt = .42f;
        [Tooltip("Strength and seconds of the shake")] public Vector2 DeathShake = new Vector2(.09f, .18f);
        [Tooltip("The last one of a room: stop, shake, seconds")] public Vector3 RoomShake = new Vector3(.09f, .1f, .2f);
        [Tooltip("Shortest and longest throw")] public Vector2 ThrowFar = new Vector2(1.4f, 1.7f);
        [Tooltip("All pieces of one death together, with those of its last hit")] public int DeathPieces = 18;
        public float TearSpeed = 8f;
        public Vector2 TearLife = new Vector2(.3f, .55f);
        [Tooltip("The wings flap on for so long, the empty box stands for so long")] public float FlapTime = .25f, EmptyStands = 1f;
        public float CoinPiece = .6f;
        [Tooltip("No more nice to have pieces from the first number on. Above the second the oldest one goes")] public int DecorPieces = 120, MostPieces = 160;
        public FlowTuning Flow = new();
        [Tooltip("Marks of the deleted ones on the floor. At most 12")] public int RemainMost = 12;
        [Header("Room won: select all, delete. Seconds after the last cut")] [Tooltip("The frame starts, and is around everything")] public float SelectFrom = .24f;
        public float SelectFull = .54f;
        [Tooltip("How long it stays full before everything leaves")] public float SelectHold = .16f;
        [Tooltip("Free space around the marks, and the smallest frame")] public float SelectSpace = .8f;
        public Vector2 SelectLeast = new Vector2(3.6f, 2.6f);
        [Tooltip("From the first to the last one that leaves, and how long each one flies")] public float SelectSpread = .1f, FlyTime = .26f;
        [Header("Guardian deleted: the end of Solitaire")] [Tooltip("Stop, first fall, first copy closes, the window of the victory opens")] public float BossStop = .12f;
        public float CardsFrom = .32f, CardsClose = 1.1f, VictoryAt = 1.9f;
        [Tooltip("Copies, seconds between two of them, and between two that close")] public int Cards = 16;
        public float CardEvery = .045f, CardClose = .03f;
        [Tooltip("Units to the side per second, and what a bounce keeps of the height")] public float CardSpeed = 6.5f, CardKeep = .55f;
        [Header("A card falls into the room")] [Tooltip("Starts this large, falls so long, and lies so long before the choice")] public float CardLarge = 1.3f;
        public float CardFall = .18f, CardLies = .07f;
        [Header("Shots")] public float ShotScale = 1f;
        [Tooltip("Degrees the cross rocks. Turned by 45 it would read as a plus")] public float ShotRock = 8f;
        [Tooltip("The wall of arrows: distance of two arrows, and how far each one reaches. No gap to slip through")] public float WallStep = .48f, WallRadius = .2f;
        [Tooltip("From this part of the warning on the cross can be cut down")] public float CrossFrom = .35f;
        [Tooltip("Share of the health of its owner a fallen cross takes")] public float CrossShare = .6f;
        public float CrossFall = .2f, CrossReach = .3f;
        [Tooltip("Most enemy shots at once in a room without a guardian, per level. 0 = no limit")] public int[] RoomShots = { 0, 0, 0, 12 };
        [Header("Guardians")] [Tooltip("Rings and spirals start at least this far from the middle, and take so long to grow there")] public float RingFrom = 1.39f;
        [Tooltip("Free space between the outer edge of the guardian and a new shot")] public float RingGap = .28f;
        public float RingGrow = .5f;
        [Tooltip("Seconds between the marked road and the dash")] public float DashWarn = .6f;
        [Tooltip("Nothing but the guardian and its name for so many seconds after it stands")] public float BossAlone = 1.2f;
        [Tooltip("A cut into a guardian: seconds and width of the white edge, and how hard it is pressed")] public float EdgeTime = .1f, EdgeWide = .11f, EdgeSquash = 3f;
        [Tooltip("A wound: units of the white border around a head and around a guardian, seconds in all, seconds at full width")] public float BurstWide = .26f, BurstBoss = .38f, BurstTime = .36f, BurstHold = .14f;
        [Tooltip("How much it grows for a moment, and how long the picture stands still for a guardian")] public float Swell = .24f, SwellBoss = .11f, BossHitStop = .06f;
        [Tooltip("Seconds the small health bar stays")] public float HitBarTime = 1.6f;
        [Tooltip("Hansette in her three forms: height, and the line around the last two")] public Vector3 HansetteTall = new Vector3(3.1f, 3.5f, 3.9f);
        public float HansetteLine = .05f;
        [Tooltip("Her way out of the shadow of the photo")] public float ShadowBirth = .8f;
        [Header("Recycle card")] public int RecycleHeal = 5;
        public int RecyclePerRoom = 2;
        [Header("Clean wave")] [Tooltip("Seconds until the grass has reached the furthest door")] public float DoorWave = .9f;
        [Header("Setup bar")] public int InstallHalf = 20;
        public float InstallResult = 2.5f;
        [Tooltip("The same when the room is won: then the sign of the door needs the place")] public float InstallWon = 1.2f;
        [Tooltip("How long it crumples and falls")] public float InstallFall = .35f;
        [Header("Her pointer")] [Tooltip("Shortest and longest dash, and seconds per unit")] public Vector2 HandDash = new Vector2(.1f, .26f);
        public float HandPerUnit = .022f, HandOver = .06f, HandPause = .12f;
        [Tooltip("Her yellow box keeps away from shots, and from numbers and the sword")] public float TipFromShot = .56f, TipFromSword = .74f;
    }

    // Everything that only decorates moves in one stream. The cuts of the player steer it, and it keeps away from what can hurt.
    [System.Serializable]
    public class FlowTuning
    {
        [Tooltip("Speed of the stream after a fast stroke, and the speed a cut or a death leaves behind")] public float Speed = 3.4f, CutSpeed = 5.5f, DeathSpeed = 7f;
        [Tooltip("How far such a current reaches, and how long it lasts")] public float Reach = 1.6f, Fade = .7f;
        [Tooltip("How fast a piece takes over the stream, and what it keeps of its own way")] public float Follow = 6f, Own = .3f;
        [Tooltip("Free space around the sword and around a shot")] public float FromSword = .9f, FromShot = .7f;
        [Tooltip("Decorating pieces at once: quiet, after two kills, after four, and while many shots fly")] public Vector4 Most = new(30f, 70f, 90f, 45f);
        [Tooltip("Kills within so many seconds count as one run")] public float Run = 2f;
        [Tooltip("The river: from the fourth kill of a run on, at most this often, this long, and its pieces")] public float RiverEvery = 4f, RiverTime = .95f;
        public int RiverPieces = 16;
    }

    private sealed class Entry
    {
        public TextMeshPro Label;
        public Renderer Face;
        public SpriteRenderer Icon;
        public NumberKind Kind;
        public object Owner;
        public int Sum;
        // Since: seconds since the last amount was added.
        public float Age, Since, Life, Wait;
        // Half the height, and how far it reaches to both sides.
        public float Half, Left, Right;
        public Vector2 At;
        public Spring Pop, X, Y;
        public bool Live, Follow, Hidden;
    }

    // The first one belongs to the player: hurt, or saved by the shield.
    private const int Most = 9, Copies = 8;
    private static readonly Color32 Gold = new(255, 214, 64, 255), Green = new(150, 240, 90, 255), Blood = new(196, 18, 47, 255),
        Sky = new(172, 219, 255, 255), Purple = new(208, 166, 255, 255);
    private readonly Entry[] _all = new Entry[Most];
    private Material _outlined, _plain;
    private readonly TextMeshPro[] _line = new TextMeshPro[Copies * 2];
    private static Tuning T => VirusTuning.I.Fight;

    private void Awake()
    {
        var font = UiKit.Head(IngameUIManager.Instance.HudFont);
        _plain = font.material;
        _outlined = new Material(font.material) { hideFlags = HideFlags.DontSave };
        _outlined.EnableKeyword("OUTLINE_ON");
        _outlined.SetFloat(ShaderUtilities.ID_FaceDilate, .12f);
        _outlined.SetFloat(ShaderUtilities.ID_OutlineWidth, .26f);
        _outlined.SetColor(ShaderUtilities.ID_OutlineColor, UiKit.Dark);
        for (int i = 0; i < Most; i++)
        {
            var label = Label("Number", transform, font, _outlined);
            var icon = new GameObject("Icon").AddComponent<SpriteRenderer>();
            icon.transform.SetParent(label.transform, false);
            icon.sortingLayerName = "Foreground";
            label.gameObject.SetActive(false);
            _all[i] = new Entry { Label = label, Face = label.GetComponent<Renderer>(), Icon = icon };
        }
        // The atlas is too tight for a line this thick, so the lines are copies behind the number: red, and black around it.
        for (int i = 0; i < _line.Length; i++)
        {
            var copy = _line[i] = Label("Line", _all[0].Label.transform, font, _plain);
            float angle = i % Copies * Mathf.PI * 2f / Copies, reach = i < Copies ? T.HurtRed : T.HurtBlack;
            copy.transform.localPosition = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;
            copy.fontSize = T.HurtSize;
            copy.color = i < Copies ? Blood : (Color32)Color.black;
            copy.sortingOrder = i < Copies ? 61 : 60;
            copy.gameObject.SetActive(false);
        }
    }

    private static TextMeshPro Label(string name, Transform parent, TMP_FontAsset font, Material material)
    {
        var label = new GameObject(name).AddComponent<TextMeshPro>();
        label.transform.SetParent(parent, false);
        label.font = font;
        label.fontSharedMaterial = material;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.rectTransform.sizeDelta = new Vector2(4f, .8f);
        label.sortingLayerID = SortingLayer.NameToID("Foreground");
        return label;
    }

    private const float Rise = .12f;

    private void OnDestroy() { if (_outlined) Destroy(_outlined); }

    internal void Show(Vector2 at, int amount, NumberKind kind, object owner)
    {
        if (kind == NumberKind.Hit && owner != null)
            foreach (var known in _all)
            {
                if (!known.Live || known.Kind != NumberKind.Hit || !ReferenceEquals(known.Owner, owner) || known.Since > T.Sum) continue;
                Add(known, amount, "{0}");
                Settle(known, at);
                return;
            }
        // Money that falls together is counted together, where the first of it fell.
        if (kind is NumberKind.Coin or NumberKind.Heal)
            foreach (var known in _all)
            {
                if (!known.Live || known.Kind != kind || known.Follow || known.Since > T.Sum || (known.At - at).sqrMagnitude > T.SumNear * T.SumNear) continue;
                Add(known, amount, "+{0}");
                return;
            }
        var entry = Take(kind, at);
        entry.Owner = owner;
        entry.Sum = amount;
        entry.Label.SetText(kind == NumberKind.Hurt ? "-{0}" : (kind is NumberKind.Coin or NumberKind.Heal) ? "+{0}" : "{0}", amount);
        Dress(entry, null);
        Settle(entry, at);
    }

    private void Add(Entry entry, int amount, string format)
    {
        entry.Sum += amount;
        entry.Age = Mathf.Min(entry.Age, .1f);
        entry.Since = 0f;
        entry.Label.SetText(format, entry.Sum);
        entry.Pop.Speed += 7f * Juice.Motion;
        Dress(entry, null);
    }

    // The restore point: comes above the sword as soon as the number of the blow has gone.
    internal void Restored(int amount)
    {
        var entry = Take(NumberKind.Heal, Sword);
        entry.Follow = true;
        entry.Owner = null;
        entry.Sum = amount;
        entry.Label.SetText("+{0}", amount);
        Dress(entry, null);
        Begin(entry);
    }

    private static Vector2 Sword => CursorManager.Instance ? (Vector2)CursorManager.Instance.transform.position : Vector2.zero;
    private static Vector2 Middle => Camera.main ? (Vector2)Camera.main.transform.position : Vector2.zero;
    private const float Top = 4.4f, Bottom = -3.8f, Wide = 7.7f;

    // Above the sword, below it at the upper edge of the picture.
    private static Vector2 Over(Vector2 sword)
    {
        float up = T.HurtUp;
        return sword + Vector2.up * (sword.y + up > Middle.y + Top ? -up : up);
    }

    private static void Begin(Entry entry)
    {
        entry.At = Over(Sword);
        entry.X = new Spring { Value = entry.At.x };
        entry.Y = new Spring { Value = entry.At.y };
    }

    private static Rect Box(Entry entry, Vector2 at) => Rect.MinMaxRect(at.x - entry.Left, at.y - entry.Half, at.x + entry.Right, at.y + entry.Half);

    private static Rect Grown(Rect box, float by) => Rect.MinMaxRect(box.xMin - by, box.yMin - by, box.xMax + by, box.yMax + by);

    // Finds a free place, first upwards, then down. Health always stands above the coins of the same place.
    private void Settle(Entry entry, Vector2 at)
    {
        if (entry == _all[0]) { Begin(entry); return; }
        Vector2 middle = Middle;
        float top = middle.y + (entry.Kind == NumberKind.Coin ? Top - T.HealAbove : Top);
        at = new Vector2(Mathf.Clamp(at.x, middle.x - Wide, middle.x + Wide), Mathf.Clamp(at.y, middle.y + Bottom, top));
        if (entry.Kind is NumberKind.Coin or NumberKind.Heal)
            foreach (var other in _all)
            {
                if (!other.Live || other.Follow || other.Kind != (entry.Kind == NumberKind.Coin ? NumberKind.Heal : NumberKind.Coin)) continue;
                if ((other.At - at).sqrMagnitude > T.SumNear * T.SumNear) continue;
                entry.At = other.At + Vector2.up * (entry.Kind == NumberKind.Heal ? T.HealAbove : -T.HealAbove);
                return;
            }
        float start = at.y, way = 1f;
        for (int guard = 0; guard < Most * 2; guard++)
        {
            Entry near = null;
            // The rise of a number is part of the distance.
            var box = Grown(Box(entry, at), T.Gap + Rise);
            foreach (var other in _all)
                if (other != entry && other != _all[0] && other.Live && !other.Follow && box.Overlaps(Box(other, other.At))) { near = other; break; }
            if (near == null) break;
            float next = near.At.y + way * (near.Half + entry.Half + T.Gap + Rise + .01f);
            if (way > 0f && next > top) { way = -1f; at.y = start - .01f; next = near.At.y - (near.Half + entry.Half + T.Gap + Rise + .01f); }
            at.y = next;
            if (at.y < middle.y + Bottom) { at.y = start; break; }
        }
        entry.At = at;
    }

    // Asked by her yellow box.
    internal bool Near(Rect box, float distance)
    {
        box = Grown(box, distance);
        foreach (var entry in _all)
            if (entry.Live && !entry.Hidden && entry.Wait <= 0f && box.Overlaps(Box(entry, entry.At))) return true;
        return false;
    }

    // The bold font has no real minus sign, so every sign is written again here.
    internal void Show(Vector2 at, string text, NumberKind kind, object owner)
    {
        if (int.TryParse(text.Trim('+', '-', '\u2212'), NumberStyles.None, CultureInfo.InvariantCulture, out int amount)) { Show(at, amount, kind, owner); return; }
        Show(at, text, kind, null, 0f);
    }

    internal void Show(Vector2 at, string text, NumberKind kind, Sprite icon, float life)
    {
        var entry = Take(kind, at);
        entry.Owner = null;
        entry.Label.text = text;
        entry.Sum = text.Length;
        if (life > 0f) entry.Life = life;
        Dress(entry, icon);
        Settle(entry, at);
    }

    private Entry Take(NumberKind kind, Vector2 at)
    {
        // The player is hurt once at a time. A second call for the same blow only corrects the first.
        var best = _all[(kind is NumberKind.Hurt or NumberKind.Shield) ? 0 : 1];
        for (int i = 2; i < Most && best != _all[0] && best.Live; i++)
            if (!_all[i].Live || _all[i].Age / _all[i].Life > best.Age / best.Life) best = _all[i];
        best.Live = true;
        best.Kind = kind;
        best.Age = best.Since = 0f;
        best.Follow = best == _all[0];
        best.Hidden = false;
        best.Wait = kind == NumberKind.Coin ? T.CoinsOut : 0f;
        best.Life = kind == NumberKind.Hit ? T.HitTime : kind == NumberKind.Hurt ? T.HurtTime : T.OtherTime;
        best.At = at;
        best.Pop = new Spring { Value = Juice.Motion > 0f ? -.5f : 0f };
        return best;
    }

    private void Dress(Entry entry, Sprite icon)
    {
        var kind = entry.Kind;
        entry.Label.color = kind switch
        {
            NumberKind.Coin => Gold, NumberKind.Heal => Green, NumberKind.Hurt => Color.white, NumberKind.Shield => Sky, NumberKind.Curse => Purple, _ => Color.white
        };
        entry.Label.fontSize = kind == NumberKind.Hit ? T.HitSize : (kind is NumberKind.Hurt or NumberKind.Shield) ? T.HurtSize : kind == NumberKind.Curse ? 3.4f : T.CoinSize;
        // Her own blow is never covered by another number.
        int order = (kind is NumberKind.Hurt or NumberKind.Shield) ? 62 : kind == NumberKind.Hit ? 54 : 58;
        entry.Label.sortingOrder = order;
        entry.Icon.sortingOrder = order;
        icon = icon ? icon : kind switch
        {
            NumberKind.Coin => VirusArt.Get("coin_kb"), NumberKind.Heal => VirusArt.Get("heart"),
            NumberKind.Shield => VirusArt.Get("card_Shield") ?? VirusArt.Get("curse_shield"), _ => null
        };
        entry.Icon.sprite = icon;
        entry.Icon.enabled = icon;
        entry.Label.gameObject.SetActive(entry.Wait <= 0f);
        entry.Face.forceRenderingOff = entry.Icon.forceRenderingOff = entry.Hidden;
        if (entry == _all[0])
        {
            bool hurt = kind == NumberKind.Hurt;
            entry.Label.fontSharedMaterial = hurt ? _plain : _outlined;
            foreach (var copy in _line)
            {
                copy.gameObject.SetActive(hurt);
                if (hurt) copy.SetText("-{0}", entry.Sum);
            }
        }
        entry.Half = entry.Label.fontSize * .037f;
        entry.Left = entry.Right = entry.Label.GetPreferredValues().x * .5f;
        if (!icon) return;
        float size = entry.Label.fontSize * (kind == NumberKind.Curse ? .2f : .13f);
        bool alone = kind == NumberKind.Curse && entry.Sum == 0;
        entry.Icon.transform.localScale = Vector3.one * (size / Mathf.Max(icon.bounds.size.x, icon.bounds.size.y));
        entry.Icon.transform.localPosition = alone ? Vector3.zero : new Vector3(-entry.Right - size * .55f, 0f, 0f);
        entry.Left = alone ? size * .5f : entry.Right + size * 1.05f;
        if (alone) entry.Right = entry.Left;
        entry.Half = Mathf.Max(entry.Half, size * .5f);
    }

    private void Update()
    {
        // Runs through a hit stop, stands still in the pause menu.
        if (GameManager.Instance && GameManager.Instance.CurrentState == GameState.Paused) return;
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
        Vector2 middle = Middle;
        var mine = _all[0];
        foreach (var entry in _all)
        {
            if (!entry.Live) continue;
            if (entry.Wait > 0f)
            {
                if ((entry.Wait -= dt) > 0f) continue;
                entry.Label.gameObject.SetActive(true);
            }
            // Nothing stands beside the number of a blow. A cut is old by then, the others wait for their turn.
            bool hide = entry != mine && mine.Live && mine.Kind == NumberKind.Hurt && Grown(Box(entry, entry.At), T.HurtAlone).Contains(mine.At);
            if (hide != entry.Hidden) entry.Face.forceRenderingOff = entry.Icon.forceRenderingOff = entry.Hidden = hide;
            if (entry.Follow && (hide || entry.Age < T.HurtFollow))
            {
                Vector2 goal = Over(Sword);
                entry.At = new Vector2(entry.X.Step(goal.x, 9f, .8f, dt), entry.Y.Step(goal.y, 9f, .8f, dt));
            }
            if (hide && entry.Kind != NumberKind.Hit) continue;
            entry.Age += dt;
            entry.Since += dt;
            float left = (entry.Life - entry.Age) / .14f;
            if (left <= 0f)
            {
                entry.Live = false;
                entry.Owner = null;
                entry.Label.gameObject.SetActive(false);
                continue;
            }
            float pop = Mathf.Clamp(entry.Pop.Step(0f, 5f, .42f, dt), -.6f, .45f), close = left < 1f ? left * (2f - left) : 1f;
            Vector2 at = entry.At + Vector2.up * (Rise * Mathf.Sqrt(entry.Age / entry.Life) * Juice.Motion + pop * .3f);
            at = middle + new Vector2(Mathf.Clamp(at.x - middle.x, -Wide, Wide), Mathf.Clamp(at.y - middle.y, Bottom, Top + .2f));
            var body = entry.Label.transform;
            body.position = at;
            body.localScale = new Vector3(1f - pop * .35f, (1f + pop * .5f) * close, 1f);
        }
    }
}

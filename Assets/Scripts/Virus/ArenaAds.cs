using System.Collections.Generic;
using UnityEngine;

// Her adverts in a fight. On the desktop closing them makes more, here leaving them does.
// They only cover the floor: no hits, no hurt, below every warning, enemy and bullet. One cut closes them.
public sealed class ArenaAds : MonoBehaviour
{
    [System.Serializable]
    public class Tuning
    {
        [Tooltip("Adverts per room, per level")] public int[] PerRoom = { 1, 2, 3, 3 };
        [Tooltip("Seconds between two of them, and until a forgotten one copies itself")] public float Gap = 12f, Copy = 6f;
        [Tooltip("Longest chain of copies")] public int Chain = 3;
        [Tooltip("Longest side in units")] public float Size = 3.6f;
        [Tooltip("No advert with more bullets than this, or with this little health")] public int Bullets = 40, Health = 25;
    }

    private sealed class Ad
    {
        public Transform Body;
        public SpriteRenderer Picture, Coin;
        public float Unit;
        public Sprite One, Two;
        public Vector2 Home, Size;
        public float Age, Copy, Gone = -1f, Way;
        public int Chain;
        public Spring In, Turn;
    }

    private readonly List<Ad> _ads = new();
    private Room _room;
    private int _wave, _left, _next;
    private float _wait, _age, _hurtAt;
    private int _health;

    private static Tuning T => VirusTuning.I.Ads;

    internal static void Attach() => new GameObject("Arena ads").AddComponent<ArenaAds>()._next = Random.Range(0, 8);

    private void Update()
    {
        var dungeon = DungeonController.Instance;
        var cursor = CursorManager.Instance;
        if (!dungeon || !cursor || !dungeon.CurrentRoom) return;
        var room = dungeon.CurrentRoom;
        if (room != _room)
        {
            foreach (var ad in _ads) Destroy(ad.Body.gameObject);
            _ads.Clear();
            _room = room;
            _wave = 0;
            _left = T.PerRoom[VirusTuning.LevelIndex];
            _wait = 0f;
        }
        float dt = CursorManager.CombatActive ? Time.deltaTime : 0f;
        Move(dt, cursor);
        if (GameManager.Instance.IsLevelEnd)
            foreach (var ad in _ads) if (ad.Gone < 0f) Close(ad, 1f);
        if (dt <= 0f) return;
        if (room.Status == RoomStatus.cleared || room.EnemiesLeft == 0)
        {
            // Nobody left to sell anything to.
            for (int i = 0; i < _ads.Count; i++) if (_ads[i].Gone < 0f && _ads[i].Age > .1f * i) Close(_ads[i], 1f);
            return;
        }
        if (cursor.CursorHealth < _health) _hurtAt = Time.time;
        _health = cursor.CursorHealth;
        if (room.Wave != _wave) { _wave = room.Wave; _age = 0f; }
        _age += dt;
        _wait -= dt;
        if (_left <= 0 || _wait > 0f || _age < 2.5f || _ads.Count > 0 || room.Role is RoomRole.Start or RoomRole.Guardian or RoomRole.Card) return;
        if (Bullets.I.Count > T.Bullets || _health <= T.Health || Time.time - _hurtAt < 2f || VirusDirector.Showing.Length > 0) return;
        var at = Spot(cursor.transform.position, null);
        if (!at.HasValue) return;
        _left--;
        _wait = T.Gap;
        Open(at.Value, 0);
    }

    private Vector2? Spot(Vector2 pointer, Ad beside)
    {
        for (int i = 0; i < 12; i++)
        {
            Vector2 centre = _room.transform.position;
            Vector2 at = beside == null ? centre + new Vector2(Random.Range(-5.4f, 5.4f), Random.Range(-2.4f, 2f)) : beside.Home + new Vector2(i % 2 == 0 ? .5f : -.5f, i % 4 < 2 ? -.45f : .45f) * (1 + i / 4);
            if (Mathf.Abs(at.x - centre.x) > 5.6f || Mathf.Abs(at.y - centre.y) > 2.6f) continue;
            if (beside == null && (Vector2.Distance(at, pointer) < 2.5f || (_room.Layout && _room.Layout.Solid(at, 1f)))) continue;
            return at;
        }
        return null;
    }

    private void Open(Vector2 at, int chain)
    {
        var advert = PopupStorm.Adverts[_next++ % PopupStorm.Adverts.Length];
        var ad = new Ad { Home = at, Chain = chain, Copy = T.Copy, One = VirusArt.Get(advert.Art), Two = advert.Other != null ? VirusArt.Get(advert.Other) : null };
        ad.Body = new GameObject("Arena ad").transform;
        ad.Body.SetParent(transform, false);
        ad.Body.position = at;
        const string layer = "Background";
        float unit = T.Size * (advert.W > advert.H * 3f ? 1.4f : 1f) / Mathf.Max(advert.W, advert.H * 1.3f), w = advert.W * unit, h = advert.H * unit;
        ad.Size = new Vector2(w + .12f, h + .42f);
        VirusDirector.Plate(ad.Body, "literally bos frame", new Vector4(40f, 40f, 40f, 90f), .28f, layer, 1, new Vector2(0f, .15f), ad.Size);
        ad.Picture = new GameObject("Picture").AddComponent<SpriteRenderer>();
        ad.Picture.transform.SetParent(ad.Body, false);
        ad.Picture.sprite = ad.One;
        ad.Picture.transform.localScale = Vector3.one * (w / ad.One.bounds.size.x);
        ad.Picture.sortingLayerName = layer;
        ad.Picture.sortingOrder = 2;
        if (advert.Art == "ad5_coin_banner")
        {
            ad.Unit = unit;
            ad.Coin = new GameObject("Coin").AddComponent<SpriteRenderer>();
            ad.Coin.transform.SetParent(ad.Body, false);
            ad.Coin.sprite = VirusArt.Get("ad5_coin_a");
            ad.Coin.transform.localScale = Vector3.one * (78f * unit / ad.Coin.sprite.bounds.size.x);
            ad.Coin.transform.localPosition = new Vector3(60f, 4f) * unit;
            ad.Coin.sortingLayerName = layer;
            ad.Coin.sortingOrder = 3;
        }
        foreach (var text in advert.Texts)
        {
            var place = new Vector2(text.At.center.x * unit - w / 2f, h / 2f - text.At.center.y * unit);
            var label = VirusDirector.Text(ad.Body, "<b>" + Localization.Get(text.Key) + "</b>", text.White ? Color.white : UiKit.Dark, layer, 3, place, text.At.size * unit, 3f, TMPro.TextAlignmentOptions.Center);
            label.textWrappingMode = TMPro.TextWrappingModes.Normal;
            label.enableAutoSizing = true;
            label.fontSizeMin = 1.6f;
            label.fontSizeMax = text.Size * unit * 10f;
        }
        var cross = VirusDirector.Text(ad.Body, "<b>X</b>", Color.white, layer, 3, new Vector2(ad.Size.x / 2f - .2f, h / 2f + .19f), new Vector2(.3f, .3f), 2.4f, TMPro.TextAlignmentOptions.Center);
        cross.name = "X";
        ad.In.Value = Juice.Motion > 0f ? 0f : 1f;
        _ads.Add(ad);
        Sfx.Play(Sound.Pop, .25f, 1.2f, 0f, true);
    }

    private void Close(Ad ad, float way)
    {
        ad.Gone = 0f;
        ad.Way = way;
        Sfx.Play(Sound.Pop, .2f, .8f, 0f, true);
    }

    private void Move(float dt, CursorManager cursor)
    {
        Ad copy = null;
        for (int i = _ads.Count - 1; i >= 0; i--)
        {
            var ad = _ads[i];
            ad.Age += dt;
            if (ad.Gone >= 0f)
            {
                // Falls off the wall of the computer.
                ad.Gone += dt;
                float t = ad.Gone / .3f;
                ad.Body.position = ad.Home + new Vector2(ad.Way * t * .7f, -1.6f * t * t);
                ad.Body.rotation = Quaternion.Euler(0f, 0f, -22f * ad.Way * t);
                ad.Body.localScale = Vector3.one * (1f - t * t);
                if (t < 1f) continue;
                Destroy(ad.Body.gameObject);
                _ads.RemoveAt(i);
                continue;
            }
            float open = ad.In.Step(1f, 5f, .5f, Mathf.Min(dt, .034f));
            ad.Body.localScale = new Vector3(Mathf.LerpUnclamped(.6f, 1f, open), Mathf.LerpUnclamped(.08f, 1f, open), 1f);
            ad.Body.rotation = Quaternion.Euler(0f, 0f, ad.Turn.Step(0f, 4f, .3f, Mathf.Min(dt, .034f)));
            int beat = (int)(Time.time / .119f);
            if (Juice.Motion > 0f)
            {
                if (ad.Two) ad.Picture.sprite = beat / 5 % 2 == 0 ? ad.One : ad.Two;
                else if (ad.Coin)
                {
                    // Walks into her fist in eight steps, is gone for a second, and does it again.
                    int step = beat % 17;
                    ad.Coin.enabled = step < 8;
                    ad.Coin.sprite = VirusArt.Get(step % 2 == 0 ? "ad5_coin_a" : "ad5_coin_b");
                    ad.Coin.transform.localPosition = new Vector3(60f + 22f * step, step % 2 == 0 ? 4f : 16f) * ad.Unit;
                }
                // Every two seconds it wants to be looked at.
                else if (beat % 17 == 0 && Mathf.Abs(ad.Turn.Speed) < 1f) ad.Turn.Speed = 60f;
            }
            Vector2 from = cursor.StrokeStart - ad.Home, to = cursor.StrokeEnd - ad.Home;
            if (dt > 0f && ad.Age > .25f && from != to && cursor.StrokeSpeed > 14f && Hit(from, to, ad.Size * .5f))
            {
                Fx.Sheets(ad.Home, 3);
                Close(ad, Mathf.Sign(to.x - from.x));
                continue;
            }
            if ((ad.Copy -= dt) > 0f || ad.Chain >= T.Chain - 1 || copy != null) continue;
            ad.Copy = float.MaxValue;
            copy = ad;
        }
        if (copy == null) return;
        var at = Spot(cursor.transform.position, copy);
        if (at.HasValue) Open(at.Value, copy.Chain + 1);
    }

    private static bool Hit(Vector2 a, Vector2 b, Vector2 half)
    {
        for (int i = 0; i <= 6; i++)
        {
            Vector2 p = Vector2.Lerp(a, b, i / 6f);
            if (Mathf.Abs(p.x) < half.x && Mathf.Abs(p.y) < half.y) return true;
        }
        return false;
    }
}

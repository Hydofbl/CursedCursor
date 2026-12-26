using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Pictures around the guardians: how they are brought in, and what falls off them. Nothing here can hit or be hit.
internal static class BossActs
{
    private static readonly List<GameObject> _props = new();
    private static Sprite _window, _brick;

    // Part of a drawing. The numbers are pixels of the 1024 pixel original, from its lower left corner.
    private static Sprite Cut(string name, float x, float y, float w, float h)
    {
        var whole = VirusArt.Get(name);
        float k = whole.rect.width / 1024f;
        return Sprite.Create(whole.texture, new Rect(whole.rect.x + x * k, whole.rect.y + y * k, w * k, h * k), Vector2.one * .5f, whole.pixelsPerUnit, 0, SpriteMeshType.FullRect);
    }

    private static Sprite Window => _window ? _window : _window = Cut("boss_error_L3_window", 356, 149, 516, 392);

    private static SpriteRenderer Prop(Sprite sprite, Vector2 at, int order)
    {
        var view = new GameObject("Boss prop").AddComponent<SpriteRenderer>();
        view.sprite = sprite;
        view.sortingLayerName = "MidgroundUp";
        view.sortingOrder = order;
        view.transform.position = at;
        return view;
    }

    // The guardian stands now, so what brought it is gone in the same frame.
    internal static void Clear()
    {
        foreach (var prop in _props) if (prop) Object.Destroy(prop);
        _props.Clear();
    }

    // Level 1: one empty window for each hard step of the camera, down to the place where the guardian will be.
    internal static void Stamp(Vector2 at, int step, float left)
    {
        if (Juice.Motion <= 0f) return;
        var view = Prop(Window, at + new Vector2(.2f - .3f * (2 - step), -.3f + .22f * (2 - step)), 1 + step);
        _props.Add(view.gameObject);
        Object.Destroy(view.gameObject, left + .5f);
    }

    // Level 4: her green pointer runs in and was never a pointer. The shadow from the photo gets up in its place,
    // and the guardian that is set down then is that shadow until its colours come (BossEnemy.Arrive).
    // Deleted: it falls through the room like the cards of a won game, leaves a picture of itself every step,
    // and then all of them close, the first one first. Pictures only, the result window waits for the end of it.
    internal static IEnumerator Cards(Sprite picture, Material skin, Vector2 at, float size)
    {
        var t = VirusTuning.I.Fight;
        int most = Juice.Motion > 0f ? t.Cards : 0;
        var cards = new Fx.Bit[most + 1];
        Vector2 room = DungeonController.Instance.CurrentRoom.transform.position;
        // Two unit tall guardians stand with their middle this far above the lower hedge.
        float tall = picture.bounds.extents.y * size, floor = room.y - 4.1f + Mathf.Min(tall, 1.6f), high = Mathf.Max(1.6f, at.y - floor);
        float way = at.x < room.x ? 1f : -1f, whole = t.CardsClose - t.CardsFrom - .06f;
        // Three falls and two rises between them fill the time until the first one closes.
        float keep = Mathf.Sqrt(t.CardKeep), first = whole / (1f + 2f * keep + 2f * keep * keep), pull = 2f * high / (first * first);
        int made = 0, closed = 0, touched = 0;
        var card = cards[most] = Card(picture, skin, at, size, 17 + most);
        if (card == null) yield break;
        for (float age = 0f; closed < cards.Length; age += Time.unscaledDeltaTime)
        {
            float time = age - t.CardsFrom;
            if (Juice.Motion > 0f && time > 0f && age < t.CardsClose)
            {
                if (touched == 0 && made == 0) Fx.Chips(at, Vector2.up, 8, 180f, 8f, t.TearLife, new Vector2(.8f, 1.3f));
                for (; made < most && time >= made * t.CardEvery; made++)
                    cards[made] = Card(picture, skin, Fall(made * t.CardEvery, first, keep, pull, high, out _) + new Vector2(at.x + way * t.CardSpeed * made * t.CardEvery, floor), size, 17 + made);
                float now = Mathf.Min(time, whole);
                var place = Fall(now, first, keep, pull, high, out int hits);
                card.View.transform.position = place + new Vector2(at.x + way * t.CardSpeed * now, floor);
                float press = place.y < .25f ? .12f * (1f - place.y / .25f) : 0f;
                card.View.transform.localScale = new Vector3(size * (1f + press), size * (1f - press), 1f);
                for (; touched < Mathf.Min(hits, 3); touched++) Sfx.Play(Sound.Cut, .5f, touched == 0 ? 1f : touched == 1 ? 1.189f : 1.498f);
            }
            for (; closed < cards.Length && age >= t.CardsClose + t.CardClose * closed; closed++)
            {
                if (closed % 3 == 0) Sfx.Play(Sound.Tick, .25f, .9f + .04f * closed);
                Fx.Release(ref cards[closed]);
            }
            yield return null;
        }
    }

    // Height above the floor after so many seconds, and how often it has touched it.
    private static Vector2 Fall(float time, float first, float keep, float pull, float high, out int hits)
    {
        hits = 0;
        if (time < first) return Vector2.up * (high - .5f * pull * time * time);
        time -= first;
        float speed = pull * first;
        for (hits = 1; hits < 3; hits++)
        {
            speed *= keep;
            float air = 2f * speed / pull;
            if (time < air) return Vector2.up * (speed * time - .5f * pull * time * time);
            time -= air;
        }
        return Vector2.zero;
    }

    private static Fx.Bit Card(Sprite picture, Material skin, Vector2 at, float size, int order)
    {
        var card = Fx.Hold(picture, at, order);
        if (card == null) return null;
        if (skin) card.View.sharedMaterial = skin;
        card.View.transform.localScale = Vector3.one * size;
        return card;
    }

    internal static readonly Color Dark = new(.05f, .03f, .04f, 1f);

    internal static IEnumerator Unmask(Vector2 at, float birth)
    {
        if (Juice.Motion <= 0f) yield break;
        const float run = .18f, tall = 3.1f, feet = 1.45f;
        var arrow = Prop(VirusArt.Get("hans_arrow") ?? VirusArt.I.Pointer, at, 7);
        arrow.transform.localScale = Vector3.one * Bullets.Native(arrow.sprite);
        _props.Add(arrow.gameObject);
        Object.Destroy(arrow.gameObject, 2f);
        for (float t = 0f; t < run && arrow; t += Time.deltaTime)
        {
            // One stroke of a mouse: quick, a little too far, back.
            float k = t / run, way = k < .72f ? 1.06f * Mathf.SmoothStep(0f, 1f, k / .72f) : 1.06f - .06f * Mathf.SmoothStep(0f, 1f, (k - .72f) / .28f);
            arrow.transform.position = at + new Vector2(6.9f * (1f - way), 0f);
            yield return null;
        }
        if (!arrow) yield break;
        Sfx.Play(Sound.Tick, .3f, .8f);
        // The drawing of the photo ends where the shoulder of Sıraç was. Her own outline fills the other half.
        var her = Prop(VirusArt.Get("uwu hans anime"), at, 5);
        var shadow = Prop(VirusArt.Get("photo_shadow_2"), at, 6);
        her.color = Dark;
        _props.Add(her.gameObject);
        _props.Add(shadow.gameObject);
        Object.Destroy(her.gameObject, 2f);
        Object.Destroy(shadow.gameObject, 2f);
        float full = tall / Mathf.Max(her.sprite.bounds.size.x, her.sprite.bounds.size.y);
        float pause = Mathf.Max(.03f, (birth - run) / 4f);
        for (int i = 0; i < 4 && her && shadow; i++)
        {
            float size = i == 0 ? .35f : i == 1 ? .66f : i == 2 ? 1.08f : 1f;
            Vector2 middle = at + Vector2.down * (feet * (1f - size));
            her.transform.localScale = Vector3.one * (full * size);
            her.transform.position = middle;
            if (shadow.sprite)
            {
                // As tall as she is: the figure fills .67 of the height of its drawing, hers .91.
                float scale = tall * .914f / (shadow.sprite.bounds.size.y * .671f) * size;
                shadow.transform.localScale = Vector3.one * scale;
                shadow.transform.position = middle - new Vector2(shadow.sprite.bounds.max.x, shadow.sprite.bounds.size.y * .027f) * scale;
            }
            if (i == 1 && arrow) arrow.enabled = false;
            Sfx.Play(Sound.Thud, .2f, 1f - .1f * i, 0f, true);
            yield return new WaitForSeconds(pause);
        }
    }

    // ------------------------------------------------ warnings on the floor, under the guardian

    private static bool Alive => BossEnemy.Current && BossEnemy.Current.CurrentState != EnemyState.Die;
    private static Sprite _frame;

    // The turning square of the attack warning (Fx.Marker), behind the one it belongs to.
    internal static IEnumerator Square(Vector2 at, float size, float seconds)
    {
        if (!_frame)
        {
            var tile = VirusArt.Get("hazard_warn");
            float w = tile.rect.width * .51f, h = tile.rect.height * .51f;
            _frame = Sprite.Create(tile.texture, new Rect(tile.rect.xMax - w, tile.rect.yMax - h, w, h), Vector2.one * .5f, tile.pixelsPerUnit * .7f);
        }
        var view = Prop(_frame, at, -7);
        for (float t = 0f; t < seconds && view && Alive; t += Time.deltaTime)
        {
            float grow = Mathf.Ceil(t / seconds * 5f) / 5f;
            view.transform.localScale = Vector3.one * (size * (1.5f - .5f * grow));
            view.transform.rotation = Quaternion.Euler(0f, 0f, grow * 90f);
            view.color = Mathf.FloorToInt(t * 5f) % 2 == 0 ? Color.white : (Color)Fx.Danger;
            yield return null;
        }
        if (view) Object.Destroy(view.gameObject);
    }

    // Where a dash will go: red bars as wide as the body run along the way, and its empty outline waits at the end.
    internal static IEnumerator Road(Vector2 from, Vector2 to, float wide, float seconds, Sprite picture, float size, float face)
    {
        const float step = .52f, bar = .27f, ink = .037f;
        Vector2 way = to - from;
        float length = Mathf.Max(step, way.magnitude - wide * .5f);
        var root = new GameObject("Dash road").transform;
        root.SetPositionAndRotation(from, Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg));
        var solid = VirusArt.Get("solid");
        Vector2 unit = solid.bounds.size;
        var bars = new Transform[Mathf.CeilToInt(length / step)];
        for (int i = 0; i < bars.Length; i++)
        {
            bars[i] = new GameObject("Bar").transform;
            bars[i].SetParent(root, false);
            for (int n = 0; n < 2; n++)
            {
                var view = Prop(solid, Vector2.zero, -11 + n);
                view.transform.SetParent(bars[i], false);
                float line = n == 0 ? ink * 2f : 0f;
                view.transform.localScale = new Vector3((bar + line) / unit.x, (wide + line) / unit.y, 1f);
                view.color = n == 0 ? Color.black : (Color)Fx.Danger;
            }
        }
        Outline(root, picture, to, size, face, ink);
        for (float t = 0f; t < seconds && root && Alive; t += Time.deltaTime)
        {
            // Rolls out from the body, then the bars walk in steps.
            float open = Juice.Motion > 0f ? 1f - Mathf.Pow(1f - Mathf.Clamp01(t / .18f), 3f) : 1f;
            float walk = Juice.Motion > 0f ? Mathf.Floor(t * 12f) / 12f * 2.6f : 0f;
            for (int i = 0; i < bars.Length; i++)
            {
                float along = Mathf.Repeat(i * step + walk, bars.Length * step);
                bars[i].localPosition = new Vector3(along, 0f, 0f);
                bars[i].gameObject.SetActive(along <= length * open);
            }
            yield return null;
        }
        if (root) Object.Destroy(root.gameObject);
    }

    // Copies in red and black around the drawing, and a mask that takes the drawing itself out.
    private static void Outline(Transform root, Sprite picture, Vector2 at, float size, float face, float ink)
    {
        if (!picture || !EnemyVisual.Solid) return;
        var turn = Quaternion.Euler(0f, 0f, face);
        int layer = SortingLayer.NameToID("MidgroundUp");
        var hole = new GameObject("Hole").AddComponent<SpriteMask>();
        hole.transform.SetParent(root, false);
        hole.transform.SetPositionAndRotation(at, turn);
        hole.transform.localScale = Vector3.one * size;
        hole.sprite = picture;
        hole.alphaCutoff = .3f;
        hole.isCustomRangeActive = true;
        hole.frontSortingLayerID = hole.backSortingLayerID = layer;
        hole.frontSortingOrder = -8;
        hole.backSortingOrder = -10;
        for (int i = 0; i < 16; i++)
        {
            bool black = i < 8;
            float angle = i * Mathf.PI * .25f, reach = black ? .06f + ink : .06f;
            var copy = Prop(picture, at + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * reach, black ? -9 : -8);
            copy.transform.rotation = turn;
            copy.transform.localScale = Vector3.one * size;
            copy.transform.SetParent(root, true);
            copy.sharedMaterial = EnemyVisual.Solid;
            copy.color = black ? Color.black : (Color)Fx.Danger;
            copy.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
        }
    }

    // Level 1: a cut knocks an empty window out of the pile. It closes itself, squeezed into its own X.
    internal static IEnumerator Loose(Vector2 at, Vector2 way)
    {
        var view = Prop(Window, at, -6);
        for (int i = 1; i <= 3 && view; i++)
        {
            view.transform.position = at + way * (.9f + .3f * i);
            yield return new WaitForSeconds(.06f);
        }
        Vector2 half = Window.bounds.extents;
        for (float t = 0f; t < .13f && view; t += Time.deltaTime)
        {
            float k = t / .13f;
            view.transform.localScale = new Vector3(1f - .9f * k, 1f - k, 1f);
            view.transform.position = at + way * 1.8f + new Vector2(half.x * .9f, half.y * .8f) * k;
            yield return null;
        }
        if (view) Object.Destroy(view.gameObject);
    }

    // Level 3: one brick with its ink line.
    internal static Transform Brick(Transform parent, int order)
    {
        if (!_brick) _brick = Cut("boss_firewall_L2_wall", 197, 332, 86, 45);
        var line = Prop(_brick, Vector2.zero, order);
        line.color = Color.black;
        line.transform.SetParent(parent, false);
        line.transform.localScale = Vector3.one * (1.45f / parent.lossyScale.x);
        var face = Prop(_brick, Vector2.zero, order + 1);
        face.transform.SetParent(line.transform, false);
        face.transform.localScale = new Vector3(.86f, .74f, 1f);
        return line.transform;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The one new rule every guardian learns with each form. White is coming, red hurts.
public sealed partial class BossEnemy
{
    private static VirusTuning.StageTuning S => VirusTuning.I.Stages;
    private readonly List<GameObject> _left = new();
    private Vector2 Middle => Room.transform.position;

    // Everything a rule has put into the room goes with it.
    private void Sweep()
    {
        foreach (var thing in _left) if (thing) Destroy(thing);
        _left.Clear();
    }

    private GameObject Thing(string name)
    {
        var thing = new GameObject(name);
        thing.transform.position = Middle;
        _left.Add(thing);
        return thing;
    }

    private void Touch() => CursorManager.Instance.TakeDamage(Stats.CurrentDamage, By, transform);

    // ------------------------------------------------ parts of the room

    // The room is cut into boxes. Some of them close: white and pulsing first, then red.
    private IEnumerator Quarantine(int times, int closed)
    {
        const int wide = 3, high = 2;
        Vector2 size = new(14.4f / wide, 7.4f / high);
        for (int turn = 0; turn < times; turn++)
        {
            var root = Thing("Quarantine");
            var areas = new List<Rect>();
            var fills = new List<SpriteRenderer>();
            // The box with the player is always one of them.
            Vector2 at = Pointer - Middle;
            int own = Mathf.Clamp((int)((at.x + 7.2f) / size.x), 0, wide - 1) + wide * Mathf.Clamp((int)((at.y + 3.7f) / size.y), 0, high - 1);
            var boxes = new List<int>();
            for (int i = 0; i < wide * high; i++) if (i != own) boxes.Insert(Random.Range(0, boxes.Count + 1), i);
            boxes.Insert(0, own);
            for (int i = 0; i < closed; i++)
            {
                Vector2 low = new(-7.2f + boxes[i] % wide * size.x, -3.7f + boxes[i] / wide * size.y);
                var area = new Rect(low + Vector2.one * .12f, size - Vector2.one * .24f);
                areas.Add(area);
                fills.Add(VirusDirector.Quad(root.transform, Color.white, "Background", 6, area.center, area.size));
                VirusDirector.Outline(root.transform, area, .1f, UiKit.Ink);
            }
            Sfx.Play(Sound.Swoosh, .4f, .7f);
            for (float t = 0f; t < S.BoxWarn; t += Time.deltaTime)
            {
                float open = Mathf.Clamp01(t / .16f);
                for (int i = 0; i < fills.Count; i++)
                {
                    fills[i].size = areas[i].size * (open + Mathf.Sin(open * Mathf.PI) * .1f);
                    fills[i].color = new Color(1f, 1f, 1f, VirusDirector.Pulse(t) ? .5f : .25f);
                }
                yield return null;
            }
            LevelAudio.Instance.PlayEnemyDash();
            Room.Decay.Pulse(.15f);
            foreach (var fill in fills) { fill.color = new Color32(238, 34, 43, 215); }
            for (float t = 0f; t < S.BoxOn; t += Time.deltaTime)
            {
                Vector2 a = CursorManager.Instance.StrokeEnd - Middle;
                foreach (var area in areas) if (area.Contains(a)) { Touch(); break; }
                yield return null;
            }
            Destroy(root);
            _left.Remove(root);
            yield return new WaitForSeconds(.35f);
        }
    }

    // A white line looks for the player. Found: a frame closes around the place, and the fists fire at it.
    private IEnumerator Scan(int times)
    {
        for (int n = 0; n < times; n++)
        {
            var root = Thing("Scan");
            var line = VirusDirector.Quad(root.transform, Color.white, "Foreground", 6, Vector2.zero, new Vector2(.12f, 7.4f));
            var haze = VirusDirector.Quad(root.transform, new Color(1f, 1f, 1f, .22f), "Background", 7, Vector2.zero, new Vector2(1.6f, 7.4f));
            float from = n % 2 == 0 ? -7.2f : 7.2f, x = from;
            Sfx.Play(Sound.Swoosh, .3f, .5f);
            while (Mathf.Abs(x - from) < 14.4f && (from < 0f ? x < Pointer.x - Middle.x : x > Pointer.x - Middle.x))
            {
                x += (from < 0f ? 1f : -1f) * S.ScanSpeed * Time.deltaTime;
                line.transform.localPosition = new Vector3(x, 0f);
                haze.transform.localPosition = new Vector3(x - Mathf.Sign(-from) * .8f, 0f);
                yield return null;
            }
            Vector2 found = Pointer;
            Destroy(root);
            _left.Remove(root);
            Fx.Marker(found, 1.3f, .7f);
            GameFeel.Instance.Number(found + Vector2.up * .9f, Localization.Get("boss.3.found"), NumberKind.Curse);
            Sfx.Play(Sound.Message, .5f, .7f);
            yield return new WaitForSeconds(.45f);
            for (int i = 0; i < 2 + _stage; i++)
            {
                Shoot();
                Visual.Blow(-5f);
                Vector2 side = Vector2.right * (i % 2 == 0 ? 1.1f : -1.1f);
                Bullets.I.Fan(Me + side, found - Me - side, 5, 11f, 6.2f, Stats.CurrentDamage, Arm(true));
                yield return new WaitForSeconds(.24f);
            }
            yield return new WaitForSeconds(.3f);
        }
    }

    // ------------------------------------------------ the error window

    // It hangs: a trail of itself stays standing, and every copy fires once before it closes.
    private IEnumerator Hang()
    {
        Vector2 from = Me, to = Middle + new Vector2(from.x > Middle.x ? -4.4f : 4.4f, Random.Range(-1.5f, 1.5f));
        var copies = new List<SpriteRenderer>();
        int count = S.HangCopies;
        for (int i = 0; i < count; i++)
        {
            var root = Thing("Hung copy");
            var copy = Grain.On(root.AddComponent<SpriteRenderer>());
            copy.sprite = Visual.Portrait;
            copy.sortingLayerName = "MidgroundUp";
            copy.sortingOrder = -2 - count + i;
            root.transform.position = Vector2.Lerp(from, to, (float)i / count);
            root.transform.localScale = Vector3.one * (Visual.Size * .8f);
            copies.Add(copy);
            Body.MovePosition(Vector2.Lerp(from, to, (i + 1f) / count));
            Sfx.Play(Sound.Tick, .4f, .7f + .06f * i, 0f, true);
            yield return new WaitForSeconds(.1f);
        }
        yield return new WaitForSeconds(S.HangWait);
        for (int i = 0; i < copies.Count; i++)
        {
            Vector2 at = copies[i].transform.position;
            Fx.Marker(at, .9f, .3f);
            yield return new WaitForSeconds(.3f);
            Shoot();
            Bullets.I.Ring(at, 8, 3f, Stats.CurrentDamage, i * .5f, false, Arm());
            Fx.Puffs(at, 0f, .9f);
            _left.Remove(copies[i].gameObject);
            Destroy(copies[i].gameObject);
        }
    }

    private readonly List<Transform> _fakes = new();

    // Three windows, one of them answers. The others are pale and say so.
    private IEnumerator Fakes()
    {
        foreach (float side in new[] { -4.6f, 4.6f })
        {
            var root = Thing("Fake");
            var view = Grain.On(root.AddComponent<SpriteRenderer>());
            view.sprite = Visual.Portrait;
            view.sortingLayerName = "MidgroundUp";
            view.sortingOrder = -2;
            view.color = new Color(.78f, .8f, .86f, 1f);
            root.transform.position = Middle + new Vector2(side, Random.Range(-1.2f, 1.2f));
            root.transform.localScale = Vector3.one * Visual.Size;
            float unit = 1f / Visual.Size;
            VirusDirector.Quad(root.transform, UiKit.Ink, "Foreground", 2, new Vector2(0f, -1.7f * unit), new Vector2(2.36f, .5f) * unit);
            VirusDirector.Quad(root.transform, UiKit.Hint, "Foreground", 3, new Vector2(0f, -1.7f * unit), new Vector2(2.3f, .44f) * unit);
            VirusDirector.Text(root.transform, Localization.Get("boss.1.hung"), UiKit.Ink, "Foreground", 4, new Vector2(0f, -1.7f / Visual.Size), new Vector2(4f, .5f), 3f / Visual.Size, TMPro.TextAlignmentOptions.Center);
            _fakes.Add(root.transform);
            Fx.Puffs(root.transform.position, 0f, 1.2f);
        }
        Sfx.Play(Sound.Pop, .6f, .6f);
        yield return new WaitForSeconds(.4f);
    }

    // Changes its place with one of the two.
    private void Switch()
    {
        var fake = _fakes[Random.Range(0, _fakes.Count)];
        if (!fake) return;
        Vector2 here = Me, there = fake.position;
        Fx.Puffs(here, 0f, 1.1f);
        Fx.Puffs(there, 0f, 1.1f);
        fake.position = here;
        Body.position = there;
        transform.position = there;
        _anchor = there;
        Visual.Blow(8f);
        Sfx.Play(Sound.Swoosh, .5f, 1.2f);
    }

    // ------------------------------------------------ the shadow

    private readonly Vector2[] _strokes = new Vector2[3], _path = new Vector2[64];
    private int _stroke, _step;
    private float _stepAt;

    private void Follow()
    {
        if (Time.time < _stepAt) return;
        _stepAt = Time.time + .05f;
        _path[_step++ % _path.Length] = InBounds(Pointer);
    }

    // It walks the way the player has just gone, a second and a half behind, and drops mines on it.
    private IEnumerator Trace()
    {
        int behind = Mathf.Min(_path.Length - 2, Mathf.RoundToInt(S.TraceBehind / .05f)), at = Mathf.Max(0, _step - behind);
        Vector2 start = _path[at % _path.Length];
        GameFeel.Instance.StartCoroutine(BossActs.Road(Me, start, HitRadius * 2f, .5f, Visual.Portrait, Visual.Size, 0f));
        yield return new WaitForSeconds(.5f);
        _dashing = true;
        Draw();
        LevelAudio.Instance.PlayEnemyDash();
        Vector2 last = Me;
        float far = 0f;
        for (float t = 0f; t < S.TraceTime; t += Time.fixedDeltaTime)
        {
            yield return new WaitForFixedUpdate();
            at = Mathf.Max(0, _step - behind);
            Vector2 next = Vector2.MoveTowards(Me, _path[at % _path.Length], 9f * Time.fixedDeltaTime);
            Visual.Dash = (next - Me).normalized;
            Body.MovePosition(next);
            far += Vector2.Distance(last, next);
            last = next;
            if (far < 3.2f) continue;
            far = 0f;
            Bullets.I.Mine(next, Stats.CurrentDamage, transform);
        }
        _dashing = false;
        Visual.Dash = Vector2.zero;
        Draw();
        // Out of breath: the best moment to cut it.
        Visual.Blow(9f);
        yield return new WaitForSeconds(S.TraceRest);
    }

    // ------------------------------------------------ Hansette

    // Her windows stand around her. As long as one is left she takes no damage.
    private void Hide(int count)
    {
        if (Armor) Destroy(Armor.gameObject);
        var around = new float[count];
        for (int i = 0; i < count; i++) around[i] = 360f * i / count + 90f;
        Armor = Plates.Put(transform, new[] { "pop_terms", "pop_scan", "pop_update", "pop_prize" }, around, 1.5f, 1.9f, true, 26);
        Armor.Gathered = _stage == 2;
        Sfx.Play(Sound.Pop, .6f, .8f);
    }
}

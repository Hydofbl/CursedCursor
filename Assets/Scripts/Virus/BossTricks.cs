using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// From the second form on: one more trick for the error window, the shadow and Hansette, every fourth attack.
public sealed partial class BossEnemy
{
    private int _tricks;
    private bool TrickNow => _stage > 0 && !_fresh && Level != 2 && ++_tricks % 4 == 2;

    private IEnumerator Trick() => Level switch { 0 => NoAnswer(), 1 => Undo(), _ => Paste() };

    private static bool Cuts(Vector2 at, float reach)
    {
        var cursor = CursorManager.Instance;
        return cursor.StrokeStart != cursor.StrokeEnd && cursor.StrokeSpeed > 5f && Bullets.Distance(at, cursor.StrokeStart, cursor.StrokeEnd) < reach;
    }

    // The window hangs and its X runs away. Close it, and the attack is over.
    private IEnumerator NoAnswer()
    {
        var root = Thing("Loose X").transform;
        root.position = Me + new Vector2(.9f, .9f);
        VirusDirector.Quad(root, UiKit.Ink, "Foreground", 10, Vector2.zero, Vector2.one * .76f);
        VirusDirector.Quad(root, Color.white, "Foreground", 11, Vector2.zero, Vector2.one * .64f);
        VirusDirector.Quad(root, new Color32(214, 62, 32, 255), "Foreground", 12, Vector2.zero, Vector2.one * .54f);
        for (int i = -1; i <= 1; i += 2) VirusDirector.Quad(root, Color.white, "Foreground", 13, Vector2.zero, new Vector2(.44f, .1f)).transform.localRotation = Quaternion.Euler(0f, 0f, 45f * i);
        Visual.Tint = new Color(.74f, .77f, .85f, 1f);
        GameFeel.Instance.Number(Me + Vector2.up * 1.9f, Localization.Get("boss.1.hung"), NumberKind.Curse);
        Sfx.Play(Sound.Message, .5f, .6f);
        Vector2 speed = Quaternion.Euler(0f, 0f, Random.Range(20f, 70f)) * Vector2.right * 4.2f;
        bool closed = false;
        int rings = 0;
        for (float t = 0f; t < 4f && !closed; t += Time.deltaTime)
        {
            Vector2 at = (Vector2)root.position + speed * Time.deltaTime, off = at - Middle;
            if (Mathf.Abs(off.x) > 6.2f) { speed.x = -Mathf.Sign(off.x) * Mathf.Abs(speed.x); Sfx.Play(Sound.Tick, .4f, 1.4f, 0f, true); }
            if (Mathf.Abs(off.y) > 2.7f) { speed.y = -Mathf.Sign(off.y) * Mathf.Abs(speed.y); Sfx.Play(Sound.Tick, .4f, 1.2f, 0f, true); }
            root.position = at;
            root.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 14f) * 12f * Juice.Motion);
            root.localScale = Vector3.one * (Mathf.Min(1f, t / .12f) * (1f + .1f * Mathf.Sin(t * 9f)));
            if (t > .8f + rings * .95f && rings < 3)
            {
                Shoot();
                Bullets.I.Circle(this, Me, 14, 2.6f, Stats.CurrentDamage, rings++ * .5f, false, Arm());
            }
            closed = t > .25f && Cuts(root.position, .6f);
            yield return null;
        }
        Vector2 last = root.position;
        _left.Remove(root.gameObject);
        Destroy(root.gameObject);
        Visual.Tint = Color.white;
        if (!closed) yield break;
        Bullets.I.Clear();
        Fx.Chips(last, CursorManager.Instance.MoveDirection, 10, 60f, 8f, new Vector2(.3f, .6f), new Vector2(.7f, 1.2f));
        Fx.Puffs(last, 0f, 1.1f);
        GameFeel.Instance.PlayBlocked(last, CursorManager.Instance.MoveDirection);
        Sfx.Play(Sound.Cut, .7f, .9f);
        Visual.Blow(10f);
        yield return new WaitForSeconds(1.5f);
    }

    // The ring comes back the same way.
    private IEnumerator Undo()
    {
        GameFeel.Instance.Number(Me + Vector2.up * 1.9f, Localization.Get("boss.2.undo"), NumberKind.Curse);
        Shoot();
        const int count = 12;
        float turn = Random.value;
        for (int i = 0; i < count; i++)
        {
            Vector2 way = Quaternion.Euler(0f, 0f, (i + turn) * 360f / count) * Vector2.right;
            Bullets.I.Boomerang(Me + way * 1.2f, way * 4f, Stats.CurrentDamage, 4.8f, .6f, 4f, Arm());
        }
        yield return new WaitForSeconds(1.2f);
        Sfx.Play(Sound.Swoosh, .5f, .6f);
        yield return new WaitForSeconds(1.9f);
    }

    // Copies the place around the player and pastes it three times.
    private IEnumerator Paste()
    {
        Vector2 size = new(3f, 2f);
        var box = Thing("Copied").transform;
        VirusDirector.Outline(box, new Rect(-size * .5f, size), .1f, Color.white);
        GameFeel.Instance.Number(Pointer + Vector2.up * 1.4f, Localization.Get("boss.4.paste"), NumberKind.Curse);
        Sfx.Play(Sound.Tick, .5f, .8f);
        for (float t = 0f; t < .7f; t += Time.deltaTime)
        {
            float open = Mathf.Clamp01(t / .14f);
            box.position = Fit(Pointer, size);
            box.localScale = Vector3.one * (open + Mathf.Sin(open * Mathf.PI) * .12f);
            yield return null;
        }
        var places = new List<Vector2> { (Vector2)box.position - Middle };
        _left.Remove(box.gameObject);
        Destroy(box.gameObject);
        for (int n = 0; n < 60 && places.Count < 3; n++)
        {
            Vector2 at = Fit(Middle + new Vector2(Random.Range(-5.6f, 5.6f), Random.Range(-2.6f, 2.6f)), size) - Middle;
            // Always a way between them.
            if (places.TrueForAll(p => Mathf.Abs(p.x - at.x) > size.x + 1.3f || Mathf.Abs(p.y - at.y) > size.y + 1.3f)) places.Add(at);
        }
        var root = Thing("Pasted").transform;
        var fills = new List<SpriteRenderer>();
        var born = new List<float>();
        for (float t = 0f; t < places.Count * .25f + 1.2f; t += Time.deltaTime)
        {
            if (fills.Count < places.Count && t >= fills.Count * .25f)
            {
                var at = places[fills.Count];
                fills.Add(VirusDirector.Quad(root, Color.white, "Background", 6, at, size));
                VirusDirector.Outline(root, new Rect(at - size * .5f, size), .1f, UiKit.Ink);
                born.Add(t);
                Sfx.Play(Sound.Pop, .5f, .8f + .15f * fills.Count);
            }
            for (int i = 0; i < fills.Count; i++)
            {
                float age = t - born[i], open = Mathf.Clamp01(age / .16f);
                bool red = age >= .85f && age < 1.2f;
                if (!fills[i]) continue;
                fills[i].enabled = age < 1.2f;
                fills[i].size = size * (open + Mathf.Sin(open * Mathf.PI) * .1f);
                if (red && fills[i].color.a < .8f) LevelAudio.Instance.PlayEnemyDash();
                fills[i].color = red ? new Color32(238, 34, 43, 215) : new Color(1f, 1f, 1f, VirusDirector.Pulse(age) ? .5f : .25f);
                if (red && new Rect(places[i] - size * .5f, size).Contains(CursorManager.Instance.StrokeEnd - Middle)) Touch();
            }
            yield return null;
        }
        _left.Remove(root.gameObject);
        Destroy(root.gameObject);
    }

    private Vector2 Fit(Vector2 at, Vector2 size)
    {
        Vector2 off = at - Middle, most = new Vector2(7.2f, 3.7f) - size * .5f;
        return Middle + new Vector2(Mathf.Clamp(off.x, -most.x, most.x), Mathf.Clamp(off.y, -most.y, most.y));
    }
}

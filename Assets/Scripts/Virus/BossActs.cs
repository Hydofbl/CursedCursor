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

    // Level 4: her own hand drags her in like a file.
    internal static IEnumerator Drag(Vector2 at, float birth)
    {
        if (Juice.Motion <= 0f) yield break;
        yield return new WaitForSeconds(Mathf.Max(0f, birth - .31f));
        var her = Prop(VirusArt.Get("uwu hans anime"), at, 5);
        var size = her.sprite.bounds.size;
        her.transform.localScale = Vector3.one * (3.1f / Mathf.Max(size.x, size.y));
        her.color = new Color(1f, 1f, 1f, .6f);
        var hand = Prop(VirusArt.Get("hansette_hand_grab_r"), at, 6);
        hand.transform.localScale = Vector3.one * (1.1f / hand.sprite.bounds.size.x);
        _props.Add(her.gameObject);
        _props.Add(hand.gameObject);
        Object.Destroy(her.gameObject, 1f);
        Object.Destroy(hand.gameObject, 1f);
        for (int i = 1; i <= 5 && her; i++)
        {
            her.transform.position = at + Vector2.right * (1.4f * (5 - i));
            hand.transform.position = (Vector2)her.transform.position + new Vector2(.5f, .5f);
            GameFeel.Instance.Focus(her.transform.position, 2.5f, .85f, .001f);
            Sfx.Play(Sound.Tick, .3f, .8f + .06f * i, 0f, true);
            yield return new WaitForSeconds(.06f);
        }
        // Lets go and leaves the way it came.
        if (hand) hand.sprite = VirusArt.Get("hansette_hand_r");
        for (int i = 0; i < 3 && hand; i++)
        {
            yield return new WaitForSeconds(.06f);
            if (hand) hand.transform.position += Vector3.right * 1.4f;
        }
        if (hand) hand.enabled = false;
        // This runs on game time and the shot on real time, so the last one to use the focus lets go of it.
        GameFeel.Instance.Focus(at, 2.5f, 0f, .2f);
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

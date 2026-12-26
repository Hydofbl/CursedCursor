using System.Collections.Generic;
using UnityEngine;

// Layers around a body. Each one takes exactly one cut, whatever its damage: melon peel on a head, her windows around a guardian.
public sealed class Plates : MonoBehaviour
{
    private sealed class Layer
    {
        public Transform View;
        public float Angle, Size;
        public Spring Kick;
    }

    private readonly List<Layer> _left = new();
    private float _far, _turn, _age;
    private bool _orbits;
    private float _next;
    // The last form: they stand together on the side of the player, like one large arm.
    internal bool Gathered;
    internal bool Orbits => _orbits;
    // True shortly after one was taken, so the same stroke does not sound like a failure.
    internal bool JustCut => Time.time < _next + .1f;

    internal int Count => _left.Count;

    // around: degrees of each layer. orbits: they circle, otherwise they sit tight like a peel.
    internal static Plates Put(Transform body, string[] art, float[] around, float size, float far, bool orbits, int order)
    {
        var plates = new GameObject("Plates").AddComponent<Plates>();
        plates.transform.SetParent(body, false);
        plates.transform.localScale = Vector3.one / Mathf.Max(.01f, body.lossyScale.x);
        plates._far = far;
        plates._orbits = orbits;
        for (int i = 0; i < around.Length; i++)
        {
            var picture = VirusArt.Get(art[i % art.Length]);
            if (!picture) continue;
            float fit = 1f / Mathf.Max(picture.bounds.size.x, picture.bounds.size.y);
            if (orbits)
            {
                plates._left.Add(new Layer { View = Window(plates.transform, picture, size, fit * size * .62f, order + i), Angle = around[i], Size = 1f });
                continue;
            }
            var view = Grain.On(new GameObject("Plate").AddComponent<SpriteRenderer>());
            view.transform.SetParent(plates.transform, false);
            view.sprite = picture;
            view.sortingLayerName = "MidgroundUp";
            view.sortingOrder = order + i;
            plates._left.Add(new Layer { View = view.transform, Angle = around[i], Size = size * fit });
        }
        plates.LateUpdate();
        return plates;
    }

    // One of her windows: blue title, X, black line, and the picture on its paper.
    private static Transform Window(Transform parent, Sprite picture, float size, float fit, int order)
    {
        var body = new GameObject("Window").transform;
        body.SetParent(parent, false);
        var group = body.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
        group.sortingLayerName = "MidgroundUp";
        group.sortingOrder = order;
        var whole = new Vector2(size * 1.12f, size);
        VirusDirector.Paper(body, UiKit.Paper, "MidgroundUp", 0, whole, .34f);
        var art = Grain.On(new GameObject("Art").AddComponent<SpriteRenderer>());
        art.transform.SetParent(body, false);
        art.transform.localPosition = new Vector3(0f, -size * .12f);
        art.transform.localScale = Vector3.one * fit;
        art.sprite = picture;
        art.sortingLayerName = "MidgroundUp";
        art.sortingOrder = 1;
        VirusDirector.Plate(body, "ds_mini frame", UiKit.FrameBorder, .34f, "MidgroundUp", 2, Vector2.zero, whole);
        return body;
    }

    // Cut by a stroke that comes in from outside. Her windows are targets of their own.
    internal bool Cut(Vector2 start, Vector2 end, float radius)
    {
        if (!_orbits || Time.time < _next) return false;
        Vector2 stroke = end - start;
        float reach = VirusTuning.I.Stages.WindowReach + radius;
        for (int i = 0; i < _left.Count; i++)
        {
            Vector2 offset = (Vector2)_left[i].View.position - start;
            if (offset.sqrMagnitude <= reach * reach) continue;
            float t = Mathf.Clamp01(Vector2.Dot(offset, stroke) / Mathf.Max(.000001f, stroke.sqrMagnitude));
            if ((offset - stroke * t).sqrMagnitude > reach * reach) continue;
            Remove(i, stroke);
            return true;
        }
        return false;
    }

    // The layer closest to the cut comes off and lies on the floor for a while.
    internal bool Take(Vector2 way)
    {
        if (_left.Count == 0) return false;
        if (Time.time < _next) return true;
        Vector2 from = CursorManager.Instance ? (Vector2)CursorManager.Instance.transform.position : (Vector2)transform.position - way;
        int pick = 0;
        for (int i = 1; i < _left.Count; i++)
            if (((Vector2)_left[i].View.position - from).sqrMagnitude < ((Vector2)_left[pick].View.position - from).sqrMagnitude) pick = i;
        Remove(pick, way);
        return true;
    }

    private void Remove(int pick, Vector2 way)
    {
        _next = Time.time + .16f;
        var layer = _left[pick];
        _left.RemoveAt(pick);
        Vector2 at = layer.View.position;
        GameFeel.Instance.StartCoroutine(Fall(layer.View, way.sqrMagnitude > .01f ? way.normalized : Vector2.up));
        Fx.Chips(at, way, 5, 60f, 6f, new Vector2(.3f, .5f), new Vector2(.6f, 1f));
        foreach (var other in _left) other.Kick.Speed += 5f;
        Sfx.Play(Sound.Pop, .5f, .7f);
    }

    // A piece that breaks off somebody large.
    internal static void Drop(string art, Vector2 at, Vector2 way, float size, int order)
    {
        var view = Grain.On(new GameObject("Dropped plate").AddComponent<SpriteRenderer>());
        view.sprite = VirusArt.Get(art);
        view.sortingLayerName = "MidgroundUp";
        view.sortingOrder = order;
        view.transform.position = at;
        view.transform.localScale = Vector3.one * size;
        GameFeel.Instance.StartCoroutine(Fall(view.transform, way));
    }

    private static System.Collections.IEnumerator Fall(Transform view, Vector2 way)
    {
        view.SetParent(null, true);
        Vector2 from = view.position, to = from + way * 1.5f + Vector2.down * .5f;
        Vector3 size = view.localScale;
        float turn = view.eulerAngles.z, spin = way.x >= 0f ? -260f : 260f;
        for (float t = 0f; t < 1f && view; t += Time.deltaTime / .34f)
        {
            view.position = Vector2.Lerp(from, to, 1f - (1f - t) * (1f - t)) + Vector2.up * (Mathf.Sin(t * Mathf.PI) * .8f * Juice.Motion);
            view.rotation = Quaternion.Euler(0f, 0f, turn + spin * t * Juice.Motion);
            yield return null;
        }
        if (!view) yield break;
        if (view.TryGetComponent<UnityEngine.Rendering.SortingGroup>(out var group)) group.sortingOrder = -13;
        else view.GetComponent<SpriteRenderer>().sortingOrder = -13;
        Sfx.Play(Sound.Tick, .3f, .6f, 0f, true);
        yield return new WaitForSeconds(1.6f);
        for (float t = 0f; t < 1f && view; t += Time.deltaTime / .2f)
        {
            view.localScale = size * (1f - t * t);
            yield return null;
        }
        if (view) Destroy(view.gameObject);
    }

    private void LateUpdate()
    {
        float dt = Time.deltaTime;
        _age += dt;
        if (_orbits && !Gathered) _turn += 70f * dt;
        float toward = 0f;
        if (Gathered && CursorManager.Instance)
        {
            Vector2 to = CursorManager.Instance.transform.position - transform.position;
            toward = Mathf.Atan2(to.y, to.x) * Mathf.Rad2Deg;
        }
        for (int i = 0; i < _left.Count; i++)
        {
            var layer = _left[i];
            // Slowly enough that a player who runs around her gets past it.
            if (Gathered) layer.Angle = Mathf.MoveTowardsAngle(layer.Angle, toward + (i - (_left.Count - 1) * .5f) * 44f - _turn, 130f * dt);
            float angle = (layer.Angle + _turn) * Mathf.Deg2Rad, kick = layer.Kick.Step(0f, 5f, .3f, dt) * Juice.Motion;
            float born = Mathf.Clamp01((_age - i * .08f) / .22f), grow = born + Mathf.Sin(born * Mathf.PI) * .3f;
            var body = layer.View;
            body.localPosition = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * (_far * (1f + kick * .3f + (Gathered && i % 2 == 1 ? .28f : 0f)));
            // The drawing of a plate stands upright, its back to the body.
            body.localRotation = Quaternion.Euler(0f, 0f, _orbits ? Mathf.Sin(_age * 2f + i) * 6f * Juice.Motion : layer.Angle + kick * 20f + Mathf.Sin(Juice.Beat * Mathf.PI + i) * 3f * Juice.Motion);
            body.localScale = Vector3.one * (layer.Size * grow);
        }
    }
}

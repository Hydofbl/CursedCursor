using UnityEngine;

// The small bar under an enemy that was cut and still stands: what is left in her purple, what was just lost in white.
public sealed class HitBar : MonoBehaviour
{
    private const float Wide = 1.1f, High = .15f;
    private const string Layer = "Foreground";
    // Three at a time: the last ones that were cut.
    private const int Most = 3;
    private static readonly System.Collections.Generic.List<HitBar> Shown = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() => Shown.Clear();

    private void OnDestroy() => Shown.Remove(this);

    private SpriteRenderer _left, _lost;
    private float _age, _share, _from;

    internal static void Show(Transform body, float radius, float before, float after)
    {
        var bar = body.GetComponentInChildren<HitBar>();
        if (!bar)
        {
            bar = new GameObject("Hit bar").AddComponent<HitBar>();
            bar.transform.SetParent(body, false);
            float scale = Mathf.Max(.01f, body.lossyScale.x);
            bar.transform.localPosition = Vector3.down * ((radius + .3f) / scale);
            bar.Build(1f / scale);
            bar._from = before;
        }
        // Several cuts in a row add up in the white part.
        else if (bar._age > .45f) bar._from = before;
        Shown.Remove(bar);
        Shown.Add(bar);
        if (Shown.Count > Most) Shown[0]._age = Mathf.Max(Shown[0]._age, VirusTuning.I.Fight.HitBarTime);
        bar._share = after;
        bar._age = 0f;
        bar.LateUpdate();
    }

    private float _size;

    private void Build(float size)
    {
        _size = size;
        VirusDirector.Quad(transform, UiKit.Ink, Layer, 0, Vector2.zero, new Vector2(Wide + .1f, High + .1f));
        _lost = VirusDirector.Quad(transform, Color.white, Layer, 1, Vector2.zero, new Vector2(Wide, High));
        _left = VirusDirector.Quad(transform, UiKit.Virus, Layer, 2, Vector2.zero, new Vector2(Wide, High));
    }

    private void LateUpdate()
    {
        var t = VirusTuning.I.Fight;
        _age += Time.deltaTime;
        float shrink = Mathf.Clamp01((_age - .35f) / .25f);
        Fill(_left, _share);
        Fill(_lost, Mathf.Lerp(_from, _share, shrink * shrink));
        float out_ = Mathf.Clamp01((_age - t.HitBarTime) / .15f), pop = 1f + .35f * Mathf.Max(0f, 1f - _age / .12f) * Juice.Motion;
        transform.localScale = new Vector3(_size, _size * pop * (1f - out_ * out_), 1f);
        transform.rotation = Quaternion.identity;
        if (out_ >= 1f) Destroy(gameObject);
    }

    private static void Fill(SpriteRenderer view, float share)
    {
        view.size = new Vector2(Wide * share, High);
        view.transform.localPosition = new Vector3(Wide * (share - 1f) * .5f, 0f);
    }
}

using UnityEngine;

// Owned by the one hunter repeating its dash. All marks die with it, including during recovery.
public sealed class ShadowEffects
{
    private readonly SpriteRenderer _face, _shadow, _corners;
    private readonly Sprite _original;
    private SpriteRenderer _path;
    private Vector3 _peek;

    public static ShadowEffects Attach(EnemyVisual visual) => new(visual.GetComponent<SpriteRenderer>());

    private ShadowEffects(SpriteRenderer face)
    {
        _face = face;
        _original = face.sprite;
        // Siblings avoid inheriting hit recoil, warning shake or the white flash material.
        Transform root = face.transform.parent;
        _shadow = AddMark("Photograph shadow", root, face, ShadowArt.Sprite, -2);
        _shadow.transform.localPosition = new Vector3(-.38f, .70f);
        _corners = AddMark("Double corners", root, face, ShadowArt.Corners, 2);
        _corners.transform.localScale = Vector3.one * 1.36f;
        // The sloping top corner stays clear of the eye during the windup.
        _corners.transform.localRotation = Quaternion.Euler(0f, 0f, 9f);
    }

    public void Recover()
    {
        // Near the edge, unfold towards the meadow so the eye stays in view.
        var hunter = _face.GetComponentInParent<MeleeEnemyManager>();
        Vector3 offset = hunter.transform.position - hunter.Room.transform.position;
        _peek = new Vector3(offset.x < -6.7f ? .65f : -.55f, offset.y > 2.9f ? -.82f : .82f);
        _shadow.transform.localPosition = _peek;
        _shadow.transform.localScale = Vector3.one * 1.22f;
    }

    public void Telegraph(Vector2 from, Vector2 to)
    {
        Transform root = _face.transform.parent;
        _path = AddMark("Return path", root, _face, ShadowArt.Path, -1);
        Vector2 delta = root.InverseTransformVector(to - from);
        _path.transform.localPosition = delta * .5f;
        _path.transform.localRotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.right, delta));
        _path.transform.localScale = new Vector3(delta.magnitude, .22f, 1f);
    }

    // The same eased windup as the attack. Keep both endpoints fixed throughout.
    public void Charge(float progress)
    {
        var scale = _path.transform.localScale;
        scale.y = .22f + .1f * progress;
        _path.transform.localScale = scale;
        _corners.transform.localScale = Vector3.one * (1.36f - .13f * progress);
        _shadow.transform.localPosition = _peek * (1f - .18f * progress);
    }

    public void Return()
    {
        _path.enabled = false;
        _shadow.enabled = false;
        _face.sprite = ShadowArt.Sprite;
    }

    public void Clear()
    {
        _face.sprite = _original;
        Object.Destroy(_path.gameObject);
        Object.Destroy(_shadow.gameObject);
        Object.Destroy(_corners.gameObject);
    }

    public static void MarkDoor(SpriteRenderer marker, bool doubled)
    {
        const string name = "Copy corners";
        var existing = marker.transform.Find(name);
        if (existing) existing.gameObject.SetActive(doubled);
        else if (doubled)
        {
            var corners = AddMark(name, marker.transform, marker, ShadowArt.Corners, 1);
            corners.transform.localScale = Vector3.one * 1.56f;
        }
    }

    private static SpriteRenderer AddMark(string name, Transform parent, SpriteRenderer source, Sprite sprite, int order)
    {
        var mark = new GameObject(name).AddComponent<SpriteRenderer>();
        mark.transform.SetParent(parent, false);
        mark.sortingLayerID = source.sortingLayerID;
        mark.sortingOrder = source.sortingOrder + order;
        mark.sprite = sprite;
        return mark;
    }
}

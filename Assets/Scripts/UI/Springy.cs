using UnityEngine;
using UnityEngine.EventSystems;

// Hover, press and small knocks for one interface object. Owns its scale and rotation, never its place.
public sealed class Springy : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
{
    private Vector3 _size;
    private Spring _scale, _turn;
    private bool _over, _down, _chosen;
    private float _hover = .04f, _breath;

    internal static Springy Add(Component target, float hover = .04f, float breath = 0f)
    {
        var springy = target.gameObject.AddComponent<Springy>();
        springy._hover = hover;
        springy._breath = breath;
        return springy;
    }

    private void Awake() => _size = transform.localScale;
    private void OnDisable() { _over = _down = false; _scale = _turn = default; transform.localScale = _size; transform.localRotation = Quaternion.identity; }

    // Speeds of the two springs: scale per second and degrees per second.
    internal void Knock(float scale, float turn = 0f)
    {
        _scale.Speed += scale * Juice.Motion;
        _turn.Speed += turn * Juice.Motion;
    }

    public void OnPointerEnter(PointerEventData data) => _over = true;
    public void OnPointerExit(PointerEventData data) => _over = _down = false;
    public void OnPointerDown(PointerEventData data) => _down = true;
    public void OnPointerUp(PointerEventData data) => _down = false;
    public void OnSelect(BaseEventData data) => _chosen = true;
    public void OnDeselect(BaseEventData data) => _chosen = false;

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        float goal = _down ? -.06f : _over ? _hover : _chosen ? _hover * .5f : 0f;
        goal += Mathf.Sin(Mathf.Floor(Juice.Beat * 4f) * .25f * Mathf.PI * .5f) * _breath * Juice.Motion;
        float size = Juice.Motion > 0f ? _scale.Step(goal, 8f, _down ? .8f : .35f, dt) : _down ? -.03f : 0f;
        transform.localScale = new Vector3(_size.x * (1f + size), _size.y * (1f + size), _size.z);
        transform.localRotation = Quaternion.Euler(0f, 0f, _turn.Step(0f, 5f, .25f, dt));
    }
}

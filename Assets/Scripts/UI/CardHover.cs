using UnityEngine;
using UnityEngine.EventSystems;

// Lifts the card under the pointer (or the selected one) and shows its ring.
public sealed class CardHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    internal RectTransform Body, Ring;
    internal System.Action<bool> Changed;
    private bool _on;
    private float _lift, _speed;

    public void OnPointerEnter(PointerEventData e) => EventSystem.current.SetSelectedGameObject(gameObject);
    public void OnPointerExit(PointerEventData e) { if (EventSystem.current.currentSelectedGameObject == gameObject) EventSystem.current.SetSelectedGameObject(null); }
    public void OnSelect(BaseEventData e) => Set(true);
    public void OnDeselect(BaseEventData e) => Set(false);

    private void Set(bool on)
    {
        _on = on;
        Ring.gameObject.SetActive(on);
        Changed?.Invoke(on);
    }

    private void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, .03f);
        _speed += (((_on ? 1f : 0f) - _lift) * 420f - _speed * 24f) * dt;
        _lift += _speed * dt;
        Body.anchoredPosition = Vector2.up * (_lift * 8f);
    }
}

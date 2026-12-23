using UnityEngine;
using UnityEngine.EventSystems;

public class DoubleClick : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private float _timer = 0.25f;
    [SerializeField] private GameObject _tab;
    private float _lastClick = float.NegativeInfinity;

    public void OnPointerClick(PointerEventData pointerEventData)
    {
        if (pointerEventData.button != PointerEventData.InputButton.Left) return;

        float now = Time.unscaledTime;
        if (now - _lastClick > _timer)
        {
            _lastClick = now;
            return;
        }

        _lastClick = float.NegativeInfinity;
        if (gameObject.name == "CurseOfTheCursor")
        {
            ScenesManager.Instance.LoadSavedLevel();
            return;
        }

        if (_tab) _tab.SetActive(true);
        if (gameObject.name == "ReadMe.txt") GameEventsManager.instance.ReadMeOpened();
    }
}

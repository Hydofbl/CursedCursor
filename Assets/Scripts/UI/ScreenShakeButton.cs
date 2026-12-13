using TMPro;
using UnityEngine;

public class ScreenShakeButton : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private void OnEnable()
    {
        Refresh();
    }

    public void Toggle()
    {
        GameFeel.IsScreenShakeOn = !GameFeel.IsScreenShakeOn;
        Refresh();
    }

    private void Refresh()
    {
        label.text = GameFeel.IsScreenShakeOn ? "Screen Shake: On" : "Screen Shake: Off";
    }
}

using UnityEngine;

// The clock of everything broken. Moves in steps, so corruption never looks like smooth weather.
public sealed class Glitch : MonoBehaviour
{
    private static readonly int Tick = Shader.PropertyToID("_RotTick"), Amount = Shader.PropertyToID("_ScreenRot"),
        Safe = Shader.PropertyToID("_ScreenRotSafe");
    private static Glitch _instance;
    private float _amount, _length, _left;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        if (_instance) return;
        _instance = new GameObject("Glitch").AddComponent<Glitch>();
        DontDestroyOnLoad(_instance.gameObject);
    }

    private const string FlashKey = "FlashesAndGlitches";
    // Its own switch: someone may want shaking without tearing, or the other way round.
    public static bool IsOn
    {
        get => PlayerPrefs.GetInt(FlashKey, GameFeel.IsScreenShakeOn ? 1 : 0) == 1;
        set => PlayerPrefs.SetInt(FlashKey, value ? 1 : 0);
    }

    public static void Kick(float amount, float seconds)
    {
        if (!_instance || !IsOn) return;
        if (_instance._left > 0 && amount < _instance._amount * _instance._left / _instance._length) return;
        _instance._amount = amount;
        _instance._length = _instance._left = Mathf.Max(.05f, seconds);
    }

    private void Update()
    {
        _left = Mathf.Max(0, _left - Time.unscaledDeltaTime);
        // Ten steps a second and only partial bands: well under three full flashes a second.
        Shader.SetGlobalFloat(Tick, Mathf.Floor(Time.unscaledTime * 10f) % 4096f);
        // A torn row may never carry a live bullet further than its own width.
        float most = CursorManager.Instance && Bullets.I && Bullets.I.Count > 0 ? .16f : 1f;
        Shader.SetGlobalFloat(Amount, _left > 0 ? Mathf.Min(most, _amount) * Mathf.Ceil(_left / _length * 4f) / 4f : 0f);
        var camera = Camera.main;
        if (camera && CursorManager.Instance)
            Shader.SetGlobalVector(Safe, camera.WorldToViewportPoint(CursorManager.Instance.transform.position));
    }

    private void OnDisable() => Shader.SetGlobalFloat(Amount, 0f);
}

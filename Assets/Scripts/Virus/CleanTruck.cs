using UnityEngine;

// The rubbish truck of the computer drives through every room that has been cleaned, picks up what is left of the
// fight and leaves. It touches nothing the player needs and never comes while something is alive.
public sealed class CleanTruck : MonoBehaviour
{
    private const float Step = .119f, Pace = .55f;
    private readonly SpriteRenderer[] _bits = new SpriteRenderer[5];
    private SpriteRenderer _view;
    private Room _room;
    private float _next, _side, _x;
    private int _tick;

    internal static void Send(Room room)
    {
        if (Juice.Motion <= 0f || !VirusArt.Get("arac_a_r")) return;
        var truck = new GameObject("Clean truck").AddComponent<CleanTruck>();
        truck.transform.SetParent(room.transform, false);
        truck._room = room;
    }

    private void Start()
    {
        _side = Random.value < .5f ? 1f : -1f;
        _x = -9.6f * _side;
        _view = gameObject.AddComponent<SpriteRenderer>();
        _view.sprite = VirusArt.Get("arac_a_r");
        _view.sortingLayerName = "MidgroundUp";
        _view.sortingOrder = 2;
        _view.flipX = _side < 0f;
        transform.localScale = Vector3.one * (1.9f / _view.sprite.bounds.size.x);
        transform.localPosition = new Vector3(_x, -2.75f);
        for (int i = 0; i < _bits.Length; i++)
        {
            var bit = _bits[i] = new GameObject("Rest").AddComponent<SpriteRenderer>();
            bit.transform.SetParent(_room.transform, false);
            bit.transform.localPosition = new Vector3(Random.Range(-6.4f, 6.4f), Random.Range(-3.1f, -2.6f));
            bit.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0, 4) * 90f + 20f);
            bit.transform.localScale = Vector3.one * .8f;
            bit.sprite = VirusArt.Get(i % 2 == 0 ? "folder_sheet" : "shard");
            bit.color = i % 2 == 0 ? Color.white : (Color)UiKit.Virus;
            bit.sortingLayerName = "MidgroundUp";
            bit.sortingOrder = 1;
        }
        _next = Time.time + .5f;
    }

    private void Update()
    {
        if (Time.time < _next) return;
        _next = Time.time + Step;
        _tick++;
        _view.sprite = VirusArt.Get(_tick % 2 == 0 ? "arac_a_r" : "arac_b_r");
        // Every fifth tick it waits, as if it counted.
        if (_tick % 5 == 0) return;
        _x += Pace * _side;
        transform.localPosition = new Vector3(_x, -2.75f + (_tick % 2) * .03f);
        foreach (var bit in _bits)
            if (bit && (bit.transform.localPosition.x - _x) * _side < .85f) { Destroy(bit.gameObject); Sfx.Play(Sound.Pop, .1f, 1.7f, 0f, true); }
        if (_x * _side > 9.7f) Destroy(gameObject);
    }
}

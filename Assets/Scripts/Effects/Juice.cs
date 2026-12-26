using System.Collections.Generic;
using UnityEngine;

// A damped spring. The one way visible poses move in this game.
public struct Spring
{
    public float Value, Speed;

    public float Step(float target, float hertz, float damping, float dt)
    {
        float w = hertz * Mathf.PI * 2f;
        for (dt = Mathf.Min(dt, .05f); dt > 0f; dt -= .008f)
        {
            float h = Mathf.Min(dt, .008f);
            Speed += (w * w * (target - Value) - 2f * damping * w * Speed) * h;
            Value += Speed * h;
        }
        return Value;
    }
}

// One clock for everything that idles, taken from the music, and the ring a kill sends through the room.
// Owns scale and rotation only. Positions, colliders and bullet paths are never touched.
[DefaultExecutionOrder(-20)]
public sealed class Juice : MonoBehaviour
{
    public sealed class Item
    {
        internal Transform Body;
        internal Vector3 Size;
        internal float Tilt, Breath, Phase, RingAt;
        internal Spring Pop;
        public void Punch(float speed) => Pop.Speed += speed * Motion;
    }

    private const float BeatsPerSecond = 126f / 60f, LoopBeats = 128f, FirstBeat = .02f;
    private static readonly int RingId = Shader.PropertyToID("_Ring"), WakeId = Shader.PropertyToID("_Wake"), BeatId = Shader.PropertyToID("_BeatStep");
    private static readonly List<Item> Items = new(64);
    private static Vector4 _ring;
    private static float _ringAge;
    private static Juice _instance;
    private Spring _wakeX, _wakeY;
    private bool _hung;

    // Runs from 0 to 128 and starts over with the music.
    public static float Beat { get; private set; }
    // Reduced motion uses the existing Screen Shake switch.
    // Where the last strokes went, one long at full speed. The stream of all decoration.
    public static Vector2 Flow { get; private set; }
    public static float Motion => GameFeel.IsScreenShakeOn ? 1f : 0f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        Items.Clear();
        _ringAge = 9f;
        if (_instance) return;
        _instance = new GameObject("Juice").AddComponent<Juice>();
        DontDestroyOnLoad(_instance.gameObject);
    }

    // tilt in degrees, breath as a share of the size
    public static Item Add(Transform body, float tilt, float breath)
    {
        var item = new Item { Body = body, Size = body.localScale, Tilt = tilt, Breath = breath, Phase = Items.Count * 1.7f };
        Items.Add(item);
        return item;
    }

    // quiet leaves the interface alone.
    public static void Ring(Vector2 at, float power, bool quiet = false)
    {
        float speed = VirusTuning.I.RingSpeed;
        _ring = new Vector4(at.x, at.y, 0f, power * Motion);
        _ringAge = 0f;
        var camera = Camera.main;
        if (!camera || quiet) return;
        foreach (var item in Items)
            if (item.Body) item.RingAt = Time.unscaledTime + Vector2.Distance(at, camera.ScreenToWorldPoint(item.Body.position)) / speed;
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        var t = VirusTuning.I;
        Beat += dt * BeatsPerSecond;
        var audio = LevelAudio.Instance;
        if (audio && audio.MusicTime > 0f)
        {
            float off = Mathf.Repeat((audio.MusicTime - FirstBeat) * BeatsPerSecond - Beat + LoopBeats * .5f, LoopBeats) - LoopBeats * .5f;
            Beat += Mathf.Abs(off) > 2f ? off : off * Mathf.Min(1f, dt * 4f);
        }
        Beat = Mathf.Repeat(Beat, LoopBeats);

        // Steps of a quarter beat, 8.4 drawings a second: the hand-drawn range.
        float step = Mathf.Floor(Beat * 4f) * .25f;
        // The song has a hole of half a second. The computer hangs in it, and jumps when the music is back. Not in a fight.
        bool hole = audio && audio.MusicTime > 0f && Beat >= 79f && Beat < 80f && Motion > 0f && Bullets.I.Count == 0;
        if (hole) step = 79f;
        if (_hung && !hole) foreach (var item in Items) item.Punch(4f);
        _hung = hole;
        for (int i = Items.Count - 1; i >= 0; i--)
        {
            var item = Items[i];
            if (!item.Body) { Items.RemoveAt(i); continue; }
            if (item.RingAt > 0f && Time.unscaledTime >= item.RingAt) { item.RingAt = 0f; item.Punch(1.5f); }
            float wave = Mathf.Sin((step + item.Phase) * Mathf.PI * .5f) * Motion;
            float size = 1f + Mathf.Clamp(item.Pop.Step(0f, 6f, .35f, dt), -.25f, .25f) + wave * item.Breath;
            item.Body.localScale = new Vector3(item.Size.x * size, item.Size.y / size, item.Size.z);
            item.Body.localRotation = Quaternion.Euler(0f, 0f, wave * item.Tilt);
        }

        _ringAge += dt;
        var ring = _ring;
        ring.z = _ringAge * t.RingSpeed;
        ring.w *= Mathf.Max(0f, 1f - _ringAge / .7f);
        Shader.SetGlobalVector(RingId, ring);
        Shader.SetGlobalFloat(BeatId, step * 4f * Motion);

        Vector2 at = new Vector2(999f, 999f), push = Vector2.zero;
        var cursor = CursorManager.Instance;
        if (cursor)
        {
            at = cursor.transform.position;
            Vector2 stroke = cursor.StrokeEnd - cursor.StrokeStart;
            Vector2 pace = Vector2.ClampMagnitude(stroke / Mathf.Max(.001f, dt) / 22f, 1f);
            // Taken over quickly, forgotten slowly.
            Flow = Vector2.Lerp(Flow, pace, 1f - Mathf.Exp(-(pace.sqrMagnitude > Flow.sqrMagnitude * .3f ? 9f : 1.6f) * dt)) * Motion;
            push = stroke.normalized * (Mathf.Clamp01(stroke.magnitude / Mathf.Max(.001f, dt) / 30f) * t.Wake * Motion);
        }
        Shader.SetGlobalVector(WakeId, new Vector4(at.x, at.y, _wakeX.Step(push.x, 3f, .35f, dt), _wakeY.Step(push.y, 3f, .35f, dt)));
    }
}

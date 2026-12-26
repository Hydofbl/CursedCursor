using UnityEngine;

// What a deleted enemy does in its last half second. Its face is never cut: it is thrown, lands and lies flat.
// Only the object it wore comes apart, each one in its own way. Owned and moved by Fx.
internal sealed class Deaths
{
    private enum Kind { Plain, Popup, Lock, Eye, Gate, Bin }

    private sealed class Actor
    {
        public Fx.Bit Bit;
        public string File;
        public Vector2 Rel;
        public float Turn;
        public Vector3 Size;
    }

    private sealed class Scene
    {
        public Kind Kind;
        // Close: its age when the empty box starts to go.
        public float Age, Side, Close;
        public Vector2 At, Way, Land, Spot;
        public int Step, Count;
        public bool Torn, Marked;
        public Fx.Bit Prop;
        public readonly Actor Head = new();
        public readonly Actor[] Parts = { new(), new(), new(), new() };
    }

    private readonly Scene[] _scenes = new Scene[24];
    private int _used;
    // Where the last one will lie.
    internal Vector2 LastSpot { get; private set; }
    private Scene _filling;
    private MaterialPropertyBlock _block;
    private static FightNumbers.Tuning T => VirusTuning.I.Fight;
    private static readonly string[] Left = { null, "fx_offline", "fx_note", "fx_bandage", "fx_fold", null };

    // The head as it is now. skin: its own material, never the white of a hit.
    internal void Begin(SpriteRenderer head, Material skin, string set, EnemyWear wear, Vector2 way)
    {
        if (_used == _scenes.Length) End(0);
        var scene = _scenes[_used] ??= new Scene();
        _used++;
        scene.Kind = set switch { "enemy_popup" => Kind.Popup, "enemy_lock" => Kind.Lock, "enemy_eye" => Kind.Eye, "enemy_gate" => Kind.Gate, "enemy_bin" => Kind.Bin, _ => Kind.Plain };
        scene.At = head.transform.parent ? head.transform.parent.position : head.transform.position;
        scene.Way = way.sqrMagnitude > .001f ? way.normalized : Vector2.up;
        scene.Side = scene.Way.x < 0f ? 1f : -1f;
        scene.Land = scene.At + scene.Way * (Random.Range(T.ThrowFar.x, T.ThrowFar.y) * Juice.Motion);
        var room = DungeonController.Instance ? DungeonController.Instance.CurrentRoom : null;
        if (room)
        {
            Vector2 middle = room.transform.position, off = scene.Land - middle;
            scene.Land = middle + new Vector2(Mathf.Clamp(off.x, -7.2f, 7.2f), Mathf.Clamp(off.y, -3.3f, 3.3f));
        }
        scene.Spot = scene.At;
        LastSpot = scene.Kind == Kind.Plain ? scene.Land : scene.At;
        scene.Age = 0f;
        scene.Close = float.MaxValue;
        scene.Step = scene.Count = 0;
        scene.Torn = scene.Marked = false;
        scene.Prop = null;
        Take(scene.Head, scene.At, null, head, skin, 7);
        _filling = scene;
        if (wear) wear.LeaveParts(this);
        _filling = null;
    }

    // One part of what it wore. Called back by the wear.
    internal void Part(string file, SpriteRenderer view, Material skin, int order)
    {
        var scene = _filling;
        if (scene == null || scene.Count == scene.Parts.Length) return;
        var actor = scene.Parts[scene.Count];
        Take(actor, scene.At, file, view, skin, 7 + order);
        if (actor.Bit != null) scene.Count++;
    }

    private void Take(Actor actor, Vector2 middle, string file, SpriteRenderer view, Material skin, int order)
    {
        var body = view.transform;
        actor.File = file;
        actor.Rel = (Vector2)body.position - middle;
        actor.Turn = body.eulerAngles.z;
        actor.Size = body.lossyScale;
        actor.Bit = Fx.Hold(view.sprite, body.position, order);
        if (actor.Bit == null) return;
        var copy = actor.Bit.View;
        copy.flipX = view.flipX;
        copy.flipY = view.flipY;
        // Worn and grey while it lived, so worn and grey now.
        if (skin) copy.sharedMaterial = skin;
        _block ??= new MaterialPropertyBlock();
        view.GetPropertyBlock(_block);
        copy.SetPropertyBlock(_block);
        Pose(actor, middle, Vector2.zero, 0f, Vector2.one);
    }

    private void End(int i)
    {
        var scene = _scenes[i];
        Fx.Release(ref scene.Head.Bit);
        foreach (var part in scene.Parts) Fx.Release(ref part.Bit);
        Fx.Release(ref scene.Prop);
        Mark(scene, scene.Spot);
        _used--;
        _scenes[i] = _scenes[_used];
        _scenes[_used] = scene;
    }

    // Another room: nothing of this one may be left there.
    internal void Clear()
    {
        while (_used > 0)
        {
            _scenes[0].Marked = true;
            End(0);
        }
    }

    internal void Step(float dt)
    {
        if (dt <= 0f) return;
        for (int i = _used - 1; i >= 0; i--)
        {
            var scene = _scenes[i];
            scene.Age += dt;
            if (!Play(scene)) End(i);
        }
    }

    private static float Ease(float k) => 1f - (1f - k) * (1f - k);
    // Pressed by a blow, then rings out.
    private static float Ring(float age) => age < 0f ? 0f : Mathf.Exp(-9f * age) * Mathf.Cos(age * 32f);

    private static void Pose(Actor actor, Vector2 middle, Vector2 move, float turn, Vector2 size)
    {
        if (actor.Bit == null) return;
        var body = actor.Bit.View.transform;
        body.SetPositionAndRotation(middle + actor.Rel + move, Quaternion.Euler(0f, 0f, actor.Turn + turn));
        body.localScale = new Vector3(actor.Size.x * size.x, actor.Size.y * size.y, 1f);
    }

    // The same for something that turns around a point as one piece.
    private static void Pose(Actor actor, Vector2 middle, Vector2 pivot, Vector2 move, float turn, float own, Vector2 size)
    {
        if (actor.Bit == null) return;
        var arm = actor.Rel - pivot;
        Vector2 at = pivot + (Vector2)(Quaternion.Euler(0f, 0f, turn) * new Vector2(arm.x * size.x, arm.y * size.y));
        var body = actor.Bit.View.transform;
        body.SetPositionAndRotation(middle + at + move, Quaternion.Euler(0f, 0f, actor.Turn + turn + own));
        body.localScale = new Vector3(actor.Size.x * size.x, actor.Size.y * size.y, 1f);
    }

    private static Actor Find(Scene scene, string word)
    {
        for (int i = 0; i < scene.Count; i++)
            if (scene.Parts[i].Bit != null && scene.Parts[i].File.Contains(word, System.StringComparison.Ordinal)) return scene.Parts[i];
        return null;
    }

    private static void Prop(Scene scene, string file, Vector2 at, int order)
    {
        if (scene.Prop == null) scene.Prop = Fx.Hold(VirusArt.Get(file), at, order);
    }

    private static void Prop(Scene scene, Vector2 at, float turn, float size, float tall = 1f)
    {
        if (scene.Prop == null) return;
        var body = scene.Prop.View.transform;
        body.SetPositionAndRotation(at, Quaternion.Euler(0f, 0f, turn));
        body.localScale = new Vector3(size, size * tall, 1f);
    }

    private static void Mark(Scene scene, Vector2 at)
    {
        if (scene.Marked) return;
        scene.Marked = true;
        Fx.Remains.Add(at, Left[(int)scene.Kind]);
    }

    // The loudest moment of the sound: here it comes apart.
    private static void Tear(Scene scene)
    {
        if (scene.Torn || scene.Age < T.TearAt) return;
        scene.Torn = true;
        // The hit before it, the face, its parts, the clouds, the coins and what the object throws itself.
        int own = scene.Kind == Kind.Plain ? 0 : scene.Kind == Kind.Bin ? 4 : 1;
        int chips = Mathf.Clamp(T.DeathPieces - T.HitPieces - 1 - scene.Count - 3 - 3 - own, 2, 8);
        // Along the cut, not in all directions: the next thing already knows where to go.
        Vector2 at = scene.Kind is Kind.Plain or Kind.Popup or Kind.Lock ? scene.Land : scene.At;
        Fx.Stir(at, scene.Way, T.Flow.DeathSpeed);
        Fx.Chips(at, scene.Way, chips, 50f, T.TearSpeed, T.TearLife, new Vector2(.6f, 1.1f));
        Fx.Puffs(at);
    }

    // 0: at its place. 1: where it lands.
    private static float Flight(float age) => Ease(Mathf.InverseLerp(T.DeathStop, T.TearAt, age));

    // Thrown along the cut, bounces once, lies down on its side. False when it is flat.
    private static bool Throw(Scene scene)
    {
        float age = scene.Age, far = Flight(age), still = Juice.Motion;
        float up = (Mathf.Sin(far * Mathf.PI) * .3f + Mathf.Sin(Mathf.InverseLerp(T.TearAt, T.BounceAt, age) * Mathf.PI) * .15f) * still;
        float flat = Mathf.InverseLerp(T.BounceAt, T.FlatAt, age);
        flat *= flat;
        Vector2 size = age < T.DeathStop ? new Vector2(1.18f, .85f) : far < 1f ? new Vector2(1.1f, .92f) :
            new Vector2(1f - .12f * Ring(age - T.TearAt), 1f + .12f * Ring(age - T.TearAt));
        // On its side the height of the picture is its width.
        bool side = still > 0f;
        size = Vector2.Scale(size, side ? new Vector2(1f - .88f * flat, 1f + .25f * flat) : new Vector2(1f + .25f * flat, 1f - .88f * flat));
        float turn = scene.Side * (far * 110f - 20f * Mathf.InverseLerp(T.TearAt, T.BounceAt, age)) * still;
        Pose(scene.Head, scene.At, (scene.Land - scene.At) * far + Vector2.up * up, turn, size);
        if (age < T.FlatAt) return true;
        Fx.Release(ref scene.Head.Bit);
        return false;
    }

    private static bool Play(Scene scene)
    {
        Tear(scene);
        // Without movement everything only lies down where it stood.
        if (Juice.Motion <= 0f)
        {
            if (scene.Torn) for (int i = 0; i < scene.Count; i++) Fx.Release(ref scene.Parts[i].Bit);
            return Throw(scene);
        }
        return scene.Kind switch
        {
            Kind.Popup => Popup(scene), Kind.Lock => Lock(scene), Kind.Eye => Eye(scene), Kind.Gate => Gate(scene), Kind.Bin => Bin(scene), _ => Plain(scene)
        };
    }

    private static bool Plain(Scene scene)
    {
        scene.Spot = scene.Land;
        return Throw(scene);
    }

    // The wings have not heard yet that the head is gone.
    private static bool Popup(Scene scene)
    {
        Throw(scene);
        float age = scene.Age - T.TearAt, flap = Mathf.Clamp01(age / T.FlapTime), fall = Mathf.Clamp01((age - T.FlapTime) / .11f);
        float open = age < 0f || flap >= 1f ? 1f : .3f + .7f * Mathf.Abs(Mathf.Cos(flap * Mathf.PI * 3f));
        var move = new Vector2(Mathf.Sin(flap * 9f) * .08f, .35f * Ease(flap) - .75f * fall * fall);
        for (int i = 0; i < scene.Count; i++)
        {
            var wing = scene.Parts[i];
            // They close toward the empty place between them.
            Pose(wing, scene.At, move + Vector2.left * (wing.Rel.x * (1f - open) * .6f), 0f, new Vector2(open, 1f - .85f * fall));
        }
        scene.Spot = scene.At + Vector2.down * .4f;
        return fall < 1f;
    }

    // The ring jumps off and shows where the password was all the time.
    private static bool Lock(Scene scene)
    {
        Throw(scene);
        float jump = Mathf.InverseLerp(T.DeathStop, .5f, scene.Age), age = scene.Age - T.TearAt, flat = Mathf.InverseLerp(.4f, .52f, scene.Age);
        var ring = Find(scene, "_back");
        if (ring != null)
        {
            Pose(ring, scene.At, new Vector2(-scene.Way.x * 1.1f * jump, 1.5f * Mathf.Sin(jump * Mathf.PI) - .7f * jump * jump), 540f * scene.Side * jump, Vector2.one);
            if (jump >= 1f) Fx.Release(ref ring.Bit);
        }
        var body = Find(scene, "_front");
        Vector2 foot = scene.At + (body != null ? body.Rel : Vector2.down * .6f);
        if (body != null) Pose(body, scene.At, Vector2.down * (.15f * flat), 0f, new Vector2(1f + .12f * Ring(age) + .2f * flat, 1f - .12f * Ring(age) - .88f * flat * flat));
        scene.Spot = scene.At + Vector2.down * .5f;
        if (age >= 0f)
        {
            Prop(scene, "fx_note", foot, 11);
            float k = Mathf.Clamp01(age / .16f), down = Mathf.InverseLerp(.38f, .55f, scene.Age);
            Prop(scene, Vector2.Lerp(foot, scene.Spot, down * down) + Vector2.up * (.55f * Ease(k) * (1f - down * down)), 10f * Ring(age), (.3f + .7f * Ease(k)) * (1f + .2f * Mathf.Sin(k * Mathf.PI)));
        }
        return scene.Age < .55f;
    }

    // Looks at the sword until the end, gets a plaster on the lens and falls on its face.
    private static bool Eye(Scene scene)
    {
        float age = scene.Age, push = Flight(age), fall = Mathf.InverseLerp(.3f, .46f, age), flat = Mathf.InverseLerp(.46f, .56f, age);
        fall *= fall;
        Vector2 foot = Vector2.down * .9f, move = scene.Way * (.4f * push);
        float turn = scene.Side * (-12f * push * (1f - fall) + 90f * fall + 7f * Ring(age - .46f) * (fall >= 1f ? 1f : 0f));
        // Every picture lies on its side now, so its width is its height.
        var size = new Vector2(1f - .85f * flat * flat, 1f + .12f * flat);
        Pose(scene.Head, scene.At, foot, move, turn, 0f, size);
        for (int i = 0; i < scene.Count; i++)
        {
            var part = scene.Parts[i];
            bool cable = part.File.Contains("_back", System.StringComparison.Ordinal);
            Vector2 look = Vector2.zero;
            if (part.File.Contains("_lens", System.StringComparison.Ordinal) && CursorManager.Instance)
                look = Vector2.ClampMagnitude((Vector2)CursorManager.Instance.transform.position - scene.At - part.Rel, 1f) * (.09f * push);
            // Two lashes of the cable.
            Pose(part, scene.At, foot, move + look, turn, cable ? Mathf.Sin(Mathf.Clamp01((age - T.TearAt) / .3f) * Mathf.PI * 4f) * 16f : 0f, size);
        }
        var lens = Find(scene, "_lens") ?? Find(scene, "_front");
        scene.Spot = scene.At + move + foot * .5f + Vector2.left * (scene.Side * .7f);
        if (age >= T.TearAt)
        {
            if (scene.Step == 0) { scene.Step = 1; Sfx.Play(Sound.Thud, .2f, 1.6f, 0f, true); }
            Vector2 on = lens != null && lens.Bit != null ? lens.Bit.View.transform.position : scene.At;
            Prop(scene, "fx_bandage", on, 12);
            float k = Mathf.Clamp01((age - T.TearAt) / .07f);
            Prop(scene, Vector2.Lerp(on, scene.Spot, flat), turn, (1.7f - k * k) * (1f + .12f * Ring(age - T.TearAt - .07f)) + .25f * flat);
        }
        return age < .57f;
    }

    // The face is the handle of the bar: five clicks down, then the bar folds up.
    private static bool Gate(Scene scene)
    {
        float age = scene.Age;
        int click = Mathf.Clamp(Mathf.CeilToInt((age - T.DeathStop) / .05f), 0, 5);
        if (click > scene.Step)
        {
            scene.Step = click;
            Sfx.Play(Sound.Tick, .3f, 1.3f - .1f * click, 0f, true);
        }
        float since = age - T.DeathStop - .05f * (click - 1), flat = Mathf.InverseLerp(.36f, .5f, age);
        float press = click > 0 ? .14f * Ring(since) : 0f;
        Pose(scene.Head, scene.At, Vector2.down * (.21f * click), 0f, new Vector2(1f + press + .25f * flat, (1f - press) * (1f - .88f * flat * flat)));
        if (age >= .5f) Fx.Release(ref scene.Head.Bit);
        float fold = Mathf.InverseLerp(.33f, .42f, age), hop = Mathf.InverseLerp(.42f, .56f, age);
        for (int i = 0; i < scene.Count; i++)
        {
            Pose(scene.Parts[i], scene.At, Vector2.down * (.3f * fold), 0f, new Vector2(1f + .3f * fold, 1f - .78f * fold * fold));
            if (fold >= 1f) Fx.Release(ref scene.Parts[i].Bit);
        }
        scene.Spot = scene.At + Vector2.down * .3f;
        if (fold >= 1f)
        {
            Prop(scene, "fx_fold", scene.Spot, 8);
            Prop(scene, scene.Spot + Vector2.up * (.3f * Mathf.Sin(hop * Mathf.PI)), scene.Side * 14f * Mathf.Sin(hop * Mathf.PI), 1f, 1f + .2f * Mathf.Sin(hop * Mathf.PI * 2f));
        }
        return age < .57f;
    }

    // Swallows its own head, gives back only paper, and stands there empty for a second.
    private static bool Bin(Scene scene)
    {
        float age = scene.Age, far = Mathf.InverseLerp(T.DeathStop, .26f, age);
        var box = Find(scene, "_front");
        Vector2 mouth = box != null ? box.Rel + new Vector2(.08f, .36f) : Vector2.down * .5f;
        float small = 1f - .6f * far * far;
        Pose(scene.Head, scene.At, (mouth - scene.Head.Rel) * (far * far) + Vector2.up * (.35f * Mathf.Sin(far * Mathf.PI)), scene.Side * 200f * far, Vector2.one * small);
        if (far >= 1f) Fx.Release(ref scene.Head.Bit);
        int beat = age >= .46f ? 3 : age >= .34f ? 2 : age >= .26f ? 1 : 0;
        while (scene.Step < beat)
        {
            scene.Step++;
            if (scene.Step == 1) { Sfx.Play(Sound.Thud, .25f, 1.8f, 0f, true); continue; }
            Sfx.Play(Sound.Pop, .35f, scene.Step == 2 ? .6f : .5f, 0f, true);
            for (int i = scene.Step == 2 ? 0 : 1; i < 2; i++)
                Fx.Toss("fx_paper", scene.At + mouth, new Vector2((i * 2 - 1) * 2.2f, 3.5f), .5f, 1f);
            if (scene.Step < 3 || box == null) continue;
            var empty = VirusArt.Get(box.File.EndsWith("_px", System.StringComparison.Ordinal) ? "enemy_bin_empty_front_px" : "enemy_bin_empty_front");
            // The empty drawing is cut closer than the full one.
            if (empty) { box.Bit.View.sprite = empty; box.Rel += new Vector2(.09f, -.004f); }
        }
        // The room is won: it does not wait any longer.
        if (age < scene.Close && age >= (Fx.Remains.Leaving ? .6f : .46f + T.EmptyStands)) scene.Close = Mathf.Min(scene.Close, age);
        float gone = age - scene.Close;
        float left = gone < 0f ? 1f : gone < .08f ? .66f : gone < .16f ? .33f : 0f;
        float gulp = Ring(age - (beat == 1 ? .26f : beat == 2 ? .34f : .46f)) * (beat > 0 ? .22f : 0f);
        for (int i = 0; i < scene.Count; i++)
            Pose(scene.Parts[i], scene.At, Vector2.zero, scene.Parts[i] == box ? 0f : -12f * Ease(Mathf.InverseLerp(.26f, .5f, age)) + 40f * gulp, new Vector2(1f + gulp, 1f - gulp) * left);
        scene.Spot = scene.At;
        if (age >= .5f) Mark(scene, scene.Spot);
        return left > 0f;
    }
}

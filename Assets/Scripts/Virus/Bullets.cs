using System.Collections.Generic;
using UnityEngine;

// What an enemy throws. Each one is a red piece of the computer.
public enum ShotShape { Cross, Arrow, Star, Warn, Error }

// Who shoots, with what, and the text key of the end window. Left out: a plain cross from nobody.
public readonly struct Shooter
{
    internal readonly ShotShape Shape;
    internal readonly Transform From;
    internal readonly string By;
    // Already grown over a head: flies at once, in full size.
    internal readonly bool Ready;

    internal Shooter(ShotShape shape, Transform from, string by = null, bool ready = false)
    {
        Shape = shape;
        From = from;
        By = by;
        Ready = ready;
    }
}

// All bullets of the level in one loop. Tested against the whole mouse stroke, so a fast flick cannot skip them.
public sealed class Bullets : MonoBehaviour
{
    private sealed class Shot
    {
        public SpriteRenderer View;
        public Vector2 Position, Velocity;
        public float Wait, Life, Radius, Angle, Orbit, Age, Grow, Size = 1f;
        public int Damage;
        public bool Friend, Grazed, Mine, Turns, Drawn, Held;
        // Where an orbit runs right now
        public float Far;
        public BaseEnemyManager Anchor;
        public Transform From;
        public string By;
        public BaseEnemyManager.Culprit? Who;
        // Comes back: from where, how far it goes, and where in that it is. 0: no, 1: out, 2: waits, 3: back.
        public Vector2 Home;
        public float Reach, Pause, Return;
        public int Leg;
        public GameObject Trail, Dots;
        public SpriteRenderer Rim;
    }

    private static Bullets _instance;
    public static Bullets I => _instance ? _instance : _instance = new GameObject("Bullets").AddComponent<Bullets>();
    public int Count => _live.Count;
    private readonly List<Shot> _live = new(128);
    private readonly Stack<SpriteRenderer> _pool = new(128);
    private static Room Current => DungeonController.Instance ? DungeonController.Instance.CurrentRoom : null;

    private static readonly string[] Shapes = { "shot_x", "shot_arrow", "shot_star", "shot_warn", "shot_error" };

    // Drawn at 256 pixels to the unit, whatever the import says.
    internal static float Native(Sprite sprite) => sprite.rect.width / 256f / sprite.bounds.size.x;

    // The cross rocks from one side to the other on every half beat, quick and then still.
    internal static float Turn
    {
        get
        {
            float half = Juice.Beat * 2f, side = Mathf.Repeat(Mathf.Floor(half), 2f) * 2f - 1f;
            return side * (Mathf.SmoothStep(0f, 1f, Mathf.Repeat(half, 1f) / .55f) * 2f - 1f) * VirusTuning.I.Fight.ShotRock * Juice.Motion;
        }
    }

    private Shot Add(string sprite, Vector2 at, Vector2 velocity, int damage, float radius)
    {
        if (_live.Count >= VirusTuning.I.BulletCap) return null;
        SpriteRenderer view = null;
        while (_pool.Count > 0 && !view) view = _pool.Pop();
        if (!view)
        {
            view = new GameObject("Shot").AddComponent<SpriteRenderer>();
            view.transform.SetParent(transform, false);
            view.sortingLayerName = "Foreground";
            // Above every enemy, effect and window (20 to 28), below the sword (38 to 41) and the numbers.
            view.sortingOrder = 30;
            Grain.On(view);
        }
        view.gameObject.SetActive(true);
        view.sprite = VirusArt.Get(sprite);
        view.color = Color.white;
        view.transform.position = at;
        view.transform.localScale = Vector3.zero;
        view.transform.rotation = Quaternion.identity;
        var shot = new Shot { View = view, Position = at, Velocity = velocity, Damage = damage, Radius = radius, Life = 9f };
        _live.Add(shot);
        return shot;
    }

    // Shots of enemies that the player has to read. Rooms of the last level hold only so many, a guardian as many as it likes.
    private int Free()
    {
        var limits = VirusTuning.I.Fight.RoomShots;
        int limit = limits.Length == 0 ? 0 : limits[Mathf.Min(VirusTuning.LevelIndex, limits.Length - 1)];
        var room = Current;
        if (limit <= 0 || !room || room.Role == RoomRole.Guardian) return int.MaxValue;
        foreach (var shot in _live) if (Counted(shot)) limit--;
        return Mathf.Max(0, limit);
    }

    private static bool Counted(Shot shot) => !shot.Friend && !shot.Mine && shot.Orbit <= 0f;

    // The oldest leave first.
    private void MakeRoom(int count)
    {
        for (int free = Free(); free < count; free++)
        {
            int oldest = _live.FindIndex(Oldest);
            if (oldest < 0) return;
            Remove(oldest, true);
        }
    }

    private static readonly System.Predicate<Shot> Oldest = Counted;

    // A pattern that does not fit comes with half of its shots, spread over the same angle.
    private int Thin(int count)
    {
        int free = Free();
        if (free >= count) return count;
        if (count < 3) return free;
        int kept = Mathf.Clamp(count / 2, 3, Mathf.Max(3, free));
        MakeRoom(kept);
        return kept;
    }

    public void Fire(Vector2 at, Vector2 velocity, int damage, bool big = false, float wait = 0f, Shooter by = default)
    {
        if (RunProgress.Has(RunProgress.Permission.Drag))
        {
            velocity *= VirusTuning.I.DragBulletSpeed;
            GameFeel.Instance.Curse(RunProgress.Permission.Drag, at);
        }
        if (Free() > 0) Launch(at, velocity, damage, big, wait, by);
    }

    private Shot Launch(Vector2 at, Vector2 velocity, int damage, bool big, float wait, Shooter by)
    {
        var t = VirusTuning.I;
        var shape = big && by.Shape == ShotShape.Cross ? ShotShape.Error : by.Shape;
        var shot = Add(big ? "bullet_big" : "bullet", at, velocity, damage, big ? t.BigBulletRadius : t.BulletRadius);
        if (shot == null) return null;
        shot.Wait = wait;
        shot.From = by.From;
        shot.By = by.By ?? "by.bullet";
        shot.Who = BaseEnemyManager.Of(by.From);
        if (by.Ready) shot.Age = .15f;
        Wear(shot, Shapes[(int)shape]);
        shot.Turns = shape == ShotShape.Cross;
        if (shape == ShotShape.Arrow) shot.View.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg);
        return shot;
    }

    // Keeps the old ball when there is no drawing.
    private static void Wear(Shot shot, string name)
    {
        var picture = VirusArt.Get(name);
        if (!picture) return;
        shot.View.sprite = picture;
        shot.Drawn = true;
        shot.Size = Native(picture) * VirusTuning.I.Fight.ShotScale;
    }

    // Flies out, hangs still, and takes the same way back. The way is drawn from the start. Whoever cuts it while it hangs or returns owns it.
    internal void Boomerang(Vector2 at, Vector2 velocity, int damage, float reach, float pause, float back, Shooter by)
    {
        var room = Current;
        if (!room || Free() <= 0) return;
        Vector2 way = velocity.normalized, centre = room.transform.position;
        float far = 1f;
        for (; far < reach; far += .2f)
        {
            Vector2 next = at + way * (far + .2f) - centre;
            if (Mathf.Abs(next.x) > 7.1f || Mathf.Abs(next.y) > 3.6f || Stopped(room, at + way * (far + .4f), .2f)) break;
        }
        var shot = Launch(at, velocity, damage, false, 0f, by);
        if (shot == null) return;
        shot.Leg = 1;
        shot.Home = at;
        shot.Reach = far;
        shot.Pause = pause;
        shot.Return = back;
        shot.Trail = new GameObject("Way back");
        shot.Trail.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg));
        // Shown only while it stands still out there: that is when the way back has to be read.
        shot.Dots = new GameObject("Dots");
        shot.Dots.transform.SetParent(shot.Trail.transform, false);
        for (float x = .5f; x < far; x += .45f)
        {
            VirusDirector.Quad(shot.Dots.transform, UiKit.Ink, "Background", 8, Vector2.right * x, new Vector2(.24f, .16f));
            VirusDirector.Quad(shot.Dots.transform, Color.white, "Background", 9, Vector2.right * x, new Vector2(.16f, .08f));
        }
        shot.Dots.SetActive(false);
        shot.Rim = new GameObject("Rim").AddComponent<SpriteRenderer>();
        shot.Rim.transform.SetParent(shot.Trail.transform, false);
        shot.Rim.sprite = shot.View.sprite;
        shot.Rim.sharedMaterial = EnemyVisual.Solid;
        shot.Rim.color = Color.white;
        shot.Rim.sortingLayerID = shot.View.sortingLayerID;
        shot.Rim.sortingOrder = shot.View.sortingOrder - 1;
        shot.Rim.enabled = false;
    }

    private static void Turns(Shot shot)
    {
        if (shot.Leg == 1 && Vector2.Distance(shot.Position, shot.Home) >= shot.Reach)
        {
            shot.Leg = 2;
            shot.Wait = shot.Pause;
            shot.Velocity = Vector2.zero;
        }
        else if (shot.Leg == 2 && shot.Wait <= 0f)
        {
            shot.Leg = 3;
            shot.Velocity = (shot.Home - shot.Position).normalized * shot.Return;
            shot.Life = Vector2.Distance(shot.Home, shot.Position) / shot.Return;
        }
        shot.Rim.enabled = shot.Leg > 1;
        if (shot.Leg < 2) return;
        shot.Rim.transform.SetPositionAndRotation(shot.Position, shot.View.transform.rotation);
        shot.Rim.transform.localScale = shot.View.transform.localScale * (1.32f + (shot.Leg == 2 ? .16f * Mathf.Sin(Mathf.Clamp01(shot.Wait / shot.Pause) * Mathf.PI) : 0f));
    }

    // Everything in the air moves with the page, but never onto the player.
    internal void Shift(Vector2 step, Vector2 pointer, float free)
    {
        foreach (var shot in _live)
        {
            if (shot.Orbit > 0f || shot.Leg > 0) continue;
            Vector2 next = shot.Position + step;
            float far = Vector2.Distance(next, pointer);
            if (far < free && far < Vector2.Distance(shot.Position, pointer)) continue;
            shot.Position = next;
        }
    }

    // Drags what is near into a mouth. Returns how much arrived.
    internal int Pull(Vector2 mouth, float reach, float step)
    {
        int eaten = 0;
        for (int i = _live.Count - 1; i >= 0; i--)
        {
            var shot = _live[i];
            if (shot.Friend || shot.Orbit > 0f || shot.Leg > 0 || Vector2.Distance(shot.Position, mouth) > reach) continue;
            shot.Velocity = Vector2.zero;
            shot.Life = Mathf.Max(shot.Life, .5f);
            shot.Position = Vector2.MoveTowards(shot.Position, mouth, step);
            if (Vector2.Distance(shot.Position, mouth) > .35f) continue;
            Remove(i, false);
            eaten++;
        }
        return eaten;
    }

    public void Ring(Vector2 at, int count, float speed, int damage, float offset = 0f, bool big = false, Shooter by = default)
    {
        count = Thin(count);
        for (int i = 0; i < count; i++) Fire(at, Aim((i + offset) * 360f / count) * speed, damage, big, 0f, by);
    }

    // The ring of a guardian lines up along the outer edge of its body, small and pale, and grows before it flies.
    internal void Circle(BossEnemy body, Vector2 at, int count, float speed, int damage, float offset, bool big, Shooter by)
    {
        var t = VirusTuning.I;
        bool fast = RunProgress.Has(RunProgress.Permission.Drag);
        if (fast) GameFeel.Instance.Curse(RunProgress.Permission.Drag, at);
        for (int i = 0; i < count; i++)
        {
            float angle = (i + offset) * 360f / count;
            Vector2 way = Aim(angle);
            var shot = Launch(at + way * Outside(body, angle, t.Fight.RingFrom), way * (fast ? speed * t.DragBulletSpeed : speed), damage, big, t.Fight.RingGrow, by);
            if (shot != null) shot.Grow = t.Fight.RingGrow;
        }
    }

    private static float Outside(BossEnemy body, float angle, float least) =>
        Mathf.Max(least, body.EdgeAt(angle) + VirusTuning.I.Fight.RingGap);

    public void Fan(Vector2 at, Vector2 toward, int count, float spacing, float speed, int damage, Shooter by = default)
    {
        float centre = Mathf.Atan2(toward.y, toward.x) * Mathf.Rad2Deg;
        int wanted = count;
        count = Thin(count);
        if (count > 1) spacing *= (wanted - 1f) / (count - 1f);
        for (int i = 0; i < count; i++) Fire(at, Aim(centre + (i - (count - 1) * .5f) * spacing) * speed, damage, false, 0f, by);
    }

    // A moving wall with one gap. side: -1 starts at the left hedge, 1 at the right one.
    // Close enough together that what looks shut is shut.
    public void Wall(Room room, int side, float gapY, float gap, float speed, int damage, Shooter by = default)
    {
        var t = VirusTuning.I;
        bool fast = RunProgress.Has(RunProgress.Permission.Drag);
        if (fast) speed *= t.DragBulletSpeed;
        // A wall with holes would lie about its gap, so it comes whole and the shots before it go.
        int arrows = 0;
        for (float y = -3.6f; y <= 3.6f; y += Mathf.Max(.2f, t.Fight.WallStep)) if (Mathf.Abs(y - gapY) > gap * .5f) arrows++;
        MakeRoom(arrows);
        for (float y = -3.6f; y <= 3.6f; y += Mathf.Max(.2f, t.Fight.WallStep))
        {
            if (Mathf.Abs(y - gapY) <= gap * .5f) continue;
            Vector2 at = (Vector2)room.transform.position + new Vector2(side * 7.2f, y);
            var shot = Launch(at, Vector2.right * (-side * speed), damage, false, 0f, by);
            if (shot != null) shot.Radius = t.Fight.WallRadius;
            if (fast) GameFeel.Instance.Curse(RunProgress.Permission.Drag, at);
        }
    }

    public void Mine(Vector2 at, int damage, Transform from = null)
    {
        var shot = Add("mine", at, Vector2.zero, damage, .22f);
        if (shot == null) return;
        shot.Mine = true;
        shot.From = from;
        shot.By = "by.mine";
        shot.Who = BaseEnemyManager.Of(from);
        shot.Life = 1.5f;
    }

    public void Orbiter(BaseEnemyManager anchor, float angle, float radius, int damage)
    {
        var shot = Add("bullet", anchor.transform.position, Vector2.zero, damage, VirusTuning.I.BulletRadius);
        if (shot == null) return;
        Wear(shot, Shapes[0]);
        shot.Turns = true;
        shot.From = anchor.transform;
        shot.Who = BaseEnemyManager.Of(anchor.transform);
        shot.By = "by.enemy";
        shot.Anchor = anchor; shot.Angle = angle; shot.Orbit = radius; shot.Life = float.MaxValue;
        // A new guardian is looked at first. Its ring comes afterwards.
        shot.Held = GameFeel.BossAlone;
        if (!shot.Held) Appear(shot);
    }

    private static void Appear(Shot shot)
    {
        shot.Held = false;
        shot.Age = 0f;
        Vector2 at = shot.Anchor.transform.position;
        if (shot.Anchor is BossEnemy body) at += Vector2.up * body.EdgeAt(90f);
        GameFeel.Instance.Curse(RunProgress.Permission.Defrag, at);
    }

    public void Friendly(Vector2 at, Vector2 velocity, int damage)
    {
        var shot = Add("bullet_friend", at, velocity, damage, .16f);
        if (shot == null) return;
        shot.Friend = true;
        Wear(shot, "shot_ok");
        shot.Life = 2.5f;
    }

    // Way out of the nearest enemy shot, as long as the space that is missing. Zero when there is enough of it.
    internal Vector2 Clear(Vector2 at, float space)
    {
        Vector2 way = Vector2.zero;
        float near = space;
        foreach (var shot in _live)
        {
            if (shot.Friend) continue;
            Vector2 off = at - shot.Position;
            float far = off.magnitude - shot.Radius;
            if (far >= near) continue;
            near = far;
            way = (off.sqrMagnitude > .0001f ? off.normalized : Vector2.up) * (space - far);
        }
        return way;
    }

    internal bool AnyIn(Rect area)
    {
        foreach (var shot in _live) if (area.Contains(shot.Position)) return true;
        return false;
    }

    private static Vector2 Aim(float degrees) => new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

    public void Clear(bool burst = true, Vector2? around = null, float radius = 0f)
    {
        for (int i = _live.Count - 1; i >= 0; i--)
            if (around == null || Vector2.Distance(_live[i].Position, around.Value) <= radius)
                Remove(i, burst && i % 2 == 0);
    }

    private void Remove(int index, bool burst)
    {
        var shot = _live[index];
        _live.RemoveAt(index);
        if (shot.Trail) Destroy(shot.Trail);
        if (!shot.View) return;
        if (burst) Fx.Shards(shot.Position, shot.Friend ? Fx.Mint : Fx.Paper, 3, Vector2.zero, 3f);
        shot.View.gameObject.SetActive(false);
        _pool.Push(shot.View);
    }

    private void Update()
    {
        if (!CursorManager.CombatActive) return;
        var cursor = CursorManager.Instance;
        var room = Current;
        if (!room) return;
        var t = VirusTuning.I;
        Vector2 centre = room.transform.position;
        var turn = Quaternion.Euler(0f, 0f, Turn);
        for (int i = _live.Count - 1; i >= 0 && i < _live.Count; i--)
        {
            var shot = _live[i];
            if (shot.Held && shot.Anchor)
            {
                if (GameFeel.BossAlone) continue;
                Appear(shot);
            }
            shot.Age += Time.deltaTime;
            shot.Life -= Time.deltaTime;
            if (shot.Orbit > 0f)
            {
                if (!shot.Anchor) { Remove(i, true); continue; }
                shot.Angle += 140f * Time.deltaTime;
                float far = shot.Anchor is BossEnemy body ? Outside(body, shot.Angle, shot.Orbit) : shot.Orbit;
                shot.Far = shot.Far <= 0f ? far : Mathf.MoveTowards(shot.Far, far, 4f * Time.deltaTime);
                shot.Position = (Vector2)shot.Anchor.transform.position + Aim(shot.Angle) * shot.Far;
            }
            else if (shot.Wait > 0f) shot.Wait -= Time.deltaTime;
            else
            {
                if (shot.Friend)
                {
                    var prey = BaseEnemyManager.Nearest(room, shot.Position, 12f, null);
                    if (prey) shot.Velocity = Vector2.MoveTowards(shot.Velocity, ((Vector2)prey.transform.position - shot.Position).normalized * 11f, 40f * Time.deltaTime);
                }
                shot.Position += shot.Velocity * Time.deltaTime;
                // The old drop points along its way, the green check stays upright.
                if (shot.Friend && !shot.Drawn) shot.View.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(shot.Velocity.y, shot.Velocity.x) * Mathf.Rad2Deg);
            }

            // Grows past its size on the first frames, so a new bullet is never a surprise pixel.
            float born = Mathf.Clamp01(shot.Age / .14f);
            float size = born + Mathf.Sin(born * Mathf.PI) * .45f;
            if (shot.Mine) shot.View.sprite = VirusArt.Get(Mathf.Repeat(shot.Age * 3f, 1f) < .5f || shot.Life < .3f ? "mine_hot" : "mine");
            if (shot.Mine) size *= 1f + .22f * Mathf.Round(Mathf.Repeat(shot.Age * 3f, 1f));
            bool lining = shot.Grow > 0f && shot.Wait > 0f;
            if (shot.Grow > 0f)
            {
                float grown = 1f - Mathf.Clamp01(shot.Wait / shot.Grow);
                // Small for the first half, then quickly past its size.
                size = Mathf.Lerp(.35f, 1f, grown * grown) + (lining ? Mathf.Sin(grown * grown * Mathf.PI) * .15f : 0f);
                shot.View.color = new Color(1f, 1f, 1f, lining ? .4f + .4f * grown : 1f);
            }
            shot.View.transform.position = shot.Position;
            shot.View.transform.localScale = Vector3.one * (size * shot.Size);
            if (shot.Turns) shot.View.transform.rotation = turn;
            if (shot.Leg > 0) Turns(shot);
            if (shot.Dots && shot.Dots.activeSelf != (shot.Leg == 2)) shot.Dots.SetActive(shot.Leg == 2);

            Vector2 local = shot.Position - centre;
            bool outside = Mathf.Abs(local.x) > 7.6f || Mathf.Abs(local.y) > 4.1f;
            if (shot.Mine && shot.Life <= 0f)
            {
                Remove(i, true);
                Ring(shot.Position, 8, 2.5f, shot.Damage, 0f, false, new Shooter(ShotShape.Warn, shot.From, shot.By));
                continue;
            }
            if (shot.Life <= 0f || (outside && shot.Orbit <= 0f && !lining)) { Remove(i, false); continue; }
            if (shot.Orbit <= 0f && !shot.Mine && Stopped(room, shot.Position, shot.Radius * .5f)) { Remove(i, true); continue; }

            if (shot.Friend)
            {
                var struck = BaseEnemyManager.Nearest(room, shot.Position, .2f, null, true);
                if (!struck) continue;
                // Gone first: a kill can clear the room, and this index with it.
                Remove(i, true);
                struck.TakePower(shot.Damage, shot.Velocity.normalized);
                continue;
            }

            if (born < 1f || lining) continue;
            float distance = Distance(shot.Position, cursor.StrokeStart, cursor.StrokeEnd);
            if (shot.Leg > 1 && cursor.StrokeSpeed > 5f && distance <= shot.Radius + t.CursorRadius + .12f)
            {
                Remove(i, true);
                Friendly(shot.Position, cursor.MoveDirection * 9f, Mathf.Max(1, shot.Damage));
                GameFeel.Instance.PlayBlocked(shot.Position, cursor.MoveDirection);
                continue;
            }
            if (distance <= shot.Radius + t.CursorRadius)
            {
                Remove(i, true);
                // Who it was stays known after the thrower has died.
                BaseEnemyManager.Striker = shot.Who;
                cursor.TakeDamage(shot.Damage, shot.By, shot.From ? shot.From : null);
                BaseEnemyManager.Striker = null;
                if (!CursorManager.CombatActive) return;
            }
            else if (!shot.Grazed && distance <= t.GrazeRange && RunPowers.I)
            {
                shot.Grazed = true;
                RunPowers.I.Graze(shot.Position);
            }
        }
    }

    // The layout asks her windows too. A room without furniture can still have a window.
    private static bool Stopped(Room room, Vector2 at, float radius) =>
        room.Layout ? room.Layout.Solid(at, radius) : ArenaAds.BlocksBullet(at, radius);

    internal static float Distance(Vector2 point, Vector2 a, Vector2 b)
    {
        Vector2 line = b - a;
        float length = line.sqrMagnitude;
        float t = length < .00001f ? 0f : Mathf.Clamp01(Vector2.Dot(point - a, line) / length);
        return Vector2.Distance(point, a + line * t);
    }
}

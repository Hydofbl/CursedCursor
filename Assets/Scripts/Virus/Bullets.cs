using System.Collections.Generic;
using UnityEngine;

// All bullets of the level in one loop. Tested against the whole mouse stroke, so a fast flick cannot skip them.
public sealed class Bullets : MonoBehaviour
{
    private sealed class Shot
    {
        public SpriteRenderer View;
        public Vector2 Position, Velocity;
        public float Wait, Life, Radius, Angle, Orbit, Age;
        public int Damage;
        public bool Friend, Grazed, Mine;
        public BaseEnemyManager Anchor;
    }

    private static Bullets _instance;
    public static Bullets I => _instance ? _instance : _instance = new GameObject("Bullets").AddComponent<Bullets>();
    public int Count => _live.Count;
    private readonly List<Shot> _live = new(128);
    private readonly Stack<SpriteRenderer> _pool = new(128);
    private static Room Current => DungeonController.Instance ? DungeonController.Instance.CurrentRoom : null;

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
            view.sortingOrder = 8;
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

    public void Fire(Vector2 at, Vector2 velocity, int damage, bool big = false, float wait = 0f)
    {
        var t = VirusTuning.I;
        if (RunProgress.Has(RunProgress.Permission.Drag)) velocity *= t.DragBulletSpeed;
        var shot = Add(big ? "bullet_big" : "bullet", at, velocity, damage, big ? t.BigBulletRadius : t.BulletRadius);
        if (shot != null) shot.Wait = wait;
    }

    public void Ring(Vector2 at, int count, float speed, int damage, float offset = 0f, bool big = false)
    {
        for (int i = 0; i < count; i++) Fire(at, Aim((i + offset) * 360f / count) * speed, damage, big);
    }

    public void Fan(Vector2 at, Vector2 toward, int count, float spacing, float speed, int damage)
    {
        float centre = Mathf.Atan2(toward.y, toward.x) * Mathf.Rad2Deg;
        for (int i = 0; i < count; i++) Fire(at, Aim(centre + (i - (count - 1) * .5f) * spacing) * speed, damage);
    }

    // A moving wall with one gap. side: -1 starts at the left hedge, 1 at the right one.
    public void Wall(Room room, int side, float gapY, float gap, float speed, int damage)
    {
        for (float y = -3.6f; y <= 3.6f; y += .72f)
            if (Mathf.Abs(y - gapY) > gap * .5f)
                Fire((Vector2)room.transform.position + new Vector2(side * 7.2f, y), Vector2.right * (-side * speed), damage);
    }

    public void Mine(Vector2 at, int damage)
    {
        var shot = Add("mine", at, Vector2.zero, damage, .22f);
        if (shot == null) return;
        shot.Mine = true;
        shot.Life = 1.5f;
    }

    public void Orbiter(BaseEnemyManager anchor, float angle, float radius, int damage)
    {
        var shot = Add("bullet", anchor.transform.position, Vector2.zero, damage, VirusTuning.I.BulletRadius);
        if (shot == null) return;
        shot.Anchor = anchor; shot.Angle = angle; shot.Orbit = radius; shot.Life = float.MaxValue;
    }

    public void Friendly(Vector2 at, Vector2 velocity, int damage)
    {
        var shot = Add("bullet_friend", at, velocity, damage, .16f);
        if (shot == null) return;
        shot.Friend = true;
        shot.Life = 2.5f;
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
        if (!shot.View) return;
        if (burst) Fx.Shards(shot.Position, shot.Friend ? Fx.Mint : Fx.Danger, 3, Vector2.zero, 3f);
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
        for (int i = _live.Count - 1; i >= 0 && i < _live.Count; i--)
        {
            var shot = _live[i];
            shot.Age += Time.deltaTime;
            shot.Life -= Time.deltaTime;
            if (shot.Orbit > 0f)
            {
                if (!shot.Anchor) { Remove(i, true); continue; }
                shot.Angle += 140f * Time.deltaTime;
                shot.Position = (Vector2)shot.Anchor.transform.position + Aim(shot.Angle) * shot.Orbit;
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
                if (shot.Friend) shot.View.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(shot.Velocity.y, shot.Velocity.x) * Mathf.Rad2Deg);
            }

            // Grows past its size on the first frames, so a new bullet is never a surprise pixel.
            float born = Mathf.Clamp01(shot.Age / .14f);
            float size = born + Mathf.Sin(born * Mathf.PI) * .45f;
            if (shot.Mine) shot.View.sprite = VirusArt.Get(Mathf.Repeat(shot.Age * 3f, 1f) < .5f || shot.Life < .3f ? "mine_hot" : "mine");
            if (shot.Mine) size *= 1f + .22f * Mathf.Round(Mathf.Repeat(shot.Age * 3f, 1f));
            shot.View.transform.position = shot.Position;
            shot.View.transform.localScale = Vector3.one * size;

            Vector2 local = shot.Position - centre;
            bool outside = Mathf.Abs(local.x) > 7.6f || Mathf.Abs(local.y) > 4.1f;
            if (shot.Mine && shot.Life <= 0f)
            {
                Remove(i, true);
                Ring(shot.Position, 8, 2.5f, shot.Damage);
                continue;
            }
            if (shot.Life <= 0f || (outside && shot.Orbit <= 0f)) { Remove(i, false); continue; }
            if (shot.Orbit <= 0f && !shot.Mine && room.Layout && room.Layout.Solid(shot.Position, shot.Radius * .5f)) { Remove(i, true); continue; }

            if (shot.Friend)
            {
                var struck = BaseEnemyManager.Nearest(room, shot.Position, .2f, null, true);
                if (!struck) continue;
                // Gone first: a kill can clear the room, and this index with it.
                Remove(i, true);
                struck.TakePower(shot.Damage, shot.Velocity.normalized);
                continue;
            }

            if (born < 1f) continue;
            float distance = Distance(shot.Position, cursor.StrokeStart, cursor.StrokeEnd);
            if (distance <= shot.Radius + t.CursorRadius)
            {
                int damage = shot.Damage;
                Remove(i, true);
                cursor.TakeDamage(damage);
                if (!CursorManager.CombatActive) return;
            }
            else if (!shot.Grazed && distance <= t.GrazeRange && RunPowers.I)
            {
                shot.Grazed = true;
                RunPowers.I.Graze(shot.Position);
            }
        }
    }

    internal static float Distance(Vector2 point, Vector2 a, Vector2 b)
    {
        Vector2 line = b - a;
        float length = line.sqrMagnitude;
        float t = length < .00001f ? 0f : Mathf.Clamp01(Vector2.Dot(point - a, line) / length);
        return Vector2.Distance(point, a + line * t);
    }
}

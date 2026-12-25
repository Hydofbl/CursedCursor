using System.Collections.Generic;
using UnityEngine;
using Card = RunProgress.Permission;

// What the chosen cards do, and what they let the virus do in return.
public sealed class RunPowers : MonoBehaviour
{
    internal static RunPowers I { get; private set; }

    private readonly List<(float time, float length)> _flick = new();
    private readonly List<SpriteRenderer> _orbiters = new(), _held = new();
    private readonly Dictionary<BaseEnemyManager, float> _orbitHit = new(), _trailHit = new();
    private readonly List<(Vector2 at, float until, SpriteRenderer view)> _tokens = new();
    private readonly List<(Vector2 a, Vector2 b, float until)> _trail = new();
    private float _flickLength, _autosave, _volley, _mine, _speed;
    private int _stored, _healed;
    private bool _split;
    private TrailRenderer _line;
    private SpriteRenderer _zone;
    private Vector2 _zoneSpeed;
    private float _zoneHurt;
    private CursorManager _cursor;
    private static VirusTuning T => VirusTuning.I;
    private static int LevelDamage => T.LevelDamage[VirusTuning.LevelIndex];
    private bool AutosaveReady => RunProgress.Has(Card.Autosave) && _autosave >= T.AutosaveEvery;
    private bool Flicking => RunProgress.Has(Card.Drag) && _flickLength >= T.FlickLength;

    private void Awake()
    {
        I = this;
        _cursor = GetComponent<CursorManager>();
        _line = new GameObject("Trail").AddComponent<TrailRenderer>();
        _line.transform.SetParent(transform, false);
        _line.sharedMaterial = GetComponent<SpriteRenderer>().sharedMaterial;
        _line.sortingLayerName = "Foreground";
        _line.sortingOrder = 7;
        _line.minVertexDistance = .08f;
        _line.widthCurve = new AnimationCurve(new Keyframe(0, 1), new Keyframe(.25f, .7f), new Keyframe(1, 0));
        _line.endColor = new Color32(159, 220, 195, 0);
    }

    private void OnDestroy() { if (I == this) I = null; }

    internal void EnterRoom()
    {
        _line.Clear();
        _trail.Clear();
        _flick.Clear();
        _trailHit.Clear();
        _orbitHit.Clear();
        _flickLength = _volley = _mine = 0;
        _split = false;
        _healed = 0;
        HideZone();
        foreach (var token in _tokens) if (token.view) Destroy(token.view.gameObject);
        _tokens.Clear();
    }

    internal void Stroke(Vector2 start, Vector2 end)
    {
        float length = Vector2.Distance(start, end);
        _speed = Mathf.Lerp(_speed, length / Mathf.Max(.001f, Time.unscaledDeltaTime), .4f);
        _flick.Add((Time.time, length));
        _flickLength += length;
        if (RunProgress.Has(Card.Track) && length > .02f) _trail.Add((start, end, Time.time + T.TrackLife));
    }

    internal int ModifyHit(int damage)
    {
        if (Flicking) damage = Mathf.RoundToInt(damage * T.FlickMultiplier);
        if (!AutosaveReady) return damage;
        _autosave = 0f;
        Fx.Shards(transform.position, Fx.Mint, 8, Vector2.zero);
        return Mathf.RoundToInt(damage * T.AutosaveMultiplier);
    }

    internal void AfterHit(BaseEnemyManager enemy, int damage)
    {
        if (RunProgress.Fork)
        {
            var other = BaseEnemyManager.Nearest(enemy.Room, enemy.transform.position, T.ForkRange, enemy);
            if (other)
            {
                Fx.Line(enemy.transform.position, other.transform.position, .09f, .12f, Fx.Mint);
                other.TakePower(Mathf.Max(1, Mathf.RoundToInt(damage * T.ForkShare)), (other.transform.position - enemy.transform.position).normalized);
            }
        }
        for (int i = 0; i < _stored; i++)
            Bullets.I.Friendly(transform.position, Circle(i * Mathf.PI * 2f / _stored) * 7f, T.ClipboardDamage);
        _stored = 0;
    }

    internal void Graze(Vector2 at)
    {
        if (!RunProgress.Has(Card.Clipboard) || _stored >= T.ClipboardMax) return;
        _stored++;
        Fx.Shards(at, Fx.Mint, 3, Vector2.zero, 2f);
    }

    internal void Killed(BaseEnemyManager enemy)
    {
        Vector2 at = enemy.transform.position;
        bool boss = enemy is BossEnemy;
        if (RunProgress.Has(Card.Zip) && !boss)
        {
            Fx.Shards(at, Fx.Paper, 14, Vector2.zero, 7f);
            BaseEnemyManager.Around(enemy.Room, at, T.ZipRadius, enemy,
                other => other.TakePower(T.ZipDamage, ((Vector2)other.transform.position - at).normalized));
            Bullets.I.Ring(at, 6, 2.5f, enemy.Damage, Random.value);
        }
        if (RunProgress.Has(Card.Recycle) && _healed < T.RecyclePerRoom)
        {
            var view = Mark("token", 1f);
            view.sortingOrder = 6;
            view.transform.position = at;
            _tokens.Add((at, Time.time + T.RecycleLife, view));
        }
        if (RunProgress.Fork && !_split && !boss && enemy.Room.SpawnedEnemyCount > 1)
        {
            _split = true;
            enemy.Room.Reinforce(EnemyKind.Runt, at + Vector2.left * .7f);
            enemy.Room.Reinforce(EnemyKind.Runt, at + Vector2.right * .7f);
        }
    }

    // The blocked hit clears the space around the pointer. Hansette answers from the same point.
    internal void Blocked()
    {
        Bullets.I.Clear(true, transform.position, 3f);
        if (RunProgress.Shield) Bullets.I.Ring(transform.position, 8, 2.5f, LevelDamage);
    }

    private void Update()
    {
        while (_flick.Count > 0 && Time.time - _flick[0].time > T.FlickWindow)
        {
            _flickLength -= _flick[0].length;
            _flick.RemoveAt(0);
        }
        bool track = RunProgress.Has(Card.Track);
        _line.time = track ? T.TrackLife : T.TrailTime;
        _line.widthMultiplier = T.TrailWidth * (track ? .7f : Mathf.InverseLerp(4f, 26f, _speed));
        _line.startColor = _cursor.IsBlunt ? new Color32(120, 120, 140, 255) : Flicking ? new Color32(186, 255, 226, 255) : Color.white;
        _speed = Mathf.MoveTowards(_speed, 0, 90f * Time.unscaledDeltaTime);
        ShowHeld();
        if (!CursorManager.CombatActive) return;

        var room = DungeonController.Instance.CurrentRoom;
        bool fighting = room.SpawnedEnemyCount > 0;
        _autosave += Time.deltaTime;
        if (fighting && RunProgress.Has(Card.Autosave) && (_volley += Time.deltaTime) >= T.AutosaveVolley)
        {
            _volley = 0;
            Vector2 from = (Vector2)room.transform.position + new Vector2(Random.value < .5f ? -7f : 7f, Random.Range(-2f, 2f));
            Vector2 aim = ((Vector2)transform.position - from).normalized;
            Fx.Line(from, from + aim * 12f, .06f, .8f);
            for (int i = 0; i < 5; i++) Bullets.I.Fire(from + Vector2.up * ((i - 2) * .45f), aim * 3f, LevelDamage, false, .8f);
        }
        if (track) Track(room, fighting);
        Quarantine(room, fighting);
        if (RunProgress.Has(Card.Defrag)) Orbit(room);
        for (int i = _tokens.Count - 1; i >= 0; i--)
        {
            var token = _tokens[i];
            bool taken = Bullets.Distance(token.at, _cursor.StrokeStart, _cursor.StrokeEnd) < .5f;
            token.view.enabled = token.until - Time.time > 1.2f || Mathf.Repeat(Time.time * 4f, 1f) < .5f;
            if (!taken && Time.time < token.until) continue;
            if (taken) { _healed++; _cursor.Heal(T.RecycleHeal); }
            else if (fighting) Bullets.I.Ring(token.at, 5, 2.4f, LevelDamage, Random.value);
            Destroy(token.view.gameObject);
            _tokens.RemoveAt(i);
        }
    }

    // The price of quarantine: one locked patch drifts through every fight.
    private void Quarantine(Room room, bool fighting)
    {
        bool on = fighting && RunProgress.Quarantine;
        if (!on)
        {
            HideZone();
            return;
        }
        Vector2 centre = room.transform.position;
        if (!_zone)
        {
            _zone = Mark("hazard_tile", 1f);
            _zone.drawMode = SpriteDrawMode.Tiled;
            _zone.size = Vector2.one * T.ZoneSize;
            _zone.sortingLayerName = "Background";
            _zone.sortingOrder = 6;
            Fx.Edge(_zone, true);
            _zone.enabled = false;
        }
        if (!_zone.enabled)
        {
            // Starts on the far side, so entering a room never hurts.
            float side = transform.position.x > centre.x ? -1f : 1f;
            _zone.transform.position = centre + new Vector2(side * 4.5f, Random.Range(-1.5f, 1.5f));
            _zoneSpeed = new Vector2(-side, Random.value < .5f ? .6f : -.6f) * T.ZoneSpeed;
            _zone.enabled = true;
            Fx.Edge(_zone, true);
        }
        Vector2 at = (Vector2)_zone.transform.position + _zoneSpeed * Time.deltaTime - centre;
        if (Mathf.Abs(at.x) > 5.6f) _zoneSpeed.x = -Mathf.Sign(at.x) * Mathf.Abs(_zoneSpeed.x);
        if (Mathf.Abs(at.y) > 2.3f) _zoneSpeed.y = -Mathf.Sign(at.y) * Mathf.Abs(_zoneSpeed.y);
        _zone.transform.position = centre + at;
        if (Time.time < _zoneHurt || Bullets.Distance(centre + at, _cursor.StrokeStart, _cursor.StrokeEnd) > T.ZoneSize * .5f) return;
        _zoneHurt = Time.time + .6f;
        _cursor.TakeDamage(LevelDamage);
    }

    private void HideZone()
    {
        if (!_zone) return;
        _zone.enabled = false;
        Fx.Edge(_zone, false);
    }

    private void Track(Room room, bool fighting)
    {
        _trail.RemoveAll(s => s.until < Time.time);
        BaseEnemyManager.Around(room, transform.position, 30f, null, enemy =>
        {
            if (_trailHit.TryGetValue(enemy, out float next) && Time.time < next) return;
            foreach (var s in _trail)
            {
                if (Bullets.Distance(enemy.transform.position, s.a, s.b) > enemy.HitRadius) continue;
                _trailHit[enemy] = Time.time + T.TrackLife;
                enemy.TakePower(T.TrackDamage, (s.b - s.a).normalized);
                break;
            }
        });
        if (!fighting || _trail.Count == 0 || (_mine += Time.deltaTime) < T.TrackMineEvery) return;
        _mine = 0;
        Bullets.I.Mine(_trail[0].a, LevelDamage);
    }

    private void Orbit(Room room)
    {
        while (_orbiters.Count < 2) _orbiters.Add(Mark("bullet_friend", 1.5f));
        bool moving = _speed > 1.5f;
        for (int i = 0; i < 2; i++)
        {
            Vector2 at = (Vector2)transform.position + Circle(Time.time * 5f + i * Mathf.PI) * T.OrbitRadius;
            _orbiters[i].transform.position = at;
            _orbiters[i].transform.rotation = Quaternion.Euler(0f, 0f, (Time.time * 5f + i * Mathf.PI) * Mathf.Rad2Deg + 90f);
            _orbiters[i].color = moving ? Color.white : new Color(1, 1, 1, .35f);
            if (!moving) continue;
            BaseEnemyManager.Around(room, at, .3f, null, enemy =>
            {
                if (_orbitHit.TryGetValue(enemy, out float next) && Time.time < next) return;
                _orbitHit[enemy] = Time.time + T.OrbitTick;
                enemy.TakePower(T.OrbitDamage, (enemy.transform.position - transform.position).normalized);
            });
        }
    }

    // Stored bullets and a ready autosave circle the pointer, so nobody has to read the HUD for them.
    private void ShowHeld()
    {
        int count = _stored + (AutosaveReady ? 1 : 0);
        while (_held.Count < count) _held.Add(Mark("bullet_friend", .8f));
        for (int i = 0; i < _held.Count; i++)
        {
            _held[i].enabled = i < count;
            if (i < count) _held[i].transform.position =
                (Vector2)transform.position + Circle(Time.unscaledTime * 2.5f + i * Mathf.PI * 2f / count) * .62f;
        }
    }

    private static Vector2 Circle(float radians) => new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));

    private static SpriteRenderer Mark(string sprite, float scale)
    {
        var mark = new GameObject(sprite).AddComponent<SpriteRenderer>();
        mark.sprite = VirusArt.Get(sprite);
        mark.sortingLayerName = "Foreground";
        mark.sortingOrder = 9;
        mark.transform.localScale = Vector3.one * scale;
        return mark;
    }
}

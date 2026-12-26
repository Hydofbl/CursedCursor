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
    private TrailRenderer _line, _ink;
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
        _ink = Swipe("Trail ink", 6);
        _line = Swipe("Trail", 7);
        _ink.startColor = _ink.endColor = new Color32(10, 0, 20, 255);
    }

    // A solid mark with a point at its end. Never see-through.
    private TrailRenderer Swipe(string name, int order)
    {
        var line = new GameObject(name).AddComponent<TrailRenderer>();
        line.transform.SetParent(transform, false);
        line.sharedMaterial = GetComponent<SpriteRenderer>().sharedMaterial;
        line.sortingLayerName = "Foreground";
        line.sortingOrder = order;
        line.minVertexDistance = .08f;
        line.widthCurve = new AnimationCurve(new Keyframe(0, 1), new Keyframe(.3f, .8f), new Keyframe(1, 0));
        return line;
    }

    private void OnDestroy() { if (I == this) I = null; }

    internal void EnterRoom()
    {
        _line.Clear();
        _ink.Clear();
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
        if (Flicking)
        {
            damage = Mathf.RoundToInt(damage * T.FlickMultiplier);
            RunHud.PowerHit(Card.Drag);
        }
        if (!AutosaveReady) return damage;
        _autosave = 0f;
        RunHud.PowerHit(Card.Autosave);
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
                RunHud.PowerHit(Card.Fork);
                other.TakePower(Mathf.Max(1, Mathf.RoundToInt(damage * T.ForkShare)), (other.transform.position - enemy.transform.position).normalized);
            }
        }
        if (_stored > 0) RunHud.PowerHit(Card.Clipboard);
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
            RunHud.PowerHit(Card.Zip);
            Fx.Shards(at, Fx.Paper, 14, Vector2.zero, 7f);
            BaseEnemyManager.Around(enemy.Room, at, T.ZipRadius, enemy,
                other => other.TakePower(T.ZipDamage, ((Vector2)other.transform.position - at).normalized));
            Bullets.I.Ring(at, 6, 2.5f, enemy.Damage, Random.value);
            GameFeel.Instance.Curse(Card.Zip, at);
        }
        if (RunProgress.Has(Card.Recycle) && _healed < T.Fight.RecyclePerRoom)
        {
            var view = Mark("token", 1f);
            // On the floor: under the enemies and their shots.
            view.sortingLayerName = "MidgroundUp";
            view.sortingOrder = -14;
            view.transform.position = at;
            _tokens.Add((at, Time.time + T.RecycleLife, view));
        }
        if (RunProgress.Fork && !_split && !boss && enemy.Room.SpawnedEnemyCount > 1)
        {
            _split = true;
            GameFeel.Instance.Curse(Card.Fork, at);
            enemy.Room.Reinforce(EnemyKind.Runt, at + Vector2.left * .7f);
            enemy.Room.Reinforce(EnemyKind.Runt, at + Vector2.right * .7f);
        }
    }

    // The blocked hit clears the space around the pointer. Hansette answers from the same point.
    internal void Blocked()
    {
        Bullets.I.Clear(true, transform.position, 3f);
        if (!RunProgress.Shield) return;
        RunHud.PowerHit(Card.Shield);
        Bullets.I.Ring(transform.position, 8, 2.5f, LevelDamage);
        // Below the zero of the shield, which stands above the sword.
        GameFeel.Instance.Curse(Card.Shield, (Vector2)transform.position + Vector2.down * 1.1f);
        RunHud.Say("shield");
    }

    private void Update()
    {
        while (_flick.Count > 0 && Time.time - _flick[0].time > T.FlickWindow)
        {
            _flickLength -= _flick[0].length;
            _flick.RemoveAt(0);
        }
        bool track = RunProgress.Has(Card.Track);
        var swipe = T.Fight;
        _line.time = _ink.time = track ? T.TrackLife : swipe.SwipeTime;
        float wide = swipe.SwipeWidth * (track ? .45f : Mathf.InverseLerp(swipe.SwipeSpeed.x, swipe.SwipeSpeed.y, _speed));
        _line.widthMultiplier = wide;
        _ink.widthMultiplier = wide > .01f ? wide + swipe.SwipeInk * 2f : 0f;
        _line.startColor = _line.endColor = Flicking ? new Color32(186, 255, 226, 255) : Fx.Mint;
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
            GameFeel.Instance.Curse(Card.Autosave, from + aim * 1.5f);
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
            if (taken)
            {
                _healed++;
                RunHud.PowerHit(Card.Recycle);
                _cursor.Heal(T.Fight.RecycleHeal);
                room.Decay.Mend(token.at, 1.1f);
                IngameUIManager.Instance.Refill(token.at, T.Fight.RecycleHeal);
                GameFeel.Instance.Number(token.at + Vector2.up * .5f, T.Fight.RecycleHeal, NumberKind.Heal);
            }
            else if (fighting)
            {
                Bullets.I.Ring(token.at, 5, 2.4f, LevelDamage, Random.value);
                GameFeel.Instance.Curse(Card.Recycle, token.at);
            }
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
            GameFeel.Instance.Curse(Card.Quarantine, _zone.transform.position);
        }
        Vector2 at = (Vector2)_zone.transform.position + _zoneSpeed * Time.deltaTime - centre;
        if (Mathf.Abs(at.x) > 5.6f) _zoneSpeed.x = -Mathf.Sign(at.x) * Mathf.Abs(_zoneSpeed.x);
        if (Mathf.Abs(at.y) > 2.3f) _zoneSpeed.y = -Mathf.Sign(at.y) * Mathf.Abs(_zoneSpeed.y);
        _zone.transform.position = centre + at;
        if (Time.time < _zoneHurt || Bullets.Distance(centre + at, _cursor.StrokeStart, _cursor.StrokeEnd) > T.ZoneSize * .5f) return;
        _zoneHurt = Time.time + .6f;
        _cursor.TakeDamage(LevelDamage, "by.floor", _zone.transform);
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
                RunHud.PowerHit(Card.Track);
                enemy.TakePower(T.TrackDamage, (s.b - s.a).normalized);
                break;
            }
        });
        if (!fighting || _trail.Count == 0 || (_mine += Time.deltaTime) < T.TrackMineEvery) return;
        _mine = 0;
        Bullets.I.Mine(_trail[0].a, LevelDamage);
        GameFeel.Instance.Curse(Card.Track, _trail[0].a);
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
                RunHud.PowerHit(Card.Defrag);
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
        var mark = Grain.On(new GameObject(sprite).AddComponent<SpriteRenderer>());
        mark.sprite = VirusArt.Get(sprite);
        mark.sortingLayerName = "Foreground";
        mark.sortingOrder = 9;
        mark.transform.localScale = Vector3.one * scale;
        return mark;
    }
}

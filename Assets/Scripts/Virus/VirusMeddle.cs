using System.Collections;
using UnityEngine;

// Her pointer between the big events: it watches, copies, gets bored, steals, helps the wrong side and takes offence.
// One thing at a time. It stays green, never hurts and never touches the player's pointer. A cut ends whatever it does.
public sealed partial class VirusDirector
{
    private enum Act { Sniff, Mimic, Doubt, Bored, Peek, Steal, Abduct, Bandage, Door, Sulk }

    private static VirusTuning.MeddleTuning M => VirusTuning.I.Meddle;
    private readonly Vector2[] _past = new Vector2[96];
    private int _pastEnd;
    private float _pastAt, _nextAct = 2f, _coinAt = -9f, _facing, _faceGoal;
    private Vector2 _coin;
    private Spring _face;
    private bool _acting, _onJob, _struck, _doorDone;
    private int _slaps, _jobs;
    private Act _lastAct;
    // The act and what it waits for. Stepped by hand, so ending it ends all of it at once.
    private readonly System.Collections.Generic.Stack<IEnumerator> _act = new();
    private GameObject _prop;
    private Fx.Bit _loot;

    // An enemy of this room is gone: the setup runs into the free space, and a coin lies there.
    internal static void Fell(Room room, Vector2 at)
    {
        if (!_instance || room != _instance._room) return;
        _instance._freed++;
        _instance._coin = at;
        _instance._coinAt = Time.time;
    }

    private void Remember()
    {
        if (Time.time < _pastAt) return;
        _pastAt = Time.time + .02f;
        _past[_pastEnd++ % _past.Length] = Pointer;
    }

    // Where the player was so many seconds ago.
    private Vector2 Before(float seconds) => _past[Mathf.Max(0, _pastEnd - 1 - Mathf.Min(_past.Length - 2, (int)(seconds / .02f))) % _past.Length];

    private void NewRoom()
    {
        _slaps = _jobs = 0;
        _doorDone = false;
        _coinAt = -9f;
        _nextAct = 1.2f;
    }

    private void EndAct()
    {
        _act.Clear();
        if (_loot != null) Fx.Release(ref _loot);
        if (_prop) Destroy(_prop);
        if (_acting) Free();
        _acting = _onJob = _struck = false;
        _faceGoal = 0f;
        _nextAct = M.Every[Level] * Random.Range(.7f, 1.2f) * (_admin > 0 ? M.AdminHurry : 1f);
    }

    private void Meddle(bool fighting)
    {
        Remember();
        if (_acting) { Step(); return; }
        if (_handTask || Herself || GameFeel.BossAlone || _busy) return;
        _nextAct -= Time.deltaTime;
        if (_nextAct > 0f) return;
        bool cleared = _room.Status == RoomStatus.cleared;
        // With many shots around or little health it only watches.
        bool quiet = Bullets.I.Count > M.QuietShots || CursorManager.Instance.CursorHealth <= M.QuietHealth || _room.Role == RoomRole.Guardian;
        if (_slaps >= 3) { Begin(Act.Sulk); return; }
        if (cleared && !_doorDone && _room.Role != RoomRole.Start && Random.value < M.DoorChance) { _doorDone = true; Begin(Act.Door); return; }
        if (!quiet && Time.time - _coinAt < 2.5f && _jobs < M.PerRoom[Level] && Random.value < M.StealChance) { _jobs++; Begin(Act.Steal); return; }
        if (fighting && !quiet && !_longRunning && _jobs < M.PerRoom[Level] && Random.value < M.JobChance)
        {
            var kind = Random.value < .5f ? Act.Abduct : Act.Bandage;
            if (kind == Act.Bandage && !Weak()) kind = Act.Abduct;
            if (kind == Act.Bandage || Prey()) { _jobs++; Begin(kind); return; }
        }
        if (Reduced) { _nextAct = 2f; return; }
        Act pick;
        do pick = (Act)Random.Range(0, 5);
        while (pick == _lastAct || pick == Act.Doubt && !fighting || quiet && pick != Act.Bored && pick != Act.Peek);
        Begin(pick);
    }

    private void Begin(Act kind)
    {
        _lastAct = kind;
        _acting = true;
        _struck = false;
        _act.Push(Run(kind));
    }

    // For filming only: does this now, or starts an event.
    internal static void Show(string what)
    {
        var me = _instance;
        if (what == "Install") { me.StartCoroutine(me.Install(true)); return; }
        if (what == "Full") { _setup = 97f; me.StartCoroutine(me.Install(true)); return; }
        if (System.Enum.TryParse(what, out Event kind)) { me._last = kind; me._busy = true; me.StartCoroutine(kind == Event.Crop ? me.Long(kind) : me.Beat(kind)); return; }
        me.EndAct();
        me.Begin((Act)System.Enum.Parse(typeof(Act), what));
    }

    private void Step()
    {
        while (_act.Count > 0)
        {
            var top = _act.Peek();
            if (!top.MoveNext()) { if (_act.Count > 0) _act.Pop(); continue; }
            if (top.Current is not IEnumerator inner) return;
            _act.Push(inner);
        }
        EndAct();
    }

    private IEnumerator Run(Act kind)
    {
        // A short stop before everything it does. That is what makes it look like somebody.
        yield return Hold(Random.Range(.08f, .3f));
        yield return kind switch
        {
            Act.Sniff => Sniff(), Act.Mimic => Mimic(), Act.Doubt => Doubt(), Act.Bored => Bored(), Act.Peek => Peek(),
            Act.Steal => Steal(), Act.Abduct => Abduct(), Act.Bandage => Bandage(), Act.Door => Lock(), _ => Sulk()
        };
    }

    // Goes there. Ends early when it was cut.
    private IEnumerator Go(Vector2 goal, Look look, string key = null, string file = null, float most = .5f)
    {
        Point(goal, look, key, file);
        yield return null;
        for (float t = 0f; t < most && !_struck && (_dashAge < _dashTime || (_dashTo - goal).sqrMagnitude > .01f); t += Time.deltaTime) yield return null;
    }

    // The arrow of the drawing points up and to the left.
    private void Face(Vector2 at) => _faceGoal = Mathf.DeltaAngle(120f, Mathf.Atan2(at.y - _handAt.y, at.x - _handAt.x) * Mathf.Rad2Deg);

    private Vector2 Bound(Vector2 world)
    {
        Vector2 middle = _room.transform.position, at = world - middle;
        return middle + new Vector2(Mathf.Clamp(at.x, -7f, 7f), Mathf.Clamp(at.y, -3.4f, 3.4f));
    }

    // ------------------------------------------------ what it does for itself

    // Comes close, walks half around the player, pokes twice.
    private static readonly float[] SniffSteps = { .34f, .16f, .16f, .42f }, SulkTaps = { .22f, .09f, .06f };

    private IEnumerator Sniff()
    {
        float angle = Random.value * Mathf.PI * 2f, side = Random.value < .5f ? -1f : 1f;
        yield return Go(Bound(Pointer + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 1.8f), Look.Arrow);
        for (int i = 0; i < 4 && !_struck; i++)
        {
            angle += side * .8f;
            _handGoal = Bound(Pointer + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 1.6f);
            Face(Pointer);
            yield return Hold(SniffSteps[i]);
        }
        for (int i = 0; i < 2 && !_struck; i++)
        {
            Vector2 toward = (Pointer - _handAt).normalized;
            Click();
            _pushX.Speed += toward.x * 7f;
            _pushY.Speed += toward.y * 7f;
            yield return Hold(.2f);
        }
    }

    // The player's own way, half a second late, and one swing too many at the end.
    private IEnumerator Mimic()
    {
        yield return Go(Bound(Before(M.MimicLate)), Look.Arrow, null, null, .35f);
        _drag = true;
        for (float t = 0f; t < M.MimicTime && !_struck; t += Time.deltaTime)
        {
            _handGoal = Bound(Vector2.Lerp(_handAt, Before(M.MimicLate), 1f - Mathf.Exp(-22f * Time.deltaTime)));
            yield return null;
        }
        _drag = false;
        _dashTo = _dashFrom = _handAt;
        for (int i = 0; i < 2 && !_struck; i++)
        {
            _handGoal = Bound(_handAt + new Vector2(i == 0 ? 2.4f : -2.4f, i == 0 ? .8f : -.6f));
            yield return Hold(.26f);
        }
        Click();
    }

    // Sets out for one, stops on the way, and takes the other. Sometimes neither.
    private IEnumerator Doubt()
    {
        var one = BaseEnemyManager.Nearest(_room, _handAt, 30f, null);
        if (!one) yield break;
        var other = BaseEnemyManager.Nearest(_room, Pointer, 30f, one);
        Vector2 goal = one.transform.position;
        yield return Go(Bound(Vector2.Lerp(_handAt, goal, .6f)), Look.Arrow);
        yield return Hold(.35f);
        Hold(Look.Wait, null, null);
        yield return Hold(.3f);
        Hold(Look.Arrow, null, null);
        if (_struck) yield break;
        yield return Go(Bound(other ? (Vector2)other.transform.position + Vector2.up * .7f : goal + Vector2.up * .7f), Look.Arrow);
        if (Random.value > .34f) Click();
        yield return Hold(.3f);
    }

    // Small boxes on empty ground, the way people do it while something loads.
    private IEnumerator Bored()
    {
        Vector2 at = Bound((Vector2)_room.transform.position + new Vector2(Random.Range(-5.5f, 5.5f), Random.Range(-2.6f, 2.6f)));
        yield return Go(at, Look.Arrow);
        _prop = new GameObject("Bored box");
        var edges = new SpriteRenderer[4];
        for (int i = 0; i < 4; i++) edges[i] = Quad(_prop.transform, Snow, "Foreground", 3, Vector2.zero, Vector2.zero);
        for (int n = 0; n < 3 && !_struck; n++)
        {
            Click();
            _drag = true;
            Vector2 from = _handAt, size = new(Random.Range(.9f, 2f) * (n % 2 == 0 ? 1f : -1f), -Random.Range(.6f, 1.2f));
            for (float t = 0f; t < 1f && !_struck; t += Time.deltaTime / .3f)
            {
                Vector2 now = size * Mathf.SmoothStep(0f, 1.1f, t);
                _handGoal = Bound(from + now);
                Frame(edges, from + now * .5f, new Vector2(Mathf.Abs(now.x), Mathf.Abs(now.y)), .05f, Snow);
                yield return null;
            }
            yield return Hold(.12f);
            foreach (var edge in edges) edge.size = Vector2.zero;
        }
    }

    // Only its tip looks in from the side, and follows.
    private IEnumerator Peek()
    {
        Vector2 middle = _room.transform.position;
        float side = Pointer.x > middle.x ? -1f : 1f;
        yield return Go(middle + new Vector2(side * 9.6f, Pointer.y - middle.y), Look.Arrow);
        for (int i = 0; i < 4 && !_struck; i++)
        {
            _handGoal = middle + new Vector2(side * (i % 2 == 0 ? 7.9f : 8.4f), Mathf.Clamp(Pointer.y - middle.y, -3f, 3f));
            Face(Pointer);
            yield return Hold(.42f);
        }
    }

    // Three hits are enough. It turns its back, and comes back angry.
    private IEnumerator Sulk()
    {
        _slaps = 0;
        Vector2 middle = _room.transform.position;
        yield return Go(middle + new Vector2(_handSide * 7.3f, 3.2f), Look.Arrow);
        _faceGoal = 180f;
        yield return Hold(M.SulkTime);
        _faceGoal = 0f;
        for (int i = 0; i < 3; i++)
        {
            yield return Go(Bound(Pointer + new Vector2(i - 1f, 1.5f)), Look.Arrow, null, null, .3f);
            Click();
            _press.Speed += 14f * Juice.Motion;
            yield return Hold(SulkTaps[i]);
        }
    }

    // ------------------------------------------------ what it does to the player

    private BaseEnemyManager Prey()
    {
        var enemy = BaseEnemyManager.Nearest(_room, Pointer, 5f, null);
        return enemy && enemy.Calm && enemy is not BossEnemy ? enemy : null;
    }

    private bool Weak() => Hurt() != null;

    private BaseEnemyManager Hurt()
    {
        BaseEnemyManager weak = null;
        BaseEnemyManager.Around(_room, _room.transform.position, 20f, null, e => { if (e is not BossEnemy && !e.Minimized && e.Left < .75f && (!weak || e.Left < weak.Left)) weak = e; });
        return weak;
    }

    // A coin that has not been counted yet. Hit the hand and it is yours.
    private IEnumerator Steal()
    {
        _onJob = true;
        Vector2 lies = Bound(_coin + new Vector2(.5f, -.3f));
        _loot = Fx.Hold(VirusArt.Get("coin_kb"), lies, 9);
        if (_loot == null) yield break;
        _loot.View.transform.localScale = Vector3.one * .9f;
        yield return Go(lies, Look.Arrow);
        Click();
        Hold(Look.Move, "tip.coin", null);
        Vector2 middle = _room.transform.position, way = new(middle.x + (_handAt.x < middle.x ? -8.6f : 8.6f), _handAt.y + 1f), from = _handAt;
        _drag = true;
        for (float t = 0f; t < 1f && !_struck; t += Time.deltaTime / M.StealTime)
        {
            // In short pulls, looking back between them.
            float k = (Mathf.Floor(t * 5f) + Mathf.SmoothStep(0f, 1f, Mathf.Repeat(t * 5f, 1f) / .7f)) / 5f;
            _handGoal = Vector2.Lerp(from, way, k);
            _loot.View.transform.position = _handAt + new Vector2(.1f, -.2f);
            yield return null;
        }
        _drag = false;
        if (!_struck) { Fx.Release(ref _loot); RunHud.Say("coin"); yield break; }
        Vector2 at = _loot.View.transform.position;
        Fx.Release(ref _loot);
        RoomLayout.Pay(M.StealCoins, at, 2);
    }

    // Pulls the one you were about to cut out of the way, never towards you.
    private IEnumerator Abduct()
    {
        _onJob = true;
        var prey = Prey();
        if (!prey) yield break;
        yield return Go(Bound(prey.transform.position), Look.Move, "tip.abduct");
        for (float t = 0f; t < .3f && prey && !_struck; t += Time.deltaTime) { _handGoal = prey.transform.position; yield return null; }
        if (!prey) yield break;
        if (_struck || !prey.Calm) { if (_struck) prey.Daze(1f); yield break; }
        Click();
        Vector2 away = ((Vector2)prey.transform.position - Pointer).normalized;
        prey.Taken((Vector2)prey.transform.position + away * M.AbductFar, .55f);
        _drag = true;
        for (float t = 0f; t < .6f && prey && !_struck; t += Time.deltaTime) { _handGoal = prey.transform.position; yield return null; }
        if (_struck && prey) prey.Daze(1f);
        _drag = false;
        yield return Hold(.2f);
    }

    // Puts a plaster on the weakest one.
    private IEnumerator Bandage()
    {
        _onJob = true;
        var weak = Hurt();
        if (!weak) yield break;
        yield return Go(Bound(weak.transform.position), Look.Wait, "tip.heal");
        _prop = new GameObject("Bandage");
        var view = Grain.On(_prop.AddComponent<SpriteRenderer>());
        view.sprite = VirusArt.Get("fx_bandage_r");
        view.sortingLayerName = "Foreground";
        view.sortingOrder = 6;
        float size = .58f / view.sprite.bounds.size.x;
        for (float t = 0f; t < M.HealTime; t += Time.deltaTime)
        {
            if (!weak || _struck) { Fx.Shards(_prop.transform.position, Fx.Paper, 5, Vector2.zero, 4f); yield break; }
            float k = Mathf.Clamp01(t / .16f);
            _prop.transform.position = weak.transform.position + new Vector3(.26f, weak.HitRadius * .95f);
            _prop.transform.localScale = Vector3.one * (size * (k + Mathf.Sin(k * Mathf.PI) * .35f));
            _prop.transform.rotation = Quaternion.Euler(0f, 0f, -20f);
            _handGoal = weak.transform.position + new Vector3(.95f, weak.HitRadius * .6f);
            yield return null;
        }
        Click();
        weak.Mend(M.HealShare);
    }

    // Shuts one door in front of you. The door opens again by itself, whatever happens to the hand.
    private IEnumerator Lock()
    {
        _onJob = true;
        Door pick = null;
        foreach (var door in _room.DoorList)
            if (door.gameObject.activeSelf && door.IsOpen && door.ConnectedRoom && (!pick || Vector2.Distance(door.transform.position, Pointer) < Vector2.Distance(pick.transform.position, Pointer))) pick = door;
        if (!pick || Vector2.Distance(pick.transform.position, Pointer) < 2f) yield break;
        yield return Go(Vector2.Lerp(pick.Badge, _room.transform.position, .12f), Look.No, "tip.lock");
        if (_struck || !pick.IsOpen) yield break;
        Click();
        pick.SetDoorStatus(false);
        pick.OpenIn(M.DoorTime);
        for (float t = 0f; t < M.DoorTime; t += Time.deltaTime)
        {
            if (_struck) { pick.OpenIn(0.01f); break; }
            yield return null;
        }
    }
}

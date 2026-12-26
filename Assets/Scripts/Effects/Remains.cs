using UnityEngine;

// The marks of the deleted ones stay on the floor until the room is won. Then the room does what one does with
// leftovers: select all, delete. Only pictures, the doors never wait for it. Owned and moved by Fx.
internal sealed class Remains
{
    private sealed class Place
    {
        public Fx.Bit Frame, Thing;
        public Vector2 At;
        // Age counts from the start of the flight once it leaves.
        public float Age, Turn, Gone;
        public bool Selected, Leaves;
        public Spring Pop;
    }

    private const int Most = 12;
    private readonly Place[] _places = new Place[Most];
    private int _used, _heard;
    private float _end = -1f;
    private Vector2 _from, _middle;
    private Door _door;
    private Fx.Bit _hand;
    private bool _left, _top;
    private static readonly Color Blue = new Color32(84, 150, 255, 255);
    private static FightNumbers.Tuning T => VirusTuning.I.Fight;

    // From the last cut until the next room.
    internal bool Leaving { get; private set; }

    // thing: what its object left, or null.
    internal void Add(Vector2 at, string thing)
    {
        if (_used >= Mathf.Min(Most, T.RemainMost)) Oldest();
        if (_used == Most) Drop(0);
        var place = _places[_used] ??= new Place();
        _used++;
        place.At = at;
        place.Turn = Random.Range(-8f, 8f);
        place.Age = place.Gone = 0f;
        place.Selected = place.Leaves = false;
        place.Pop = new Spring { Value = Juice.Motion > 0f ? -.35f : 0f };
        place.Frame = Fx.Hold(VirusArt.Get("fx_cut"), at, 4, "Background");
        place.Thing = thing == null ? null : Fx.Hold(VirusArt.Get(thing), at, 5, "Background");
        // Too late for the frame. It goes after the others.
        if (Leaving && (_end < 0f || _end >= T.SelectFull + T.SelectHold)) Go(place, 0f);
        Show(place, 0f);
    }

    private void Oldest()
    {
        for (int i = 0; i < _used; i++)
        {
            if (_places[i].Gone > 0f || _places[i].Leaves) continue;
            _places[i].Gone = .001f;
            return;
        }
    }

    private static void Go(Place place, float wait)
    {
        place.Selected = place.Leaves = true;
        // Up from the floor, over the furniture.
        Lift(place.Frame, 9);
        Lift(place.Thing, 10);
        place.Age = -wait;
    }

    private static void Lift(Fx.Bit bit, int order)
    {
        if (bit == null) return;
        bit.View.sortingLayerName = "Foreground";
        bit.View.sortingOrder = order;
    }

    private void Drop(int i)
    {
        var place = _places[i];
        Fx.Release(ref place.Frame);
        Fx.Release(ref place.Thing);
        _used--;
        for (int k = i; k < _used; k++) _places[k] = _places[k + 1];
        _places[_used] = place;
    }

    internal void Clear()
    {
        while (_used > 0) Drop(_used - 1);
        Unframe();
        _end = -1f;
        _door = null;
        Leaving = false;
    }

    // The last one of the room was cut here.
    internal void SelectAll(Room room, Vector2 from)
    {
        Leaving = true;
        _end = 0f;
        _heard = 0;
        _from = from;
        _middle = room.transform.position;
        _door = null;
        float closest = float.MaxValue;
        foreach (var door in room.DoorList)
        {
            if (!door.gameObject.activeSelf || !door.HasNextRoom || !door.ConnectedRoom) continue;
            // The way on comes before the way back.
            float far = Vector2.Distance(from, door.transform.position) + (door.ConnectedRoom.Status == RoomStatus.cleared ? 100f : 0f);
            if (far >= closest) continue;
            closest = far;
            _door = door;
        }
    }

    internal void Step(float dt)
    {
        if (dt <= 0f) return;
        if (_end >= 0f) Select(dt);
        for (int i = _used - 1; i >= 0; i--)
        {
            var place = _places[i];
            place.Age += dt;
            if (place.Gone > 0f) place.Gone += dt;
            bool there = place.Leaves && place.Age >= (_door && Juice.Motion > 0f ? T.FlyTime : .24f);
            if (there && _door) _door.Bump();
            if (there || place.Gone > .24f) Drop(i);
            else Show(place, dt);
        }
    }

    private void Select(float dt)
    {
        float before = _end, leave = T.SelectFull + T.SelectHold;
        _end += dt;
        if (_end < T.SelectFrom) return;
        if (_end < leave)
        {
            // Everything that lies here, and the last one before it has landed.
            Vector2 space = Vector2.one * T.SelectSpace, low = Fx.Deaths.LastSpot, high = low;
            for (int i = 0; i < _used; i++)
            {
                low = Vector2.Min(low, _places[i].At);
                high = Vector2.Max(high, _places[i].At);
            }
            Vector2 centre = (low + high) * .5f, half = Vector2.Max((high - low) * .5f + space, T.SelectLeast * .5f), room = new(8.4f, 4.4f);
            low = Vector2.Max(centre - half, _middle - room);
            high = Vector2.Min(centre + half, _middle + room);
            // The mouse goes down beside the last one and is pulled to the opposite corner.
            if (before < T.SelectFrom) _left = _from.x < centre.x || Mathf.Approximately(_from.x, centre.x);
            if (before < T.SelectFrom) _top = _from.y > centre.y;
            Vector2 start = new(_left ? low.x : high.x, _top ? high.y : low.y), goal = new(_left ? high.x : low.x, _top ? low.y : high.y);
            float open = Juice.Motion > 0f ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(T.SelectFrom, T.SelectFull, _end)) : 1f;
            Vector2 hand = Vector2.Lerp(start, goal, open);
            Frame(Vector2.Min(start, hand), Vector2.Max(start, hand), hand);
            Touch(Vector2.Min(start, hand), Vector2.Max(start, hand));
            return;
        }
        if (before < leave)
        {
            Unframe();
            for (int i = 0; i < _used; i++)
                if (_places[i].Gone <= 0f) Go(_places[i], T.SelectSpread * i / Mathf.Max(1, _used));
        }
        if (_end > leave + T.SelectSpread + T.FlyTime) _end = -1f;
    }

    private void Touch(Vector2 low, Vector2 high)
    {
        for (int i = 0; i < _used; i++)
        {
            var place = _places[i];
            if (place.Selected || place.At.x < low.x || place.At.x > high.x || place.At.y < low.y || place.At.y > high.y) continue;
            place.Selected = true;
            place.Pop.Speed += 7f * Juice.Motion;
            if (_heard < 5) Sfx.Play(Sound.Tick, .3f, 1.1f * Mathf.Pow(1.1225f, _heard++));
        }
    }

    // The frame of fx_select, line by line, so its edge keeps its width at every size: 6 pixels of ink, 3 of white, 256 to a unit.
    private const float Outer = 6f / 256f, Inner = 3f / 256f, HandSize = .6f;
    private static readonly Color Ink = new Color32(18, 46, 122, 255), Fill = new Color32(143, 188, 242, 96);
    private readonly Fx.Bit[] _lines = new Fx.Bit[9];

    private void Frame(Vector2 low, Vector2 high, Vector2 hand)
    {
        Vector2 size = Vector2.Max(high - low, Vector2.one * .1f), centre = (low + high) * .5f;
        Plate(0, centre, size, Fill);
        for (int i = 0; i < 2; i++)
        {
            float wide = i == 0 ? Outer : Inner, off = i == 0 ? Outer * .5f : Outer + Inner * .5f;
            Color tone = i == 0 ? Ink : Color.white;
            Vector2 far = size * .5f - Vector2.one * off;
            Plate(1 + i * 4, centre + Vector2.up * far.y, new Vector2(size.x - i * Outer * 2f, wide), tone);
            Plate(2 + i * 4, centre + Vector2.down * far.y, new Vector2(size.x - i * Outer * 2f, wide), tone);
            Plate(3 + i * 4, centre + Vector2.left * far.x, new Vector2(wide, size.y - i * Outer * 2f), tone);
            Plate(4 + i * 4, centre + Vector2.right * far.x, new Vector2(wide, size.y - i * Outer * 2f), tone);
        }
        _hand ??= Fx.Hold(VirusArt.Get("cursor_plain"), hand, 11);
        if (_hand == null) return;
        // The tip of the arrow, not its middle, pulls the corner.
        _hand.View.transform.position = hand + new Vector2(.18f, -.3f) * HandSize;
        _hand.View.transform.localScale = Vector3.one * HandSize;
    }

    private void Plate(int i, Vector2 at, Vector2 size, Color tone)
    {
        var line = _lines[i] ??= Fx.Hold(VirusArt.Get("solid"), at, i == 0 ? 9 : 10);
        if (line == null) return;
        var bounds = line.View.sprite.bounds.size;
        line.View.color = tone;
        line.View.transform.position = at;
        line.View.transform.localScale = new Vector3(Mathf.Max(.001f, size.x) / bounds.x, Mathf.Max(.001f, size.y) / bounds.y, 1f);
    }

    private void Unframe()
    {
        for (int i = 0; i < _lines.Length; i++) Fx.Release(ref _lines[i]);
        Fx.Release(ref _hand);
    }

    private void Show(Place place, float dt)
    {
        float size = 1f + place.Pop.Step(0f, 6f, .4f, dt), turn = place.Turn;
        Vector2 at = place.At;
        float gone = place.Gone;
        if (place.Leaves && place.Age > 0f)
        {
            if (_door && Juice.Motion > 0f)
            {
                float k = Mathf.Clamp01(place.Age / T.FlyTime);
                // A short pull back first, then in a bow. It keeps its shape and most of its size.
                at = Vector2.LerpUnclamped(place.At, _door.Badge, k * k * (1.6f * k - .6f)) + Vector2.up * (.6f * Mathf.Sin(k * Mathf.PI));
                size *= 1f + .2f * Mathf.Sin(k * Mathf.PI) - .4f * k * k * k;
                turn += 40f * k * k;
            }
            // Without a door, or without movement, it goes where it lies.
            else gone = place.Age;
        }
        if (gone > 0f) size *= gone < .08f ? .66f : gone < .16f ? .33f : .15f;
        Put(place.Frame, at, turn, size * .85f, place.Selected);
        Put(place.Thing, at, turn, size, place.Selected);
    }

    private static void Put(Fx.Bit bit, Vector2 at, float turn, float size, bool selected)
    {
        if (bit == null) return;
        bit.View.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, 0f, turn));
        bit.View.transform.localScale = new Vector3(size, size, 1f);
        bit.View.color = selected ? Blue : Color.white;
    }
}

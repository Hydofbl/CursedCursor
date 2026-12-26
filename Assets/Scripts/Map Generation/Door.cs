using UnityEngine;

public class Door : MonoBehaviour
{
    public enum DoorType
    {
        left,right, top, bottom
    }

    public DoorType type;
    public Room ConnectedRoom;
    public bool IsOpen;

    public bool HasNextRoom;

    // A door that opens under the pointer waits until the pointer has left it once.
    internal bool Armed { get; private set; }
    private float _openedAt;

    private BoxCollider2D _collider;
    private SpriteRenderer _spriteRenderer;
    private Vector2 _closedSize;
    private Vector2 _closedOffset;
    private SpriteRenderer _marker;

    private void Awake()
    {
        _collider = GetComponent<BoxCollider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _closedSize = _collider.size;
        _closedOffset = _collider.offset;

        HasNextRoom = true;
        SetDoorStatus(false);
        _ready = true;
    }

    // The hedge itself keeps its size, because the collider shares its transform. A copy plays the movement.
    private bool _ready;
    private SpriteRenderer _leaf;
    private float _leafAge = 9f;
    private bool _leafOpens;
    private const float Rustle = .119f, Shrink = .18f;

    private void Move(bool opens)
    {
        if (!_leaf)
        {
            _leaf = new GameObject("Leaf").AddComponent<SpriteRenderer>();
            _leaf.transform.SetParent(transform, false);
            _leaf.sprite = _spriteRenderer.sprite;
            _leaf.sharedMaterial = _spriteRenderer.sharedMaterial;
            _leaf.sortingLayerID = _spriteRenderer.sortingLayerID;
            _leaf.sortingOrder = _spriteRenderer.sortingOrder;
            _leaf.flipX = _spriteRenderer.flipX;
            _leaf.flipY = _spriteRenderer.flipY;
            var block = new MaterialPropertyBlock();
            _spriteRenderer.GetPropertyBlock(block);
            _leaf.SetPropertyBlock(block);
        }
        _leafOpens = opens;
        _leafAge = 0f;
        _leaf.enabled = true;
        _spriteRenderer.enabled = false;
        Fx.Leaves(_spriteRenderer.bounds.center, opens ? 7 : 3, 3.5f, .4f);
        ShowLeaf();
    }

    private void ShowLeaf()
    {
        _leafAge += Time.deltaTime;
        float t = _leafAge, left, sway = 0f;
        if (_leafOpens)
        {
            sway = t < Rustle ? Mathf.Sin(t / Rustle * Mathf.PI * 4f) * .06f : 0f;
            float k = Mathf.Clamp01((t - Rustle) / Shrink);
            left = k < .3f ? 1f + .08f * Mathf.Sin(k / .3f * Mathf.PI * .5f) : 1.08f * (1f - Mathf.Pow((k - .3f) / .7f, 2f));
        }
        else
        {
            float k = Mathf.Clamp01(t / .16f);
            left = k < .65f ? 1.1f * (1f - Mathf.Pow(1f - k / .65f, 2f)) : Mathf.Lerp(1.1f, 1f, (k - .65f) / .35f);
        }
        bool wide = type == DoorType.top || type == DoorType.bottom;
        // Shrinks into the wall behind it.
        Vector2 half = _spriteRenderer.sprite.bounds.extents, middle = _spriteRenderer.sprite.bounds.center;
        float outward = type == DoorType.left || type == DoorType.bottom ? -1f : 1f;
        Vector2 local = transform.InverseTransformVector(wide ? Vector2.up * outward : Vector2.right * outward);
        bool alongY = Mathf.Abs(local.y) > Mathf.Abs(local.x);
        float side = Mathf.Sign(alongY ? local.y : local.x);
        Vector3 size = alongY ? new Vector3(1f, left, 1f) : new Vector3(left, 1f, 1f);
        Vector2 edge = alongY ? new Vector2(0f, middle.y + half.y * side) : new Vector2(middle.x + half.x * side, 0f);
        _leaf.transform.localScale = size;
        _leaf.transform.localPosition = edge * (1f - left) + (alongY ? Vector2.right : Vector2.up) * sway;
        if (t < (_leafOpens ? Rustle + Shrink : .16f)) return;
        _leaf.enabled = false;
        _spriteRenderer.enabled = !IsOpen;
    }

    // Where its sign hangs, for things that fly into it.
    internal Vector2 Badge => _marker ? _marker.transform.position : transform.position;

    // Something was thrown in.
    internal void Bump()
    {
        // Its sign was still on the way. It comes with the first one.
        if (_signAt > 0f && Time.time >= _signFrom) _signAt = Time.time;
        if (_item != null) _item.Punch(5f);
        Fx.Leaves(_spriteRenderer.bounds.center, 2, 3f, .4f);
        Sfx.Play(Sound.Pop, .15f, 1.5f, 0f, true);
    }

    // The pointer goes through: the hedge loses leaves and the sign gives way.
    internal void Pass()
    {
        Fx.Leaves(_spriteRenderer.bounds.center, 8, 6f, .5f);
        if (!_marker) return;
        _marker.gameObject.SetActive(true);
        _item.Punch(-9f);
        _passed = Time.time + .3f;
    }

    private float _passed;
    private bool _near;
    private float _opensAt;
    internal void OpenIn(float seconds) => _opensAt = Time.time + seconds;

    public void SetDoorStatus(bool status)
    {
        _opensAt = 0f;
        bool showMarker = status && HasNextRoom && ConnectedRoom;
        bool locked = showMarker && ConnectedRoom.Role == RoomRole.Guardian && !DungeonController.Instance.HasKey;
        bool was = IsOpen;
        IsOpen = showMarker && !locked;
        _spriteRenderer.enabled = !IsOpen;
        if (_leaf) { _leaf.enabled = false; _leafAge = 9f; }
        if (_ready && was != IsOpen && Juice.Motion > 0f && HasNextRoom && gameObject.activeInHierarchy) Move(IsOpen);
        _collider.isTrigger = IsOpen;

        // The visible badge is also a valid mouse target, including on the lower HUD edge.
        Vector2 inward = type == DoorType.left ? Vector2.right : type == DoorType.right ? Vector2.left :
            type == DoorType.top ? Vector2.down : Vector2.up;
        Vector2 extension = IsOpen ? inward * 1.2f : Vector2.zero;
        _collider.offset = _closedOffset + extension * 0.5f;
        _collider.size = _closedSize + new Vector2(Mathf.Abs(extension.x), Mathf.Abs(extension.y));
        Armed = false;
        _openedAt = Time.time;
        if (_marker) _marker.gameObject.SetActive(showMarker);
        if (showMarker) DrawMarker(inward, locked);
        else if (_marker) ShadowEffects.MarkDoor(_marker, false);
        // One sign after the other: the door beside the pointer first.
        _signAt = 0f;
        if (showMarker && Time.time < _signFrom)
        {
            _signAt = _signFrom;
            _marker.gameObject.SetActive(false);
            return;
        }
        if (!showMarker || Juice.Motion <= 0f || !CursorManager.Instance || Vector2.Distance(CursorManager.Instance.transform.position, transform.position) < 5f) return;
        _signAt = Time.time + .119f;
        _marker.gameObject.SetActive(false);
    }

    private float _signAt, _signFrom;

    // Something else is still read at this place. The door opens as always, only its sign waits.
    internal void KeepSign(float seconds)
    {
        _signFrom = Time.time + seconds;
        if (!_marker || !_marker.gameObject.activeSelf && _signAt <= 0f) return;
        _signAt = _signFrom;
        _marker.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (_leaf && _leaf.enabled) ShowLeaf();
        if (_opensAt > 0f && Time.time >= _opensAt)
        {
            SetDoorStatus(true);
            if (IsOpen) Sfx.Play(Sound.Door, .7f);
        }
        if (_signAt > 0f && Time.time >= _signAt)
        {
            _signAt = 0f;
            _marker.gameObject.SetActive(true);
            _item.Punch(6f);
        }
        if (_passed > 0f && Time.time > _passed)
        {
            _passed = 0f;
            if (!IsOpen) _marker.gameObject.SetActive(false);
        }
        if (!IsOpen || !CursorManager.Instance) return;
        bool near = _marker && _marker.gameObject.activeSelf && Vector2.Distance(CursorManager.Instance.transform.position, _marker.transform.position) < 1.2f;
        if (near && !_near) _item.Punch(4f);
        _near = near;
        if (Armed || DungeonController.Instance.InTransition || Time.time - _openedAt < .1f) return;
        // Physics must have let go of the pointer as well, or coming back is no new entry and the door stays dead.
        var cursor = CursorManager.Instance;
        Armed = !_collider.OverlapPoint(cursor.transform.position) && !_collider.IsTouching(cursor.Body);
    }

    private static readonly Color32 Night = new(15, 20, 54, 255), BeenRim = new(172, 219, 255, 255);
    private SpriteRenderer _rim, _glyph, _plate;
    private TMPro.TextMeshPro _label;
    private Juice.Item _item;

    // A hand-drawn badge and one word: what waits behind this door.
    private void DrawMarker(Vector2 inward, bool locked)
    {
        if (!_marker)
        {
            _marker = Piece("Route badge", transform, "badge_plate", 7,
                // The bar of the HUD covers the lower edge of the room.
                inward * (type == DoorType.bottom ? .82f : .65f));
            _rim = Piece("Rim", _marker.transform, "badge_rim", 8, Vector2.zero);
            _glyph = Piece("Icon", _marker.transform, "", 9, Vector2.zero);
            _glyph.transform.localScale = Vector3.one * .7f;
            // Beside the badge on top and bottom doors, under it on side doors.
            bool side = type == DoorType.left || type == DoorType.right;
            _plate = Piece("Word plate", _marker.transform, "", 7, side ? new Vector2(0f, -.74f) : new Vector2(1.32f, 0f));
            _plate.sprite = UiKit.Sliced("badge_plate", Vector4.one * 70f, .18f);
            _plate.drawMode = SpriteDrawMode.Sliced;
            _plate.size = new Vector2(1.55f, .4f);
            _label = VirusDirector.Text(_plate.transform, "", Color.white, "", 9, Vector2.zero, new Vector2(1.45f, .38f), 2.6f, TMPro.TextAlignmentOptions.Center);
            _label.sortingLayerID = _spriteRenderer.sortingLayerID;
            _label.enableAutoSizing = true;
            _label.fontSizeMin = 1.8f;
            _label.fontSizeMax = 2.6f;
            _item = Juice.Add(_marker.transform, 2f, .03f);
        }

        bool been = ConnectedRoom.Status == RoomStatus.cleared;
        string icon = been ? "badge_back" : RoomMap.RoleIcon(ConnectedRoom, !locked) ?? "badge_fight";
        // With the key in hand one of the "back" doors is the way on. It says so.
        bool way = been && DungeonController.Instance.HasKey && ToGuardian();
        _rim.color = way ? RoomMap.RoleColor(RoomRole.Guardian) : been ? BeenRim : RoomMap.RoleColor(ConnectedRoom.Role);
        _glyph.sprite = VirusArt.Get(icon);
        _glyph.transform.localRotation = Quaternion.Euler(0f, 0f, been ? Vector2.SignedAngle(Vector2.up, -inward) : 0f);
        _label.text = Localization.Get(way ? "door.guardian" : been ? "door.back" : ConnectedRoom.Role switch
        {
            RoomRole.Key => "door.key", RoomRole.File => "door.file", RoomRole.Card => "door.card", RoomRole.Risk => "door.coins",
            RoomRole.Guardian => locked ? "door.locked" : "door.guardian", _ => "door.fight"
        });
        _item.Punch(4f);
        bool shadowRoute = ConnectedRoom.Role == RoomRole.File || ConnectedRoom.Role == RoomRole.Guardian;
        ShadowEffects.MarkDoor(_marker, shadowRoute && DungeonController.Instance.ShadowActive);
    }

    private bool ToGuardian()
    {
        var own = GetComponentInParent<Room>();
        var seen = new System.Collections.Generic.HashSet<Room> { own };
        var open = new System.Collections.Generic.Queue<Room>();
        open.Enqueue(ConnectedRoom);
        while (open.Count > 0)
        {
            var room = open.Dequeue();
            if (!room || !seen.Add(room)) continue;
            if (room.Role == RoomRole.Guardian) return true;
            foreach (var door in room.DoorList) if (door.HasNextRoom) open.Enqueue(door.ConnectedRoom);
        }
        return false;
    }

    private SpriteRenderer Piece(string name, Transform parent, string sprite, int order, Vector2 at)
    {
        var piece = new GameObject(name).AddComponent<SpriteRenderer>();
        piece.transform.SetParent(parent, false);
        piece.transform.localPosition = at;
        piece.sprite = sprite.Length > 0 ? VirusArt.Get(sprite) : null;
        // Above the flower border (4), below the cursor (10).
        piece.sortingLayerID = _spriteRenderer.sortingLayerID;
        piece.sortingOrder = order;
        return piece;
    }
}

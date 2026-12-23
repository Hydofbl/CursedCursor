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

    private BoxCollider2D _collider;
    private SpriteRenderer _spriteRenderer;
    private Vector2 _closedSize;
    private Vector2 _closedOffset;
    private SpriteRenderer _marker;
    private Sprite _icon;
    private Texture2D _pixels;

    private void Awake()
    {
        _collider = GetComponent<BoxCollider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _closedSize = _collider.size;
        _closedOffset = _collider.offset;

        HasNextRoom = true;
        SetDoorStatus(false);
    }

    public void SetDoorStatus(bool status)
    {
        bool showMarker = status && HasNextRoom && ConnectedRoom;
        bool locked = showMarker && ConnectedRoom.Role == RoomRole.Guardian && !DungeonController.Instance.HasKey;
        IsOpen = showMarker && !locked;
        _spriteRenderer.enabled = !IsOpen;
        _collider.isTrigger = IsOpen;

        // The visible badge is also a valid mouse target, including on the lower HUD edge.
        Vector2 inward = type == DoorType.left ? Vector2.right : type == DoorType.right ? Vector2.left :
            type == DoorType.top ? Vector2.down : Vector2.up;
        Vector2 extension = IsOpen ? inward * 1.2f : Vector2.zero;
        _collider.offset = _closedOffset + extension * 0.5f;
        _collider.size = _closedSize + new Vector2(Mathf.Abs(extension.x), Mathf.Abs(extension.y));
        if (_marker) _marker.enabled = showMarker;
        if (showMarker) DrawMarker(inward, locked);
        else if (_marker) ShadowEffects.MarkDoor(_marker, false);
    }

    // Small bitmap badges match the desktop icons and stay legible on the corrupted levels.
    private void DrawMarker(Vector2 inward, bool locked)
    {
        if (!_marker)
        {
            _marker = new GameObject("Route badge").AddComponent<SpriteRenderer>();
            _marker.transform.SetParent(transform, false);
            _marker.transform.localPosition = inward * 0.65f;
            _marker.sortingLayerID = _spriteRenderer.sortingLayerID;
            // Above the flower border (4), below the cursor (10).
            _marker.sortingOrder = 7;
            _pixels = new Texture2D(17, 17, TextureFormat.RGBA32, false);
            _pixels.filterMode = FilterMode.Point;
            _pixels.wrapMode = TextureWrapMode.Clamp;
            _icon = Sprite.Create(_pixels, new Rect(0, 0, 17, 17), Vector2.one * 0.5f, 16f, 0, SpriteMeshType.FullRect);
            _marker.sprite = _icon;
        }

        string[] glyph = Arrow;
        Color32 accent = new Color32(255, 255, 255, 255);
        if (ConnectedRoom.Status == RoomStatus.cleared)
        {
            accent = new Color32(172, 219, 255, 255);
        }
        else if (ConnectedRoom.Role == RoomRole.Key)
        {
            glyph = Key;
            accent = new Color32(255, 221, 64, 255);
        }
        else if (ConnectedRoom.Role == RoomRole.File)
        {
            glyph = File;
            accent = new Color32(77, 255, 212, 255);
        }
        else if (ConnectedRoom.Role == RoomRole.Guardian)
        {
            glyph = locked ? Lock : Skull;
            accent = new Color32(255, 135, 122, 255);
        }
        float angle = glyph == Arrow ? Vector2.SignedAngle(Vector2.up, -inward) : 0f;
        _marker.transform.localRotation = Quaternion.Euler(0, 0, angle);
        Color32 backing = new Color32(15, 20, 54, 255);
        for (int y = 0; y < 17; y++)
        for (int x = 0; x < 17; x++)
        {
            int edge = Mathf.Min(Mathf.Min(x, y), Mathf.Min(16 - x, 16 - y));
            bool ink = edge >= 3 && glyph[13 - y][x - 3] == '#';
            _pixels.SetPixel(x, y, edge == 1 || ink ? accent : backing);
        }
        _pixels.Apply(false);
        bool shadowRoute = ConnectedRoom.Role == RoomRole.File || ConnectedRoom.Role == RoomRole.Guardian;
        ShadowEffects.MarkDoor(_marker, shadowRoute && DungeonController.Instance.ShadowActive);
    }

    private static readonly string[] Arrow = {
        ".....#.....","....###....","...#####...","..#######..",".###.#.###.","###.###.###",
        ".#..###..#.","....###....","....###....","....###....","....###...." };
    private static readonly string[] Key = {
        "......####.",".....######",".....##..##",".....##..##",".....######","....######.",
        "...###.....","..###......",".#####.....","#####......","##........." };
    private static readonly string[] File = {
        ".######....",".##..###...",".##..####..",".##..#####.",".##.....##.",".##.###.##.",
        ".##.....##.",".##.###.##.",".##.....##.",".#########.",".#########." };
    private static readonly string[] Lock = {
        "...#####...","..#######..","..##...##..","..##...##..",".#########.",".#########.",
        ".###...###.",".####.####.",".####.####.",".#########.",".#########." };
    private static readonly string[] Skull = {
        "..#######..",".#########.","###########","###########","##...#...##","##...#...##",
        "#####.#####",".#########.","...#####...","...#.#.#...","...#.#.#..." };

    private void OnDestroy()
    {
        if (_icon) Destroy(_icon);
        if (_pixels) Destroy(_pixels);
    }
}

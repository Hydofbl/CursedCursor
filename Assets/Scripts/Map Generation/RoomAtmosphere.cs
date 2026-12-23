using UnityEngine;

// These prints live on the hedge, below the route badges. Only the junction print changes.
internal static class RoomAtmosphere
{
    private static Sprite _corner, _flower, _file, _tear;

    internal static void Dress(Room room)
    {
        int level = room.gameObject.scene.buildIndex;
        if (level == 1 && room.IsStartingRoom)
        {
            Mark(room, Corner, -6.8f, 4.12f);
            Mark(room, Corner, 6.8f, 4.12f).flipX = true;
            Mark(room, Corner, -6.8f, -3.97f).flipY = true;
            var bottomRight = Mark(room, Corner, 6.8f, -3.97f);
            bottomRight.flipX = bottomRight.flipY = true;
        }
        if (level < 2 || level > 4) return;

        // Every room prefab already carries the undamaged meadow for the minimap.
        // Borrow just its sprite. Leave the minimap renderer and its tint alone.
        var floor = room.transform.Find("Background")?.GetComponent<SpriteRenderer>();
        var meadow = room.transform.Find("MinimapBackground")?.GetComponent<SpriteRenderer>();
        if (floor && meadow && meadow.sprite)
        {
            floor.sprite = meadow.sprite;
            floor.color = level == 2 ? new Color32(225, 246, 255, 255) :
                level == 3 ? new Color32(178, 221, 255, 255) : new Color32(157, 199, 255, 255);
        }

        // Keep the silhouettes and gaps of the original wall art. Suppress static and
        // the repeated "Wall.PNG" lettering without touching any door or wall collider.
        Color32 hedge = level == 2 ? new Color32(68, 103, 66, 202) :
            level == 3 ? new Color32(51, 67, 98, 216) : new Color32(25, 22, 54, 230);
        var walls = room.transform.Find("Walls");
        if (walls)
            foreach (var wall in walls.GetComponentsInChildren<SpriteRenderer>()) wall.color = hedge;
        foreach (var door in room.DoorList)
            if (door.TryGetComponent<SpriteRenderer>(out var panel)) panel.color = hedge;

        Mark(room, Flower, -7.98f, 2.4f);
        Mark(room, Flower, 5.95f, 4.1f).flipX = true;
        Mark(room, Flower, -4.2f, -3.98f).flipX = true;
        Mark(room, Flower, 7.94f, -2.72f);
        Mark(room, Tear, 5.65f, 4.05f);
        if (level >= 3) Mark(room, Tear, -4.53f, -3.95f).flipX = true;
        if (level == 4) Mark(room, Tear, -7.84f, 2.34f);
    }

    // Centre of the blue flower in the original upper-left hedge.
    internal static SpriteRenderer AddFlower(Room room) => Mark(room, Flower, -6.5f, 3.72f);

    private static SpriteRenderer Mark(Room room, Sprite sprite, float x, float y)
    {
        var mark = new GameObject(sprite.name).AddComponent<SpriteRenderer>();
        mark.transform.SetParent(room.transform, false);
        mark.transform.localPosition = new Vector3(x, y, sprite == _tear ? -.02f : -.01f);
        mark.sortingLayerName = "Foreground";
        mark.sortingOrder = 6;
        mark.sprite = sprite;
        return mark;
    }

    private static Sprite Corner => _corner ? _corner : _corner = Print("Photo crop",
        "#############", "#WWWWWWWWWWW#", "#WWWWWWWWWWW#", "#WW##########",
        "#WW#.........", "#WW#.........", "#WW#.........", "#WW#.........",
        "#WW#.........", "#WW#.........", "#WW#.........", "#WW#.........",
        "####.........");

    private static Sprite Flower => _flower ? _flower : _flower = Print("Hedge flower",
        "......WWW.......", "......WWW.......", "..WWW.WWW..WWW..", "..WWWWWWWWWWWW..",
        "..WWWWWYYWWWWW..", "....WWYYYYWW....", ".....WYYYYW.....", "....WWWYYWWW....",
        "..WWWWW..WWWWW..", "..WWWW.GG.WWWW..", "...WW..GG..WW...", "GGG....GG...GGGG",
        ".GGGG..GG.GGGGG.", "..GGGGGGGGGGGG..", "....GGGGGGGG....", ".......GG.......");

    internal static Sprite File => _file ? _file : _file = Print("Meadow file",
        "..#########.....", "..#WWWWWWW##....", "..#WWWWWWWB##...", "..#WWWWWWWBB##..",
        "..#WWWWWWWBBB##.", "..#WWWWWWW#####.", "..#WWWWWWWWWB##.", "..#WWBBBBBWWB##.",
        "..#WWWWWWWWWB##.", "..#WWBBBBBBWB##.", "..#WWWWWWWWWB##.", "..#WWBBBBWWWB##.",
        "..#WWWWWWWWWB##.", "..#BBBBBBBBBB##.", "..#############.", "...############.");

    private static Sprite Tear => _tear ? _tear : _tear = Print("Broken pixels",
        "..............PPPPP.............",
        ".....C...##############..##.....",
        "...........####.....CCC.........",
        "................................",
        "..PP.....#################...#..",
        ".....CCCC######......PP.........",
        "..........##########............",
        "....................C..CCC......");

    private static Sprite Print(string name, params string[] rows)
    {
        int w = rows[0].Length, h = rows.Length;
        var pixels = new Color32[w * h];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
            pixels[(h - 1 - y) * w + x] = rows[y][x] switch
            {
                '#' => new Color32(11, 14, 38, 255),
                'W' => new Color32(255, 255, 226, 255),
                'B' => new Color32(106, 165, 232, 255),
                'C' => new Color32(0, 234, 255, 255),
                'P' => new Color32(242, 39, 131, 255),
                'G' => new Color32(121, 175, 50, 255),
                'Y' => new Color32(255, 186, 48, 255),
                _ => default
            };

        var texture = new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            name = name, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
        };
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        var sprite = Sprite.Create(texture, new Rect(0, 0, w, h), Vector2.one * .5f, 25f, 0, SpriteMeshType.FullRect);
        sprite.name = name;
        return sprite;
    }
}

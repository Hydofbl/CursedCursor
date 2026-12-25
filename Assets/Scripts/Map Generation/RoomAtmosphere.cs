using UnityEngine;

// The file that waits behind the junction, pinned to the hedge once the way to it is open.
internal static class RoomAtmosphere
{
    internal static SpriteRenderer PinFile(Room room)
    {
        var mark = new GameObject("Pinned file").AddComponent<SpriteRenderer>();
        mark.transform.SetParent(room.transform, false);
        mark.transform.localPosition = new Vector3(-6.5f, 3.72f, -.01f);
        mark.transform.localRotation = Quaternion.Euler(0f, 0f, 8f);
        mark.sortingLayerName = "Foreground";
        mark.sortingOrder = 6;
        mark.sprite = VirusArt.Get("badge_file");
        Juice.Add(mark.transform, 2f, .02f);
        return mark;
    }
}

using UnityEngine;

// The file that waits behind the junction, pinned to the hedge once the way to it is open.
internal static class RoomAtmosphere
{
    private const float CardSize = 1.1f;

    // The card of this room, still above the floor.
    internal static SpriteRenderer Card(Room room)
    {
        var card = new GameObject("Fallen card").AddComponent<SpriteRenderer>();
        card.transform.SetParent(room.transform, false);
        card.transform.position = RoomLayout.FreeSpot(room.transform.position, .5f);
        card.sortingLayerName = "Foreground";
        card.sortingOrder = 6;
        card.sprite = VirusArt.Get("badge_card");
        card.enabled = false;
        return card;
    }

    internal static System.Collections.IEnumerator Fall(SpriteRenderer card, float seconds)
    {
        var body = card.transform;
        float large = Juice.Motion > 0f ? VirusTuning.I.Fight.CardLarge : 1f;
        card.enabled = true;
        for (float age = 0f; card && age < seconds; age += Time.deltaTime)
        {
            // Slow at the top, its whole weight at the end.
            float k = age / seconds, down = k * k * k;
            body.localScale = Vector3.one * (CardSize * Mathf.Lerp(large, 1f, down));
            body.localRotation = Quaternion.Euler(0f, 0f, 14f * (1f - down) * Juice.Motion);
            yield return null;
        }
        if (!card) yield break;
        body.localScale = Vector3.one * CardSize;
        body.localRotation = Quaternion.identity;
        Juice.Add(body, 2f, .02f).Punch(6f);
        Sfx.Play(Sound.Thud, .35f, 1.2f);
        Fx.Sheets(body.position, 6);
    }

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

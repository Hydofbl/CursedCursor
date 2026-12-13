using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    public DungeonGenerationData DungeonGenerationData;

    private void Start()
    {
        Encounter[] encounters = DungeonGenerationData.GetEncounters();

        DungeonController.Instance.SetEncounters(DungeonGenerationData, encounters);
        SpawnRooms(DungeonCrawlerController.GenerateDungeon(encounters.Length));
    }

    private void SpawnRooms(IEnumerable<Vector2Int> rooms)
    {
        foreach(Vector2Int room in rooms)
        {
            RoomInfo roomInfo = new RoomInfo();
            roomInfo.X = room.x;
            roomInfo.Y = room.y;

            DungeonController.Instance.AddRoom(roomInfo);
        }
    }
}

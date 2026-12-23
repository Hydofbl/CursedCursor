using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    public DungeonGenerationData DungeonGenerationData;

    private void Start()
    {
        Encounter[] encounters = DungeonGenerationData.GetEncounters();

        DungeonController.Instance.SetEncounters(DungeonGenerationData, encounters);
        int rooms = encounters.Length - (encounters[0].IsPassive ? 1 : 0);
        SpawnRooms(DungeonCrawlerController.GenerateDungeon(rooms));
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

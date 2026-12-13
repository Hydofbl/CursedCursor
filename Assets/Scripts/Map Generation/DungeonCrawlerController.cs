using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Direction
{
    up = 0,
    left = 1,
    down = 2,
    right = 3
}

public class DungeonCrawlerController : MonoBehaviour
{
    private static readonly Dictionary<Direction, Vector2Int> _directionMovementMap = new Dictionary<Direction, Vector2Int>
    {
        {Direction.up, Vector2Int.up },
        {Direction.left, Vector2Int.left },
        {Direction.down, Vector2Int.down },
        {Direction.right, Vector2Int.right }
    };

    // Starting room and one connected room for each encounter
    public static List<Vector2Int> GenerateDungeon(int roomCount)
    {
        DungeonCrawler crawler = new DungeonCrawler(Vector2Int.zero);
        List<Vector2Int> positionsVisited = new List<Vector2Int> { Vector2Int.zero };

        while (positionsVisited.Count <= roomCount)
        {
            Vector2Int newPos = crawler.Move(_directionMovementMap);

            if (!positionsVisited.Contains(newPos))
            {
                positionsVisited.Add(newPos);
            }
        }

        return positionsVisited;
    }
}

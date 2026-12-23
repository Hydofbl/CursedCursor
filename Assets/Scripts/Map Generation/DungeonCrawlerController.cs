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

    // The last four positions are the hub and three independent leaves.
    // Randomize both the approach and the three rewards without ever isolating the key.
    public static List<Vector2Int> GenerateDungeon(int roomCount)
    {
        var positions = new List<Vector2Int> { Vector2Int.zero };
        var crawler = new DungeonCrawler(Vector2Int.zero);
        Vector2Int forward = crawler.Move(_directionMovementMap);
        Vector2Int side = new Vector2Int(-forward.y, forward.x) * (Random.value < 0.5f ? -1 : 1);
        int approach = Mathf.Max(1, roomCount - 4);
        int turn = Random.Range(0, Mathf.Max(1, approach - 1));
        Vector2Int junction = Vector2Int.zero;
        for (int i = 0; i < approach; i++)
        {
            // Keep two straight tiles before the junction so no leaf touches an earlier room.
            junction += i < turn ? side : forward;
            positions.Add(junction);
        }
        var exits = new[] { forward, side, -side };
        for (int i = 0; i < exits.Length; i++)
        {
            int choice = Random.Range(i, exits.Length);
            positions.Add(junction + exits[choice]);
            exits[choice] = exits[i];
        }
        return positions;
    }
}

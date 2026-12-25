using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Grows a random tree of rooms and gives every room a job.
// The key is never behind the guardian and optional rooms never block the way.
public static class DungeonPlanner
{
    public sealed class Cell
    {
        public Vector2Int At;
        public RoomRole Role = RoomRole.Passage;
        public Cell Parent;
        public int Depth, Exits;
        public string Waves = "";
    }

    private static readonly Vector2Int[] Ways = { Vector2Int.up, Vector2Int.left, Vector2Int.down, Vector2Int.right };
    public static bool UsedFallback { get; private set; }

    public static List<Cell> Create(int level, VirusTuning.LevelPlan plan, System.Random random)
    {
        UsedFallback = false;
        for (int attempt = 0; attempt < 2000; attempt++)
        {
            var cells = Grow(level, plan.Rooms, random);
            if (cells != null && Assign(cells, level, plan, random)) return cells;
        }
        UsedFallback = true;
        return Straight(plan);
    }

    private static List<Cell> Grow(int level, int count, System.Random random)
    {
        var cells = new List<Cell> { new Cell { At = Vector2Int.zero, Role = RoomRole.Start } };
        for (int tries = 0; cells.Count < count && tries < 400; tries++)
        {
            // Level 1 teaches in order: start, first fight, first card. After that it may branch.
            var from = level > 0 ? cells[random.Next(cells.Count)] :
                cells.Count < 3 ? cells[cells.Count - 1] : cells[random.Next(2, cells.Count)];
            var way = level == 0 && cells.Count == 1 ? Ways[random.Next(2) * 2 + 1] : Ways[random.Next(4)];
            var at = from.At + way;
            if (Mathf.Abs(at.x) > 4 || Mathf.Abs(at.y) > 3) continue;
            // Exactly one neighbour keeps it a tree, because doors open to every neighbour.
            if (cells.Any(c => c.At == at) || cells.Count(c => (c.At - at).sqrMagnitude == 1) != 1) continue;
            from.Exits++;
            cells.Add(new Cell { At = at, Parent = from, Depth = from.Depth + 1 });
        }
        return cells.Count == count ? cells : null;
    }

    private static bool Assign(List<Cell> cells, int level, VirusTuning.LevelPlan plan, System.Random random)
    {
        if (level > 0 && cells[0].Exits < 2) return false;
        var leaves = cells.Where(c => c.Exits == 0 && c.Parent != null).OrderByDescending(c => c.Depth).ToList();
        bool risk = level > 0;
        if (leaves.Count < (risk ? 4 : 3) || leaves[0].Depth < 4) return false;
        var boss = leaves[0];
        var key = leaves.Skip(1).FirstOrDefault(c => c.Depth >= 3 && Distance(c, boss) >= (level == 0 ? 2 : 4));
        if (key == null) return false;
        var card = level == 0 ? cells[2] : key;
        while (level > 0 && card.Depth > 2) card = card.Parent;
        if (card.Exits == 0 || card == boss.Parent) return false;

        boss.Role = RoomRole.Guardian;
        key.Role = RoomRole.Key;
        card.Role = RoomRole.Card;
        boss.Parent.Role = RoomRole.Junction;
        var rest = leaves.Where(c => c.Role == RoomRole.Passage).ToList();
        if (rest.Count < (risk ? 2 : 1)) return false;
        rest[0].Role = RoomRole.File;
        if (risk) rest[1].Role = RoomRole.Risk;

        var fights = Fights(level, plan, random);
        int fight = 0;
        foreach (var cell in cells.OrderBy(c => c.Depth))
            cell.Waves = cell.Role switch
            {
                RoomRole.Start => plan.Start,
                RoomRole.Key => plan.Key,
                RoomRole.File => plan.File,
                RoomRole.Risk => plan.Risk,
                RoomRole.Guardian => plan.Boss,
                RoomRole.Card => "",
                _ => fights[Mathf.Min(fight++, fights.Length - 1)]
            };
        return true;
    }

    // Another order and other waves every run, but a gentle first fight.
    private static string[] Fights(int level, VirusTuning.LevelPlan plan, System.Random random)
    {
        var t = VirusTuning.I;
        var fights = (string[])plan.Fights.Clone();
        if (!t.ShuffleFights || (level == 0 && RunProgress.SessionLosses == 0)) return fights;
        for (int i = 0; i < fights.Length; i++)
            if (plan.AltFights != null && i < plan.AltFights.Length && !string.IsNullOrEmpty(plan.AltFights[i]) && random.NextDouble() < t.AltWaveChance)
                fights[i] = plan.AltFights[i];
        for (int i = fights.Length - 1; i > 0; i--)
        {
            int other = random.Next(i + 1);
            (fights[i], fights[other]) = (fights[other], fights[i]);
        }
        int first = System.Array.FindIndex(fights, f => f.Count(char.IsLetter) <= t.FirstFightMax && f.IndexOfAny(new[] { 'L', 'G' }) < 0);
        if (first > 0) (fights[0], fights[first]) = (fights[first], fights[0]);
        return fights;
    }

    private static int Distance(Cell a, Cell b)
    {
        int steps = 0;
        while (a != b)
        {
            if (a.Depth >= b.Depth) a = a.Parent; else b = b.Parent;
            steps++;
        }
        return steps;
    }

    // Last resort, always valid.
    private static List<Cell> Straight(VirusTuning.LevelPlan plan)
    {
        Cell Next(Cell from, Vector2Int way, RoomRole role, string waves)
        {
            from.Exits++;
            return new Cell { At = from.At + way, Parent = from, Depth = from.Depth + 1, Role = role, Waves = waves };
        }
        var start = new Cell { Role = RoomRole.Start, Waves = plan.Start };
        var fight = Next(start, Vector2Int.right, RoomRole.Passage, plan.Fights[0]);
        var card = Next(fight, Vector2Int.right, RoomRole.Card, "");
        var hub = Next(card, Vector2Int.right, RoomRole.Junction, plan.Fights[1]);
        return new List<Cell>
        {
            start, fight, card, hub, Next(hub, Vector2Int.up, RoomRole.Key, plan.Key),
            Next(hub, Vector2Int.down, RoomRole.File, plan.File), Next(hub, Vector2Int.right, RoomRole.Guardian, plan.Boss)
        };
    }
}

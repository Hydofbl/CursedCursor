using System;
using System.Linq;
using UnityEngine;

[Serializable]
public class Encounter
{
    public int MeleeCount;
    public int RangedCount;
    [Tooltip("Enemies never attack. Teaches that touching an enemy hurts it.")]
    public bool IsPassive;

    public int EnemyCount => MeleeCount + RangedCount;
}

[CreateAssetMenu(fileName = "DungeonGenerationData.asset", menuName = "Game Datas/Dungeon Data")]
public class DungeonGenerationData : ScriptableObject
{
    public GameObject MeleePref;
    public GameObject RangedPref;

    [Tooltip("One room for each encounter, in the order the player enters them. A room has 10 spawn points.")]
    [SerializeField] private Encounter[] encounters;

    public Encounter[] GetEncounters()
    {
        if (!QuickTest.Enabled)
        {
            return encounters;
        }

        // First and last encounter with one enemy of each type
        return new[] { encounters.First(), encounters.Last() }.Select(encounter => new Encounter
        {
            MeleeCount = Mathf.Min(1, encounter.MeleeCount),
            RangedCount = Mathf.Min(1, encounter.RangedCount),
            IsPassive = encounter.IsPassive
        }).ToArray();
    }
}

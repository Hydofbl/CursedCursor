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

    [Tooltip("An opening passive wave shares its room with the first hunter. Last three encounters: key, file, guardian.")]
    [SerializeField] private Encounter[] encounters;

    public Encounter[] GetEncounters()
    {
        if (!QuickTest.Enabled)
        {
            return encounters;
        }

        // Keep the fork and the same victory rules even on a short test run.
        return encounters.Take(encounters[0].IsPassive ? 3 : 2)
            .Concat(encounters.Skip(encounters.Length - 3)).Select(encounter => new Encounter
        {
            MeleeCount = Mathf.Min(1, encounter.MeleeCount),
            RangedCount = Mathf.Min(1, encounter.RangedCount),
            IsPassive = encounter.IsPassive
        }).ToArray();
    }
}

using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    public DungeonGenerationData DungeonGenerationData;

    private void Start()
    {
        EnemySpawner.Instance.Data = DungeonGenerationData;
        // The seed is logged, so a strange map can be looked at again.
        int seed = System.Environment.TickCount;
        Debug.Log("Map seed " + seed);
        DungeonController.Instance.Build(BossTest.On ? BossTest.Rooms(VirusTuning.I.Plan) :
            DungeonPlanner.Create(VirusTuning.LevelIndex, VirusTuning.I.Plan, new System.Random(seed)));
    }
}

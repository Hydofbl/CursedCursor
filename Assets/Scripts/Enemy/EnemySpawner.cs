using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Transform parentTransform;

    public static EnemySpawner Instance;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public int SpawnEnemies(GameObject enemyPref, int amount, List<SpawnPoint> spawnPoints, Room room, bool isPassive)
    {
        int spawned = 0;
        while (spawned < amount)
        {
            // Reservoir sampling picks an unused point in one bounded pass.
            SpawnPoint spawnPoint = null;
            int available = 0;
            foreach (var point in spawnPoints)
            {
                if (!point.IsUsed && point.SpawnPointTransform && Random.Range(0, ++available) == 0)
                    spawnPoint = point;
            }
            if (spawnPoint == null) break;

            // instantiate enemy and set it's room
            BaseEnemyManager enemy = Instantiate(enemyPref, spawnPoint.SpawnPointTransform.position, Quaternion.identity, parentTransform).GetComponent<BaseEnemyManager>();
            enemy.Room = room;
            enemy.IsPassive = isPassive;

            spawnPoint.IsUsed = true;
            spawned++;
        }
        return spawned;
    }
}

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

    public void SpawnEnemies(GameObject enemyPref, int amount, List<SpawnPoint> spawnPoints, Room room, bool isPassive)
    {
        for (int i = 0; i < amount; i++)
        {
            SpawnPoint spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];

            if(spawnPoint.IsUsed)
            {
                i--;
                continue;
            }

            // instantiate enemy and set it's room
            BaseEnemyManager enemy = Instantiate(enemyPref, spawnPoint.SpawnPointTransform.position, Quaternion.identity, parentTransform).GetComponent<BaseEnemyManager>();
            enemy.Room = room;
            enemy.IsPassive = isPassive;

            spawnPoint.IsUsed = true;
        }
    }
}

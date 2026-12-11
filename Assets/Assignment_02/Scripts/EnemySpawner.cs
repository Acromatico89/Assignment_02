using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public Transform spawnPoint;

    void Start()
    {
        SpawnRandomEnemy();
    }

    void SpawnRandomEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError("EnemySpawner: no enemy prefabs assigned");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogWarning("EnemySpawner: no spawn point, using the spawner position");
            spawnPoint = transform;
        }

        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject prefab = enemyPrefabs[randomIndex];

        if (prefab == null)
        {
            Debug.LogError("EnemySpawner: prefab at index " + randomIndex + " is empty");
            return;
        }

        Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        Debug.Log("Spawned enemy: " + prefab.name);
    }
}

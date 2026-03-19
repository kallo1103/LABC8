using UnityEngine;
using System.Collections.Generic;

public class AdvancedEnemySpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    [Tooltip("List of enemy prefabs (variants) to spawn")]
    public List<GameObject> enemyPrefabs;
    
    [Tooltip("Time between spawns in seconds")]
    public float spawnInterval = 2f;
    
    [Tooltip("Spawn position offset radius")]
    public float spawnRadius = 5f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        // Check if there are prefabs to spawn
        if (enemyPrefabs == null || enemyPrefabs.Count == 0)
        {
            Debug.LogWarning("AdvancedEnemySpawner has no enemy prefabs assigned!");
            return;
        }

        // Randomly choose an enemy variant
        int randomIndex = Random.Range(0, enemyPrefabs.Count);
        GameObject prefabToSpawn = enemyPrefabs[randomIndex];
        
        if (prefabToSpawn == null) return;

        // Calculate a random spawn position within the radius
        Vector3 randomOffset = new Vector3(
            Random.Range(-spawnRadius, spawnRadius),
            0f,
            Random.Range(-spawnRadius, spawnRadius)
        );

        Vector3 spawnPosition = transform.position + randomOffset;

        // Spawn the enemy
        Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
    }
}

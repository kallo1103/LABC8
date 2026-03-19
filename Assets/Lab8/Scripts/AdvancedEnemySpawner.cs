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

    [Header("Visual Settings")]
    [Tooltip("Max number of enemies alive at once")]
    public int maxEnemies = 15;

    [Tooltip("Spawned enemies auto-destroy after this many seconds (0 = never)")]
    public float autoDestroyTime = 8f;

    private float timer;
    private int enemyCount = 0;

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

        // Limit max enemies in scene
        if (maxEnemies > 0 && enemyCount >= maxEnemies)
        {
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
        GameObject enemy = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
        enemyCount++;

        // Auto-destroy spawned enemy after a set time
        if (autoDestroyTime > 0)
        {
            Destroy(enemy, autoDestroyTime);
            Invoke(nameof(DecrementCount), autoDestroyTime);
        }
    }

    void DecrementCount()
    {
        enemyCount = Mathf.Max(0, enemyCount - 1);
    }

    // Draw a visual indicator in the Scene view for the spawn area
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, Vector3.one * 0.5f);
    }
}

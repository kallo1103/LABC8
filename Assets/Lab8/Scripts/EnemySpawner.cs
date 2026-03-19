using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public GameObject enemyPrefab;

    [Header("Visual Settings")]
    [Tooltip("Spawned enemies auto-destroy after this many seconds (0 = never)")]
    public float autoDestroyTime = 10f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (enemyPrefab != null)
            {
                GameObject enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
                Debug.Log("Spawned new Enemy at: " + transform.position);

                // Auto-destroy spawned enemy after a set time to prevent clutter
                if (autoDestroyTime > 0)
                {
                    Destroy(enemy, autoDestroyTime);
                }
            }
            else
            {
                Debug.LogWarning("Enemy Prefab is unassigned in EnemySpawner!");
            }
        }
    }

    // Draw a visual indicator in the Scene view for the spawn point
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 2f);
    }
}
